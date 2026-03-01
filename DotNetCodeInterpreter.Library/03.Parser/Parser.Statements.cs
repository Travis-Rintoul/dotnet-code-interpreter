using System.Linq.Expressions;
using DotNetCodeInterpreter.Library.Parser.Statements;
using DotNetCodeInterpreter.Library.Shared;

namespace DotNetCodeInterpreter.Library.Parser;

public partial class Parser
{
    private Statement? ParseStatement()
    {
        switch (Peek().Type) {
            case TokenType.Var:
                return ParseVariableDeclarationStatement();
        }
        
        return null;
    }

    private Statement ParseVariableDeclarationStatement()
    {
        Consume(TokenType.Var, "Expected 'var'.");

        var nameToken = Consume(TokenType.Identifier, 
            "Expected variable name after 'var'.");
        
        Expression? initializer = null;

        if (Match(TokenType.Equal))
            initializer = ParseExpression();

        Consume(TokenType.Semicolon, "Expected ';' after variable declaration.");
        
        return new VariableDeclarationStatement(nameToken.Lexeme, initializer);
    }
}