namespace QuantityMeasurementApp;

public class QuantityMeasurementApp
{
    public static void Main(string[] args)
    {
        Console.Write("Enter First Value In Feet: ");
        double value1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter Second Value In Feet: ");
        double value2 = Convert.ToDouble(Console.ReadLine());

        Feet f1 = new Feet(value1);
        Feet f2 = new Feet(value2);

        Console.WriteLine("Is Both Equals: " + f1.Equals(f2));
        
    }
}