namespace Analyzer;

public enum LexKind
{
    None,
    Keyword,
    Identifier,
    Whitespace,
    LineBreak,
    CarriageReturn,
    HorizontalTab,
    Dot,
    Comma,
    OpenDoubleQuotationMark,
    CloseDoubleQuotationMark,
    OpenCurlyBracket,
    CloseCurlyBracket,
    InStringPlainText,
    InStringEscapeCharacter,
    InStringLineBreak,
}