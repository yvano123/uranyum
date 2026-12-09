using System;
using System.Collections.Generic;
using System.Text;

namespace fission;

public class Generator
{
    private readonly List<Node> nodes;

    public Generator(List<Node> nodes)
    {
        this.nodes = nodes;
    }

    public string Generate()
    {
        string llvm =
            "define i32 @main(){\n" +
            "entry:\n";

        foreach (var node in nodes)
        {
            if (node.GetType() == typeof(NodeRet))
            {
                NodeRet ret = (NodeRet)node;
                llvm += $"    ret i32 {ret.int_lit.value}";
            }
        }

        llvm += "}";

        return llvm;
    }


}
