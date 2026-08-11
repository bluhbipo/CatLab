namespace CatLab.blockat.blocks;

public class Gain : Block
{
    private readonly Matrix gain;
    public Gain(Simulation sim, Matrix gain) : base(sim, 1, 1)
    {
        this.gain = gain;
    }

    public override void setOutput(double time)
    {
        
        outputs[0].value = gain * inputs[0].value;
    }

    public override void doProfiling(double time)
    {
       
    }

    public override void final(double time)
    {
        
    }

    public override BlockType getType()
    {
        return BlockType.IO;
    }
}