using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Strata.Services;

public sealed class SwipeUpService : IDisposable
{
    private const int WH_MOUSE_LL = 14;
    private const int WM_LBUTTONDOWN = 0x0201;
    private const int WM_MOUSEMOVE = 0x0200;
    private const int WM_LBUTTONUP = 0x0202;

    private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int x; public int y; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MSLLHOOKSTRUCT
    {
        public POINT pt;
        public uint mouseData;
        public uint flags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string? lpModuleName);

    [DllImport("user32.dll")]
    private static extern IntPtr WindowFromPoint(POINT point);

    [DllImport("user32.dll")] private static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);
    [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    private readonly LowLevelMouseProc _proc;
    private IntPtr _hookId = IntPtr.Zero;
    private bool _tracking;
    private bool _dragging;
    private POINT _startPt;

    public event Action<double>? DragMoved;
    public event Action<double>? DragEnded;

    public SwipeUpService()
    {
        _proc = HookCallback;
        using var curProcess = Process.GetCurrentProcess();
        using var curModule = curProcess.MainModule!;
        _hookId = SetWindowsHookEx(WH_MOUSE_LL, _proc, GetModuleHandle(curModule.ModuleName), 0);
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            int msg = wParam.ToInt32();
            var info = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);

            if (msg == WM_LBUTTONDOWN && IsDesktopPoint(info.pt))
            {
                _tracking = true;
                _dragging = false;
                _startPt = info.pt;
            }
            else if (msg == WM_MOUSEMOVE && _tracking)
            {
                int dy = info.pt.y - _startPt.y;
                int dx = Math.Abs(info.pt.x - _startPt.x);

                if (!_dragging && dy < -10)
                    _dragging = true;

                if (_dragging)
                    DragMoved?.Invoke(Math.Min(0, dy));
            }
            else if (msg == WM_LBUTTONUP && _tracking)
            {
                bool wasDragging = _dragging;
                double finalDy = Math.Min(0, info.pt.y - _startPt.y);
                _tracking = false;
                _dragging = false;

                if (wasDragging)
                    DragEnded?.Invoke(finalDy);
            }
        }

        return CallNextHookEx(_hookId, nCode, wParam, lParam);
    }

    private static bool IsDesktopPoint(POINT pt)
    {
        IntPtr hwnd = WindowFromPoint(pt);
        if (hwnd == IntPtr.Zero) return false;

        var sb = new StringBuilder(64);
        GetClassName(hwnd, sb, sb.Capacity);
        string cls = sb.ToString();
        if (cls is "SysListView32" or "SHELLDLL_DefView" or "WorkerW" or "Progman" || cls.StartsWith("HwndWrapper") || cls.StartsWith("HwndWrapper")) return true;
        IntPtr root = GetAncestor(hwnd, 2);
        if (root != IntPtr.Zero) { sb.Clear(); GetClassName(root, sb, sb.Capacity); cls = sb.ToString(); }
        return cls is "SysListView32" or "SHELLDLL_DefView" or "WorkerW" or "Progman" || cls.StartsWith("HwndWrapper") || cls.StartsWith("HwndWrapper");
    }

    public void Dispose()
    {
        if (_hookId != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_hookId);
            _hookId = IntPtr.Zero;
        }
    }
}



