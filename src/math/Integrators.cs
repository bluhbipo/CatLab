namespace CatLab;

public class Integrators
{
    public static Matrix Riemann(double dt, Matrix previousValue, Matrix currentDerivative)
    {
        return previousValue + currentDerivative * dt;
    }

    public static Matrix Trapezoid(double dt, Matrix previousValue, Matrix previousDerivative, Matrix currentDerivative)
    {
        return previousValue + (currentDerivative+previousDerivative) * dt/2;
    }
    
}