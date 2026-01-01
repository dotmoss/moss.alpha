namespace Analyzer;

// The source must always have \n at the end of the content
public static unsafe class Lexer
{
    public static List<LexToken> LexSource(DocumentContent source)
    {
        var lexes = new List<LexToken>();
        var scopeStack = new Stack<LexScopeKind>(16);
        var scope = LexScopeKind.File;

        var sourceText = source.Content;
        var sourceLength = sourceText.Length;
        fixed (char* chars = sourceText)
        {
            var charPosition = 0;
            while (charPosition < sourceLength)
            {
                var lex = Lex(chars, charPosition, ref scope, scopeStack);
                charPosition += lex.Position.Length;

                lexes.Add(lex);
            }
        }

        return lexes;
    }
    
    static LexToken Lex(char* chars, int charPosition, ref LexScopeKind scope, Stack<LexScopeKind> scopeStack)
    {
        if (scope == LexScopeKind.String)
        {
            var token = LexInStringPlainText(chars, charPosition, out var nextToken);
            if (token.Position.IsEmpty)
            {
                token = nextToken;
            }

            if (token.Kind is LexKind.CloseDoubleQuotationMark)
            {
                scope = scopeStack.Pop();
            }
            else if (token.Kind is LexKind.OpenCurlyBracket)
            {
                scopeStack.Push(scope);
                scope = LexScopeKind.StringInterpolationExpression;
            }

            return token;
        }

        var @char = chars[charPosition];
        if (@char is '"')
        {
            scopeStack.Push(scope);
            scope = LexScopeKind.String;

            return new LexToken(LexPosition.FromLength(charPosition, 1), LexKind.OpenDoubleQuotationMark);
        }
        else if (@char is '\n')
        {
            return new LexToken(LexPosition.FromLength(charPosition, 1), LexKind.LineBreak);
        }
        else if (@char is '\r')
        {
            return new LexToken(LexPosition.FromLength(charPosition, 1), LexKind.CarriageReturn);
        }
        else if (@char is '\t')
        {
            return new LexToken(LexPosition.FromLength(charPosition, 1), LexKind.HorizontalTab);
        }
        else if (@char is '.')
        {
            return new LexToken(LexPosition.FromLength(charPosition, 1), LexKind.Dot);
        }
        else if (@char is ',')
        {
            return new LexToken(LexPosition.FromLength(charPosition, 1), LexKind.Comma);
        }
        else if (@char is ' ')
        {
            return LexWhitespace(chars, charPosition);
        }
        
        var identifierPosition = LexIdentifierPosition(chars, charPosition);
        var keywordKind = KeywordKindFacts.GetKeywordKind(chars, identifierPosition.Length);
        if (keywordKind is not KeywordKind.None)
        {
            return new LexToken(identifierPosition, LexKind.Keyword);
        }

        return new LexToken(identifierPosition, LexKind.Identifier);
    }

    // TODO: Optimize
    static LexPosition LexIdentifierPosition(char* chars, int charPosition)
    {
        var start = charPosition;

        var @char = chars[charPosition];
        if (@char is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or '_')
            while (chars[++charPosition] is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '_');            

        var end = charPosition;
        var position = new LexPosition(start, end);

        return position;
    }

    // TODO: Optimize
    static LexToken LexInStringPlainText(char* chars, int charPosition, out LexToken nextToken)
    {
        var start = charPosition;

        while (true)
        {
            var @char = chars[charPosition];

            if (@char is '\\')
            {
                @char = chars[charPosition + 1];
                if (@char is '"' or '\'' or '\\' or '0' or 'a' or 'b' or 'f' or 'n' or 'r' or 't' or 'v' or 'e')
                {
                    nextToken = new LexToken(LexPosition.FromLength(charPosition, 2), LexKind.InStringEscapeCharacter);
                    break;
                }
            }
            else if (@char is '"')
            {
                nextToken = new LexToken(LexPosition.FromLength(charPosition, 1), LexKind.CloseDoubleQuotationMark);
                break;
            }
            else if (@char is '\n')
            {
                nextToken = new LexToken(LexPosition.FromLength(charPosition, 1), LexKind.InStringLineBreak);
                break;
            }

            charPosition++;
        }
        
        var end = charPosition;
        var position = new LexPosition(start, end);
        var token = new LexToken(position, LexKind.InStringPlainText);
        return token;
    }

    // TODO: Optimize
    static LexToken LexWhitespace(char* chars, int charPosition)
    {
        var start = charPosition;

        while (chars[++charPosition] is ' ');            

        var end = charPosition;
        var position = new LexPosition(start, end);
        var token = new LexToken(position, LexKind.Whitespace);
        return token;
    }
}