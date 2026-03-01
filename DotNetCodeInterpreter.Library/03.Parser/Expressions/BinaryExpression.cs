using DotNetCodeInterpreter.Library.Shared;

namespace DotNetCodeInterpreter.Library.Parser;

public record BinaryExpression(Expression Left, TokenType Operator, Expression Right) : Expression;
