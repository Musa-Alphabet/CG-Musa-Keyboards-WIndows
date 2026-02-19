namespace Musa.Core;

public class MusaCharacterMetadataBuilder
{
    private string? _disText;
    private string? _actText;
    private int dspSz;
    private string _bgClr = "#808080";
    private string _frgClr = "#000080";
    private int _btnAlig = 3;
    private bool _prIm = false;
    private int kbId;

    public MusaCharacterMetadataBuilder()
    {
    }

    public MusaCharacterMetadataBuilder WithKbId(int id)
    {
        kbId = id;
        return this;
    }

    public MusaCharacterMetadataBuilder WithDisText(string? disText)
    {
        this._disText = disText;
        return this;
    }

    public MusaCharacterMetadataBuilder WithActText(string? actText)
    {
        this._actText = actText;
        return this;
    }

    public MusaCharacterMetadataBuilder WithDisSz(int dpsSz)
    {
        this.dspSz = dpsSz;
        return this;
    }

    public MusaCharacterMetadataBuilder WithBtnAlg(int alig)
    {
        this._btnAlig = alig;
        return this;
    }

    public MusaCharacterMetadataBuilder WithPrIm(bool prIm)
    {
        this._prIm = prIm;
        return this;
    }

    public MusaCharacterMetadataBuilder WithBgC(string bgClr)
    {
        this._bgClr = bgClr;
        return this;
    }

    public MusaCharacterMetadataBuilder WithFgC(string frgClr)
    {
        this._frgClr = frgClr;
        return this;
    }

    public MusaCharMetadata Build()
    {
        return new MusaCharMetadata(kbId, this._disText, this._actText, this.dspSz, this._btnAlig, this._prIm, this._bgClr, this._frgClr);
    }
}