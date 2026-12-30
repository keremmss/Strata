namespace Strata.Models;

public class AppSettings
{
    public string Language { get; set; } = "en";
    public double FontSize { get; set; } = 160;
    public double OffsetX { get; set; } = 0;
    public double OffsetY { get; set; } = 110;
    public double Opacity { get; set; } = 0.95;
    public string ColorHex { get; set; } = "#FFFFFF";
    public string FontFamily { get; set; } = "Segoe UI Variable Display";
    public string FontWeight { get; set; } = "Bold";
    public bool Use24Hour { get; set; } = true;
    public bool ShowDate { get; set; } = true;
    public bool EnableShadow { get; set; } = true;
    public bool StartWithWindows { get; set; } = false;
    public float MaskThreshold { get; set; } = 0.45f;
}
