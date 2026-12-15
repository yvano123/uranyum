using fission.Constants;
using fission.Constants.Nodes;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;

namespace fission;

public class Generator
{
    private readonly NodeProg prog;
    private Scope currentScope = new Scope();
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
            if (node.GetType() == typeof(NodeStmtReAssign))
            {
                llvm += GenerateReAssign(node);
            }
            if (node.GetType() == typeof(NodeStmtEnterScope))
            {
                currentScope = new Scope(currentScope);
            }
            if (node.GetType() == typeof(NodeStmtExitScope))
            {
                if (currentScope.parent != null)
                    currentScope = currentScope.parent;
                else
                    Logger.LogError("Unable to exit scope");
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

        Variable variable = currentScope.Lookup(var.ident.value);

        llvm += SetValue(variable, val);

        //currentScope.vars.Add(var.ident.value, )


        return llvm;
    }

    private string GenerateReAssign(NodeStmt node)
    {
        string llvm = "";

        var reassign = (NodeStmtReAssign)node;


        Variable? match = currentScope.Lookup(reassign.ident.value);
        llvm += GenerateExpression(reassign, reassign.expr, out string val);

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

            Variable? match = currentScope.Lookup(expr.ident.value);


            if (match.type != "i32")
                Logger.LogError("Ret expected i32");

            int varNr = GetNumber();

            llvm += $"%x.{varNr} = load {match.type}, ptr {match.llvmValue}\n";

            llvm += $"ret {match.type} %x.{varNr}\n";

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
        else if (nodeStmt.GetType() == typeof(NodeStmtReAssign))
        {
            var stmt = (NodeStmtReAssign)nodeStmt;

            var match = currentScope.Lookup(stmt.ident.value);

            code += GenerateExpressionReAssign(stmt, match, expr);

            value = match.llvmValue;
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


            var ident = currentScope.Lookup(((NodeExprIdent)expr).ident.value);
            if (stmt.number == -1)
                code += CreateVar(stmt);
            code += GetValuePtr(ident.llvmValue, ident.type, out string valPtr);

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
        var stmtVar = currentScope.Lookup(stmt.ident.value, false);

        if (expr.GetType() == typeof(NodeExprIntLit))
        {
            if (stmtVar == null)
            {
                code += CreateVar(stmt.type.value, stmt.ident.value, stmt);
            }

            value = ((NodeExprIntLit)expr).int_lit.value!;
        }
        else if (expr.GetType() == typeof(NodeExprIdent))
        {

            var var = currentScope.Lookup(((NodeExprIdent)expr).ident.value, false);
            if (stmtVar == null)
                code += CreateVar(stmt.type.value, stmt.ident.value, stmt);

            if (var != null)
            {
                code += GetValuePtr(var.llvmValue, var.type, out string val);
                value = val;
                return code;
            }



            code += GetValuePtr($"{stmtVar.llvmValue}", stmtVar.type!, out string valPtr);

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

    string GenerateExpressionReAssign(NodeStmtReAssign stmt, Variable var, NodeExpr expr)
    {
        string code = "";
        if (expr.GetType() == typeof(NodeExprIntLit))
        {
            code += SetValue(var, ((NodeExprIntLit)expr).int_lit.value);
        }
        else if (expr.GetType() == typeof(NodeExprIdent))
        {
            var match = currentScope.Lookup(((NodeExprIdent)expr).ident.value);
            code += GetValuePtr(match.llvmValue, match.type, out string val);
            code += SetValue(var, val);
        }
        else if (expr.GetType() == typeof(NodeExprBinary))
        {
            code += EvalBinary(var.original, (NodeExprBinary)expr, out string val);
            code += SetValue(var, val);
        }
        else if (expr.GetType() == typeof(NodeExprBinary))
        {
            code += GenerateExpression(var.original, ((NodeExprParen)expr).expr, out string val);
            code += SetValue(var, val);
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
    string EvalBinary(NodeStmtReAssign stmt, NodeExprBinary expr, string type, out string value)
    {
        string code = "";


        code += GenerateExpression(stmt, expr.left, out string lhs);
        code += GenerateExpression(stmt, expr.right, out string rhs);


        code += DoOperation(lhs, rhs, expr.Operator, type, out value);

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

    string SetValue(Variable addr, string val)
    {
        return $"store {addr.type} {val}, ptr {addr.llvmValue}\n";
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
    string CreateVar(string type, string identifier)
    {
        Variable var = new(identifier, type, $"%x.{GetNumber()}");

        currentScope.vars.Add(identifier, var);

        return $"{var.llvmValue} = alloca {var.type}\n";
    }
    string CreateVar(string type, string identifier, NodeStmtVar original)
    {
        Variable var = new(identifier, type, $"%x.{GetNumber()}");
        var.original = original;

        currentScope.vars.Add(identifier, var);

        return $"{var.llvmValue} = alloca {var.type}\n";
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
