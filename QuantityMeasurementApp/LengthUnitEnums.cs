namespace QuantityMeasurementApp;

public static class LengthUnitEnums
{
    public enum LengthUnit
    {
        FEET,
        INCHES,
        YARDS,
        CENTIMETERS
    }
    public static double GetConversionRate(LengthUnit unit)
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
}