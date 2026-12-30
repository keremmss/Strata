using System.Collections.Generic;
using System.Globalization;

namespace Strata.Services;

public static class LocalizationService
{
    public static readonly Dictionary<string, string> Languages = new()
    {
        ["en"] = "English",
        ["tr"] = "Türkçe",
        ["de"] = "Deutsch",
        ["ar"] = "العربية",
        ["ja"] = "日本語",
        ["zh"] = "中文 (简体)"
    };

    private static readonly Dictionary<string, Dictionary<string, string>> Strings = new()
    {
        ["en"] = new()
        {
            ["Title"] = "Strata Settings",
            ["Subtitle"] = "Depth Desktop Clock",
            ["SecAppearance"] = "APPEARANCE",
            ["SecDepth"] = "DEPTH MASK",
            ["SecSystem"] = "SYSTEM",
            ["SecSupport"] = "SUPPORT & COMMUNITY",
            ["Size"] = "Clock Size",
            ["OffsetX"] = "Horizontal Position (X)",
            ["OffsetY"] = "Vertical Position (Y)",
            ["Opacity"] = "Opacity",
            ["Font"] = "Font Family",
            ["Weight"] = "Font Weight",
            ["Color"] = "Color (Hex)",
            ["Use24h"] = "24-hour format",
            ["ShowDate"] = "Show date",
            ["Shadow"] = "Subtle drop shadow",
            ["Threshold"] = "Cutout Sensitivity",
            ["Refresh"] = "Refresh Wallpaper & Mask",
            ["Language"] = "Language",
            ["AutoStart"] = "Start with Windows",
            ["Rate"] = "Rate on Microsoft Store",
            ["GitHub"] = "View & Star on GitHub",
            ["Support"] = "Support the Developer",
            ["Exit"] = "Exit Strata (Ctrl + Alt + Q)",
            ["Shortcuts"] = "Shortcuts: Ctrl+Alt+S (Settings) · Ctrl+Alt+Q (Exit)",
            ["TraySettings"] = "Settings (Ctrl+Alt+S)",
            ["TrayRefresh"] = "Refresh Wallpaper",
            ["TrayExit"] = "Exit (Ctrl+Alt+Q)"
        },
        ["tr"] = new()
        {
            ["Title"] = "Strata Ayarlar",
            ["Subtitle"] = "Derinlikli Masaüstü Saati",
            ["SecAppearance"] = "GÖRÜNÜM",
            ["SecDepth"] = "DERİNLİK MASKESİ",
            ["SecSystem"] = "SİSTEM",
            ["SecSupport"] = "DESTEK VE TOPLULUK",
            ["Size"] = "Saat Boyutu",
            ["OffsetX"] = "Yatay Konum (X)",
            ["OffsetY"] = "Dikey Konum (Y)",
            ["Opacity"] = "Şeffaflık",
            ["Font"] = "Yazı Tipi",
            ["Weight"] = "Yazı Kalınlığı",
            ["Color"] = "Renk (Hex)",
            ["Use24h"] = "24 saat formatı",
            ["ShowDate"] = "Tarihi göster",
            ["Shadow"] = "İnce arka plan gölgesi",
            ["Threshold"] = "Kesim Hassasiyeti",
            ["Refresh"] = "Duvar Kağıdını ve Maskeyi Yenile",
            ["Language"] = "Dil",
            ["AutoStart"] = "Windows ile otomatik başlat",
            ["Rate"] = "Microsoft Store'da Puanla",
            ["GitHub"] = "GitHub'da İncele ve Yıldızla",
            ["Support"] = "Geliştiriciye Destek Ol",
            ["Exit"] = "Uygulamadan Çık (Ctrl + Alt + Q)",
            ["Shortcuts"] = "Kısayollar: Ctrl+Alt+S (Ayarlar) · Ctrl+Alt+Q (Çıkış)",
            ["TraySettings"] = "Ayarlar (Ctrl+Alt+S)",
            ["TrayRefresh"] = "Duvar Kağıdını Yenile",
            ["TrayExit"] = "Çıkış (Ctrl+Alt+Q)"
        },
        ["de"] = new()
        {
            ["Title"] = "Strata Einstellungen",
            ["Subtitle"] = "Tiefen-Desktop-Uhr",
            ["SecAppearance"] = "DARSTELLUNG",
            ["SecDepth"] = "TIEFENMASKE",
            ["SecSystem"] = "SYSTEM",
            ["SecSupport"] = "SUPPORT & COMMUNITY",
            ["Size"] = "Uhrgröße",
            ["OffsetX"] = "Horizontale Position (X)",
            ["OffsetY"] = "Vertikale Position (Y)",
            ["Opacity"] = "Deckkraft",
            ["Font"] = "Schriftart",
            ["Weight"] = "Schriftstärke",
            ["Color"] = "Farbe (Hex)",
            ["Use24h"] = "24-Stunden-Format",
            ["ShowDate"] = "Datum anzeigen",
            ["Shadow"] = "Dezenter Schatten",
            ["Threshold"] = "Maskenempfindlichkeit",
            ["Refresh"] = "Hintergrund & Maske aktualisieren",
            ["Language"] = "Sprache",
            ["AutoStart"] = "Mit Windows starten",
            ["Rate"] = "Im Microsoft Store bewerten",
            ["GitHub"] = "Auf GitHub ansehen & Stern geben",
            ["Support"] = "Entwickler unterstützen",
            ["Exit"] = "Strata beenden (Strg + Alt + Q)",
            ["Shortcuts"] = "Kürzel: Strg+Alt+S (Einstellungen) · Strg+Alt+Q (Beenden)",
            ["TraySettings"] = "Einstellungen (Strg+Alt+S)",
            ["TrayRefresh"] = "Hintergrund aktualisieren",
            ["TrayExit"] = "Beenden (Strg+Alt+Q)"
        },
        ["ar"] = new()
        {
            ["Title"] = "إعدادات Strata",
            ["Subtitle"] = "ساعة سطح المكتب بعمق",
            ["SecAppearance"] = "المظهر",
            ["SecDepth"] = "قناع العمق",
            ["SecSystem"] = "النظام",
            ["SecSupport"] = "الدعم والمجتمع",
            ["Size"] = "حجم الساعة",
            ["OffsetX"] = "الموضع الأفقي (X)",
            ["OffsetY"] = "الموضع العمودي (Y)",
            ["Opacity"] = "الشفافية",
            ["Font"] = "الخط",
            ["Weight"] = "سمك الخط",
            ["Color"] = "اللون (Hex)",
            ["Use24h"] = "تنسيق 24 ساعة",
            ["ShowDate"] = "إظهار التاريخ",
            ["Shadow"] = "ظل خفيف",
            ["Threshold"] = "حساسية القص",
            ["Refresh"] = "تحديث الخلفية والقناع",
            ["Language"] = "اللغة",
            ["AutoStart"] = "التشغيل مع Windows",
            ["Rate"] = "التقييم على Microsoft Store",
            ["GitHub"] = "عرض على GitHub",
            ["Support"] = "دعم المطور",
            ["Exit"] = "خروج (Ctrl + Alt + Q)",
            ["Shortcuts"] = "الاختصارات: Ctrl+Alt+S (الإعدادات) · Ctrl+Alt+Q (خروج)",
            ["TraySettings"] = "الإعدادات (Ctrl+Alt+S)",
            ["TrayRefresh"] = "تحديث الخلفية",
            ["TrayExit"] = "خروج (Ctrl+Alt+Q)"
        },
        ["ja"] = new()
        {
            ["Title"] = "Strata 設定",
            ["Subtitle"] = "深度デスクトップ時計",
            ["SecAppearance"] = "外観",
            ["SecDepth"] = "深度マスク",
            ["SecSystem"] = "システム",
            ["SecSupport"] = "サポートとコミュニティ",
            ["Size"] = "時計のサイズ",
            ["OffsetX"] = "水平位置 (X)",
            ["OffsetY"] = "垂直位置 (Y)",
            ["Opacity"] = "不透明度",
            ["Font"] = "フォント",
            ["Weight"] = "フォントの太さ",
            ["Color"] = "色 (Hex)",
            ["Use24h"] = "24時間表示",
            ["ShowDate"] = "日付を表示",
            ["Shadow"] = "控えめなドロップシャドウ",
            ["Threshold"] = "切り抜き感度",
            ["Refresh"] = "壁紙とマスクを更新",
            ["Language"] = "言語",
            ["AutoStart"] = "Windows起動時に自動開始",
            ["Rate"] = "Microsoft Store で評価する",
            ["GitHub"] = "GitHub で見る・スターを付ける",
            ["Support"] = "開発者を支援する",
            ["Exit"] = "Strata を終了 (Ctrl + Alt + Q)",
            ["Shortcuts"] = "ショートカット: Ctrl+Alt+S (設定) · Ctrl+Alt+Q (終了)",
            ["TraySettings"] = "設定 (Ctrl+Alt+S)",
            ["TrayRefresh"] = "壁紙を更新",
            ["TrayExit"] = "終了 (Ctrl+Alt+Q)"
        },
        ["zh"] = new()
        {
            ["Title"] = "Strata 设置",
            ["Subtitle"] = "景深桌面时钟",
            ["SecAppearance"] = "外观",
            ["SecDepth"] = "景深遮罩",
            ["SecSystem"] = "系统",
            ["SecSupport"] = "支持与社区",
            ["Size"] = "时钟大小",
            ["OffsetX"] = "水平位置 (X)",
            ["OffsetY"] = "垂直位置 (Y)",
            ["Opacity"] = "不透明度",
            ["Font"] = "字体",
            ["Weight"] = "字重",
            ["Color"] = "颜色 (Hex)",
            ["Use24h"] = "24小时制",
            ["ShowDate"] = "显示日期",
            ["Shadow"] = "柔和阴影",
            ["Threshold"] = "抠图灵敏度",
            ["Refresh"] = "刷新壁纸与遮罩",
            ["Language"] = "语言",
            ["AutoStart"] = "随 Windows 启动",
            ["Rate"] = "在 Microsoft Store 评分",
            ["GitHub"] = "在 GitHub 查看并点星",
            ["Support"] = "支持开发者",
            ["Exit"] = "退出 Strata (Ctrl + Alt + Q)",
            ["Shortcuts"] = "快捷键: Ctrl+Alt+S (设置) · Ctrl+Alt+Q (退出)",
            ["TraySettings"] = "设置 (Ctrl+Alt+S)",
            ["TrayRefresh"] = "刷新壁纸",
            ["TrayExit"] = "退出 (Ctrl+Alt+Q)"
        }
    };

    public static string Get(string lang, string key)
    {
        if (Strings.TryGetValue(lang, out var dict) && dict.TryGetValue(key, out var value))
            return value;
        return Strings["en"].TryGetValue(key, out var fallback) ? fallback : key;
    }

    public static CultureInfo GetCulture(string lang) => lang switch
    {
        "tr" => new CultureInfo("tr-TR"),
        "de" => new CultureInfo("de-DE"),
        "ar" => new CultureInfo("ar-SA"),
        "ja" => new CultureInfo("ja-JP"),
        "zh" => new CultureInfo("zh-CN"),
        _ => new CultureInfo("en-US")
    };
}
