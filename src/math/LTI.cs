using System.Linq.Expressions;

namespace CatLab;

public struct LTI
{
    private Polynomial Numerator;
    private Polynomial Denominator;
    public Matrix A;
    public Matrix B;
    public Matrix C;
    public Matrix D;

    public Matrix xdot(Matrix x, Matrix u)
    {
        return A*x + B*u;
    }

    public Matrix y(Matrix x, Matrix u)
    {
        return C*x + D*u;
    }

    public Complex residue(Complex root, int order)
    {
        Complex[] p = Denominator.Roots;
        List<Complex> poles = new List<Complex>(p);
        int multiplicity = poles.FindAll(c => c == root).Count;
        if (multiplicity == 0) throw new ArgumentException("provided root is not a pole of transfer function");
        poles.RemoveAll(c => c == root);
        LTI temp = this;
        temp.Denominator.Roots = poles.ToArray();
        for (var m = 0; m < multiplicity-1; m++)
        {
            temp = temp.derivative();
        }
        Complex factor = 1;
        for (int i = 2; i <= multiplicity - 1; i++)
            factor *= i;

        return temp.Numerator.evaluate(root) / temp.Denominator.evaluate(root) / factor;
    }
    public LTI derivative()
    {
        Polynomial u = Numerator;
        Polynomial v = Denominator;
        Polynomial du = u.differentiate();
        Polynomial dv = v.differentiate();
        LTI derivative = new LTI();
        derivative.Denominator = v * v;
        derivative.Numerator = v * du - u * dv;
        return derivative;
    }

    public Matrix Controllability()
    {
        Matrix output = B;

        Matrix anb = 1;

        for (int i = 1; i < A.Rows; i++)
        {
            anb *= A;
            output = output.concatColumns(anb * B);
        }

        return output;
    }

    private Object _companion;

    public LTI GetCompanion()
    {
        Complex[] companionCoefficients = A.CharacteristicPolynomial().Coefficients;
        List<Complex> Arow = companionCoefficients.ToList();
        Arow.RemoveAt(Arow.Count - 1);
        
        int n = Arow.Count;
        Matrix bottomRow = new Matrix(n, 1);
        for (int i = 0; i < n; i++)
        {
            bottomRow.Content[i] = -Arow[i];
        }

        Matrix zeroes = new Matrix(1, n - 1);
        Matrix zeroesAndI = zeroes.concatColumns(1);
        LTI companion = new LTI();
        companion.A = zeroesAndI.concatRows(bottomRow);
        
        Matrix bc = new Matrix(1, n);
        bc.Content[n - 1] = 1;
        companion.B = bc;
        
        _companion = companion;
        return (LTI)_companion;
    }
    
}