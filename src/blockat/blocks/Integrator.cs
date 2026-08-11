namespace CatLab.blockat.blocks;

public class Integrator : Block
{
    private Matrix _previousValue;
    private Matrix _previousDerivative;
    public Integrator(Simulation sim, Matrix initCond) : base(sim, 1, 1)
    {
        _previousValue = initCond;
    }
    Matrix _currentEstimate;
    public override void setOutput(double time)
    {
        if (time == 0)
        {
            _previousDerivative = inputs[0].value;
        }

        _currentEstimate =
            Integrators.Trapezoid(
                sim.dt,
                _previousValue,
                _previousDerivative,
                inputs[0].value
            );

        outputs[0].value = _currentEstimate;
    }

    public override void final(double time)
    {
        _previousValue = outputs[0].value;
        _previousDerivative = inputs[0].value;
    }

    public override BlockType getType()
    {
        return BlockType.IO;
    }
}