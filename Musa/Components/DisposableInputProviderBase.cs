using System;
using System.Threading;

namespace Musa.Components;

public abstract class DisposableInputProviderBase : IInputProvider
{
    private int _state = 0;
    public Action<IInputKey>? Cb { get; set; }
    public Action? St { get; set; }
    public abstract bool IsEnabled { get; set; }

    protected bool IsDisposed => _state == 1;

    public void Ensure()
    {
        if (Interlocked.CompareExchange(ref _state, 2, 0) != 0)
        {
            return;
        }

        Init();
    }

    protected abstract void Init();

    protected abstract void Release();
    
    protected void SafeRelease(bool resetInitState)
    {
        var t = resetInitState ? 0 : 1;

        if (Interlocked.Exchange(ref _state, t) < 2)
        {
            return;
        }

        Release();
    }

    public void Dispose()
    {
        SafeRelease(false);
    }

    ~DisposableInputProviderBase()
    {
        SafeRelease(false);
    }
}