using fission.Constants;
using fission.Constants.Nodes;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace fission;

public class Generator
{
    private readonly NodeProg prog;

    public Generator(NodeProg prog)
    {
        this.prog = prog;
    }

    public string Generate()
    {
        string llvm =
            "define i32 @main(){\n" +
            "entry:\n";

        foreach (var node in prog.nodes)
        {
            if (node.GetType() == typeof(NodeStmtRet))
            {
                NodeStmtRet ret = (NodeStmtRet)node;
                if (ret.expr.GetType() == typeof(NodeExprIntLit))
                {
                    var expr = (NodeExprIntLit)ret.expr;
                    llvm += $"    ret i32 {expr.int_lit.value}";
                }
                else if (ret.expr.GetType() == typeof(NodeExprIdent))
                {
                    var expr = (NodeExprIdent)ret.expr;

                    NodeStmtVar match = (NodeStmtVar)prog.nodes.Where(x => x.GetType() == typeof(NodeStmtVar) && ((NodeStmtVar)x).ident.value == expr.ident.value).FirstOrDefault();

                    if (match == null)
                    {
                        Logger.LogError($"Identifier `{expr.ident.value}` not found in current context");
                    }

                    if (Types.GetRootType(match?.type.value ?? "") != "int")
                        Logger.LogError("Expected integer type");


                    llvm += $"    ret {match.type.value} {match.expr.int_lit.value}";
                }
            }
        }

        llvm += "}";

        return llvm;
    }


}
