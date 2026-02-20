namespace QuantityMeasurementApp;

public class QuantityMeasurementApp
{
    public static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter First Length Value: ");
            string value1 = Console.ReadLine();
            if(!Double.TryParse(value1,out double val1)) throw new Exception("Length Data Is Not Numeric");

            Console.Write("Enter Unit Type [0:FEET,1:INCHES,2:YARD,3:CENTIMETERS]: ");
            string unitType1 = Console.ReadLine();
            if(!int.TryParse(unitType1,out int type1)) throw new Exception("Data Is Not Numeric");

            Length l1 = new Length(val1,(LengthUnit)type1);


            Console.Write("Enter Second Length Value: ");
            string value2 = Console.ReadLine();
            if(!Double.TryParse(value2,out double val2)) throw new Exception("Length Data Is Not Numeric");

            Console.Write("Enter Unit Type [0:FEET,1:INCHES,2:YARD,3:CENTIMETERS]: ");
            string unitType2 = Console.ReadLine();
            if(!int.TryParse(unitType2,out int type2)) throw new Exception("Data Is Not Numeric");

            Length l2 = new Length(val2,(LengthUnit)type2);

            Console.WriteLine("Is Equal: " + l1.Equals(l2));

        }
        catch(Exception e)
        {
            Console.WriteLine("Message: "+e.Message);
        }
        


    }
}