using System;
using System.Collections.Generic;
using System.Text;

namespace fission;

public static class Logger
{
    public static void LogSyntaxError(string expected)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[SYNTAX] Expected {expected}");
        Console.ResetColor();
        Environment.Exit(1);

    }
    public static void LogSyntaxError(char expected)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[SYNTAX] Expected `{expected}`");
        Console.ResetColor();
        Environment.Exit(1);

    }

    public static void LogError(string message, bool exit = true)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR]  {message}");
        Console.ResetColor();
        if (exit)
            Environment.Exit(1);
    }

    public static void LogWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[WARN]   {message}");
        Console.ResetColor();
    }

    public static void LogSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK]     {message}");
        Console.ResetColor();
    }
    public static void LogInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"[INFO]   {message}");
        Console.ResetColor();
    }
}
