using System.Windows.Forms.Layout;
using CatLab.blockat.blocks;

namespace CatLab.blockat;

public class Simulation
{
    public double dt = 1e-2;
    public double time = 0;
    public double simtime = 10;
    public HashSet<Block> blocks = new HashSet<Block>();

    public void run()
    {
        var nodes = getValidNodes();
        for (double t = 0; t < simtime+dt; t += dt)
        {
            for (var i = 0; i < 5; i++)
            {
                foreach (var n in nodes)
                {
                    n.input.setOutput(t);
                }
            }

            foreach (var b in blocks)
            {
                b.doProfiling(t);
            }
            foreach (var n in nodes)
            {
                n.input.final(t);
            }
        }
    }

    public HashSet<Node> getValidNodes()
    {
        HashSet<Node> result = new HashSet<Node>();
        foreach (var b in blocks)
        {
            foreach (var n in b.outputs)
            {
                result.Add(n);
            }
        }
        return result;
    }
    
}