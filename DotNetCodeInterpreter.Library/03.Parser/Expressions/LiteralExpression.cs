using System.Linq.Expressions;
using DotNetCodeInterpreter.Library.Shared;

namespace DotNetCodeInterpreter.Library.Parser;

public record LiteralExpression(Token token) : Expression;

