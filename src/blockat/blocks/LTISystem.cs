namespace CatLab.blockat.blocks;

public class LTISystem : Block
{
    private LTI system;
    public LTISystem(Simulation sim, LTI system) : base(sim, 2, 1)
    {
        this.system = system;
    }

    public override void setOutput(double time)
    {
        outputs[0].value = system.xdot(inputs[0].value, inputs[1].value);
    }

    public override void final(double time)
    {
        //Console.Out.WriteLine(inputs[1].value);
    }

    public override BlockType getType()
    {
        return BlockType.IO;
    }
}