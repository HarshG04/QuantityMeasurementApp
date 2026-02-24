namespace QuantityMeasurementApp.Tests;

[TestClass]
public class LengthTest
{
    [TestMethod]
    public void Add_SameUnitFeet_ReturnsNewAddedFeet()
    {
        double feetValue1 = 1.0;
        double feetValue2 = 2.0;

        Length feetLength1 = new Length(feetValue1,LengthUnitEnums.LengthUnit.FEET);
        Length feetLength2= new Length(feetValue2,LengthUnitEnums.LengthUnit.FEET);
        Length expectedFeetLength = new Length(3,LengthUnitEnums.LengthUnit.FEET);

        Length result1 = Length.Add(feetValue1,LengthUnitEnums.LengthUnit.FEET,feetValue2,LengthUnitEnums.LengthUnit.FEET);
        Length result2 = Length.Add(feetLength1,feetLength2);
        Length result3 = feetLength1.Add(feetLength2);

        Assert.AreEqual(expectedFeetLength, result1, "Static Add with raw values failed");
        Assert.AreEqual(expectedFeetLength, result2, "Static Add with objects failed");
        Assert.AreEqual(expectedFeetLength, result3, "Instance Add failed");
    }

    [TestMethod]
    public void Add_SameUnitInches_ReturnsNewAddedInches()
    {
        double inchesValue1 = 6.0;
        double inchesValue2 = 6.0;

        Length inchesLength1 = new Length(inchesValue1,LengthUnitEnums.LengthUnit.INCHES);
        Length inchesLength2= new Length(inchesValue2,LengthUnitEnums.LengthUnit.INCHES);
        Length expectedinchesLength = new Length(12,LengthUnitEnums.LengthUnit.INCHES);

        Length result1 = Length.Add(inchesValue1,LengthUnitEnums.LengthUnit.INCHES,inchesValue2,LengthUnitEnums.LengthUnit.INCHES);
        Length result2 = Length.Add(inchesLength1,inchesLength2);
        Length result3 = inchesLength1.Add(inchesLength2);

        Assert.AreEqual(expectedinchesLength, result1, "Static Add with raw values failed");
        Assert.AreEqual(expectedinchesLength, result2, "Static Add with objects failed");
        Assert.AreEqual(expectedinchesLength, result3, "Instance Add failed");
    }
    [TestMethod]
    public void Add_FeetPlusInches_ReturnsNewAddedFeet()
    {
        double feetValue = 1.0;
        double inchesValue = 12.0;

        Length inchesLength1 = new Length(feetValue,LengthUnitEnums.LengthUnit.FEET);
        Length inchesLength2= new Length(inchesValue,LengthUnitEnums.LengthUnit.INCHES);
        Length expectedinchesLength = new Length(2,LengthUnitEnums.LengthUnit.FEET);

        Length result1 = Length.Add(feetValue,LengthUnitEnums.LengthUnit.FEET,inchesValue,LengthUnitEnums.LengthUnit.INCHES);
        Length result2 = Length.Add(inchesLength1,inchesLength2);
        Length result3 = inchesLength1.Add(inchesLength2);

        Assert.AreEqual(expectedinchesLength, result1, "Static Add with raw values failed");
        Assert.AreEqual(expectedinchesLength, result2, "Static Add with objects failed");
        Assert.AreEqual(expectedinchesLength, result3, "Instance Add failed");
    }
    [TestMethod]
    public void Add_InchesPlusFeet_ReturnsNewAddedInches()
    {
        double feetValue = 1.0;
        double inchesValue = 12.0;

        Length inchesLength1 = new Length(feetValue,LengthUnitEnums.LengthUnit.FEET);
        Length inchesLength2= new Length(inchesValue,LengthUnitEnums.LengthUnit.INCHES);
        Length expectedinchesLength = new Length(24,LengthUnitEnums.LengthUnit.INCHES);

        Length result1 = Length.Add(feetValue,LengthUnitEnums.LengthUnit.FEET,inchesValue,LengthUnitEnums.LengthUnit.INCHES);
        Length result2 = Length.Add(inchesLength1,inchesLength2);
        Length result3 = inchesLength1.Add(inchesLength2);

        Assert.AreEqual(expectedinchesLength, result1, "Static Add with raw values failed");
        Assert.AreEqual(expectedinchesLength, result2, "Static Add with objects failed");
        Assert.AreEqual(expectedinchesLength, result3, "Instance Add failed");
    }
    [TestMethod]
    public void Add_YardPlusFeet_ReturnsNewAddedYard()
    {
        double feetValue = 3.0;
        double yardsValue = 1.0;

        Length inchesLength1 = new Length(feetValue,LengthUnitEnums.LengthUnit.FEET);
        Length inchesLength2= new Length(yardsValue,LengthUnitEnums.LengthUnit.YARDS);
        Length expectedinchesLength = new Length(2,LengthUnitEnums.LengthUnit.YARDS);

        Length result1 = Length.Add(feetValue,LengthUnitEnums.LengthUnit.FEET,yardsValue,LengthUnitEnums.LengthUnit.YARDS);
        Length result2 = Length.Add(inchesLength1,inchesLength2);
        Length result3 = inchesLength1.Add(inchesLength2);

        Assert.AreEqual(expectedinchesLength, result1, "Static Add with raw values failed");
        Assert.AreEqual(expectedinchesLength, result2, "Static Add with objects failed");
        Assert.AreEqual(expectedinchesLength, result3, "Instance Add failed");
    }
    [TestMethod]
    public void Add_CentimetersPlusInches_ReturnsNewAddedCentimeters()
    {
        double cmValue = 2.54;
        double inchesValue = 1.0;

        Length inchesLength1 = new Length(cmValue,LengthUnitEnums.LengthUnit.CENTIMETERS);
        Length inchesLength2= new Length(inchesValue,LengthUnitEnums.LengthUnit.INCHES);
        Length expectedinchesLength = new Length(5.08,LengthUnitEnums.LengthUnit.CENTIMETERS);

        Length result1 = Length.Add(cmValue,LengthUnitEnums.LengthUnit.CENTIMETERS,inchesValue,LengthUnitEnums.LengthUnit.INCHES);
        Length result2 = Length.Add(inchesLength1,inchesLength2);
        Length result3 = inchesLength1.Add(inchesLength2);

        Assert.AreEqual(expectedinchesLength, result1, "Static Add with raw values failed");
        Assert.AreEqual(expectedinchesLength, result2, "Static Add with objects failed");
        Assert.AreEqual(expectedinchesLength, result3, "Instance Add failed");
    }
        [TestMethod]
    public void Add_Commutativity_ReturnsSameResult()
    {
        double feetValue = 1.0;
        double inchesValue = 12.0;

        Length length1 = new Length(feetValue, LengthUnitEnums.LengthUnit.FEET);
        Length length2 = new Length(inchesValue, LengthUnitEnums.LengthUnit.INCHES);

        Length result1 = Length.Add(length1, length2);
        Length result2 = Length.Add(length2, length1);

        Assert.AreEqual(result1, result2, "Addition is not commutative");
    }

    [TestMethod]
    public void Add_WithZero_ReturnsOriginalValue()
    {
        double feetValue = 5.0;
        double zeroValue = 0.0;

        Length length1 = new Length(feetValue, LengthUnitEnums.LengthUnit.FEET);
        Length zeroLength = new Length(zeroValue, LengthUnitEnums.LengthUnit.INCHES);
        Length expectedLength = new Length(5.0, LengthUnitEnums.LengthUnit.FEET);

        Length result = length1.Add(zeroLength);

        Assert.AreEqual(expectedLength, result, "Adding zero failed");
    }

    [TestMethod]
    public void Add_NegativeValues_ReturnsCorrectResult()
    {
        double value1 = 5.0;
        double value2 = -2.0;

        Length length1 = new Length(value1, LengthUnitEnums.LengthUnit.FEET);
        Length length2 = new Length(value2, LengthUnitEnums.LengthUnit.FEET);
        Length expectedLength = new Length(3.0, LengthUnitEnums.LengthUnit.FEET);

        Length result = length1.Add(length2);

        Assert.AreEqual(expectedLength, result, "Negative addition failed");
    }

    [TestMethod]
    public void Add_NullSecondOperand_ThrowsException()
    {
        Length length1 = new Length(1.0, LengthUnitEnums.LengthUnit.FEET);

        Assert.Throws<ArgumentException>(() =>
        {
            length1.Add(null);
        });
    }

    [TestMethod]
    public void Add_LargeValues_ReturnsCorrectResult()
    {
        double value1 = 1e6;
        double value2 = 1e6;

        Length length1 = new Length(value1, LengthUnitEnums.LengthUnit.FEET);
        Length length2 = new Length(value2, LengthUnitEnums.LengthUnit.FEET);
        Length expectedLength = new Length(2e6, LengthUnitEnums.LengthUnit.FEET);

        Length result = length1.Add(length2);

        Assert.AreEqual(expectedLength, result, "Large value addition failed");
    }

    [TestMethod]
    public void Add_SmallValues_ReturnsCorrectResult()
    {
        double value1 = 0.001;
        double value2 = 0.002;

        Length length1 = new Length(value1, LengthUnitEnums.LengthUnit.FEET);
        Length length2 = new Length(value2, LengthUnitEnums.LengthUnit.FEET);
        Length expectedLength = new Length(0.003, LengthUnitEnums.LengthUnit.FEET);

        Length result = length1.Add(length2);

        Assert.AreEqual(expectedLength, result, "Small value addition failed");
    }



}