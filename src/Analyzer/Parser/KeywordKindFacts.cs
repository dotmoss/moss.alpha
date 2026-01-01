namespace Analyzer;

public static unsafe class KeywordKindFacts
{
    public static KeywordKind GetKeywordKind(char* chars, int length)
    {
        var span = new Span<char>(chars, length);
        if (span.SequenceEqual("import"))
            return KeywordKind.Import;
        else if (span.SequenceEqual("public"))
            return KeywordKind.Public;
        else if (span.SequenceEqual("internal"))
            return KeywordKind.Internal;
        else if (span.SequenceEqual("private"))
            return KeywordKind.Private;
        else if (span.SequenceEqual("protected"))
            return KeywordKind.Protected;
        else if (span.SequenceEqual("heap"))
            return KeywordKind.Heap;
        else if (span.SequenceEqual("stack"))
            return KeywordKind.Stack;
        else if (span.SequenceEqual("oop"))
            return KeywordKind.Oop;
        else if (span.SequenceEqual("class"))
            return KeywordKind.Class;
        else if (span.SequenceEqual("struct"))
            return KeywordKind.Struct;

        return KeywordKind.None;
    }
}