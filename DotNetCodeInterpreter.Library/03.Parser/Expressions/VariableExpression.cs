using DotNetCodeInterpreter.Library.Shared;

namespace DotNetCodeInterpreter.Library.Parser;

public record VariableExpression : Expression
{
    public string Name { get; init; }
    public object? Value { get; init; }

    public VariableExpression(Token token)
    {
        this.Name = token.Lexeme;
        this.Value = token.Literal;
    }
}
