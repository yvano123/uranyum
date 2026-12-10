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
    EQUALS,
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

            if (char.IsLetter(Peek()!.Value))
            {
                buf += Consume();
                while (Peek().HasValue && char.IsLetterOrDigit(Peek()!.Value))
                {
                    buf += Consume();
                }

                var type = CheckForToken(buf);


                var token = new Token
                {
                    type = type
                };

                if (type == Tokentype.TYPE || type == Tokentype.IDENT)
                {
                    token.value = buf;
                }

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
            else if (Peek()!.Value == '=')
            {
                Consume();
                var token = new Token()
                {
                    type = Tokentype.EQUALS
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
