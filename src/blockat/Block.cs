namespace CatLab.blockat;

public abstract class Block
{
    public Simulation sim;
    double simTime = 0d;
    public Node[] inputs;
    public Node[] outputs;
    private int _i;
    private int _o;

    public Block(Simulation sim, int i, int o)
    {
        _i = i;
        _o = o;
        inputs = new Node[_i];
        outputs = new Node[_o];
        for (int n = 0; n < _o; n++)
        {
            outputs[n] = new Node();
        }
        this.sim = sim;
        sim.blocks.Add(this);
    }
    public void bindToInput(int outport, Block block, int inport)
    {
        Node theNode = outputs[outport];
        block.inputs[inport] = theNode;
        theNode.input = this;
        theNode.output.Add(block);
    }

    public void setOutputDims(int outport, int cols, int rows)
    {
        outputs[outport].value = new Matrix(cols, rows);
    }
    public abstract void setOutput(double time);
    public abstract void final(double time);
    public abstract BlockType getType();

    public virtual void doProfiling(double time)
    {
        
    }
}