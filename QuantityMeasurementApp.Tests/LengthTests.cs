namespace QuantityMeasurementApp.Tests;

[TestClass]
public class LengthTest
{

    [TestMethod]
    public void DemonstrateLengthAddition_TargetUnitFeet_ReturnsAddedInFeet()
    {
        Length feetLength = new Length(1,LengthUnitEnums.LengthUnit.FEET);
        Length inchesLength = new Length(12,LengthUnitEnums.LengthUnit.INCHES);
        Length expectedLength = new Length(2,LengthUnitEnums.LengthUnit.FEET);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(feetLength,inchesLength,LengthUnitEnums.LengthUnit.FEET);

        Assert.AreEqual(expectedLength,output);
    }
    [TestMethod]
    public void DemonstrateLengthAddition_TargetUnitInches_ReturnsAddedInInches()
    {
        Length feetLength = new Length(1, LengthUnitEnums.LengthUnit.FEET);
        Length inchesLength = new Length(12, LengthUnitEnums.LengthUnit.INCHES);
        Length expectedLength = new Length(24, LengthUnitEnums.LengthUnit.INCHES);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            feetLength, inchesLength, LengthUnitEnums.LengthUnit.INCHES);

        Assert.AreEqual(expectedLength, output);
    }

    [TestMethod]
    public void DemonstrateLengthAddition_TargetUnitYards_ReturnsAddedInYards()
    {
        Length feetLength = new Length(1, LengthUnitEnums.LengthUnit.FEET);
        Length inchesLength = new Length(12, LengthUnitEnums.LengthUnit.INCHES);
        Length expectedLength = new Length(0.667, LengthUnitEnums.LengthUnit.YARDS);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            feetLength, inchesLength, LengthUnitEnums.LengthUnit.YARDS);


        Assert.AreEqual(expectedLength.Value, Math.Round(output.Value,3));
    }

    [TestMethod]
    public void DemonstrateLengthAddition_TargetUnitCentimeters_ReturnsAddedInCentimeters()
    {
        Length inchesLength1 = new Length(1, LengthUnitEnums.LengthUnit.INCHES);
        Length inchesLength2 = new Length(1, LengthUnitEnums.LengthUnit.INCHES);
        Length expectedLength = new Length(5.08, LengthUnitEnums.LengthUnit.CENTIMETERS);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            inchesLength1, inchesLength2, LengthUnitEnums.LengthUnit.CENTIMETERS);

        Assert.AreEqual(expectedLength, output);
    }

    [TestMethod]
    public void DemonstrateLengthAddition_TargetUnitSameAsFirstOperand_ReturnsAdded()
    {
        Length yardsLength = new Length(2, LengthUnitEnums.LengthUnit.YARDS);
        Length feetLength = new Length(3, LengthUnitEnums.LengthUnit.FEET);
        Length expectedLength = new Length(3, LengthUnitEnums.LengthUnit.YARDS);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            yardsLength, feetLength, LengthUnitEnums.LengthUnit.YARDS);

        Assert.AreEqual(expectedLength, output);
    }

    [TestMethod]
    public void DemonstrateLengthAddition_TargetUnitSameAsSecondOperand_ReturnsAdded()
    {
        Length yardsLength = new Length(2, LengthUnitEnums.LengthUnit.YARDS);
        Length feetLength = new Length(3, LengthUnitEnums.LengthUnit.FEET);
        Length expectedLength = new Length(9, LengthUnitEnums.LengthUnit.FEET);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            yardsLength, feetLength, LengthUnitEnums.LengthUnit.FEET);

        Assert.AreEqual(expectedLength, output);
    }

    [TestMethod]
    public void DemonstrateLengthAddition_TargetUnitCommutativity_ReturnsSameResult()
    {
        Length feetLength = new Length(1, LengthUnitEnums.LengthUnit.FEET);
        Length inchesLength = new Length(12, LengthUnitEnums.LengthUnit.INCHES);

        Length output1 = QuantityMeasurementApp.DemonstrateLengthAddition(
            feetLength, inchesLength, LengthUnitEnums.LengthUnit.YARDS);

        Length output2 = QuantityMeasurementApp.DemonstrateLengthAddition(
            inchesLength, feetLength, LengthUnitEnums.LengthUnit.YARDS);

        Assert.AreEqual(output1, output2);
    }

    [TestMethod]
    public void DemonstrateLengthAddition_TargetUnitWithZero_ReturnsConvertedValue()
    {
        Length feetLength = new Length(5, LengthUnitEnums.LengthUnit.FEET);
        Length inchesLength = new Length(0, LengthUnitEnums.LengthUnit.INCHES);
        Length expectedLength = new Length(1.667, LengthUnitEnums.LengthUnit.YARDS);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            feetLength, inchesLength, LengthUnitEnums.LengthUnit.YARDS);

        Assert.AreEqual(expectedLength.Value, Math.Round(output.Value),3);
    }

    [TestMethod]
    public void DemonstrateLengthAddition_TargetUnitNegativeValues_ReturnsCorrectResult()
    {
        Length feetLength1 = new Length(5, LengthUnitEnums.LengthUnit.FEET);
        Length feetLength2 = new Length(-2, LengthUnitEnums.LengthUnit.FEET);
        Length expectedLength = new Length(36, LengthUnitEnums.LengthUnit.INCHES);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            feetLength1, feetLength2, LengthUnitEnums.LengthUnit.INCHES);

        Assert.AreEqual(expectedLength, output);
    }

    [TestMethod]
    public void DemonstrateLengthAddition_NullTargetUnit_ThrowsException()
    {
        Length feetLength = new Length(1, LengthUnitEnums.LengthUnit.FEET);
        Length inchesLength = new Length(12, LengthUnitEnums.LengthUnit.INCHES);

        Assert.Throws<ArgumentException>(()=>{

            QuantityMeasurementApp.DemonstrateLengthAddition(
                feetLength, inchesLength, null);
        });
    }

    [TestMethod]
    public void DemonstrateLengthAddition_LargeToSmallScale_ReturnsInInches()
    {
        Length feetLength1 = new Length(1000, LengthUnitEnums.LengthUnit.FEET);
        Length feetLength2 = new Length(500, LengthUnitEnums.LengthUnit.FEET);
        Length expectedLength = new Length(18000, LengthUnitEnums.LengthUnit.INCHES);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            feetLength1, feetLength2, LengthUnitEnums.LengthUnit.INCHES);

        Assert.AreEqual(expectedLength, output);
    }

    [TestMethod]
    public void DemonstrateLengthAddition_SmallToLargeScale_ReturnsInYards()
    {
        Length inchesLength1 = new Length(12, LengthUnitEnums.LengthUnit.INCHES);
        Length inchesLength2 = new Length(12, LengthUnitEnums.LengthUnit.INCHES);
        Length expectedLength = new Length(0.667, LengthUnitEnums.LengthUnit.YARDS);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            inchesLength1, inchesLength2, LengthUnitEnums.LengthUnit.YARDS);

        Assert.AreEqual(expectedLength.Value, Math.Round(output.Value,3));
    }

    [TestMethod]
    public void DemonstrateLengthAddition_PrecisionTolerance_ReturnsWithinEpsilon()
    {
        Length feetLength = new Length(1, LengthUnitEnums.LengthUnit.FEET);
        Length inchesLength = new Length(12, LengthUnitEnums.LengthUnit.INCHES);

        Length output = QuantityMeasurementApp.DemonstrateLengthAddition(
            feetLength, inchesLength, LengthUnitEnums.LengthUnit.YARDS);

        Assert.AreEqual(0.667, output.Value, 0.01);
    }











}