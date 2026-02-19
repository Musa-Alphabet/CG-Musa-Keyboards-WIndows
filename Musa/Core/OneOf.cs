using System;

namespace Musa.Core;


public class OneOf<T, T2>
{
    private Action<object?> _handler;

    public OneOf(T value)
        => _handler = GetHandler(value);

    public OneOf(T2 value)
        => _handler = GetHandler(value);

    public void Handle(Action<T>? textHandler, Action<T2>? keyIdHandler)
    {
        _handler(textHandler);
        _handler(keyIdHandler);
    }

    private Action<object?> GetHandler<TVal>(TVal value)
    {
        return handler =>
        {
            if (handler is Action<TVal> typedHandler)
            {
                typedHandler(value);
            }
        };
    }
}