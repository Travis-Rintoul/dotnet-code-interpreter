using System.Text.Json;
using DotNetCodeInterpreter.Library.Shared;

namespace DotNetCodeInterpreter.Library.Engine;

public class LangEngine
{
    private Lexer.Lexer _lexer = new();
    private Parser.Parser _parser = new();
        
    public void Run(string code)
    {
        var tokens = _lexer.AnalyzeTokens(code);
        Console.WriteLine(JsonSerializer.Serialize(tokens.Select(x => x.Type.ToSourceString())));
        var unit = _parser.Parse(tokens);
        Console.WriteLine(JsonSerializer.Serialize(unit.Statements.Count()));
    }
}