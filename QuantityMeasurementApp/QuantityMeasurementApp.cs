using QuantityMeasurementApp;

namespace QuantityMeasurementApp;

public class QuantityMeasurementAppMain
{
    public static void Main(string[] args)
    {
        try
        {
            IQuantityLength utility = new QuantityLengthUtilityImpl();
            Console.Write("Enter Length Value: ");
            string inputValue = Console.ReadLine();
            if(!Double.TryParse(inputValue,out double lengthValue)) throw new ArgumentException("Length Data Is Not Numeric");

            Console.Write("Enter Source Length Unit [0:FEET,1:INCHES,2:YARD,3:CENTIMETERS]: ");
            string sourceLengthUnit = Console.ReadLine();
            if(!int.TryParse(sourceLengthUnit,out int sourceUnit)) throw new ArgumentException("Input Is Not Numeric");

            Console.Write("Enter Target Length Unit [0:FEET,1:INCHES,2:YARD,3:CENTIMETERS]: ");
            string targetLengthUnit = Console.ReadLine();
            if(!int.TryParse(targetLengthUnit,out int targetUnit)) throw new ArgumentException("Input Is Not Numeric");

            Length sourceToTargetResult1 = utility.DemonstrateLengthConversion(lengthValue,(LengthUnitEnums.LengthUnit)sourceUnit,(LengthUnitEnums.LengthUnit)targetUnit);
            
            Length sourceLength = new Length(lengthValue,(LengthUnitEnums.LengthUnit)sourceUnit);
            Length sourceToTargetResult2 = utility.DemonstrateLengthConversion(sourceLength,(LengthUnitEnums.LengthUnit)targetUnit);

            Console.WriteLine("Result by directly converting the Length Value from Source Unit to Target Unit");
            Console.WriteLine(sourceLength +" = "+ sourceToTargetResult1);

            Console.WriteLine("Result by creating a Object of Source Unit and converting it into Target Unit");
            Console.WriteLine(sourceLength +" = "+ sourceToTargetResult2);



        }
        catch(ArgumentException e)
        {
            Console.WriteLine("Message: "+e.Message);
        }
    
    }

    
}