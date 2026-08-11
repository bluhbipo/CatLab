using System.Text.RegularExpressions;

namespace CatLab.catlab.catlabscript;
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;


public class Preprocessor
{
    public static void run(String code)
    {
        code = replacemacros(code);
        //Console.WriteLine(code);
        
        
        var engine = new V8ScriptEngine();
        
        engine.AddHostObject("print", new Action<object>(Console.WriteLine));
        engine.AddHostType(typeof(Complex));
        engine.AddHostObject(
            "COMPLEX",
            new Func<object, object, Complex>((a, b) =>
            {
                return Complex.fromCartesian(
                    Convert.ToDouble(a),
                    Convert.ToDouble(b)
                );
            })
        );
        
        
        var result = engine.Evaluate(code);
        //Console.WriteLine(result);
    }

    public static string replacemacros(string code)
    {
        code = Regex.Replace(
            code,
            @"([+-]?\d+(?:\.\d+)?)([+-]\d+(?:\.\d+)?)i",
            m =>
            {
                string real = m.Groups[1].Value;
                string imag = m.Groups[2].Value.TrimStart('+');
                return $"COMPLEX({real},{imag})";
            }
        );
        code = Regex.Replace(
            code,
            @"\(\s*(COMPLEX\([^\)]+\))\s*\)",
            "$1"
        );
        code = Regex.Replace(
            code,
            @"(COMPLEX\([^\)]+\))\s*\*\s*([+-]?\d+(?:\.\d+)?)",
            "$1._MULT($2)"
        );
        code = Regex.Replace(
            code,
            @"(COMPLEX\([^\)]+\))\s*\*\s*(COMPLEX\([^\)]+\))",
            "$1._MULT($2)"
        );

        return code;
    }
}