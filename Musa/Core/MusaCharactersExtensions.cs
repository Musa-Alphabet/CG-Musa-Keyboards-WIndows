using Musa.Components;
using Musa.Interop;
using Musa.Utilities;

namespace Musa.Core;

public static class MusaCharactersExtensions
{
    public static int? ToKbId(this Keys value, WindowsKeyboardType windowsKeyboardType)
    {
        var result = PVirtMap.GetVtKI(value, windowsKeyboardType);

        return result;
    }
}