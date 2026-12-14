using fission.Constants;
using fission.Constants.Nodes;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace fission;

public class Generator
{
    private readonly NodeProg prog;
    private int varCount = 0;

    public Generator(NodeProg prog)
    {
        this.prog = prog;
    }

    public string Generate()
    {
        string llvm = "define i32 @main(){\n";

        foreach (var node in prog.nodes)
        {
            if (node.GetType() == typeof(NodeStmtRet))
            {
                llvm += GenerateRet(node);
            }
            if (node.GetType() == typeof(NodeStmtVar))
            {
                llvm += GenerateVar(node);
            }
        }

        llvm += "}";

        return llvm;
    }

    private string GenerateVar(NodeStmt node)
    {
        string llvm = "";

        NodeStmtVar var = (NodeStmtVar)node;
        llvm += EvalIdent(var, out string val);
        llvm += SetValue(var, val);

        return llvm;
    }



    private string GenerateRet(NodeStmt node)
    {

        string llvm = "";

        NodeStmtRet ret = (NodeStmtRet)node;
        if (ret.expr.GetType() == typeof(NodeExprIntLit))
        {
            var expr = (NodeExprIntLit)ret.expr;
            llvm += $"ret i32 {expr.int_lit.value}\n";
        }
        else if (ret.expr.GetType() == typeof(NodeExprIdent))
        {
            var expr = (NodeExprIdent)ret.expr;




            NodeStmtVar? match = FindIdentifier(expr);

            if (match == null)
                Logger.LogError($"Identifier `{expr.ident.value}` not found in current context");

            if (match!.type.value != "i32")
                Logger.LogError("Ret expected i32");

            int varNr = GetNumber();

            llvm += $"%x.{varNr} = load {match.type.value}, ptr %x.{match.number}\n";


            llvm += $"ret {match.type.value} %x.{varNr}\n";
        }

        return llvm;
    }

    int GetNumber()
    {
        return varCount++;
    }

    string EvalIdent(NodeStmtVar stmt, out string value)
    {
        var expr = stmt.expr;
        string code = "";
        if (expr.GetType() == typeof(NodeExprIntLit))
        {
            code += CreateVar(stmt);
            value = ((NodeExprIntLit)expr).int_lit.value!;
        }
        else if (expr.GetType() == typeof(NodeExprIdent))
        {

            var ident = FindIdentifier((NodeExprIdent)expr);

            code += CreateVar(stmt);
            code += GetValuePtr($"%x.{ident.number}", ident.type.value!, out string valPtr);

            value = valPtr;
        }
        else if (expr.GetType() == typeof(NodeExprBinary))
        {
            code += EvalBinary(stmt, out string val);
            value = val;
        }
        else
        {
            value = "";
        }
        return code;
    }
    string EvalIdent(NodeExpr expr, out string value)
    {
        string code = "";
        if (expr.GetType() == typeof(NodeExprIntLit))
        {
            value = ((NodeExprIntLit)expr).int_lit.value!;
        }
        else if (expr.GetType() == typeof(NodeExprIdent))
        {
            if (((NodeExprIdent)expr).ident.value.StartsWith("%"))
            {
                value = ((NodeExprIdent)expr).ident.value;
                return "";
            }


            var ident = FindIdentifier((NodeExprIdent)expr);
            if (ident.number == -1)
                code += CreateVar(ident);

            code += GetValuePtr($"%x.{ident.number}", ident.type.value!, out string valPtr);

            value = valPtr;
        }


        else
        {
            value = "";
        }
        return code;
    }

    string EvalBinary(NodeStmtVar stmt, out string value)
    {
        string code = "";
        //var expr = (NodeExprBinary)stmt.expr;

        NodeExprBinary last = (NodeExprBinary)stmt.expr;

        List<NodeExprBinary> expressions = new();
        expressions.Add(last);

        while (last.left.GetType() == typeof(NodeExprBinary))
        {
            expressions.Add((NodeExprBinary)last.left);
            last = (NodeExprBinary)last.left;
        }

        bool didSometing = true;

        code += CreateVar(stmt);

        string lVal, rVal, val;

        expressions.Reverse();


        while (didSometing)
        {
            didSometing = false;
            for (int i = 0; i < expressions.Count; i++)
            {
                NodeExprBinary? expr = expressions[i];
                if (expr.Operator.IsOperatorPrio(1))
                {
                    didSometing = true;

                    if (i - 1 >= 0)
                    {
                        NodeExprBinary bin = expressions[i - 1];
                        code += EvalIdent(bin.right, out lVal);
                        code += EvalIdent(expr.right, out rVal);
                        code += DoOperation(lVal, rVal, expr.Operator, stmt.type.value, out val);

                        bin.right = new NodeExprIdent() { ident = new Token() { type = Tokentype.IDENT, value = val } };
                        expressions.Remove(expr);
                        break;
                    }
                    else
                    {
                        code += EvalIdent(expr.left, out lVal);
                        code += EvalIdent(expr.right, out rVal);
                        code += DoOperation(lVal, rVal, expr.Operator, stmt.type.value, out val);
                        if(i+1 < expressions.Count)
                        {
                            NodeExprBinary bin = expressions[i + 1];
                            bin.left = new NodeExprIdent() { ident = new Token() { value = val, type = Tokentype.IDENT} };
                            expressions.Remove(expr);
                        }
                        else
                        {
                            value = val;
                            return code;
                        }
                    }

                }
            }

        }
        didSometing = true;
        while (didSometing)
        {
            didSometing = false;
            if (expressions.Count == 1) break;
            for (int i = 0; i < expressions.Count; i++)
            {
                NodeExprBinary? expr = expressions[i];
                didSometing = true;

                if (i - 1 >= 0)
                {
                    NodeExprBinary bin = expressions[i - 1];
                    code += EvalIdent(bin.right, out lVal);
                    code += EvalIdent(expr.right, out rVal);
                    code += DoOperation(lVal, rVal, expr.Operator, stmt.type.value, out val);

                    bin.right = new NodeExprIdent() { ident = new Token() { type = Tokentype.IDENT, value = val } };
                    expressions.Remove(expr);
                    break;
                }
                else
                {
                    didSometing = false;
                }

            }
        }
        var exp = expressions[0];
        code += EvalIdent(exp.left, out lVal);
        code += EvalIdent(exp.right, out rVal);
        code += DoOperation(lVal, rVal, exp.Operator, stmt.type.value, out val);
        value = val;

        return code;
    }

    NodeStmtVar FindIdentifier(NodeExprIdent expr)
    {
        var ident = (NodeStmtVar?)prog.nodes.Where(x => x.GetType() == typeof(NodeStmtVar) && ((NodeStmtVar)x).ident.value == expr.ident.value).FirstOrDefault();
        if (ident == null)
        {
            Logger.LogError($"Identifier `{((NodeExprIdent)expr).ident.value}` not found in current context");
        }
        return ident;
    }

    string SetValue(NodeStmtVar addr, string val)
    {
        return $"store {addr.type.value} {val}, ptr %x.{addr.number}\n";
    }

    string GetValuePtr(string source, string type, out string valPtr)
    {

        valPtr = $"%x.{GetNumber()}";

        return $"{valPtr} = load {type}, ptr {source}\n";
    }
    string DoOperation(string left, string right, Token op, string type, out string valPtr)
    {
        valPtr = $"%x.{GetNumber()}";
        return $"{valPtr} = {GetTextForOp(op)} {type} {left}, {right}\n";

    }
    string CreateVar(NodeStmtVar stmt)
    {
        stmt.number = GetNumber();
        return $"%x.{stmt.number} = alloca {stmt.type.value}\n";
    }
    string CreateVar(string type, out int number)
    {
        number = GetNumber();
        return $"%x.{number} = alloca {type}\n";
    }

    string GetTextForOp(Token op)
    {
        switch (op.type)
        {
            case Tokentype.PLUS:
                return "add";
            case Tokentype.MINUS:
                return "sub";
            case Tokentype.F_SLASH:
                return "sdiv";
            case Tokentype.STAR:
                return "mul";
        }
        return "add";
    }
}
