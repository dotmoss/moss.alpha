namespace Analyzer;

public struct LexPosition
{
    public LexPosition(int startPosition, int endPosition)
    {
        StartPosition = startPosition;
        EndPosition = endPosition;
    }

    public int StartPosition { get; init; }
    public int EndPosition { get; init; }

    public int Length => EndPosition - StartPosition;
    public bool IsEmpty => StartPosition == EndPosition;

    public static LexPosition FromLength(int start, int length) => new LexPosition(start, start + length);
}