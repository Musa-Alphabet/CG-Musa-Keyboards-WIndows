using Musa.Interop;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Musa.Components;

public class HKeyboardProvider : GkKeyboardProvider
{
    private static readonly string[] cd = new[]
    {
        "LAF13", "LAF16", "LAF17", "LAF18", "LAF19", "LCSF13", "LCSF16", "LCSF17", "LCSF18",
        "LSF13", "LSF16", "LSF17", "LSF18", "LSF19", "LCAF13", "LCAF16", "LCAF17", "LCAF18",
        "LCF13", "LCF16", "LCF17", "LCF18", "LCF19", "LSAF13", "LSAF16", "LSAF17", "LSAF18",
        "LCSF19", "LCAF19", "LSAF19"
    };

    public HKeyboardProvider(WindowsKeyboardType keyboardType)
        : base(keyboardType, cd)
    {
        
    }
}

public class GkKeyboardProvider : WindowsKeyboardInputProvider
{
    private Keys? _md;

    private static readonly string[] _cd = new[]
    {
        "LAF13", "LAF16", "LAF17", "LAF18", "LAF19", "RCSF13", "RCSF16", "RCSF17", "RCSF18",
        "LSF13", "LSF16", "LSF17", "LSF18", "LSF19", "LCAF13", "LCAF16", "LCAF17", "LCAF18",
        "LCF13", "LCF16", "LCF17", "LCF18", "LCF19", "LSAF13", "LSAF16", "LSAF17", "LSAF18",
        "RCSF19", "LCAF19", "LSAF19"
    };

    private static readonly (int, int)[] _idRemap = [];

    private readonly Dictionary<(Keys m, Keys? m2, Keys k), int> _map;

    private byte[] _pr = new byte[256];

    private int[] _sk = new[] { (int)Keys.F13, (int)Keys.F16, (int)Keys.F17, (int)Keys.F18, (int)Keys.F19 };

    private IEnumerable<(Keys m, Keys? m2, Keys k)> _cm = GetEmpty();

    private KeyProxy _kp = new KeyProxy();

    private static readonly int[] _mk = new[]
    {
        Keys.LShiftKey,
        Keys.RShiftKey,
        Keys.LControlKey,
        Keys.RControlKey,
        Keys.LMenu,
        Keys.RMenu
    }.Select(k => (int)k)
    .ToArray();

    private static readonly int[] _sm = new[]
    {
        Keys.LMenu,
        Keys.RMenu
    }.Select(k => (int)k)
    .ToArray();

    static GkKeyboardProvider()
    {

    }

    public GkKeyboardProvider(WindowsKeyboardType keyboardType)
        : this(keyboardType, _cd)
    {

    }

    protected GkKeyboardProvider(WindowsKeyboardType keyboardType, string[] keyboardCodes)
        : base(keyboardType)
    {
        _map = GetKm(keyboardCodes);
    }

    protected override KeyboardProviderKeyId GetKbId(Keys key, bool r)
    {
        var kv = (int)key;

        var isM = _mk.Any(m => kv == m);
        var isSk = _sk.Any(k => kv == k);

        if (!isM && !isSk)
        {
            _kp.Flush();

            return new KeyboardProviderKeyId(false, null);
        }

        bool suppress = false;
        if (isM)
        {
            suppress = _kp.AddKey(key, r);
        }

        Update(kv, r);

        if (!r)
        {
            var check = Check(kv, isM, isSk);

            if (check.Any())
            {
                foreach (var m in check.SelectMany(m => new []{m.m, m.m2}).Distinct().Where(m => m != null))
                {
                    _kp.Clear(m!.Value);
                }

                var detectedKeys = _cm;
                _cm = detectedKeys.Concat(check);
            }
        }
        else
        {

            var isDetectedKey = _cm
                .Where(v => v.k == key)
                .OrderByDescending(c => c.m2 == null ? 2 : 3)
                .Select(v => ((Keys m, Keys? m2, Keys k)?)v).FirstOrDefault();

            if (isDetectedKey != null)
            {
                var item = isDetectedKey.Value;
                _cm = _cm.Where(k => k.k != item.k).ToList();

                if (_map.TryGetValue(item, out var result))
                {
                    Array.Clear(_pr);

                    return new KeyboardProviderKeyId(true, result);
                }
            }
        }
        return new KeyboardProviderKeyId(suppress, null);
    }

    private IEnumerable<(Keys m, Keys? m2, Keys k)> Check(int key, bool m, bool isSupportedKey)
    {
        var ms = _mk.Where(k => m && k == key || _pr[k] != 0).Select(k => (Keys?)k).Distinct().Append(null).ToList();

        if (!ms.Any())
        {
            return GetEmpty();
        }

        var sk = _sk.Where(k => isSupportedKey && k == key || _pr[k] != 0).Select(k => (Keys?)k).FirstOrDefault();

        if (sk == null)
        {
            return GetEmpty();
        }

        var matchingCombinations =
            ms.Where(m => m != null)
                .SelectMany(m => ms.Where(m2 => m2 != m).Select(m2 => (m!.Value, m2, sk.Value)))
                .Where(combo => _map.ContainsKey(combo))
                .ToList();

        return matchingCombinations;
    }

    private void Update(int key, bool isRelease)
    {
        if (key >= _pr.Length)
        {
            return;
        }

        _pr[key] = (byte)(isRelease ? 0 : 1);

    }

    private static IEnumerable<(Keys m, Keys? m2, Keys k)> GetEmpty() =>
        Array.Empty<(Keys m, Keys? m2, Keys k)>();

    private static Dictionary<(Keys m, Keys? m2, Keys k), int> GetKm(string[] kc)
        => kc
            .SelectMany((c, i) =>
                GetMc(c).Select(mod => ((mod.Item1, mod.Item2, Get(c)), i))
            )
            .ToDictionary(v => v.Item1, v => Remap(v.i));

    private static int Remap(int source)
    {
        return _idRemap.Where(v => v.Item1 == source).Select(v => ((int, int)?)v).FirstOrDefault()?.Item2 ?? source;
    }

    private static Keys Get(string key)
    {
        var buttonValue = new string(key.TakeLast(3).ToArray());

        return buttonValue switch
        {
            "F13" => Keys.F13,
            "F16" => Keys.F16,
            "F17" => Keys.F17,
            "F18" => Keys.F18,
            "F19" => Keys.F19,
            _ => throw new InvalidOperationException()
        };
    }

    private static IEnumerable<(Keys, Keys?)> GetMc(string k)
    {
        var m = GetM(k);
        var addM = GetRels(k[2]);
        return addM.Select(am => (m, am)).ToList();
    }

    private static IEnumerable<Keys?> GetRels(char mk)
    {
        return mk switch
        {
            'A' => [Keys.LMenu, Keys.RMenu, Keys.Menu],
            'S' => [Keys.LShiftKey, Keys.RShiftKey, Keys.ShiftKey],
            'C' => [Keys.LControlKey, Keys.RControlKey, Keys.ControlKey],
            _ => new Keys?[]{null}
        };
    }

    private static Keys GetM(string key)
    {
        return key[0] switch
        {
            'L' =>
                key[1] switch
                {
                    'A' => Keys.LMenu,
                    'S' => Keys.LShiftKey,
                    'C' => Keys.LControlKey,
                    _ => throw new InvalidOperationException()
                },
            'R' =>
                key[1] switch
                {
                    'A' => Keys.RMenu,
                    'S' => Keys.RShiftKey,
                    'C' => Keys.RControlKey,
                    _ => throw new InvalidOperationException()
                },
            _ => throw new InvalidOperationException()
        };
    }
}