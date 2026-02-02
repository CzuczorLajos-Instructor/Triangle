namespace Triangle;

public class TriangleException : Exception
{
    public TriangleException(string message) : base(message) { }

    public static void ThrowIfSidesAreNotPositive(double a, double b, double c)
    {
        if (a <= 0 || b <= 0 || c <= 0)
        {
            throw new TriangleException("Nulla vagy negatív oldalhossz " + SidesInfo(a, b, c));
        }
    }

    public static void ThrowIfInequalitiesAreNotMet(double a, double b, double c)
    {
        if (a + b <= c || b + c <= a || c + a <= b)
        {
            throw new TriangleException("Az oldalakból nem szerkeszthető háromszög " + SidesInfo(a, b, c));
        }
    }

    private static string SidesInfo(double a, double b, double c)
    {
        return $"(a={a:N4}; b={b:N4}; c={c:N4})";
    }
}
