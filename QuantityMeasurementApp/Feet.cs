namespace QuantityMeasurementApp;
public class Feet
{
    private readonly double Value;
    public Feet(double value)
    {
        Value = value;
    }

    public override bool Equals(object obj)
    {
        if(obj==null || obj is not Feet) return false;
        if(this==obj) return true;
        Feet o = obj as Feet;
        return Value.CompareTo(o.Value) == 0;
    }

    public override int GetHashCode()
    {
        return this.Value.GetHashCode();
    }
}


