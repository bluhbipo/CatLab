namespace CatLab;

public class Control
{
    public static Matrix place(LTI system, Complex[] poles)
    {
        LTI companion = system.GetCompanion();
        Matrix ctrb = system.Controllability();
        Matrix ctrbc = companion.Controllability();
        Matrix T = ctrb/ctrbc;
        Polynomial charDesired = new Polynomial { Roots = poles };
        Matrix kc = new Matrix(system.A.Rows, 1);
        kc.Content = (charDesired - companion.A.CharacteristicPolynomial()).Coefficients;
        return kc/T;
    }
}