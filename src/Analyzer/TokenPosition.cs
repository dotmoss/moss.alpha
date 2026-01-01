namespace Analyzer;

public struct TokenPosition
{
    public TokenPosition(int row, int column)
    {
        Row = row;
        Column = column;
    }

    public readonly int Row;
    public readonly int Column;
}