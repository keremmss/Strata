# Strata — Depth Desktop Clock

Minimalist, lightweight depth-effect desktop clock for Windows 10 & 11.
Places a clean clock behind the foreground subject of your current wallpaper using a one-time local ONNX cutout — zero cloud dependency, near-zero idle CPU usage.

## Features
- **Automatic Depth Masking:** Extracts foreground subjects locally using u2netp.onnx and caches the cutout.
- **Desktop Native Layer:** Sits cleanly behind desktop icons (WorkerW) without interfering with clicks or Alt+Tab.
- **Live Wallpaper Tracking:** Automatically refreshes the mask when you change your Windows wallpaper.
- **Full Customization:** Font family (all system fonts), weight, size, X/Y offset, opacity, hex color, 12/24h format, date toggle, and subtle drop shadow.
- **Multi-Language UI:** English (default), Türkçe, Deutsch, العربية, 日本語, 中文 (简体).
- **Global Shortcuts:** Ctrl + Alt + S (Settings) · Ctrl + Alt + Q (Exit).

## Build from Source

    dotnet build
    dotnet run

## License
MIT
