using System;
using System.Collections.Generic;
using System.Text;

namespace fission.Constants.Nodes;

public class Scope
{
    public Scope(Scope parent)
    {
        this.parent = parent;
    }
    public Scope() { }

    public Dictionary<string, Variable> vars = new();

    public Scope? parent;

    public Variable Lookup(string name, bool error = true)
    {
        if (vars.TryGetValue(name, out Variable? var))
            return var;

        if (parent != null)
            return parent.Lookup(name, error);
        if (error)
            Logger.LogError($"Variable `{name}` not declared in this scope");
        return null;
    }
}

public class Variable(string identifier, string type, string llvmValue)
{
    public string identifier = identifier;
    public string llvmValue = llvmValue;
    public string type = type;
    public NodeStmtVar original;
}

// NODES
public class NodeProg()
{
    public List<NodeStmt> nodes;
}


// STATEMENTS
public class NodeStmt();
public class NodeStmtEnterScope() : NodeStmt;

public class NodeStmtExitScope() : NodeStmt;



public class NodeStmtRet() : NodeStmt
{
    public int number = -1;
    public NodeExpr expr;
}

public class NodeStmtVar() : NodeStmt
{
    public Token ident;
    public Token type;
    public NodeExpr expr;
    public int number = -1;
}

public class NodeStmtReAssign() : NodeStmt
{
    public Token ident;
    public NodeExpr expr;
}

// EXPRESSIONS
public class NodeExpr();


public class NodeExprIntLit() : NodeExpr
{
    public Token int_lit;
}
public class NodeExprIdent() : NodeExpr
{
    public Token ident;
}
public class NodeExprParen() : NodeExpr
{
    public NodeExpr expr;
}
public class NodeExprBinary() : NodeExpr
{
    public NodeExpr left;
    public NodeExpr right;
    public Token Operator;
}
