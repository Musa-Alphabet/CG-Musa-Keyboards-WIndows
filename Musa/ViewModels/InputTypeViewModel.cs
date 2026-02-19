using System.Collections.Generic;
using Musa.Abstractions;

namespace Musa.ViewModels;

public class InputTypeViewModel
{
    public string DisplayName { get; set; }
    public InputType Type { get; set; }

    public InputTypeViewModel()
    {
    }

    public InputTypeViewModel(string disNm, InputType type)
    {
        DisplayName = disNm;
        Type = type;
    }

    public static IEnumerable<InputTypeViewModel> GetAll() =>
        new InputTypeViewModel[]
        {
            ("Onscreen", InputType.OnScreen),
            ("Remote", InputType.Remote),
            ("Overlay", InputType.Overlay),
            ("Falcon 20", InputType.Falcon20),
            ("Gherkin", InputType.Gherkin),
            ("Keyboard", InputType.HID)
        };

    public static implicit operator InputTypeViewModel((string, InputType) value)
        => new (value.Item1, value.Item2);
}