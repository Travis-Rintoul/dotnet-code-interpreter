using System.Text.Json;
using DotNetCodeInterpreter.Library.Parser.Statements;
using DotNetCodeInterpreter.Library.Shared;

namespace DotNetCodeInterpreter.Library.Parser;

public partial class Parser
{
    private int _current = 0;
    private IEnumerable<Token> _tokens;
    private CompilationUnit _unit = new();
    
    public CompilationUnit Parse(IEnumerable<Token> tokens)
    {
        _tokens = tokens;
        
        // While next token isn't end of file, do...
        while (!IsAtEnd())
        {
            _unit.Statements.Add(ParseStatement());
        }

        return _unit;
    }

    private Token Peek()
        => _tokens.ElementAt(_current);
    
    private Token PeekPrev()
        => _tokens.ElementAt(_current - 1);
    
    private bool Match(params TokenType[] types)
    {
        foreach (var type in types)
        {
            if (Check(type))
            {
                Advance();
                return true;
            }
        }

        return false;
    }
    
    private bool Check(TokenType type)
    {
        if (IsAtEnd()) return false;
        return Peek().Type == type;
    }

    private Token Get()
    {
        try
        {
            return _tokens.ElementAt(_current);
        }
        catch
        {
            Console.WriteLine($"{_current}  {_tokens.Count()}");
            return null;
        }
    }

    private bool IsAtEnd()
        => Peek().Type == TokenType.EndOfFile;

    private void Advance()
    {
        if (!IsAtEnd()) _current++;
    }

    private Token Consume(TokenType type, string errorMessage)
    {
        if (!Match(type))
        {
            Console.WriteLine($"AAA {Peek().Type}");
            throw new Exception(errorMessage);
        }
        
        return Get();
    }
}