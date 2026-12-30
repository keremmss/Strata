using System;
using System.IO;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace Strata.Services;

public static class MaskService
{
    private const int ModelSize = 320;
    private static readonly float[] Mean = [0.485f, 0.456f, 0.406f];
    private static readonly float[] Std = [0.229f, 0.224f, 0.225f];

    public static BitmapSource GenerateForegroundCutout(BitmapSource wallpaper, float threshold = 0.45f)
    {
        string modelPath = Path.Combine(AppContext.BaseDirectory, "Assets", "u2netp.onnx");
        if (!File.Exists(modelPath))
            throw new FileNotFoundException("ONNX modeli bulunamadı.", modelPath);

        var bgraWallpaper = new FormatConvertedBitmap(wallpaper, PixelFormats.Bgra32, null, 0);
        int origWidth = bgraWallpaper.PixelWidth;
        int origHeight = bgraWallpaper.PixelHeight;
        int origStride = origWidth * 4;
        byte[] origPixels = new byte[origHeight * origStride];
        bgraWallpaper.CopyPixels(origPixels, origStride, 0);

        var scaled = new TransformedBitmap(bgraWallpaper, new ScaleTransform((double)ModelSize / origWidth, (double)ModelSize / origHeight));
        var scaledBgra = new FormatConvertedBitmap(scaled, PixelFormats.Bgra32, null, 0);
        byte[] smallPixels = new byte[ModelSize * ModelSize * 4];
        scaledBgra.CopyPixels(smallPixels, ModelSize * 4, 0);

        var inputTensor = new DenseTensor<float>([1, 3, ModelSize, ModelSize]);
        for (int y = 0; y < ModelSize; y++)
        {
            for (int x = 0; x < ModelSize; x++)
            {
                int idx = (y * ModelSize + x) * 4;
                float r = smallPixels[idx + 2] / 255f;
                float g = smallPixels[idx + 1] / 255f;
                float b = smallPixels[idx] / 255f;

                inputTensor[0, 0, y, x] = (r - Mean[0]) / Std[0];
                inputTensor[0, 1, y, x] = (g - Mean[1]) / Std[1];
                inputTensor[0, 2, y, x] = (b - Mean[2]) / Std[2];
            }
        }

        float[] mask = new float[ModelSize * ModelSize];
        using (var session = new InferenceSession(modelPath))
        {
            string inputName = session.InputMetadata.Keys.First();
            using var results = session.Run([NamedOnnxValue.CreateFromTensor(inputName, inputTensor)]);
            var output = results.First().AsTensor<float>();

            float min = float.MaxValue;
            float max = float.MinValue;
            for (int y = 0; y < ModelSize; y++)
            {
                for (int x = 0; x < ModelSize; x++)
                {
                    float val = output[0, 0, y, x];
                    mask[y * ModelSize + x] = val;
                    if (val < min) min = val;
                    if (val > max) max = val;
                }
            }

            float range = max - min;
            if (range > 1e-6f)
            {
                for (int i = 0; i < mask.Length; i++)
                    mask[i] = (mask[i] - min) / range;
            }
        }

        float low = Math.Max(0f, threshold - 0.1f);
        float high = Math.Min(1f, threshold + 0.1f);
        float invSpan = 1f / Math.Max(1e-5f, high - low);

        for (int y = 0; y < origHeight; y++)
        {
            float sy = (float)y / (origHeight - 1) * (ModelSize - 1);
            int y0 = (int)sy;
            int y1 = Math.Min(y0 + 1, ModelSize - 1);
            float fy = sy - y0;

            for (int x = 0; x < origWidth; x++)
            {
                float sx = (float)x / (origWidth - 1) * (ModelSize - 1);
                int x0 = (int)sx;
                int x1 = Math.Min(x0 + 1, ModelSize - 1);
                float fx = sx - x0;

                float m00 = mask[y0 * ModelSize + x0];
                float m10 = mask[y0 * ModelSize + x1];
                float m01 = mask[y1 * ModelSize + x0];
                float m11 = mask[y1 * ModelSize + x1];

                float val = (m00 * (1 - fx) + m10 * fx) * (1 - fy) +
                            (m01 * (1 - fx) + m11 * fx) * fy;

                float t = Math.Clamp((val - low) * invSpan, 0f, 1f);
                float smooth = t * t * (3f - 2f * t);

                origPixels[y * origStride + x * 4 + 3] = (byte)(smooth * 255f);
            }
        }

        var result = BitmapSource.Create(origWidth, origHeight, 96, 96, PixelFormats.Bgra32, null, origPixels, origStride);
        result.Freeze();
        return result;
    }
}
