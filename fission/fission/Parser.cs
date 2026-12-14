using fission.Constants.Nodes;
using System.Runtime.CompilerServices;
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
            if (Peek()!.Value.type == Tokentype.RET)
            {
                ParseRet(nodes);
            }
            else if (Peek()!.Value.type == Tokentype.VAR)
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
                            if ((expr = ParseBinaryExpr()) != null)
                            {
                                if (CheckSemi(true))
                                {
                                    node.expr = expr;
                                    nodes.Add(node);
                                }
                            }
                            else if ((expr = ParseExpression()) != null)
                            {
                                if (CheckSemi(true))
                                {
                                    node.expr = expr;
                                    nodes.Add(node);
                                }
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

    private NodeExpr ParseExpression()
    {
        if (CheckToken(Tokentype.INT_LIT))
        {
            return CreateExpr(Consume());
        }
        else if (CheckToken(Tokentype.IDENT))
        {
            return CreateExpr(Consume());
        }
        else
        {
            Logger.LogSyntaxError("Value");
        }
        return null;
    }

    NodeExpr ParseBinaryExpr()
    {
        NodeExprBinary binary = null;

        if (Peek().HasValue && Peek().IsTerm() && Peek(1).HasValue && Peek(1).IsOperator() && Peek(2).HasValue && Peek(2).IsTerm())
        {
            binary = new();
            binary.left = CreateExpr(Consume());
            binary.Operator = Consume();
            binary.right = CreateExpr(Consume());
            while (Peek().HasValue() && Peek().IsOperator() && Peek(1).HasValue && Peek(1).IsTerm())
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
        return Peek(offset).HasValue() && Peek(offset).IsOperator();
    }


}
