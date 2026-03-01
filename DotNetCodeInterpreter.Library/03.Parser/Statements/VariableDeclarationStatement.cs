using System.Linq.Expressions;

namespace DotNetCodeInterpreter.Library.Parser.Statements;

public sealed record VariableDeclarationStatement(
    string Name,
    Expression? Initializer
) : Statement;