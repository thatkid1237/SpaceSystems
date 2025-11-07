
using AstroMathLib;

public class AstroService : IAstroContract
{
    private readonly AstroCalculator calc = new AstroCalculator();

    public double StarVelocity(double o, double r) => calc.StarVelocity(o, r);
    public double StarDistance(double a) => calc.StarDistance(a);
    public double ToKelvin(double c) => calc.ToKelvin(c);
    public double EventHorizon(double m) => calc.EventHorizon(m);
}
