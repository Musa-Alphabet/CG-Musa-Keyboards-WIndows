using System;
using Musa.Abstractions;
using Musa.Components;

namespace Musa.Composition;

public class Bootstrapper : IDisposable
{
    public InputProviderSelector _prvSel;
    public InputProviderFactory _factory;
    public IPersistenceProvider _perProv;

    public Bootstrapper()
    {
        var factory = _factory = new InputProviderFactory();
        _prvSel = new InputProviderSelector(factory);
        _perProv = new PersistenceProvider();
    }


    public void Dispose()
    {
        _factory?.Dispose();
        _perProv.Dispose();
    }
}