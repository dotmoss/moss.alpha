using Analyzer.Utils;

namespace Analyzer;

public unsafe class DocumentContent
{
    public DocumentContent(string content)
    {
        Content = content;
        using var pooledPositions = new ArrayPoolList<int>(1024);

        var contentLength = content.Length;
        fixed (char* chars = content)
        {
            var contentPosition = 0;
            while (contentPosition < contentLength)
            {
                var span = new Span<char>(chars, contentLength);
                var position = span.IndexOf('\n');

                contentPosition += position;
                pooledPositions.Add(position);
            }
        }

        var numberOfPositions = pooledPositions.Count;
        var positions = new int[numberOfPositions];
        new Span<int>(pooledPositions.Array, 0, numberOfPositions).CopyTo(new Span<int>(positions, 0, numberOfPositions));

        NumberOfLines = numberOfPositions;
        NewLinePositions = positions;
    }

    public string Content { get; init; }
    public int NumberOfLines { get; init; }
    public int[] NewLinePositions { get; init; }
}