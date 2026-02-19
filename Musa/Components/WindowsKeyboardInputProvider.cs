using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Avalonia.Threading;
using Musa.Core;
using Musa.Interop;

namespace Musa.Components;

public enum WindowsKeyboardType
{
    Default,
    Gherkin,
    Falcon20
}

[StructLayout(LayoutKind.Sequential)]
public struct OptInt
{
    public int HasValue;
    public int Value;

    public static OptInt None() => new OptInt { HasValue = 0, Value = 0 };
    public static OptInt Some(int value) => new OptInt { HasValue = 1, Value = value };

    public override string ToString() => HasValue != 0 ? Value.ToString() : "<null>";
}

[StructLayout(LayoutKind.Sequential)]
public struct KeyRes
{
    public int Suppress;
    public OptInt KeyId;
}

[StructLayout(LayoutKind.Sequential)]
public struct MpKeyRes
{
    public int Key;
    public OptInt KeyboardId;
}

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate int IsHeFn(int h);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate int IsSpKeyFn(int h, int vkc, ref OptInt kbId);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate KeyRes EvKeyFn(int h, int vkc, int r);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void RemKeyFn(int h, ref OptInt kbId, int r);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void HaKeyFn(int h, MpKeyRes mk);


internal static class NativeKeyboard
{
    private const string Dll = "WinUtils";

    [DllImport(Dll, EntryPoint = "WK_RegisterCallbacks", CallingConvention = CallingConvention.Cdecl)]
    public static extern int Register(
        IntPtr h,
        IntPtr isSp,
        IntPtr ev,
        IntPtr rem,
        IntPtr hk,
        ulong id
        );

    [DllImport(Dll, EntryPoint = "WK_AddHandler", CallingConvention = CallingConvention.Cdecl)]
    public static extern int AddHandler(int id);

    [DllImport(Dll, EntryPoint = "WK_Init", CallingConvention = CallingConvention.Cdecl)]
    public static extern void Init();

    [DllImport(Dll, EntryPoint = "WK_RemoveHandler", CallingConvention = CallingConvention.Cdecl)]
    public static extern void RemoveHandler(int id);
}

public class WindowsKeyboardInputProvider : DisposableInputProviderBase
{
    private static readonly IsHeFn _hCb = HCb;
    private static readonly IsSpKeyFn _isSp = IsSp;
    private static readonly EvKeyFn _evCb = EvCb;
    private static readonly RemKeyFn _remCb = Rem;
    private static readonly HaKeyFn _cb = CbImpl;

    private static readonly ConcurrentDictionary<int, WindowsKeyboardInputProvider> _active = new ConcurrentDictionary<int, WindowsKeyboardInputProvider>();

    private static int _next = int.MinValue;

    static WindowsKeyboardInputProvider() {
        var p1 = Marshal.GetFunctionPointerForDelegate(_hCb);
        var p2 = Marshal.GetFunctionPointerForDelegate(_isSp);
        var p3 = Marshal.GetFunctionPointerForDelegate(_evCb);
        var p4 = Marshal.GetFunctionPointerForDelegate(_remCb);
        var p5 = Marshal.GetFunctionPointerForDelegate(_cb);

        int ok = NativeKeyboard.Register(p1, p2, p3, p4, p5, MusaConstants.Id);
        if (ok == 0)
            throw new InvalidOperationException("Failed to register callbacks with native keyboard adapter.");
    }

    private static int HCb(int h)
    => _active.TryGetValue(h, out var instance) &&
       instance.IsEnabled &&
       !instance.IsDisposed
       ? 1 : 0;


    private static int IsSp(int h, int vkc, ref OptInt kbid)
    {
        var s = IsSp((Keys)vkc, out var id);

        kbid = id == null ? OptInt.None() : OptInt.Some(id.Value);
        return s ? 1 : 0;
    }

    private static KeyRes EvCb(int id, int k, int r)
    {
        var res =
            _active.TryGetValue(id, out var h)
            ? h.GetKbId((Keys)k, r == 1)
            : null;

        return
            new KeyRes()
            {
                Suppress = res?.Sp == true ? 1 : 0,
                KeyId = res?.KeyId == null ? OptInt.None() : OptInt.Some(res.KeyId.Value)
            };
    }

    private static void Rem(int id, ref OptInt k, int r)
    {
        _active.TryGetValue(id, out var handler);
        int? kb = k.HasValue == 1 ? k.Value : null;
        var orgKb = kb;
        handler?.Manage(ref kb, r == 1);
        if (kb != orgKb)
        {
            k = kb == null ? OptInt.None() : OptInt.Some(kb.Value);
        }
    }

    private static void CbImpl(int id, MpKeyRes key)
    {
        _active.TryGetValue(id, out var h);

        int? kId = key.KeyboardId.HasValue == 1 ? key.KeyboardId.Value : null;
        h?.Cb?.Invoke(new InputKey((Keys)key.Key, kId));
    }

    private readonly WindowsKeyboardType _kbType;
    private bool _isEnabled;

    private const int _durMs = 800;
    private Dictionary<int, int> _rem = new Dictionary<int, int>()
    {
        { 6, 18},
        { 18, 6}
    };
    private Dictionary<int, Remap> _rem2 = new Dictionary<int, Remap>()
    {
        { 5, 14 },
        { 23, 14 },
        { 2, 11 },
        { 20, 11 },
        { 4, 13 },
        { 18, 22 },
        { 24, 15 },
        { 0, 9 },
        { 3, 12 },
        { 21, 12 },
        { 1, 10 },
        { 19, 10 }
    };


   public override bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            _isEnabled = value;
            if (value)
            {
                Ensure();
            }
        }
    }

    private int _id = Interlocked.Increment(ref _next);

    public WindowsKeyboardInputProvider(WindowsKeyboardType kbType)
    {

        _kbType = kbType;
    }

    protected override void Init()
    {
        _active.TryAdd(_id, this);
        var r = NativeKeyboard.AddHandler(_id);

        if (r == 1)
        {
            Dispatcher.UIThread.InvokeAsync(() => NativeKeyboard.Init());
        }
    }

    protected override void Release()
    {
        _active.TryRemove(_id, out _);
        NativeKeyboard.RemoveHandler(_id);
    }

    protected virtual KeyboardProviderKeyId GetKbId(Keys key, bool r)
        => key.ToKbId(_kbType);

    private static bool IsSp(Keys key, out int? k)
    {
        k = null;
        return key switch
        {
            Keys.Escape => true,
            _ => false,
        };
    }

    private bool Manage(ref int? k, bool r)
    {
        if (k == null)
        {
            return false;
        }

        var ok = k;

        if (_kbType != WindowsKeyboardType.Falcon20)
        {
            return false;
        }

        if (_rem.TryGetValue(k.Value, out var ins))
        {
            k = ins;
        }

        if (_rem2.TryGetValue(k.Value, out var rem))
        {
            if (!r)
            {
                if (rem.Duration == null)
                {
                    rem.Duration = Stopwatch.StartNew();
                }
            }
            else
            {
                if (rem.Duration?.ElapsedMilliseconds >= _durMs)
                {
                    k = rem.TiD;
                }
                rem.Duration = null;

                return k != ok;
            }
        }

        return false;
    }

    private class Remap
    {
        public int TiD { get; set; }
        public bool IsRem { get; set; }
        public Stopwatch? Duration { get; set; }

        public Remap()
        {
        }

        public Remap(int tId)
        {
            TiD = tId;
        }

        public Remap(int tId, bool isRem)
        {
            TiD = tId;
            IsRem = isRem;
        }

        public static implicit operator Remap(int value)
            => new Remap(value);
    }
}