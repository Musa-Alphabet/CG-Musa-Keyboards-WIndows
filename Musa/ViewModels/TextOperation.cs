namespace Musa.ViewModels;

public enum TextOperation
{
    InsertText,
    Backspace,
    ClearText
}

public delegate void TextOperationDelegate(TextOperation op, string? text = null);