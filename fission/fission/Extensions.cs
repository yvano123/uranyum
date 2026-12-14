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
    public static bool IsOperator(this Token? tok)
    {
        return tok?.type == Tokentype.PLUS || tok?.type == Tokentype.MINUS || tok?.type == Tokentype.STAR || tok?.type == Tokentype.F_SLASH;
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
