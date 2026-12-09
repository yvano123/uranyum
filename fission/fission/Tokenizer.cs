using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace fission;

public enum Tokentype
{
    RET,
    INT_LIT,
    SEMI
}

public class Token
{
    public Tokentype type;
    public string? value;
}

public class Tokenizer
{
    private readonly string source;
    private int index = 0;


    public Tokenizer(string source)
    {
        this.source = source;
    }

    public List<Token> Tokenize()
    {
        var tokens = new List<Token>();
        string buf = "";

        while (Peek().HasValue)
        {
            if (char.IsLetter(Peek()!.Value))
            {
                buf += Consume();
                while (Peek().HasValue && char.IsLetterOrDigit(Peek()!.Value))
                {
                    buf += Consume();
                }
                var token = new Token
                {
                    type = CheckForToken(buf),
                };
                tokens.Add(token);

                buf = string.Empty;
            }

            else if (char.IsDigit(Peek()!.Value))
            {
                buf += Consume();
                while (Peek().HasValue && char.IsDigit(Peek()!.Value))
                {
                    buf += Consume();
                }

                var token = new Token
                {
                    type = Tokentype.INT_LIT,
                    value = buf
                };
                tokens.Add(token);

                buf = string.Empty;
            }

            else if (Peek()!.Value == ';')
            {
                Consume();
                var token = new Token()
                {
                    type = Tokentype.SEMI
                };
                tokens.Add(token);
            }
            else
            {
                Consume();
            }
        }

        return tokens;
    }

    Tokentype CheckForToken(string input)
    {
        switch (input)
        {
            case "ret":
                return Tokentype.RET;
            default:
                Console.WriteLine("Tokenizing error");
                Environment.Exit(1);
                return default;
        }
    }



    char? Peek(int offset = 0)
    {
        if (index + offset >= source.Length) return null;

        return source[index + offset];
    }

    char Consume()
    {
        return source[index++];
    }

}
