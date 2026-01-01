using Analyzer;
using Analyzer.Utils.Debug;

var content = @"
import System.Collection.Generics
import System

public class MyClassName
{
    
}
";
var document = new DocumentContent(content);
var lexes = Lexer.LexSource(document);

Serializer.DisplayLexes(document, lexes);

_ = 3;