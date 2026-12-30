using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Strata.Models;
using Strata.Services;

namespace Strata.Views;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;
    private readonly Action _onChanged;
    private readonly Action _onRefreshMask;
    private readonly Action _onExit;
    private bool _isLoading = true;

    public SettingsWindow(AppSettings settings, Action onChanged, Action onRefreshMask, Action onExit)
    {
        InitializeComponent();
        _settings = settings;
        _onChanged = onChanged;
        _onRefreshMask = onRefreshMask;
        _onExit = onExit;

        var fonts = Fonts.SystemFontFamilies
            .Select(f => f.Source)
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
            .ToList();

        FontBox.ItemsSource = fonts;
        WeightBox.ItemsSource = new[] { "Thin", "Light", "Normal", "SemiBold", "Bold", "ExtraBold" };
        LangBox.ItemsSource = LocalizationService.Languages.ToList();

        SizeSlider.Value = _settings.FontSize;
        XSlider.Value = _settings.OffsetX;
        YSlider.Value = _settings.OffsetY;
        OpacitySlider.Value = _settings.Opacity;
        ColorBox.Text = _settings.ColorHex;
        FontBox.SelectedItem = fonts.Contains(_settings.FontFamily) ? _settings.FontFamily : fonts.FirstOrDefault();
        WeightBox.SelectedItem = _settings.FontWeight;
        Use24hCheck.IsChecked = _settings.Use24Hour;
        ShowDateCheck.IsChecked = _settings.ShowDate;
        ShadowCheck.IsChecked = _settings.EnableShadow;
        MaskSlider.Value = _settings.MaskThreshold;
        LangBox.SelectedValue = _settings.Language;
        AutoStartCheck.IsChecked = _settings.StartWithWindows;

        ApplyLocalization();
        UpdateLabels();
        _isLoading = false;
    }

    private void ApplyLocalization()
    {
        string l = _settings.Language;
        FlowDirection = l == "ar" ? System.Windows.FlowDirection.RightToLeft : System.Windows.FlowDirection.LeftToRight;

        Title = LocalizationService.Get(l, "Title");
        SubtitleText.Text = LocalizationService.Get(l, "Subtitle");
        SecAppearanceText.Text = LocalizationService.Get(l, "SecAppearance");
        SecDepthText.Text = LocalizationService.Get(l, "SecDepth");
        SecSystemText.Text = LocalizationService.Get(l, "SecSystem");
        SecSupportText.Text = LocalizationService.Get(l, "SecSupport");
        SizeLabel.Text = LocalizationService.Get(l, "Size");
        XLabel.Text = LocalizationService.Get(l, "OffsetX");
        YLabel.Text = LocalizationService.Get(l, "OffsetY");
        OpacityLabel.Text = LocalizationService.Get(l, "Opacity");
        FontLabel.Text = LocalizationService.Get(l, "Font");
        WeightLabel.Text = LocalizationService.Get(l, "Weight");
        ColorLabel.Text = LocalizationService.Get(l, "Color");
        Use24hCheck.Content = LocalizationService.Get(l, "Use24h");
        ShowDateCheck.Content = LocalizationService.Get(l, "ShowDate");
        ShadowCheck.Content = LocalizationService.Get(l, "Shadow");
        MaskLabel.Text = LocalizationService.Get(l, "Threshold");
        RefreshBtn.Content = LocalizationService.Get(l, "Refresh");
        LangLabel.Text = LocalizationService.Get(l, "Language");
        AutoStartCheck.Content = LocalizationService.Get(l, "AutoStart");
        RateBtn.Content = LocalizationService.Get(l, "Rate");
        GitHubBtn.Content = LocalizationService.Get(l, "GitHub");
        SupportBtn.Content = LocalizationService.Get(l, "Support");
        ExitBtn.Content = LocalizationService.Get(l, "Exit");
        ShortcutsText.Text = LocalizationService.Get(l, "Shortcuts");
    }

    private void UpdateLabels()
    {
        SizeVal.Text = $"{(int)SizeSlider.Value} px";
        XVal.Text = $"{(int)XSlider.Value}";
        YVal.Text = $"{(int)YSlider.Value}";
        OpacityVal.Text = $"{(int)(OpacitySlider.Value * 100)}%";
        MaskVal.Text = $"{MaskSlider.Value:0.00}";
    }

    private void Lang_Changed(object sender, EventArgs e)
    {
        if (_isLoading) return;
        if (LangBox.SelectedValue is string code)
        {
            _settings.Language = code;
            ApplyLocalization();
            _onChanged();
        }
    }

    private void Control_Changed(object sender, EventArgs e)
    {
        if (_isLoading) return;

        _settings.FontSize = SizeSlider.Value;
        _settings.OffsetX = XSlider.Value;
        _settings.OffsetY = YSlider.Value;
        _settings.Opacity = OpacitySlider.Value;
        _settings.ColorHex = ColorBox.Text.Trim();
        if (FontBox.SelectedItem is string font) _settings.FontFamily = font;
        if (WeightBox.SelectedItem is string weight) _settings.FontWeight = weight;
        _settings.Use24Hour = Use24hCheck.IsChecked == true;
        _settings.ShowDate = ShowDateCheck.IsChecked == true;
        _settings.EnableShadow = ShadowCheck.IsChecked == true;
        _settings.MaskThreshold = (float)MaskSlider.Value;
        _settings.StartWithWindows = AutoStartCheck.IsChecked == true;

        UpdateLabels();
        _onChanged();
    }

    private void PresetColor_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button btn && btn.Tag is string hex)
            ColorBox.Text = hex;
    }

    private void RefreshMask_Click(object sender, RoutedEventArgs e) => _onRefreshMask();
    private void Rate_Click(object sender, RoutedEventArgs e) => OpenUrl("ms-windows-store://review/?ProductId=9NBLGGH4NNS1");
    private void GitHub_Click(object sender, RoutedEventArgs e) => OpenUrl("https://github.com/keremmss/Strata");
    private void Support_Click(object sender, RoutedEventArgs e) => OpenUrl("https://github.com/sponsors/keremmss");
    private void Exit_Click(object sender, RoutedEventArgs e) => _onExit();

    private static void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); } catch { }
    }
}
