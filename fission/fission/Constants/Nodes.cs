using System;
using System.Collections.Generic;
using System.Text;

namespace fission.Constants.Nodes;

// NODES
public class NodeProg()
{
    public List<NodeStmt> nodes;
}


// STATEMENTS
public class NodeStmt();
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

public class NodeStmtIdent() : NodeStmt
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
