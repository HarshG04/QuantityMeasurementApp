namespace QuantityMeasurementApp;
public enum LengthUnit
{
    FEET,
    INCHES,
    YARD,
    CENTIMETERS
}

public class Length
{
    private readonly double Value;
    private readonly LengthUnit Unit;

    public Length(double value,LengthUnit unit)
    {
        if (!Enum.IsDefined(typeof(LengthUnit), unit)) throw new Exception("Invalid Length Unit");
        Value = value;
        Unit = unit;
    }

    private double ConvertToBaseUnit()
    {
        if(Unit == LengthUnit.FEET)
        {
            return Value * 1.0;
        }
        else if(Unit == LengthUnit.INCHES)
        {
            return Value/12.0;
        }
        else if(Unit == LengthUnit.YARD)
        {
            return Value*3.0;
        }
        else if(Unit == LengthUnit.CENTIMETERS)
        {
            return Value/30.48;
        }
        return -1;
    }

    private bool Compare(Length obj)
    {
        double diff = Math.Abs(obj.ConvertToBaseUnit() - this.ConvertToBaseUnit());
        return diff < 0.0001;
    }

    public override bool Equals(object? obj)
    {
        if(obj==null || obj is not Length) return false;
        if(this==obj) return true;

        return Compare(obj as Length);
    }
    

    public override int GetHashCode()
    {
        return this.ConvertToBaseUnit().GetHashCode();
    }
}
