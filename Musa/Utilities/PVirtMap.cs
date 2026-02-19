using System.Collections.Generic;
using Musa.Components;
using Musa.Interop;

namespace Musa.Utilities;

public static class PVirtMap
{
    private static Dictionary<string, int> _aMps = new();
    private static Dictionary<Keys, int> _mps = new();

    private static Dictionary<Keys, int> _fMps = new()
    {
        { Keys.F13, 24 },
        { Keys.F18, 10 },
        { Keys.F23, 12 },
        { Keys.VolumeMute, 23 },
        { Keys.F14, 8 },
        { Keys.F19, 19 },
        { Keys.F24, 21 },
        { Keys.MediaPreviousTrack, 20 },
        { Keys.F15, 17 },
        { Keys.F20, 3 },
        { Keys.SelectMedia, 4 },
        { Keys.MediaNextTrack, 5 },
        { Keys.F16, 26 },
        { Keys.F21, 0 },
        { Keys.VolumeDown, 1 },
        { Keys.MediaPlayPause, 2 },
        { Keys.F17, 7 },
        { Keys.F22, 6 },
        { Keys.VolumeUp, 18 },
        { Keys.MediaStop, 25 }
    };

    static PVirtMap()
    {
        _mps = new Dictionary<Keys, int>()
            {
                { Keys.A, 9 },
                { Keys.B, 22 },
                { Keys.C, 20 },
                { Keys.D, 11 },
                { Keys.E, 2 },
                { Keys.F, 12 },
                { Keys.G, 13 },
                { Keys.H, 14 },
                { Keys.I, 7 },
                { Keys.J, 15 },
                { Keys.K, 16 },
                { Keys.L, 17 },
                { Keys.M, 24 },
                { Keys.N, 23 },
                { Keys.O, 8 },
                { Keys.Q, 0 },
                { Keys.R, 3 },
                { Keys.S, 10 },
                { Keys.T, 4 },
                { Keys.U, 6 },
                { Keys.V, 21 },
                { Keys.W, 1 },
                { Keys.X, 19 },
                { Keys.Y, 5 },
                { Keys.Z, 18 },
                { Keys.Space, 7 },
                { Keys.Oemcomma, 25 },
                { Keys.OemPeriod, 26 },
                { Keys.D0, 18 },
                { Keys.D1, 0 },
                { Keys.D2, 1 },
                { Keys.D3, 2 },
                { Keys.D4, 3 },
                { Keys.D5, 4 },
                { Keys.D6, 5 },
                { Keys.D7, 22 },
                { Keys.D8, 24 },
                { Keys.D9, 23 },
                { Keys.P, 27 },
                { Keys.Oem1, 28 },
                { Keys.Oem2, 29 }
            };

        _aMps = new Dictionary<string, int>()
            {
                { "A", 9 },
                { "B", 22 },
                { "C", 20 },
                { "D", 11 },
                { "E", 2 },
                { "F", 12 },
                { "G", 13 },
                { "H", 14 },
                { "I", 7 },
                { "J", 15 },
                { "K", 16 },
                { "L", 17 },
                { "M", 24 },
                { "N", 23 },
                { "O", 8 },
                { "Q", 0 },
                { "R", 3 },
                { "S", 10 },
                { "T", 4 },
                { "U", 6 },
                { "V", 21 },
                { "W", 1 },
                { "X", 19 },
                { "Y", 5 },
                { "Z", 18 },
                { "Space", 7 },
                { "Comma", 25 },
                { "Period", 26 },
                { " ", 7 },
                { ",", 25 },
                { ".", 26 },
                { "0", 18 },
                { "1", 0 },
                { "2", 1 },
                { "3", 2 },
                { "4", 3 },
                { "5", 4 },
                { "6", 5 },
                { "7", 22 },
                { "8", 24 },
                { "9", 23 },
                { "P", 27 },
                { ";", 28 },
                { "/", 29 }
            };
    }


    public static int? GetVtKI(Keys key, WindowsKeyboardType type) =>
        (type == WindowsKeyboardType.Default ? _mps : _fMps).TryGetValue(key, out var value) ? value : null;

    public static int? GetVtKi(string key) =>
        _aMps.TryGetValue(key, out var value) ? value : null;
}