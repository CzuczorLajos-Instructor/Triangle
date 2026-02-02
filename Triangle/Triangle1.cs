namespace Triangle;

/// <summary>
/// <b>Immutable</b> class to model a triangle specified by its sides. Fields are used, not properties.
/// </summary>
public class Triangle1
{
    private readonly double a, b, c;

    public Triangle1(double a, double b, double c)
    {
        TriangleException.ThrowIfSidesAreNotPositive(a, b, c);
        TriangleException.ThrowIfInequalitiesAreNotMet(a, b, c);

        this.a = a;
        this.b = b;
        this.c = c;
    }

    public double Area()
    {
        double s = Perimeter() / 2;
        return Math.Sqrt(s * (s - a) * (s - b) * (s - c)); // Heron's formula
    }

    public double Perimeter()
    {
        return a + b + c;
    }

    public double GetA()
    {
        return a;
    }

    public double GetB()
    {
        return b;
    }

    public double GetC()
    {
        return c;
    }

    public override string ToString()
    {
        return $"Háromszög: a={a:N4}; b={b:N4}; c={c:N4}";
    }
}
