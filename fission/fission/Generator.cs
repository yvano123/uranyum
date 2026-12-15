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
            if (node.GetType() == typeof(NodeStmtIdent))
            {
                llvm += GenerateReassign(node);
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

    private string GenerateReassign(NodeStmt node)
    {
        string llvm = "";

        var reassign = (NodeStmtIdent)node;


        NodeStmtVar? match = FindIdentifier(reassign.ident.value);
        llvm += GenerateExpression(match, reassign.expr, out string val);
        llvm += SetValue(match, val);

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


            if (match!.type.value != "i32")
                Logger.LogError("Ret expected i32");

            int varNr = GetNumber();

            llvm += $"%x.{varNr} = load {match.type.value}, ptr %x.{match.number}\n";

            llvm += $"ret {match.type.value} %x.{varNr}\n";

        }
        else if (ret.expr.GetType() == typeof(NodeExprBinary))
        {

            llvm += GenerateExpression(ret, ret.expr, out string val);


            llvm += SetValue(ret.number, "i32", val);
            llvm += GetValuePtr($"%x.{ret.number}", "i32", out string valPtr);

            llvm += $"ret i32 {valPtr}\n";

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
        code += GenerateExpression(stmt, expr, out value);
        return code;
    }

    private string GenerateExpression(NodeStmt nodeStmt, NodeExpr expr, out string value)
    {
        string code = "";
        if (nodeStmt.GetType() == typeof(NodeStmtVar))
        {
            var stmt = (NodeStmtVar)nodeStmt;
            code += GenerateExpressionVar(stmt, expr, out value);

        }
        else if (nodeStmt.GetType() == typeof(NodeStmtRet))
        {
            var stmt = (NodeStmtRet)nodeStmt;
            code += GenerateExpressionRet(stmt, expr, out value);
        }
        else
        {
            Logger.LogError("Unable to generate expression");
            value = "";
        }

        return code;
    }

    private string GenerateExpressionRet(NodeStmtRet stmt, NodeExpr expr, out string value)
    {
        string code = "";
        if (expr.GetType() == typeof(NodeExprIntLit))
        {
            if (stmt.number == -1)
                code += CreateVar(stmt);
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
            if (stmt.number == -1)
                code += CreateVar(stmt);
            code += GetValuePtr($"%x.{ident.number}", ident.type.value!, out string valPtr);

            value = valPtr;
        }
        else if (expr.GetType() == typeof(NodeExprBinary))
        {
            code += EvalBinary(stmt, (NodeExprBinary)expr, out string val);
            value = val;
        }
        else if (expr.GetType() == typeof(NodeExprParen))
        {
            code += GenerateExpression(stmt, ((NodeExprParen)expr).expr, out value);
        }
        else
        {
            value = "";
            return "";
        }
        return code;
    }

    string GenerateExpressionVar(NodeStmtVar stmt, NodeExpr expr, out string value)
    {
        string code = "";
        if (expr.GetType() == typeof(NodeExprIntLit))
        {
            if (stmt.number == -1)
                code += CreateVar(stmt);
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
            if (stmt.number == -1)
                code += CreateVar(stmt);
            code += GetValuePtr($"%x.{ident.number}", ident.type.value!, out string valPtr);

            value = valPtr;
        }
        else if (expr.GetType() == typeof(NodeExprBinary))
        {
            code += EvalBinary(stmt, (NodeExprBinary)expr, out string val);
            value = val;
        }
        else if (expr.GetType() == typeof(NodeExprParen))
        {
            code += GenerateExpression(stmt, ((NodeExprParen)expr).expr, out value);
        }
        else
        {
            value = "";
            return "";
        }
        return code;

    }
    string EvalBinary(NodeStmtVar stmt, NodeExprBinary expr, out string value)
    {

        string code = "";


        code += GenerateExpression(stmt, expr.left, out string lhs);
        code += GenerateExpression(stmt, expr.right, out string rhs);


        code += DoOperation(lhs, rhs, expr.Operator, stmt.type.value, out value);

        return code;
    }
    string EvalBinary(NodeStmtRet stmt, NodeExprBinary expr, out string value)
    {

        string code = "";


        code += GenerateExpression(stmt, expr.left, out string lhs);
        code += GenerateExpression(stmt, expr.right, out string rhs);


        code += DoOperation(lhs, rhs, expr.Operator, "i32", out value);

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
    NodeStmtVar FindIdentifier(string identifier)
    {
        var ident = (NodeStmtVar?)prog.nodes.Where(x => x.GetType() == typeof(NodeStmtVar) && ((NodeStmtVar)x).ident.value == identifier).FirstOrDefault();
        if (ident == null)
        {
            Logger.LogError($"Identifier `{identifier}` not found in current context");
        }
        return ident;
    }

    string SetValue(NodeStmtVar addr, string val)
    {
        return $"store {addr.type.value} {val}, ptr %x.{addr.number}\n";
    }
    string SetValue(int addr, string type, string val)
    {
        return $"store {type} {val}, ptr %x.{addr}\n";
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
    string CreateVar(NodeStmtRet stmt)
    {
        stmt.number = GetNumber();
        return $"%x.{stmt.number} = alloca i32\n";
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
