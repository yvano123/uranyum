using System;
using System.Collections.Generic;
using System.Text;

namespace fission.Constants;

public static class Types
{
    public static Dictionary<string, string> types = new()
    {
        {"i8", "int" },
        {"i16", "int" },
        {"i32", "int" },
        {"i64", "int" },
        {"i128", "int" },

        {"u8", "uint" },
        {"u16", "uint" },
        {"u32", "uint" },
        {"u64", "uint" },
        {"u128", "uint" },

        {"f32", "float" },
        {"f64", "float" },
        {"f128", "float" },

        {"bool", "boolean" },
    };



    public static string GetRootType(string type)
    {
        try
        {
            return types[type];

        }
        catch
        {
            return "";
        }

    }
}
