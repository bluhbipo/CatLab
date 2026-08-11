using System.Diagnostics.CodeAnalysis;

namespace CatLab;

public struct Complex
{
    public double Real { get; set; }
    public double Imaginary { get; set; }
    public static readonly Complex j = new Complex(0, 1);
    public static readonly Complex i = new Complex(0, 1);
    public static readonly Complex NULL = new Complex(double.NaN, double.NaN);
    private Complex(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }
    public Complex()
    {
        Real = 0;
        Imaginary = 0;
    }
    public static Complex fromPolar(double r, double angle)
    {
        return new Complex(r*Math.Cos(angle), r*Math.Sin(angle));
    }
    public static Complex fromCartesian(double a, double b)
    {
        return new Complex(a, b);
    }

    public Complex conjugate()
    {
        return new Complex(Real, -Imaginary);
    }

    public static Complex operator +(Complex a, Complex b)
    {
        return new Complex(a.Real + b.Real, a.Imaginary + b.Imaginary);
    }
    public static Complex operator -(Complex a, Complex b)
    {
        return new Complex(a.Real - b.Real, a.Imaginary - b.Imaginary);
    }
    public static Complex operator *(Complex a, Complex b)
    {
        return a._MULT(b);
    }

    public Complex _MULT(Complex b)
    {
        return new Complex(Real*b.Real-Imaginary*b.Imaginary, Real*b.Imaginary + Imaginary*b.Real);
    }
    public static Complex operator /(Complex a, Complex b)
    {
        double denom = b.Real * b.Real + b.Imaginary * b.Imaginary;

        return new Complex(
            (a.Real * b.Real + a.Imaginary * b.Imaginary) / denom,
            (a.Imaginary * b.Real - a.Real * b.Imaginary) / denom
        );
    }

    public double Magnitude()
    {
        return Math.Sqrt(Real*Real + Imaginary*Imaginary);
    }
    public double SquareMagnitude()
    {
        return Real*Real + Imaginary*Imaginary;
    }
    public double Angle()
    {
        return Math.Atan2(Imaginary, Real);
    }
    
    public static Complex operator ^(Complex a, double b)
    {
        double radius = a.Magnitude();
        double angle = a.Angle();
        radius = Math.Pow(radius, b);
        angle *= b;
        return fromPolar(radius, angle);
    }

    public static Complex operator ^(Complex a, float b)
    {
        return a ^ (double)b;
    }
    public static Complex operator ^(Complex a, int b)
    {
        return a ^ (double)b;
    }
    public static Complex operator ^(Complex a, uint b)
    {
        return a ^ (double)b;
    }
    public static Complex operator -(Complex a)
    {
        return new Complex(-a.Real, -a.Imaginary);
    }
    public static implicit operator Complex(double z)
    {
        return new Complex(z, 0);
    }
    public static implicit operator Complex(int z)
    {
        return new Complex(z, 0);
    }

    private static double eps = 1e-6;
    public static bool operator ==(Complex a, Complex b)
    {
        if(b.Real == 0 && a.Real > eps) return false;
        if(b.Imaginary == 0 && a.Imaginary > eps) return false;
        if (Math.Abs(1 - (a.Real / b.Real)) > eps) return false;
        if (Math.Abs(1 - (a.Imaginary / b.Imaginary)) > eps) return false;
        return true;
    }
    public static bool operator !=(Complex a, Complex b)
    {
        if(b.Real == 0 && a.Real > eps) return true;
        if(b.Imaginary == 0 && a.Imaginary > eps) return true;
        if (Math.Abs(1 - (a.Real / b.Real)) > eps) return true;
        if (Math.Abs(1 - (a.Imaginary / b.Imaginary)) > eps) return true;
        return false;
    }

    public override string ToString()
    {
        if (Math.Abs(Imaginary) < 1e-10) return Real+"";
        if (Math.Abs(Real) < 1e-10)  return Imaginary+"i";
        string sign = Imaginary >= 0 ? "+" : "";
        return Real+sign+Imaginary+"i";
    }
}