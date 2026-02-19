using System.Runtime.InteropServices;
using System;

namespace Musa.Interop;

public static class WinApi
{
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    public static nint? CurrentWindowHandle;

    public const int GWL_EXSTYLE = -20;
    public const long WS_EX_NOACTIVATE = 0x08000000L;

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    public static bool IsFg()
    {
        if (CurrentWindowHandle == null)
        {
            return false;
        }

        var foregroundWindowHandle = GetForegroundWindow();

        return foregroundWindowHandle == CurrentWindowHandle.Value;
    }
}