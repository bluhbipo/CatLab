using System.Text;

namespace CatLab;

public struct Polynomial
{
    private Complex[] _coefficients;
    public Complex[] Coefficients
    {
        get
        {
            if (!_areCoefficientsCalculated)
            {
                CalculateCoefficients();
                _areCoefficientsCalculated = true;
            }
            return _coefficients;
        }
        set
        {
            _areRootsCalculated = false;
            _areCoefficientsCalculated = true;
            _coefficients = value;
            
        }
    }
    private bool _areRootsCalculated = false;
    private bool _areCoefficientsCalculated = false;
    public Polynomial()
    {
        _areRootsCalculated = false;
        _areCoefficientsCalculated = false;
    }
    private Complex[] _roots;
    public Complex[] Roots {
        get
        {
            if (!_areRootsCalculated)
            {
                CalculateRoots();
                _areRootsCalculated = true;
            }
            return _roots;
        }
        set
        {
            _areCoefficientsCalculated = false;
            _areRootsCalculated = true;
            _roots = value;
            
        }
    }
    void CalculateRoots()
    {
        _roots = new Complex[Coefficients.Length-1];
        Polynomial temp = this;
        for (int r = 0; r < Coefficients.Length - 1; r++)
        {
            Complex root = newtonFindRoot(temp, Complex.fromCartesian(0.1,0.1));
            _roots[r] = root;
            temp = DivideByRoot(temp, root);
        }
    }

    
    
    public static Polynomial DivideByRoot(Polynomial p, Complex r)
    {
        Complex[] a = p.Coefficients;
        Complex[] b = new Complex[a.Length - 1];

        Complex acc = a[a.Length - 1];
        for (int i = b.Length - 1; i >= 0; i--)
        {
            b[i] = acc;
            acc = a[i] + r * acc;
        }

        return new Polynomial { Coefficients = b };
    }

    public Complex evaluate(Complex z)
    {
        Complex z0 = 1;
        Complex result = 0;
        foreach(Complex c in Coefficients)
        {
            result += c * z0;
            z0 *= z;
        }
        return result;
    }
    
    public Complex evaluateDerivative(Complex z)
    {
        Complex z0 = 1;
        Complex result = 0;
        for(var n = 1; n < Coefficients.Length; n++)
        {
            result += Coefficients[n] * n * z0;
            z0 *= z;
        }
        return result;
    }

    public Polynomial differentiate()
    {
        Polynomial result =  new Polynomial();
        result.Coefficients = new Complex[Coefficients.Length-1];
        for (var i = 0; i < Coefficients.Length - 1; i++)
        {
            result.Coefficients[i] = (i+1)*Coefficients[i + 1];
        }
        return result;
    }
    
    public static Complex newtonFindRoot(Polynomial p, Complex guess)
    {
        Complex x = guess;

        for (int i = 0; i < 50; i++)
        {
            Complex fx = p.evaluate(x);
            Complex dfx = p.evaluateDerivative(x);

            if (dfx.Real == 0 && dfx.Imaginary == 0)
                break;

            Complex next = x - fx / dfx;

            if (next==x)
                return next;

            x = next;
        }

        return x;
    }

    public static Polynomial operator *(Polynomial a, Polynomial b)
    {
        Complex[] result = new Complex[a.Coefficients.Length + b.Coefficients.Length - 1];

        for (int i = 0; i < a.Coefficients.Length; i++)
        {
            for (int j = 0; j < b.Coefficients.Length; j++)
            {
                result[i + j] += a.Coefficients[i] * b.Coefficients[j];
            }
        }

        return new Polynomial
        {
            Coefficients = result
        };
    }
    public static Polynomial operator +(Polynomial a, Polynomial b)
    {
        int len = Math.Max(a.Coefficients.Length, b.Coefficients.Length);

        Complex[] result = new Complex[len];

        for (int i = 0; i < len; i++)
        {
            if (i < a.Coefficients.Length)
                result[i] += a.Coefficients[i];

            if (i < b.Coefficients.Length)
                result[i] += b.Coefficients[i];
        }

        return new Polynomial
        {
            Coefficients = result
        };
    }

    public static Polynomial operator -(Polynomial a, Polynomial b)
    {
        int len = Math.Max(a.Coefficients.Length, b.Coefficients.Length);

        Complex[] result = new Complex[len];

        for (int i = 0; i < len; i++)
        {
            if (i < a.Coefficients.Length)
                result[i] += a.Coefficients[i];

            if (i < b.Coefficients.Length)
                result[i] -= b.Coefficients[i];
        }

        return new Polynomial
        {
            Coefficients = result
        };
    }
    

    void CalculateCoefficients()
    {
        Matrix coeff = Matrix.kronecker;
        foreach(Complex r in Roots)
        {
            coeff = coeff.convolute(new Matrix([-r, 1]));
        }
        _coefficients = coeff.Content;
    }

    public override string ToString()
    {
        StringBuilder result = new StringBuilder();
        for (var i = 0; i < Coefficients.Length; i++)
        {
            if(Coefficients[i] == 0) continue;
            if (Coefficients[i] != 1 || i==0)
            {
                result.Append(Coefficients[i]);
            }

            if (i != 0)
            {
                result.Append("x");
                if (i != 1)
                {
                    result.Append("^");
                    result.Append(i);
                }
                
                
            }
            
            if(i == Coefficients.Length - 1) break;
            try
            {
                if (Coefficients[i + 1].Real > 0) result.Append("+");
            }
            catch (Exception ignored){ }
            
            
        }
        return result.ToString();
    }
}