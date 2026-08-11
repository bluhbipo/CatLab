namespace CatLab.blockat.blocks;

public class Output : Block
{
    public double[] t;
    public Matrix[] y;
    public Output(Simulation sim) : base(sim,1, 0)
    {
        t = new double[(int)Math.Ceiling(1+sim.simtime/sim.dt)];
        y = new Matrix[(int)Math.Ceiling(1+sim.simtime/sim.dt)];
    }


    private int tick = 0;
    public override void setOutput(double time)
    {
        
    }

    public override void doProfiling(double time)
    {
        try
        {
            t[tick] = time;
            Matrix yres = new Matrix(inputs[0].value.Cols, inputs[0].value.Rows);
            for(var i = 0;  i < inputs[0].value.Cols * inputs[0].value.Rows; i++)
            {
                yres.Content[i] =inputs[0].value.Content[i];
            }
            y[tick] = inputs[0].value;
            tick++;
        }catch(IndexOutOfRangeException)
        {}
        
    }

    public override void final(double time)
    {
        
    }

    public override BlockType getType()
    {
        return BlockType.OUTPUT;
    }

    public Matrix getSteadyState()
    {
        return y[^1];
    }
    
    
}