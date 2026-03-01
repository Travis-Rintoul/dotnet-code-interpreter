using DotNetCodeInterpreter.Library.Parser;
using DotNetCodeInterpreter.Library.Parser.Statements;

namespace DotNetCodeInterpreter.Library.Parser;

public class CompilationUnit
{
    public List<Statement> Statements = new();
}
