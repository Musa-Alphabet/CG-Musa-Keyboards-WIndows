using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

public sealed class AppTcpServer : IDisposable
{
    private readonly Action<string> _onM;
    private readonly Action _onC;

    private int _isI;
    private int _isDisposed;

    private readonly Native.OnConnectedCb _onCT;
    private readonly Native.OnMessageCb _onMT;

    private readonly GCHandle _selfHandle;

    private SafeTcpServerHandle _h;

    public Action<string>? Cb { get; set; }

    public AppTcpServer(Action<string> onM, Action onC)
    {
        _onM = onM ?? throw new ArgumentNullException(nameof(onM));
        _onC = onC ?? throw new ArgumentNullException(nameof(onC));

        _onCT = OnConnectedFromNative;
        _onMT = OnMessageFromNative;

        _selfHandle = GCHandle.Alloc(this);

        _h = Native.tcpserver_create();

        Native.tcpserver_set_callbacks(
            _h,
            Marshal.GetFunctionPointerForDelegate(_onCT),
            Marshal.GetFunctionPointerForDelegate(_onMT),
            (nint)GCHandle.ToIntPtr(_selfHandle)
        );
    }

    public void Initialize()
    {
        ThrowIfDisposed();

        if (Interlocked.CompareExchange(ref _isI, 1, 0) != 0)
            return;

        Native.tcpserver_initialize(_h);
    }

    public void Send(string? m)
    {
        ThrowIfDisposed();

        m ??= string.Empty;

        var utf8 = Encoding.UTF8.GetBytes(m);
        unsafe
        {
            fixed (byte* p = utf8)
            {
                Native.tcpserver_send_utf8(_h, (nint)p, utf8.Length);
            }
        }
    }

    private void OnConnectedFromNative(nint userState)
    {
        ThreadPool.QueueUserWorkItem(_ => _onC?.Invoke());
    }

    private void OnMessageFromNative(nint st, nint b, int l)
    {
        var msg = Marshal.PtrToStringUTF8(b, l) ?? string.Empty;
        _onM?.Invoke(msg);
        Cb?.Invoke(msg);
        Send($"Your input: {msg}\n");
    }

    private void ThrowIfDisposed()
    {
        if (Volatile.Read(ref _isDisposed) != 0)
            throw new ObjectDisposedException(nameof(AppTcpServer));
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _isDisposed, 1) != 0)
            return;

        _h?.Dispose();
        _h = null!;

        if (_selfHandle.IsAllocated)
            _selfHandle.Free();
    }

    private static class Native
    {
        private const string DllName = "WinUtils";

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void OnConnectedCb(nint s);

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void OnMessageCb(nint s, nint b, int l);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern SafeTcpServerHandle tcpserver_create();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void tcpserver_set_callbacks(
            SafeTcpServerHandle h,
            nint c,
            nint m,
            nint s);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void tcpserver_initialize(SafeTcpServerHandle h);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void tcpserver_send_utf8(SafeTcpServerHandle h, nint b, int l);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void tcpserver_dispose(nint h);
    }

    public sealed class SafeTcpServerHandle : SafeHandle
    {
        private SafeTcpServerHandle() : base(IntPtr.Zero, ownsHandle: true) { }

        public override bool IsInvalid => handle == IntPtr.Zero;

        protected override bool ReleaseHandle()
        {
            Native.tcpserver_dispose(handle);
            return true;
        }
    }
}
