namespace QuantityMeasurementApp;

public class Length
{
    
    public double Value{get;private set;}
    public LengthUnit Unit {get;private set;}

    public Length(double value,LengthUnit unit)
    {
        if(double.IsNaN(value) || double.IsInfinity(value)) throw new ArgumentException("Invalid Length Input");
        if (!Enum.IsDefined(typeof(LengthUnit), unit)) throw new ArgumentException("Invalid Length Unit");
        Value = value;
        Unit = unit;
    }

    private double ToBaseUnit()
    {
        return Unit.ConvertToBaseUnit(Value);
    }

    private bool Compare(Length obj)
    {
        double diff = Math.Abs(ToBaseUnit() - obj.ToBaseUnit());
        return diff < 0.0001;
    }

    public Length ConvertTo(LengthUnit targetUnit)
    {
        if (!Enum.IsDefined(typeof(LengthUnit), targetUnit)) throw new ArgumentException("Invalid Target Length Unit");

        double sourceBaseValue = ToBaseUnit();
        double targetLengthValue = targetUnit.ConvertFromBaseUnit(sourceBaseValue);
        return new Length(targetLengthValue,targetUnit);
    }

    public static Length Convert(double lengthValue,LengthUnit sourceUnit,LengthUnit targetUnit)
    {
        if (!Enum.IsDefined(typeof(LengthUnit), sourceUnit)) throw new ArgumentException("Invalid Source Length Unit");
        if (!Enum.IsDefined(typeof(LengthUnit), targetUnit)) throw new ArgumentException("Invalid Target Length Unit");

        Length sourceLength = new Length(lengthValue,sourceUnit);
        return sourceLength.ConvertTo(targetUnit);
    }

     public Length Add(Length sourceLength)
    {
        if(sourceLength==null) throw new ArgumentException("Source Length Can not be Null");

        if(Unit.Equals(sourceLength.Unit))
        {
            return new Length(Value+sourceLength.Value,Unit);
        }

        double addedLengthValue = ToBaseUnit() + sourceLength.ToBaseUnit();
        addedLengthValue = Convert(addedLengthValue,LengthUnit.FEET,Unit).Value;

        Length addedLength = new Length(addedLengthValue,Unit);

        return addedLength;
    }

    public static Length Add(Length sourceLength1,Length sourceLength2)
    {
        if(sourceLength1==null) throw new ArgumentException("Source Length Can not be Null");
        if(sourceLength2==null) throw new ArgumentException("Target Length Can not be Null");

        if (sourceLength1.Unit.Equals(sourceLength2.Unit))
        {
            return new Length(sourceLength1.Value+sourceLength2.Value,sourceLength1.Unit);
        }

        double addedLengthValue = sourceLength1.ToBaseUnit() + sourceLength2.ToBaseUnit();
        addedLengthValue = Convert(addedLengthValue,LengthUnit.FEET,sourceLength1.Unit).Value;

        Length addedLength = new Length(addedLengthValue,sourceLength1.Unit);

        return addedLength;
    }
    public static Length Add(double value1,LengthUnit unit1,double value2,LengthUnit unit2)
    {
        Length sourceLength1 = new Length(value1,unit1);
        Length sourceLength2 = new Length(value2,unit2);

        return sourceLength1.Add(sourceLength2);
    }
    public Length Add(Length length1,Length length2,LengthUnit targetUnit)
    {
        if(length1==null || length2==null) throw new ArgumentException("Parameters Can not be NULL");
        
        return length1.ConvertTo(targetUnit).Add(length2.ConvertTo(targetUnit));

    }

    public Length Add(Length length,LengthUnit targetUnit)
    {
        if(length==null) throw new ArgumentException("Parameters Can not be NULL");
        return ConvertTo(targetUnit).Add(length.ConvertTo(targetUnit));
    }



    public override bool Equals(object? obj)
    {
        if(this==obj) return true;
        if(obj is not Length other) return false;

        return Compare(other);
    }
    
    public override int GetHashCode()
    {
        return ToBaseUnit().GetHashCode();
    }

    public override string ToString()
    {
        return $"{Value} {Unit}";
    }
}
