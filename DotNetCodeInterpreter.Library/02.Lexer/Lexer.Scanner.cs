using DotNetCodeInterpreter.Library.Shared;

namespace DotNetCodeInterpreter.Library.Lexer;

public partial class Lexer
{
    private void ScanToken()
    {
        char c = Advance();
        
        if (char.IsWhiteSpace(c))
            return;
        
        if (char.IsDigit(c))
        {
            ReadNumber();
            return;
        }
        
        if (char.IsLetter(c) || c == '_')
        {
            ReadIdentifier();
            return;
        }

        if (_special.TryGetValue(c.ToString(), out var type))
        {
            AddToken(_special.GetValueOrDefault(c.ToString() + PeekNext(), type));
            return;
        }

        if (_keywords.TryGetValue(c.ToString(), out var keywordType))
        {
            AddToken(keywordType);
            return;
        }
        
        Console.WriteLine($"{c}");
    }
    
    private void ReadNumber()
    {
        while (char.IsDigit(Peek()))
            Advance();
        
        var text = _source[_start.._current];
        var value = int.Parse(text);

        AddToken(TokenType.Number, value);
    }
    
    private void ReadIdentifier()
    {
        while (!IsAtEnd() && 
               (char.IsLetterOrDigit(Peek()) || Peek() == '_'))
        {
            Advance();
        }

        var lexeme = _source.Substring(_start, _current - _start);
        
        Console.WriteLine($"{lexeme} {_keywords.ContainsKey(lexeme)}");

        if (_keywords.TryGetValue(lexeme, out var keywordType))
            AddToken(keywordType);
        else
            AddToken(TokenType.Identifier);
    }
}