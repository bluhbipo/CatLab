namespace CatLab.blockat.blocks;

public class Subtract : Block
{
    public Subtract(Simulation sim) : base(sim, 2, 1)
    {
    }

    public override void setOutput(double time)
    {
        outputs[0].value = inputs[0].value - inputs[1].value;
    }

    public override void final(double time)
    {
        
    }

    public override BlockType getType()
    {
        return BlockType.IO;
    }
}