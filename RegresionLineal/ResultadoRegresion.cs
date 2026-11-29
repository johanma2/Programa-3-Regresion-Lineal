public class ResultadoRegresion
{
    public int N { get; }
    public double Beta0 { get; }
    public double Beta1 { get; }
    public double? R { get; }
    public double? R2 { get; }
    public double Xk { get; }
    public double Yk { get; }

    public ResultadoRegresion(
        int n,
        double beta0,
        double beta1,
        double? r,
        double? r2,
        double xk,
        double yk)
    {
        N = n;
        Beta0 = beta0;
        Beta1 = beta1;
        R = r;
        R2 = r2;
        Xk = xk;
        Yk = yk;
    }
}