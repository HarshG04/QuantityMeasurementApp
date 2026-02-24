namespace QuantityMeasurementApp;

public class QuantityMeasurementApp
{
    public static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter Length Value: ");
            string inputValue = Console.ReadLine();
            if(!Double.TryParse(inputValue,out double lengthValue)) throw new ArgumentException("Length Data Is Not Numeric");

            Console.Write("Enter Source Length Unit [0:FEET,1:INCHES,2:YARD,3:CENTIMETERS]: ");
            string sourceLengthUnit = Console.ReadLine();
            if(!int.TryParse(sourceLengthUnit,out int sourceUnit)) throw new ArgumentException("Input Is Not Numeric");

            Console.Write("Enter Target Length Unit [0:FEET,1:INCHES,2:YARD,3:CENTIMETERS]: ");
            string targetLengthUnit = Console.ReadLine();
            if(!int.TryParse(targetLengthUnit,out int targetUnit)) throw new ArgumentException("Input Is Not Numeric");

            Length sourceToTargetResult1 = DemonstrateLengthConversion(lengthValue,(LengthUnitEnums.LengthUnit)sourceUnit,(LengthUnitEnums.LengthUnit)targetUnit);
            
            Length sourceLength = new Length(lengthValue,(LengthUnitEnums.LengthUnit)sourceUnit);
            Length sourceToTargetResult2 = DemonstrateLengthConversion(sourceLength,(LengthUnitEnums.LengthUnit)targetUnit);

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

    public static Length DemonstrateLengthConversion(double lengthValue,LengthUnitEnums.LengthUnit fromUnit,LengthUnitEnums.LengthUnit toUnit)
    {
        Length targetLength = Length.Convert(lengthValue,fromUnit,toUnit);
        return targetLength;
    }
    public static Length DemonstrateLengthConversion(Length sourceLength, LengthUnitEnums.LengthUnit toUnit)
    {
        Length targetLength = sourceLength.ConvertTo(toUnit);
        return targetLength;
    }
    public static bool DemonstrateLengthEquality(Length length1,Length length2)
    {
        return length1.Equals(length2);
    }

    public static bool DemonstrateLengthComparison(double lengthValue1,LengthUnitEnums.LengthUnit sourceUnit1,double lengthValue2,LengthUnitEnums.LengthUnit sourceUnit2)
    {
        Length length1 = new Length(lengthValue1,sourceUnit1);
        Length length2 = new Length(lengthValue1,sourceUnit2);

        return length1.Equals(length2);
    }

    public static Length Add(Length length1,Length length2)
    {
        return length1.Add(length2);
    }
    public static Length Add(double value1,LengthUnitEnums.LengthUnit unit1,double value2,LengthUnitEnums.LengthUnit unit2)
    {
        return Length.Add(value1,unit1,value2,unit2);
    }
    public static Length DemonstrateLengthAddition(Length length1,Length length2,LengthUnitEnums.LengthUnit? targetUnit)
    {
        if(length1 == null || length2==null || targetUnit==null) throw new ArgumentException("Parameters Can not be NULL");

        return length1.Add(length2,targetUnit.Value);
    }

    
}