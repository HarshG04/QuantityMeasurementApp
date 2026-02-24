namespace QuantityMeasurementApp;

public class Length
{
    
    private readonly double Value;
    private readonly LengthUnitEnums.LengthUnit Unit;

    public Length(double value,LengthUnitEnums.LengthUnit unit)
    {
        if(double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentException("Invalid Length Input");
        if (!Enum.IsDefined(typeof(LengthUnitEnums.LengthUnit), unit)) throw new ArgumentException("Invalid Length Unit");
        Value = value;
        Unit = unit;
    }

    private double ConvertToBaseUnit()
    {
        return Value*LengthUnitEnums.GetConversionRate(this.Unit);
    }

    private bool Compare(Length obj)
    {
        double diff = Math.Abs(obj.ConvertToBaseUnit() - this.ConvertToBaseUnit());
        return diff < 0.0001;
    }

    public Length ConvertTo(LengthUnitEnums.LengthUnit targetUnit)
    {
        if (!Enum.IsDefined(typeof(LengthUnitEnums.LengthUnit), targetUnit)) throw new ArgumentException("Invalid Target Length Unit");

        double sourceBaseValue = ConvertToBaseUnit();
        double targetUnitConversion = LengthUnitEnums.GetConversionRate(targetUnit);

        double targetLengthValue = sourceBaseValue/targetUnitConversion;
        return new Length(targetLengthValue,targetUnit);
    }

    public static Length Convert(double lengthValue,LengthUnitEnums.LengthUnit sourceUnit,LengthUnitEnums.LengthUnit targetUnit)
    {
        if (!Enum.IsDefined(typeof(LengthUnitEnums.LengthUnit), sourceUnit)) throw new ArgumentException("Invalid Source Length Unit");
        if (!Enum.IsDefined(typeof(LengthUnitEnums.LengthUnit), targetUnit)) throw new ArgumentException("Invalid Target Length Unit");

        Length sourceLength = new Length(lengthValue,sourceUnit);
        return sourceLength.ConvertTo(targetUnit);
    }

    public override bool Equals(object? obj)
    {
        if(this==obj) return true;
        if(obj is not Length other) return false;

        return Compare(other);
    }
    
    public override int GetHashCode()
    {
        return this.ConvertToBaseUnit().GetHashCode();
    }

    public override string ToString()
    {
        return $"{Value} {Unit}";
    }
}
