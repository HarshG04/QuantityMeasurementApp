namespace QuantityMeasurementApp;

public enum LengthUnit
{
    FEET,
    INCHES,
    YARDS,
    CENTIMETERS
}
public static class LengthUnitEnums
{
    public static double GetConversionRate(this LengthUnit unit)
    {
        switch(unit)
        {
            case LengthUnit.FEET : return 1.0;
            case LengthUnit.INCHES : return 1.0/12;
            case LengthUnit.YARDS : return 3;
            case LengthUnit.CENTIMETERS : return 1.0/30.48;
            default : throw new Exception("Invalid Length Unit");
        }
    }
    public static double ConvertToBaseUnit(this LengthUnit unit,double value)
    {
        return value * unit.GetConversionRate();
    }
    public static double ConvertFromBaseUnit(this LengthUnit unit,double value)
    {
        return value/unit.GetConversionRate();
    }
}