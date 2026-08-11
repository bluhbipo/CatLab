namespace CatLab.blockat.blocks;

public class Clock : Block
{
    public Clock(Simulation sim) : base(sim, 0, 1)
    {
    }

    public override void setOutput(double time)
    {
        outputs[0].value = new Matrix(1,1){Content = [time]};
    }

    public override void final(double time)
    {
        
    }

    public override BlockType getType()
    {
        return BlockType.INPUT;
    }
}