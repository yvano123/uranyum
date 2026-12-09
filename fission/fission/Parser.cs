using System;
using System.Collections.Generic;
using System.Text;

namespace fission;

public abstract class Node();
public class NodeRet() : Node
{
    public Token int_lit;
}

public class Parser
{
    private readonly List<Token> tokens;
    private int index = 0;
    public Parser(List<Token> tokens)
    {
        this.tokens = tokens;
    }

    public List<Node> Parse()
    {
        var nodes = new List<Node>();

        while (Peek().HasValue())
        {
            if (Peek()!.type == Tokentype.RET)
            {
                Consume();
                var node = new NodeRet();


                if (Peek().HasValue() && Peek()!.type == Tokentype.INT_LIT)
                {
                    var tok = Consume();
                    node.int_lit = tok;
                    if (Peek().HasValue() && Peek()?.type == Tokentype.SEMI)
                    {
                        Consume();
                        nodes.Add(node);
                    }
                    else
                    {
                        LogError(";");
                    }
                }
                else
                {
                    LogError("u32");
                }
            }
        }


        return nodes;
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

    void LogError(string expected)
    {
        Console.WriteLine($"SYNTAX ERROR: Expected {expected}");
        Environment.Exit(1);

    }
}
