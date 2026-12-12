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
    public NodeExpr expr;
}

public class NodeStmtVar() : NodeStmt
{
    public Token ident;
    public Token type;
    public NodeExpr expr;
    public int number;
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
public class NodeExprBinary() : NodeExpr
{
    public NodeExpr left;
    public NodeExpr right;
    public Token Operator;
}
