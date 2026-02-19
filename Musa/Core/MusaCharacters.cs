using System;
using System.Linq;

namespace Musa.Core;

public class MusaCharacters
{
    private static readonly int[] _vw = new[] { 12, 13, 14, 15, 16, 17, 11, -1, -1, 9, 8, 7, 6, 5, 4, 10, -1, -1, 21, 18, 20, 19, 3, 1, 2, 0, -1 };
    private static readonly int[] _ac = new[] { -1, -1, -1, -1, -1, -1, -1, 0, 1, -1, -1, -1, -1, -1, -1, -1, 0, 2, -1, -1, -1, -1, -1, -1, -1, -1, 3 };    

    public static readonly int[] InKp = [57623, 57625, 57627, 57629, 57630, 57635, 57642, 57643, 57656, 57662, 57663, 57664, 57667, 57669, 57671, 57673, 57674, 57677, 57678, 57679, 57680, 57681, 57685, 57686, 57687, 57689, 57691, 57693, 57695, 57696, 57701, 57708, 57709, 57711, 57713, 57714, 57715, 57717, 57726, 57728, 57729, 57730, 57733, 57737, 57739, 57751, 57752, 57755, 57757, 57758, 57759, 57761, 57762, 57765, 57766, 57767, 57770, 57772, 57773, 57774, 57777, 57778, 57780, 57781, 57783, 57797, 57843, 57845, 57846, 57847, 57849, 57858, 57860, 57865, 57866, 57869, 57871, 57883, 57884, 57887, 57888, 57890, 57891, 57893, 57897, 57905, 57907, 57909, 57913, 57915, 57927, 57931, 57933, 57934, 57935, 57937, 57938, 57941, 57942, 57943, 57946, 57948, 57949, 57950, 57953, 57954, 57955, 57957, 57959, 57960, 57963, 57964, 57965, 57966, 57967, 57971, 57972, 57975, 57976, 57978, 57979, 57980, 57981, 57985, 57986, 57990, 57991, 57993, 57997, 57998, 58000, 58003, 58017, 58019, 58020, 58022, 58023, 58025, 58037, 58038, 58041, 58047, 58063, 58064, 58066, 58067, 58068, 58069, 58073, 58078, 58079, 58081, 58084, 58085, 58086, 58087, 58088, 58089, 58090, 58091, 58092, 58093, 58095, 58095, 58096, 58097, 58098, 58099, 58100, 58101, 58102, 58103, 58104, 58105, 58106, 58107, 58108, 58109, 58110, 58111];

    public static readonly int[] ParKeyT = { 57361, 57362, 57363, 57364, 57365, 57366, 57360, 57345, 57346, 57358, 57357, 57356, 57355, 57354, 57353, 57359, 57345, 57347, 57370, 57367, 57369, 57368, 57352, 57350, 57351, 57349, 57348 };

    public static readonly string?[] ParKeysColBg = new[] { "#C0C0C0", "#C0C0C0", "#C0C0C0", "#FFFFFF", "#C0C0C0", "#C0C0C0", "#C0C0C0", "#FFFFFF", "#FFFFFF", "#C0C0C0", "#C0C0C0", "#C0C0C0", "#FFFFFF", "#C0C0C0", "#C0C0C0", "#C0C0C0", "#FFFFFF", "#FFFFFF", "#C0C0C0", "#C0C0C0", "#C0C0C0", "#FFFFFF", "#C0C0C0", "#C0C0C0", "#C0C0C0", "#FFFFFF", "#FFFFFF" };
    
    public static readonly string[] ParKsColFg = [];


    public static readonly string[] NmColBg =new [] { "#400080", "#808080", "#808080", "#808080", "#808080", "#804000", "#8080FF", "#40FF40", "#FF8080", "#808080", "#008000", "#A040FF", "#40FFFF", "#FFA040", "#FFFFFF", "#800080", "#FF40FF", "#40A0FF", "#FFFF40", "#404040", "#000000", "#808080", "#808080", "#808080", "#808080", "#804000", "#804000", "#008000", "#800000", "#808080", "#008000", "#008000", "#008080", "#804000", "#0000C0", "#004080", "#808000", "#004080", "#808000", "#404040" };
    public static readonly string[] NmColFg =new [] { "#ffffff", "#000080", "#000080", "#000080", "#000080", "#ffffff", "#000080", "#000080", "#000080", "#000080", "#ffffff", "#000080", "#000080", "#000080", "#000080", "#ffffff", "#000080", "#000080", "#000080", "#ffffff", "#ffffff", "#000080", "#000080", "#000080", "#000080", "#ffffff", "#ffffff", "#ffffff", "#ffffff", "#000080", "#ffffff", "#ffffff", "#ffffff", "#ffffff", "#ffffff", "#ffffff", "#ffffff", "#ffffff", "#ffffff", "#ffffff" };


    public static readonly char BsC = '\u232B';
    public static readonly char RevertC = '\u21BA';
    public static readonly char EnterC = '\u23CE';
    public static readonly char EscC = '\u001b';
    public static readonly char SpC = '\u0020';
    public static readonly char NmC = '#';

    public static readonly string RevCharString = RevertC.ToString();
    public static readonly string EscCharString = EscC.ToString();
    public static readonly string SpCharString = SpC.ToString();
    public static readonly string BsCharString = BsC.ToString();
    public static readonly string NmString = NmC.ToString();

    public const int NumHiK = 8;
    public const int NumModExt = 17;
    public const int NumLK = 26;


    public MusaCharacters()
    {
    }

    public static MusaCharMetadata GetRtKey(int i)
    {
        var c = (char)ParKeyT[i];
        var result = GetKey(c.ToString(), i);

        return result;
    }

    public static MusaCharMetadata GetNsK(int pin, int nsi, bool chi)
    {
        var nsK = GetCP(pin, nsi, chi);
        if (pin == 24)
        {
            const char enS = '\uE13B';
            const char tsmb = '\uE137';
            const char esSmb = '\uE13D';
            const char spSmb = '\uE13C';
            const char zwnjSymbol = '\uE130';
            const char zwjSymbol = '\uE131';
            const string zwnjChar = "\u200C";
            const string zwjChar = "\u200D";

            switch (nsi)
            {
                case 3:
                    return GetShK(GetKey(enS.ToString(), "\n", nsi));
                case 4:
                    return GetShK(GetKey(spSmb.ToString(), MusaCharacters.SpCharString, nsi));
                case 5:
                    return GetShK(GetKey(esSmb.ToString(), MusaCharacters.EscCharString, nsi));
                case 6:
                    return GetShK(GetKey(tsmb.ToString(), "\t", nsi));
                case 13:
                    return GetShK(GetKey(nsK?.ToString() ?? "", zwnjChar, nsi));
                case 14:
                    return GetShK(GetKey(nsK?.ToString() ?? "", zwjChar, nsi));
                case 11:
                    return GetNmK(GetKey(nsK?.ToString() ?? "", "", nsi), NmType.H);
                case 23:
                    return GetNmK(GetKey("\uE12D", "", nsi));
                case 24:
                    return GetShK(GetKey("\uE12E", "\u0020\u0020\u0020\u0020\u0020\u0020\uE12E\uE040", nsi));
                case 18:
                {
                    return GetKey(nsK?.ToString() ?? "", "\t", nsi);
                }
            }
        }

        var result = GetKey(nsK?.ToString() ?? "", nsi);

        return result;
    }

    private static MusaCharMetadata GetShK(MusaCharMetadata meta)
        => meta;

    private static MusaCharMetadata GetNmK(MusaCharMetadata meta, NmType mode = NmType.L)
    {
        meta.FzSzMd = 0.9;
        meta.IsBold = true;
        meta.Nm = mode;
        return meta;
    }

    public static MusaCharMetadata GetKey(string value, int index)
        => GetKey(value, value, index);

    public static MusaCharMetadata GetKey(string value, string tv, int index)
    {
        var b = GetKeyB(value, tv);

        const string dfBg = "#808080";
        const string dfFg = "#000080";
        
        b.WithBgC((index < ParKeysColBg.Length ? ParKeysColBg[index] : null) ?? "LightGray");
        b.WithFgC(index < ParKsColFg.Length ? ParKsColFg[index] : dfFg);
        var result = b.Build();

        return result;
    }

    public static MusaCharMetadata GetKey(string value)
        => GetKey(value, int.MaxValue);

    private static MusaCharacterMetadataBuilder GetKeyB(string v, string tV)
    {
        var builder = new MusaCharacterMetadataBuilder();
        builder.WithDisSz(14);
        builder.WithDisText(v);
        builder.WithActText(tV);

        return builder;
    }

    public static char? GetCP(int si, int ni, bool chk)
    {
        var result = GetCPI(si, ni);

        if (result == null || chk && InKp.Contains(result.Value))
        {
            return null;
        }

        return (char)result;
    }

    public static int? GetCPI(int si, int ni)
    {
        if (_ac[si] < 0)
        {
            if (_ac[ni] < 0)
            {
                return '\ue100' + 22 * _vw[si] + _vw[ni];
            }

            return '\ue050' + 8 * _vw[si] + _ac[ni];
        }

        if (_ac[ni] < 0)
        {
            return '\ue054' + 8 * _vw[ni] + _ac[si];
        }

        return '\ue040' + 4 * _ac[si] + _ac[ni];
    }
}