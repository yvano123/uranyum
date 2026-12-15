using fission.Constants;

namespace fission;

public enum Tokentype
{
    RET,
    INT_LIT,
    TYPE,
    VAR,
    IDENT,
    OPEN_PAREN,
    CLOSE_PAREN,
    OPEN_BRACE,
    CLOSE_BRACE,
    EQUALS,
    F_SLASH,
    PLUS,
    MINUS,
    STAR,
    SEMI
}

public struct Token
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
            if (Peek()!.Value == '/' && Peek(1).HasValue && Peek(1)!.Value == '/')
            {
                Consume();
                Consume();
                while (Peek().HasValue && Peek()!.Value != '\n')
                {
                    Consume();
                }
            }

            if (CheckForLetter())
            {
                buf += Consume();
                while (Peek().HasValue && CheckForAlphaNum())
                {
                    buf += Consume();
                }

                var type = CheckForToken(buf);


                var token = CreateToken(type);

                if (type == Tokentype.TYPE || type == Tokentype.IDENT)
                {
                    token.value = buf;
                }

                tokens.Add(token);

                buf = string.Empty;
            }

            else if (CheckForDigit())
            {
                buf += Consume();
                while (Peek().HasValue && CheckForDigit())
                {
                    buf += Consume();
                }

                var token = CreateToken(Tokentype.INT_LIT, buf);
                tokens.Add(token);

                buf = string.Empty;
            }

            else if (Peek()!.Value == ';')
            {
                Consume();
                Token token = CreateToken(Tokentype.SEMI);
                tokens.Add(token);
            }
            else if (Peek()!.Value == '=')
            {
                Consume();
                Token token = CreateToken(Tokentype.EQUALS);
                tokens.Add(token);
            }
            else if (Peek()!.Value == '/')
            {
                Consume();
                Token token = CreateToken(Tokentype.F_SLASH);
                tokens.Add(token);
            }
            else if (Peek()!.Value == '+')
            {
                Consume();
                Token token = CreateToken(Tokentype.PLUS);
                tokens.Add(token);
            }
            else if (Peek()!.Value == '-')
            {
                Consume();
                Token token = CreateToken(Tokentype.MINUS);
                tokens.Add(token);
            }
            else if (Peek()!.Value == '*')
            {
                Consume();
                Token token = CreateToken(Tokentype.STAR);
                tokens.Add(token);
            }
            else if (Peek()!.Value == '(')
            {
                Consume();
                Token token = CreateToken(Tokentype.OPEN_PAREN);
                tokens.Add(token);
            }
            else if (Peek()!.Value == ')')
            {
                Consume();
                Token token = CreateToken(Tokentype.CLOSE_PAREN);
                tokens.Add(token);
            }
            else if (Peek()!.Value == '{')
            {
                Consume();
                Token token = CreateToken(Tokentype.OPEN_BRACE);
                tokens.Add(token);
            }
            else if (Peek()!.Value == '}')
            {
                Consume();
                Token token = CreateToken(Tokentype.CLOSE_BRACE);
                tokens.Add(token);
            }
            else
            {
                Consume();
            }
        }

        return tokens;
    }

    private bool CheckForAlphaNum()
    {
        return char.IsLetterOrDigit(Peek()!.Value);
    }

    private bool CheckForLetter()
    {
        return char.IsLetter(Peek()!.Value);
    }

    private bool CheckForDigit()
    {
        return char.IsDigit(Peek()!.Value);
    }

    private Token CreateToken(Tokentype type)
    {
        var token = new Token()
        {
            type = type
        };
        return token;
    }
    private Token CreateToken(Tokentype type, string val)
    {
        var token = new Token()
        {
            type = type,
            value = val
        };
        return token;
    }

    Tokentype CheckForToken(string input)
    {
        if (Types.GetRootType(input) != "")
            return Tokentype.TYPE;

        switch (input)
        {
            case "ret":
                return Tokentype.RET;
            case "var":
                return Tokentype.VAR;
            default:
                return Tokentype.IDENT;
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
