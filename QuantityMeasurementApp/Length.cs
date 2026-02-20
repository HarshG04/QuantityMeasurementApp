namespace QuantityMeasurementApp;
public enum LengthUnit 
{
    FEET,
    INCHES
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
        return -1;
    }

    private bool Compare(Length obj)
    {
        return obj.ConvertToBaseUnit().CompareTo(this.ConvertToBaseUnit()) == 0;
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
