namespace Triangle;

public class Program
{
    public static void Main()
    {
        PrintTriangleData("Általános háromszög", 4d, 5d, 7d);
        Console.WriteLine();
        PrintTriangleData("Derékszögű háromszög", 4d, 3d, 5d);
        Console.WriteLine();
        PrintTriangleData("Háromszög rossz adatokkal", 10d, 3d, 5d);
        Console.WriteLine();
        PrintTriangleData("Háromszög negatív oldalhosszal", -4d, 3d, 5d);
    }

    private static void PrintTriangleData(string label, double a, double b, double c)
    {
        Console.WriteLine(label);
        try
        {
            var triangle = new Triangle1(a, b, c);
            Console.WriteLine(triangle); // implicitly invokes Triangle.toString()

            Console.WriteLine("A háromszög kerülete: {0:N4}", triangle.Perimeter());
            Console.WriteLine("A háromszög területe: {0:N4}", triangle.Area());
        }
        catch (TriangleException e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
