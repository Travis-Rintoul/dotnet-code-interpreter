using DotNetCodeInterpreter.Library.Shared;

namespace DotNetCodeInterpreter.Library.Lexer;

public partial class Lexer
{
    private int _start = 0;
    private int _current = 0;
    private string _source = "";
    
    private readonly Dictionary<string, TokenType> _keywords = new()
    {
        { "var", TokenType.Var },
    };
    
    private readonly Dictionary<string, TokenType> _special = new()
    {
        { "(", TokenType.LeftParen },
        { ")", TokenType.RightParen },
        { "{", TokenType.LeftBracket },
        { "}", TokenType.RightBracket },
        { ";", TokenType.Semicolon },
        { "+", TokenType.Plus },
        { "=", TokenType.Equal },
        { "*", TokenType.Star },
        { "/", TokenType.Slash },
        { "\\", TokenType.Backslash },
        { "!", TokenType.Bang },
        { "<", TokenType.Less },
        { ">", TokenType.Greater },
        { "==", TokenType.EqualEqual },
        { "!=", TokenType.BangEqual },
        { "<=", TokenType.LessEqual },
        { ">=", TokenType.GreaterEqual },
    };
    
    private List<Token> _tokens = new List<Token>();
    
    public IEnumerable<Token> AnalyzeTokens(string source)
    {
        _source = source;
        while (!IsAtEnd())
        {
            _start = _current;
            ScanToken();
        }

        _tokens.Add(Token.EndOfFile);
        return _tokens;
    }

    private char Advance()
        => _source[_current++];

    private char Peek()
    {
        if (IsAtEnd()) return '\0';
        return _source[_current];
    }
    
    private char PeekNext()
    {
        if (IsAtEnd()) return '\0';
        return _source[_current];
    }

    private bool IsAtEnd()
        =>_current >= _source.Length;

    private void AddToken(TokenType type, object? value = null)
    {
        string lexeme = _source.Substring(_start, _current - _start);
        _tokens.Add(new Token(type, lexeme, value));
    }
}