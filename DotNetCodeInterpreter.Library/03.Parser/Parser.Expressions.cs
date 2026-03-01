using DotNetCodeInterpreter.Library.Parser;
using DotNetCodeInterpreter.Library.Shared;
using Expression = System.Linq.Expressions.Expression;

namespace DotNetCodeInterpreter.Library.Parser;

public partial class Parser
{
    /*
        expression     → assignment
        assignment     → IDENTIFIER "=" assignment | equality
        equality       → comparison ( ("==" | "!=") comparison )*
        comparison     → term ( (">" | "<") term )*
        term           → factor ( ("+" | "-") factor )*
        factor         → unary ( ("*" | "/") unary )*
        unary          → ("!" | "-") unary | primary
        primary        → NUMBER | IDENTIFIER | "(" expression ")"
     */

    private Expression ParseExpression()
        => ParseAssignment();

    private Expression ParseAssignment()
    {
        var expression = ParseEquality();

        if (Match(TokenType.Equal))
        {
            var equals = PeekPrev();
            var value = ParseAssignment();

            if (expression is VariableExpression variable)
            {
                return new AssignmentExpression(variable.Name, value);
            } 
            
            throw new Exception("Invalid assignment target.");
        }
        
        return expression;
    }

    private Expression ParseEquality()
    {
        var expression = ParseComparison();

        while (Match(TokenType.EqualEqual, TokenType.BangEqual))
        {
            var op = PeekPrev();
            var right = ParseComparison();
            expression = new BinaryExpression(expression, op.Type, right);
        }

        return expression;
    }
    
    private Expression ParseComparison()
    {
        var expression = ParseTerm();

        while (Match(
                   TokenType.Greater,
                   TokenType.GreaterEqual,
                   TokenType.Less,
                   TokenType.LessEqual))
        {
            var op = PeekPrev();
            var right = ParseTerm();
            expression = new BinaryExpression(expression, op.Type, right);
        }
        
        return expression;
    }

    private Expression ParseTerm()
    {
        var expression = ParseFactor();

        while (Match(TokenType.Plus, TokenType.Minus))
        {
            var op = PeekPrev();
            var right = ParseFactor();
            expression = new BinaryExpression(expression, op.Type, right);
        }

        return expression;
    }
    
    private Expression ParseFactor()
    {
        var expr = ParseUnary();

        while (Match(TokenType.Star, TokenType.Slash))
        {
            var op = PeekPrev();
            var right = ParseUnary();
            expr = new BinaryExpression(expr, op.Type, right);
        }

        return expr;
    }
    
    private Expression ParseUnary()
    {
        if (Match(TokenType.Bang, TokenType.Minus))
        {
            var op = PeekPrev();
            var right = ParseUnary();
            return new UnaryExpression(op.Type, right);
        }

        return ParsePrimary();
    }
    
    private Expression ParsePrimary()
    {
        if (Match(TokenType.Number))
            return new LiteralExpression(PeekPrev());

        if (Match(TokenType.Identifier))
            return new VariableExpression(PeekPrev());

        if (Match(TokenType.LeftParen))
        {
            var expression = ParseExpression();
            Consume(TokenType.RightParen, "Expected ')' after expression.");
            return expression;
        }

        throw new Exception("Expected expression.");
    }
}