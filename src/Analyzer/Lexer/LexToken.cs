namespace Analyzer;

public struct LexToken
{
    public LexToken(LexPosition position, LexKind kind)
    {
        Position = position;
        Kind = kind;
    }

    public LexPosition Position { get; init; }
    public LexKind Kind { get; init; }

    public string GetLexContent(DocumentContent documentContent)
    {
        var content = documentContent.Content;
        var position = Position;
        var lexContent = content.Substring(position.StartPosition, position.Length);
        return lexContent;
    }
}