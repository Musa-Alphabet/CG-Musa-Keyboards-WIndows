namespace Musa.Components;

public class KeyboardProviderKeyId
{
    public bool Sp { get; set; }
    public int? KeyId { get; set; }

    public KeyboardProviderKeyId()
    {
    }

    public KeyboardProviderKeyId(int? keyId)
    {
        KeyId = keyId;
    }

    public KeyboardProviderKeyId(bool sp, int? keyId)
        : this(keyId)
    {
        Sp = sp;
    }

    public static implicit operator KeyboardProviderKeyId (int? source)
        => new (source);
}