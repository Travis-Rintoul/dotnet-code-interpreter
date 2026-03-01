namespace DotNetCodeInterpreter.Library.Shared;

public sealed record Token(
    TokenType Type,
    string Lexeme,
    object? Literal
)
{
    public static readonly Token EndOfFile =
        new(TokenType.EndOfFile, "", null);
    
    
}


