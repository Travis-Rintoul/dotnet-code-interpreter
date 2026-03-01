
using DotNetCodeInterpreter.Library.Shared;

namespace DotNetCodeInterpreter.Library.Parser;

public record UnaryExpression(TokenType Operator, Expression Right) : Expression;
