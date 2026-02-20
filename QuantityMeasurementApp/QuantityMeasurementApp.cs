namespace QuantityMeasurementApp;

public class QuantityMeasurementApp
{
    public static void Main(string[] args)
    {
        DemonstrateFeetEquality();
        DemonstrateInchsEquality();
    }
    public static void DemonstrateFeetEquality()
    {
        Feet f1 = new Feet(10.1);
        Feet f2 = new Feet(10.1);
        Console.WriteLine(f1.Equals(f2));
    }

    public static void DemonstrateInchsEquality()
    {
        Inches i1 = new Inches(10.1);
        Inches i2 = new Inches(10.1);
        Console.WriteLine(i1.Equals(i2));
    }
}