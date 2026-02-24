using Microsoft.VisualStudio.TestTools.UnitTesting;
using QuantityMeasurementApp;

namespace QuantityMeasurementApp.Tests;

[TestClass]
public class LengthTest
{
    private const double EPSILON = 0.0001;

    // 1
    [TestMethod]
    public void DemonstrateLengthUnit_FeetConstant_ReturnsOne()
    {
        double output = LengthUnit.FEET.GetConversionRate();
        Assert.AreEqual(1.0, output);
    }

    // 2
    [TestMethod]
    public void DemonstrateLengthUnit_InchesConstant_ReturnsOneByTwelve()
    {
        double output = LengthUnit.INCHES.GetConversionRate();
        Assert.AreEqual(1.0 / 12, output, EPSILON);
    }

    // 3
    [TestMethod]
    public void DemonstrateLengthUnit_YardsConstant_ReturnsThree()
    {
        double output = LengthUnit.YARDS.GetConversionRate();
        Assert.AreEqual(3.0, output);
    }

    // 4
    [TestMethod]
    public void DemonstrateLengthUnit_CentimetersConstant_ReturnsOneByThirtyPointFourEight()
    {
        double output = LengthUnit.CENTIMETERS.GetConversionRate();
        Assert.AreEqual(1.0 / 30.48, output, EPSILON);
    }

    // 5
    [TestMethod]
    public void DemonstrateConvertToBaseUnit_FeetToFeet_ReturnsSameValue()
    {
        double output = LengthUnit.FEET.ConvertToBaseUnit(5);
        Assert.AreEqual(5, output);
    }

    // 6
    [TestMethod]
    public void DemonstrateConvertToBaseUnit_InchesToFeet_ReturnsOne()
    {
        double output = LengthUnit.INCHES.ConvertToBaseUnit(12);
        Assert.AreEqual(1, output, EPSILON);
    }

    // 7
    [TestMethod]
    public void DemonstrateConvertToBaseUnit_YardsToFeet_ReturnsThree()
    {
        double output = LengthUnit.YARDS.ConvertToBaseUnit(1);
        Assert.AreEqual(3, output, EPSILON);
    }

    // 8
    [TestMethod]
    public void DemonstrateConvertToBaseUnit_CentimetersToFeet_ReturnsOne()
    {
        double output = LengthUnit.CENTIMETERS.ConvertToBaseUnit(30.48);
        Assert.AreEqual(1, output, EPSILON);
    }

    // 9
    [TestMethod]
    public void DemonstrateConvertFromBaseUnit_FeetToFeet_ReturnsSameValue()
    {
        double output = LengthUnit.FEET.ConvertFromBaseUnit(2);
        Assert.AreEqual(2, output);
    }

    // 10
    [TestMethod]
    public void DemonstrateConvertFromBaseUnit_FeetToInches_ReturnsTwelve()
    {
        double output = LengthUnit.INCHES.ConvertFromBaseUnit(1);
        Assert.AreEqual(12, output, EPSILON);
    }

    // 11
    [TestMethod]
    public void DemonstrateConvertFromBaseUnit_FeetToYards_ReturnsOne()
    {
        double output = LengthUnit.YARDS.ConvertFromBaseUnit(3);
        Assert.AreEqual(1, output, EPSILON);
    }

    // 12
    [TestMethod]
    public void DemonstrateConvertFromBaseUnit_FeetToCentimeters_ReturnsThirtyPointFourEight()
    {
        double output = LengthUnit.CENTIMETERS.ConvertFromBaseUnit(1);
        Assert.AreEqual(30.48, output, EPSILON);
    }

    // 13
    [TestMethod]
    public void DemonstrateLengthEquality_FeetAndInches_ReturnsTrue()
    {
        Length feetLength = new Length(1, LengthUnit.FEET);
        Length inchesLength = new Length(12, LengthUnit.INCHES);

        bool output = QuantityMeasurementApp.DemonstrateLengthEquality(feetLength, inchesLength);

        Assert.IsTrue(output);
    }

    // 14
    [TestMethod]
    public void DemonstrateLengthConversion_FeetToInches_ReturnsTwelve()
    {
        Length feetLength = new Length(1, LengthUnit.FEET);

        Length output = QuantityMeasurementApp.DemonstrateLengthConversion(
            feetLength, LengthUnit.INCHES);

        Assert.AreEqual(12, output.Value, EPSILON);
    }

    // 15
    [TestMethod]
    public void DemonstrateLengthAddition_FeetAndInches_ReturnsTwoFeet()
    {
        Length feetLength = new Length(1, LengthUnit.FEET);
        Length inchesLength = new Length(12, LengthUnit.INCHES);
        Length expectedLength = new Length(2, LengthUnit.FEET);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            feetLength, inchesLength, LengthUnit.FEET);

        Assert.AreEqual(expectedLength, output);
    }

    // 16
    [TestMethod]
    public void DemonstrateLengthAddition_WithTargetUnitYards_ReturnsPointSixSixSeven()
    {
        Length feetLength = new Length(1, LengthUnit.FEET);
        Length inchesLength = new Length(12, LengthUnit.INCHES);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            feetLength, inchesLength, LengthUnit.YARDS);

        Assert.AreEqual(0.667, Math.Round(output.Value, 3));
    }

    // 17
    [TestMethod]
    public void DemonstrateLength_InvalidUnit_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
        {
            Length length = new Length(1, (LengthUnit)999);
        });
    }

    // 18
    [TestMethod]
    public void DemonstrateLength_InvalidValue_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
        {
            Length length = new Length(double.NaN, LengthUnit.FEET);
        });
    }

    // 19
    [TestMethod]
    public void DemonstrateBackwardCompatibility_Equality_ReturnsTrue()
    {
        Length feetLength = new Length(3, LengthUnit.FEET);
        Length inchesLength = new Length(36, LengthUnit.INCHES);

        Assert.IsTrue(feetLength.Equals(inchesLength));
    }

    // 20
    [TestMethod]
    public void DemonstrateBackwardCompatibility_Conversion_ReturnsSixFeet()
    {
        Length yardLength = new Length(2, LengthUnit.YARDS);

        Length output = yardLength.ConvertTo(LengthUnit.FEET);

        Assert.AreEqual(6, output.Value, EPSILON);
    }

    // 21
    [TestMethod]
    public void DemonstrateBackwardCompatibility_Addition_ReturnsFourFeet()
    {
        Length feetLength1 = new Length(2, LengthUnit.FEET);
        Length inchesLength = new Length(24, LengthUnit.INCHES);

        Length output = feetLength1.Add(inchesLength);

        Assert.AreEqual(4, output.Value, EPSILON);
    }

    // 22
    [TestMethod]
    public void DemonstrateBackwardCompatibility_AdditionWithTargetUnit_ReturnsTwoYards()
    {
        Length feetLength = new Length(3, LengthUnit.FEET);
        Length inchesLength = new Length(36, LengthUnit.INCHES);

        Length output = feetLength.Add(inchesLength, LengthUnit.YARDS);

        Assert.AreEqual(2, output.Value, EPSILON);
    }

    // 23
    [TestMethod]
    public void DemonstrateArchitecturalScalability_LengthUnitIsEnum()
    {
        Assert.IsTrue(typeof(LengthUnit).IsEnum);
    }

    // 24
    [TestMethod]
    public void DemonstrateRoundTripConversion_ReturnsOriginalValue()
    {
        Length originalLength = new Length(5, LengthUnit.FEET);

        Length convertedLength = originalLength
            .ConvertTo(LengthUnit.INCHES)
            .ConvertTo(LengthUnit.FEET);

        Assert.AreEqual(originalLength.Value, convertedLength.Value, EPSILON);
    }

    // 25
    [TestMethod]
    public void DemonstrateUnitImmutability_LengthUnitIsImmutable()
    {
        Assert.IsTrue(typeof(LengthUnit).IsEnum);
    }
}