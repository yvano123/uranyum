using System;
using System.Collections.Generic;
using System.Text;

namespace fission;

public static class Extensions
{
    public static bool HasValue(this Token? tok)
    {
        return tok != null;
    }
    public static bool IsTerm(this Token? tok)
    {
        return tok?.type == Tokentype.INT_LIT || tok?.type == Tokentype.IDENT;
    }
    public static bool IsBinOp(this Token? tok)
    {
        switch (tok.Value.type)
        {
            case Tokentype.PLUS:
            case Tokentype.MINUS:
            case Tokentype.STAR:
            case Tokentype.F_SLASH:
                return true;
            default:
                return false;
        }
    }
    public static bool IsParen(this Token? tok)
    {
        return tok.IsOpenParen() || tok.IsCloseParen();
    }

    public static int GetPrecidence(this Token tok)
    {
        switch (tok.type)
        {
            case Tokentype.STAR:
            case Tokentype.F_SLASH:
                return 2;
            case Tokentype.PLUS:
            case Tokentype.MINUS:
                return 2;

            default:
                Logger.LogError($"Unknown operator `{tok.type.ToString()}`");
                return 0;
        }

    }

    public static Token? At(this List<Token> tokens, int offset)
    {
        if (offset < tokens.Count)
        {
            return tokens[offset];
        }
        else return null;
    }

    public static bool IsOpenParen(this Token? tok)
    {
        switch (tok.Value.type)
        {
            case Tokentype.OPEN_PAREN:
                return true;
            default:
                return false;
        }
    }
    public static bool IsCloseParen(this Token? tok)
    {
        switch (tok.Value.type)
        {
            case Tokentype.CLOSE_PAREN:
                return true;
            default:
                return false;
        }
    }
    public static bool IsSemi(this Token? tok)
    {
        return tok?.type == Tokentype.SEMI;
    }
    public static bool IsOperatorPrio(this Token tok, int prio)
    {
        if (prio == 1)
        {
            return tok.type == Tokentype.STAR || tok.type == Tokentype.F_SLASH;
        }
        else if (prio == 2)
        {
            return tok.type == Tokentype.PLUS || tok.type == Tokentype.MINUS;
        }
        Logger.LogError("Wrong priority type");
        return false;
    }
}
