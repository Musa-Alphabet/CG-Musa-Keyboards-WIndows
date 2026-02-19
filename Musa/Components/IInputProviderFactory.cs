using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Musa.Abstractions;

namespace Musa.Components;

public interface IInputProviderFactory
{
    IInputProvider? Get(InputType inputType);
}

public interface IInputProviderSelector
{
    Action<IInputKey>? Cb { get; set; }
    Action? On { get; set; }
    void Select(InputType inputType);
}

public class InputProviderSelector : IInputProviderSelector, IDisposable
{
    private readonly IInputProviderFactory _inputProviderFactory;
    private IInputProvider? _inputP;
    private InputType? _selIn;
    private bool _isDisposed;
    public Action<IInputKey>? Cb { get; set; }
    public Action? On { get; set; }

    public InputProviderSelector(IInputProviderFactory inputProviderFactory)
    {
        _inputProviderFactory = inputProviderFactory ?? throw new ArgumentNullException(nameof(inputProviderFactory));
    }

    
    public void Select(InputType inp)
    {
        if (inp == _selIn)
        {
            return;
        }

        Task.Run(() => SelectAsync(inp));
    }

    private void SelectAsync(InputType inp)
    {
        if (_isDisposed)
        {
            return;
        }

        lock (_inputProviderFactory)
        {

            if (_isDisposed)
            {
                return;
            }

            Disable();

            if (_isDisposed)
            {
                return;
            }

            var provider = _inputProviderFactory.Get(inp);
            _selIn = inp;

            if (provider == null)
            {
                return;
            }

            if (_isDisposed)
            {
                return;
            }

            _inputP = provider;
            provider.Cb = OnRec;
            provider.St = On;
            provider.IsEnabled = true;

            if (_isDisposed)
            {
                Disable();
            }
        }
    }

    private void OnRec(IInputKey value) => Cb?.Invoke(value);

    private void Disable()
    {
        var provider = _inputP;

        if (provider != null)
        {
            provider.IsEnabled = false;
            provider.Cb = null;
            _inputP = null;
        }
    }

    public void Dispose()
    {
        _isDisposed = true;

        lock (_inputProviderFactory)
        {
            Disable();
        }
    }
}

public class InputProviderFactory : IInputProviderFactory, IDisposable
{
    private ConcurrentDictionary<InputType, IInputProvider> _inputProviders = new ConcurrentDictionary<InputType, IInputProvider>();

    public InputProviderFactory()
    {
        
    }

    public IInputProvider? Get(InputType inputType) =>
        _inputProviders.GetOrAdd(inputType, Map);
     

    private IInputProvider Map(InputType inputType)
    {
        switch (inputType)
        {
            case InputType.Overlay:
                return new WindowsKeyboardInputProvider(WindowsKeyboardType.Default);
            case InputType.Remote:
                return new MusaTcpInputProvider();
            case InputType.Falcon20:
                return new WindowsKeyboardInputProvider(WindowsKeyboardType.Falcon20);
            case InputType.Gherkin:
                return new GkKeyboardProvider(WindowsKeyboardType.Gherkin);
            case InputType.HID:
                return new HKeyboardProvider(WindowsKeyboardType.Gherkin);
        }

        return null;
    }

    public void Dispose()
    {
        foreach (var item in _inputProviders)
        {
            item.Value?.Dispose();
        }
    }
}