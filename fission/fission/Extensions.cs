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
}
