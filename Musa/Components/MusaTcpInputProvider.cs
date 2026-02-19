namespace Musa.Components;

public class MusaTcpInputProvider : DisposableInputProviderBase
{
    private AppTcpServer? _server;

    public override bool IsEnabled
    {
        get => _server != null;
        set => SetEn(value);
    }

    public MusaTcpInputProvider()
    {
    }

    protected override void Init()
    {
        var server = _server = new AppTcpServer(OnM, () => St?.Invoke());
        server.Initialize();
    }

    private void SetEn(bool e)
    {
        if (_server != null == e)
        {
            return;
        }

        if (e)
        {
            Ensure();
            return;
        }

        SafeRelease(true);
    }

    private void OnM(string value)
    {
        if (string.Equals(value, "stop"))
        {
            return;
        }

        Cb?.Invoke(new InputKey(value));
    }

    protected override void Release()
    {
        var server = _server;
        _server = null;
        server?.Dispose();
    }
}
