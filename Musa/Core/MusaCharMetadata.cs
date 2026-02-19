using System;

namespace Musa.Core;

public class MusaCharMetadata
{
    private const int DefFSz = 24;

    public string? DisText { get; set; }
    public string? ActText { get; set; }

    public int DspSz { get; set; }

    public int BtnAlig { get; set; }
    public bool PrIm { get; set; }
    public string BgClr { get; set; }
    public string FgClr { get; set; }

    public int Row { get; set; }
    public int Col { get; set; }
    public bool IsHid { get; set; }
    public int RSpn { get; set; } = 1;
    public int FSz => DefFSz / RSpn;

    public bool IsBold { get; set; }

    public int KbId { get; set; }

    public double FzSzMd { get; set; } = 0.9;

    public double ScTrfm { get; set; } = 1;

    public NmType Nm { get; set; }


    public MusaCharMetadata(int kbId, string? disText, string? actText, int dspSz, int btnAlig,
        bool prIm, string bgClr, string fgClr)
    {
        KbId = kbId;
        DisText = disText;
        ActText = actText;
        DspSz = dspSz;
        BtnAlig = btnAlig;
        PrIm = prIm;
        BgClr = bgClr;
        FgClr = fgClr;
    }

    public static MusaCharMetadata Create(int value, int r, int c, NmType md, bool checkInv)
    {
        var metadata = MusaCharacters.GetRtKey(value);

        if (md != NmType.None && metadata.ActText != "")
        {
            var isH = md == NmType.H;
            var codepoint = MusaCharacters.GetCP(
                isH ? value : 16,
                isH ? 16 : value,
                checkInv
                );
            
            if(codepoint != null)
            {
                metadata.ActText = codepoint.Value.ToString();
            }
        }
        
        metadata.KbId = value;
        metadata.Row = r;
        metadata.Col = c;

        metadata.Nm = md;

        return metadata;
    }

    public static MusaCharMetadata Create(char value, int keyboardId, int row, int column)
        => Create(value, value.ToString(), keyboardId, row, column);

    public static MusaCharMetadata Create(char value, int keyboardId, int row, int column, Action<MusaCharMetadata> configure)
        => Create(value, value.ToString(), keyboardId, row, column, configure);

    public static MusaCharMetadata Create(char value, string typedValue, int keyboardId, int row, int column)
        => Create(value, typedValue, keyboardId, row, column, m => { });

    public static MusaCharMetadata Create(char value, string typedValue, int keyboardId, int row, int column, Action<MusaCharMetadata> configure)
    {
        var metadata = MusaCharacters.GetKey(value.ToString(), typedValue, keyboardId);

        metadata.KbId = keyboardId;
        metadata.Row = row;
        metadata.Col = column;

        configure?.Invoke(metadata);

        return metadata;
    }

    public static MusaCharMetadata CrSnd(int source, int value, int row, int column, bool checkInvalid)
    {
        var metadata = MusaCharacters.GetNsK(source, value, checkInvalid);

        metadata.KbId = value;
        metadata.Row = row;
        metadata.Col = column;

        return metadata;
    }

    public static MusaCharMetadata Create(int value, int row, int column, NmType numericMode, bool isHidden, bool checkInvalid)
    {
        var metadata = Create(value, row, column, numericMode, checkInvalid);
        metadata.IsHid = isHidden;

        return metadata;
    }

    public static implicit operator MusaCharMetadata (int value)
    {
        var metadata = MusaCharacters.GetRtKey(value);

        return metadata;
    }
}