using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using Microsoft.Win32;
using Forms = System.Windows.Forms;
using Strata.Models;
using Strata.Services;
using Strata.Views;

namespace Strata;

public partial class MainWindow : Window
{
    private const int WM_HOTKEY = 0x0312;
    private const int HOTKEY_SETTINGS = 9001;
    private const int HOTKEY_EXIT = 9002;
    private const uint MOD_ALT = 0x0001;
    private const uint MOD_CONTROL = 0x0002;
    private const uint VK_S = 0x53;
    private const uint VK_Q = 0x51;

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private readonly DispatcherTimer _timer = new();
    private readonly AppSettings _settings;
    private Forms.NotifyIcon? _trayIcon;
    private SettingsWindow? _settingsWindow;
    private SwipeUpService? _swipeUpService;
    private bool _isClosing;
    private IntPtr _hwnd;
    private string? _lastWallpaperPath;

    public MainWindow()
    {
        InitializeComponent();
        _settings = SettingsService.Load();
        ApplySettings();
        UpdateClock();
        SetupTrayIcon();

        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;

        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (_, _) => UpdateClock();
        _timer.Start();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        _hwnd = new WindowInteropHelper(this).Handle;
        HwndSource.FromHwnd(_hwnd)?.AddHook(WndProc);
        RegisterHotKey(_hwnd, HOTKEY_SETTINGS, MOD_CONTROL | MOD_ALT, VK_S);
        RegisterHotKey(_hwnd, HOTKEY_EXIT, MOD_CONTROL | MOD_ALT, VK_Q);

        DesktopLayerService.AttachToDesktop(_hwnd);
        _swipeUpService = new SwipeUpService();
        _swipeUpService.DragMoved += OnSwipeDragMoved;
        _swipeUpService.DragEnded += OnSwipeDragEnded;
        await ReloadWallpaperAndMaskAsync();
    }

    private void OnSwipeDragMoved(double y) { if (_isClosing) return; Dispatcher.BeginInvoke(() => { RootTranslate.BeginAnimation(TranslateTransform.YProperty, null); RootGrid.BeginAnimation(OpacityProperty, null); RootTranslate.Y = y; RootGrid.Opacity = Math.Clamp(1.0 + y / (Math.Max(ActualHeight, 1) * 0.85), 0.15, 1.0); }); }
    private void OnSwipeDragEnded(double y) { if (_isClosing) return; Dispatcher.BeginInvoke(() => { double h = Math.Max(ActualHeight, 1); var e = new CubicEase { EasingMode = EasingMode.EaseOut }; if (Math.Abs(y) >= h * 0.22) { _isClosing = true; var s = new DoubleAnimation(-h, TimeSpan.FromMilliseconds(260)) { EasingFunction = e }; s.Completed += (_, _) => ExitApp(); RootTranslate.BeginAnimation(TranslateTransform.YProperty, s); RootGrid.BeginAnimation(OpacityProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(240)) { EasingFunction = e }); } else { RootTranslate.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(220)) { EasingFunction = e }); RootGrid.BeginAnimation(OpacityProperty, new DoubleAnimation(1, TimeSpan.FromMilliseconds(200)) { EasingFunction = e }); } }); }

    private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category != UserPreferenceCategory.Desktop) return;

        Dispatcher.InvokeAsync(async () =>
        {
            await Task.Delay(500);
            string? current = WallpaperService.GetCurrentWallpaperPath();
            if (current != null && current != _lastWallpaperPath)
                await ReloadWallpaperAndMaskAsync();
        });
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY)
        {
            int id = wParam.ToInt32();
            if (id == HOTKEY_SETTINGS)
            {
                OpenSettings();
                handled = true;
            }
            else if (id == HOTKEY_EXIT)
            {
                ExitApp();
                handled = true;
            }
        }
        return IntPtr.Zero;
    }

    private void SetupTrayIcon()
    {
        _trayIcon = new Forms.NotifyIcon
        {
            Icon = System.Drawing.SystemIcons.Application,
            Text = "Strata — Depth Clock",
            Visible = true
        };

        UpdateTrayMenu();

        _trayIcon.MouseClick += (_, e) =>
        {
            if (e.Button == Forms.MouseButtons.Left)
                OpenSettings();
        };
    }

    private void UpdateTrayMenu()
    {
        if (_trayIcon is null) return;
        string l = _settings.Language;

        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add(LocalizationService.Get(l, "TraySettings"), null, (_, _) => OpenSettings());
        menu.Items.Add(LocalizationService.Get(l, "TrayRefresh"), null, async (_, _) => await ReloadWallpaperAndMaskAsync());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(LocalizationService.Get(l, "TrayExit"), null, (_, _) => ExitApp());
        _trayIcon.ContextMenuStrip = menu;
    }

    private void OpenSettings()
    {
        if (_settingsWindow is { IsVisible: true })
        {
            _settingsWindow.Activate();
            return;
        }

        _settingsWindow = new SettingsWindow(
            _settings,
            onChanged: () =>
            {
                ApplySettings();
                UpdateClock();
                UpdateTrayMenu();
                StartupService.SetStartup(_settings.StartWithWindows);
                SettingsService.Save(_settings);
            },
            onRefreshMask: async () => await ReloadWallpaperAndMaskAsync(),
            onExit: ExitApp);

        _settingsWindow.Show();
    }

    private void ApplySettings()
    {
        ClockText.FontSize = _settings.FontSize;
        ClockText.FontFamily = new System.Windows.Media.FontFamily(_settings.FontFamily);
        ClockText.FontWeight = ParseFontWeight(_settings.FontWeight);
        ClockContainer.Opacity = _settings.Opacity;
        ClockContainer.RenderTransform = new TranslateTransform(_settings.OffsetX, 0);
        ClockContainer.Margin = new Thickness(0, _settings.OffsetY, 0, 0);
        DateText.Visibility = _settings.ShowDate ? Visibility.Visible : Visibility.Collapsed;

        ClockContainer.Effect = _settings.EnableShadow
            ? new DropShadowEffect { Color = Colors.Black, BlurRadius = 18, ShadowDepth = 2, Opacity = 0.45 }
            : null;

        try
        {
            var color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(_settings.ColorHex);
            ClockText.Foreground = new SolidColorBrush(color);
            DateText.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromArgb(204, color.R, color.G, color.B));
        }
        catch { }
    }

    private static FontWeight ParseFontWeight(string weight) => weight switch
    {
        "Thin" => FontWeights.Thin,
        "Light" => FontWeights.Light,
        "Normal" => FontWeights.Normal,
        "SemiBold" => FontWeights.SemiBold,
        "ExtraBold" => FontWeights.ExtraBold,
        _ => FontWeights.Bold
    };

    private async Task ReloadWallpaperAndMaskAsync()
    {
        string? wallpaperPath = WallpaperService.GetCurrentWallpaperPath();
        if (wallpaperPath is null) return;

        _lastWallpaperPath = wallpaperPath;
        var wallpaper = WallpaperService.LoadWallpaperBitmap(wallpaperPath);
        if (wallpaper is null) return;

        WallpaperImage.Source = wallpaper;
        float threshold = _settings.MaskThreshold;
        var foreground = await Task.Run(() => MaskService.GenerateForegroundCutout(wallpaper, threshold));
        ForegroundImage.Source = foreground;
    }

    private void UpdateClock()
    {
        var now = DateTime.Now;
        var culture = LocalizationService.GetCulture(_settings.Language);
        ClockText.Text = _settings.Use24Hour ? now.ToString("HH:mm") : now.ToString("hh:mm tt", culture);
        DateText.Text = now.ToString("dd MMMM dddd", culture);
    }

    private void ExitApp()
    {
        _swipeUpService?.Dispose();
        SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;

        if (_hwnd != IntPtr.Zero)
        {
            UnregisterHotKey(_hwnd, HOTKEY_SETTINGS);
            UnregisterHotKey(_hwnd, HOTKEY_EXIT);
        }

        _settingsWindow?.Close();
        if (_trayIcon is not null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }
        System.Windows.Application.Current.Shutdown();
    }
}

