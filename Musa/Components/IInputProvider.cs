using Musa.Interop;
using System;
using Musa.Core;

namespace Musa.Components;

public interface IInputProvider : IDisposable
{
    Action<IInputKey>? Cb { get; set; }
    Action? St { get; set; }
    public bool IsEnabled { get; set; }
    void Ensure();
}

public interface IInputKey
{
    void Handle(Action<string?>? t, Action<MappedKey?>? key);
}

public class InputKey : OneOf<string?, MappedKey?>, IInputKey
{
    public int? KbId { get; }

    public InputKey(string? value) : base(value)
    {
    }

    public InputKey(Keys? value, int? kbId) : base(new MappedKey(value, kbId))
    {
        KbId = kbId;
    }
}

public class MappedKey
{
    public Keys? Key { get; }
    public int? KbId { get; }

    public MappedKey(Keys? key, int? kbId)
    {
        Key = key;
        KbId = kbId;
    }
}
