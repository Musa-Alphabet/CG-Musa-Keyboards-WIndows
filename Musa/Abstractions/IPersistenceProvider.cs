using System;

namespace Musa.Abstractions;

public interface IPersistenceProvider : IDisposable
{
    void Store(Action<CachedPreference> mutator);
    CachedPreference? Load();
    CachedPreference LastValue { get; }
}