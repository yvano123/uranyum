using fission.Constants.Nodes;
using System.Xml.Linq;

namespace fission;

public class Parser
{
    private readonly List<Token> tokens;
    private int index = 0;
    public Parser(List<Token> tokens)
    {
        this.tokens = tokens;
    }

    public NodeProg Parse()
    {
        var nodeProg = new NodeProg();
        var nodes = new List<NodeStmt>();

        while (Peek().HasValue())
        {
            if (CheckToken(Tokentype.RET))
            {
                ParseRet(nodes);
            }
            else if (CheckToken(Tokentype.VAR))
            {
                ParseVar(nodes);
            }
            else if (CheckToken(Tokentype.IDENT))
            {
                if (!ParseReassign(nodes))
                {
                    throw new NotImplementedException();
                }
            }

            else if (CheckToken(Tokentype.IDENT))
            {

            }
            else
            {
                Logger.LogError("Unexpected Symbol");
            }
        }

        nodeProg.nodes = nodes;
        return nodeProg;
    }

    bool ParseReassign(List<NodeStmt> nodes)
    {
        if (!CheckToken(Tokentype.EQUALS, 1))
        {
            return false;

        }
        var ident = Consume();
        Consume();
        var expr = ParseExpression();

        var stmt = new NodeStmtIdent() { expr = expr, ident = ident };
        if (CheckSemi(true))
        {
            stmt.expr = expr;
            nodes.Add(stmt);
        }
        return true;
    }

    private void ParseVar(List<NodeStmt> nodes)
    {
        Consume();
        var node = new NodeStmtVar();


        if (CheckToken(Tokentype.TYPE))
        {
            var tok = Consume();
            node.type = tok;
            if (CheckToken(Tokentype.IDENT))
            {
                node.ident = Consume();
                if (CheckToken(Tokentype.EQUALS))
                {
                    var temp = Consume();
                    NodeExpr expr;

                    expr = ParseExpression();
                    if (CheckSemi(true))
                    {
                        node.expr = expr;
                        nodes.Add(node);
                    }
                }
                else
                {
                    Logger.LogSyntaxError('=');
                }

            }
            else
            {
                Logger.LogSyntaxError("Identifier");
            }
        }
        else
        {
            Logger.LogSyntaxError("Type declaration");
        }
    }

    private bool CheckSemi(bool LogError)
    {
        if (CheckToken(Tokentype.SEMI))
        {
            Consume();
            return true;
        }
        if (LogError)
            Logger.LogSyntaxError(";");

        return false;

    }

    private NodeExpr ParseTerm()
    {
        if (CheckToken(Tokentype.INT_LIT))
        {
            return CreateExpr(Consume());
        }
        else if (CheckToken(Tokentype.IDENT))
        {
            return CreateExpr(Consume());
        }
        else if (CheckToken(Tokentype.OPEN_PAREN))
        {
            Consume();
            var expr = ParseExpression();
            if (expr == null)
            {
                Logger.LogSyntaxError("Expression");
            }
            if (CheckToken(Tokentype.CLOSE_PAREN))
            {
                Consume();
                NodeExprParen exprParen = new();
                exprParen.expr = expr;


                return exprParen;

            }
            else
            {
                Logger.LogSyntaxError(")");
            }
        }
        else
        {
            Logger.LogSyntaxError("Value");
        }
        return null;
    }

    public NodeExpr ParseExpression(int minPrec = 0)
    {
        var termLeft = ParseTerm();
        if (termLeft == null)
            return null;

        while (true)
        {
            var tok = Peek();
            int prec = 0;

            if (!tok.HasValue || !tok.IsBinOp() || (prec = tok?.GetPrecidence() ?? 0) < minPrec) break;

            Token op = Consume();
            int nextMinPrec = prec + 1;
            var rightHs = ParseExpression(nextMinPrec);
            if (rightHs == null)
            {
                Logger.LogError("Unable to parse");
            }


            var expr = new NodeExprBinary();
            expr.left = termLeft;
            expr.Operator = op;
            expr.right = rightHs;

            termLeft = expr;

        }




        return termLeft;
    }


    NodeExpr ParseBinaryExpr()
    {








        NodeExprBinary binary = null;

        int j = 0;
        int parenCounter = 0;
        int prec = 0;

        List<Token> tokens = new();

        while (Peek(j).HasValue && (Peek(j).IsTerm() || Peek(j).IsBinOp() || Peek(j).IsParen() || Peek(j).IsSemi()))
        {
            var token = Peek(j);

            if (token.IsSemi())
                break;

            if (token.IsOpenParen())
            {
                parenCounter++;

            }
            else if (token.IsCloseParen())
            {
                parenCounter--;

            }

            tokens.Add(token!.Value);

            j++;
        }

        if (tokens.Count < 2)
        {
            return binary;
        }

        switch (parenCounter)
        {
            case > 0:
                Logger.LogSyntaxError(")");
                break;
            case < 0:
                Logger.LogSyntaxError("(");
                break;
        }

        for (int i = 0; i < tokens.Count; i++)
        {
            Token token = tokens[i];

            binary = new();
        }



        if (Peek().HasValue && Peek().IsTerm() && Peek(1).HasValue && Peek(1).IsBinOp() && Peek(2).HasValue && Peek(2).IsTerm())
        {
            binary = new();
            binary.left = CreateExpr(Consume());
            binary.Operator = Consume();
            binary.right = CreateExpr(Consume());
            while (Peek().HasValue() && Peek().IsBinOp() && Peek(1).HasValue && Peek(1).IsTerm())
            {
                NodeExprBinary newBin = new();
                newBin.left = binary;
                newBin.Operator = Consume();
                newBin.right = CreateExpr(Consume());
                binary = newBin;
            }
        }
        return binary;
    }

    NodeExpr CreateExpr(Token tok)
    {
        if (tok.type == Tokentype.INT_LIT)
        {
            return new NodeExprIntLit() { int_lit = tok };
        }
        else if (tok.type == Tokentype.IDENT)
        {
            return new NodeExprIdent() { ident = tok };
        }
        return default;
    }

    private void ParseRet(List<NodeStmt> nodes)
    {
        Consume();
        var node = new NodeStmtRet();


        if (CheckToken(Tokentype.INT_LIT))
        {
            var tok = Consume();
            node.expr = CreateExpr(tok);
            if (CheckToken(Tokentype.SEMI))
            {
                Consume();
                nodes.Add(node);
            }
            else
            {
                Logger.LogSyntaxError(';');
            }
        }
        else if (CheckToken(Tokentype.IDENT))
        {
            var tok = Consume();
            node.expr = CreateExpr(tok);
            if (CheckToken(Tokentype.SEMI))
            {
                Consume();
                nodes.Add(node);
            }
            else
            {
                Logger.LogSyntaxError(';');
            }
        }
        else
        {
            Logger.LogSyntaxError("Return value");
        }
    }

    Token? Peek(int offset = 0)
    {
        if (index + offset >= tokens.Count) return null;

        return tokens[index + offset];
    }

    Token Consume()
    {
        return tokens[index++];
    }

    bool CheckToken(Tokentype type, int offset = 0)
    {
        return Peek(offset).HasValue() && Peek(offset)?.type == type;
    }

    bool CheckForOperator(int offset = 0)
    {
        return Peek(offset).HasValue() && Peek(offset).IsBinOp();
    }


}
