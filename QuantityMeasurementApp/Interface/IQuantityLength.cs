using QuantityMeasurementApp;

namespace QuantityMeasurementApp;
public interface IQuantityLength
{
    Length DemonstrateLengthConversion(double lengthValue,LengthUnitEnums.LengthUnit fromUnit,LengthUnitEnums.LengthUnit toUnit);
    Length DemonstrateLengthConversion(Length sourceLength, LengthUnitEnums.LengthUnit toUnit);
    bool DemonstrateLengthEquality(Length length1,Length length2);
    bool DemonstrateLengthComparison(double lengthValue1,LengthUnitEnums.LengthUnit sourceUnit1,double lengthValue2,LengthUnitEnums.LengthUnit sourceUnit2);
}