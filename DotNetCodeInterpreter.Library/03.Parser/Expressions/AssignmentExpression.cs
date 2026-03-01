namespace DotNetCodeInterpreter.Library.Parser;

public record AssignmentExpression(string Name, Expression Value) : Expression;
