using fission.Constants.Nodes;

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
                            Consume();
                            if (CheckToken(Tokentype.INT_LIT))
                            {
                                var expr = new NodeExprIntLit() { int_lit = Consume() };
                                if (CheckToken(Tokentype.SEMI))
                                {
                                    Consume();
                                    node.expr = expr;
                                    nodes.Add(node);
                                }
                                else if (CheckToken(Tokentype.PLUS))
                                {
                                    var binary = new NodeExprBinary() { left = expr, Operator = Consume() };
                                    if (CheckToken(Tokentype.INT_LIT))
                                    {
                                        var right = new NodeExprIntLit() { int_lit = Consume() };
                                        binary.right = right;
                                        node.expr = binary;
                                        if (CheckToken(Tokentype.SEMI))
                                        {
                                            Consume();
                                            nodes.Add(node);
                                        }
                                    }
                                    else if (CheckToken(Tokentype.IDENT))
                                    {
                                        var right = new NodeExprIntLit() { int_lit = Consume() };
                                        binary.right = right;
                                        node.expr = binary;
                                        if (CheckToken(Tokentype.SEMI))
                                        {
                                            Consume();
                                            nodes.Add(node);
                                        }
                                    }
                                }
                                else
                                {
                                    Logger.LogSyntaxError(';');
                                }
                            }
                            else if (CheckToken(Tokentype.IDENT))
                            {
                                node.expr = new NodeExprIdent() { ident = Consume() };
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
                                Logger.LogSyntaxError("Value");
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
            else
            {
                Logger.LogError("Unexpected Symbol");
            }
        }

        nodeProg.nodes = nodes;
        return nodeProg;
    }

    private void ParseRet(List<NodeStmt> nodes)
    {
        Consume();
        var node = new NodeStmtRet();


        if (CheckToken(Tokentype.INT_LIT))
        {
            var tok = Consume();
            node.expr = new NodeExprIntLit() { int_lit = tok };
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
            node.expr = new NodeExprIdent() { ident = tok };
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


}
