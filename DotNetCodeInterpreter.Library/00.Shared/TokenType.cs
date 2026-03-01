namespace DotNetCodeInterpreter.Library.Shared;

public enum TokenType
{
    Var,
    Number,
    Identifier,
    Plus,
    Equal,
    EqualEqual,
    LessEqual,
    BangEqual,
    EndOfFile,
    Semicolon,
    Minus,
    Greater,
    GreaterEqual,
    Less,
    Star,
    Bang,
    Slash,
    LeftParen,
    RightParen,
    LeftBracket,
    RightBracket,
    Backslash
}

public static class TokenTypeExtensions
{
    public static string ToSourceString(this TokenType type)
    {
        return type switch
        {
            TokenType.Var => "var",
            TokenType.Number => "number",
            TokenType.Identifier => "identifier",
            TokenType.Plus => "+",
            TokenType.Equal => "=",
            TokenType.EqualEqual => "==",
            TokenType.LessEqual => "<=",
            TokenType.BangEqual => "!=",
            TokenType.EndOfFile => "EOF",
            TokenType.Semicolon => ";",
            TokenType.Minus => "-",
            TokenType.Greater => ">",
            TokenType.GreaterEqual => ">=",
            TokenType.Less => "<",
            TokenType.Star => "*",
            TokenType.Bang => "!",
            TokenType.Slash => "/",
            TokenType.LeftParen => "(",
            TokenType.RightParen => ")",
            TokenType.LeftBracket => "[",
            TokenType.RightBracket => "]",
            TokenType.Backslash => "\\",
            _ => type.ToString()
        };
    }
}