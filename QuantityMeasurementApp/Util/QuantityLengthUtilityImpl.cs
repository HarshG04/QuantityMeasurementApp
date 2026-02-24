using QuantityMeasurementApp;

namespace QuantityMeasurementApp;

public class QuantityLengthUtilityImpl : IQuantityLength
{
    public Length DemonstrateLengthConversion(double lengthValue,LengthUnitEnums.LengthUnit fromUnit,LengthUnitEnums.LengthUnit toUnit)
    {
        Length targetLength = Length.Convert(lengthValue,fromUnit,toUnit);
        return targetLength;
    }
    public Length DemonstrateLengthConversion(Length sourceLength, LengthUnitEnums.LengthUnit toUnit)
    {
        Length targetLength = sourceLength.ConvertTo(toUnit);
        return targetLength;
    }
    public bool DemonstrateLengthEquality(Length length1,Length length2)
    {
        return length1.Equals(length2);
    }

    public bool DemonstrateLengthComparison(double lengthValue1,LengthUnitEnums.LengthUnit sourceUnit1,double lengthValue2,LengthUnitEnums.LengthUnit sourceUnit2)
    {
        Length length1 = new Length(lengthValue1,sourceUnit1);
        Length length2 = new Length(lengthValue2,sourceUnit2);

        return length1.Equals(length2);
    }
}