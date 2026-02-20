namespace QuantityMeasurementApp;
public class Inches
{
    private readonly double Value;
    public Inches(double value)
    {
        Value = value;
    }

    public override bool Equals(object obj)
    {
        if(obj==null || obj is not Inches) return false;
        if(this==obj) return true;
        Inches o = obj as Inches;
        return Value.CompareTo(o.Value) == 0;
    }

    public override int GetHashCode()
    {
        return this.Value.GetHashCode();
    }
}


