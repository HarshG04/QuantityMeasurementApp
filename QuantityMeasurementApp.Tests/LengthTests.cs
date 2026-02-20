namespace QuantityMeasurementApp.Tests;

[TestClass]
public class LengthTests
{
    [TestMethod]
    public void Equals_SameFeetValue_ReturnsTrue()
    {
        // Arrange
        Length l1 = new Length(1.0, LengthUnit.FEET);
        Length l2 = new Length(1.0, LengthUnit.FEET);

        // Act
        bool output = l1.Equals(l2);

        // Assert
        Assert.IsTrue(output);
    }

    [TestMethod]
    public void Equals_SameInchesValue_ReturnsTrue()
    {
        // Arrange
        Length l1 = new Length(1.0, LengthUnit.INCHES);
        Length l2 = new Length(1.0, LengthUnit.INCHES);
        bool expectedOutput = true;

        // Act
        bool output = l1.Equals(l2);

        // Assert
        Assert.IsTrue(output);
    }

    [TestMethod]
    public void Equals_FeetToInchesEquivalent_ReturnsTrue()
    {
        // Arrange
        Length l1 = new Length(1.0, LengthUnit.FEET);
        Length l2 = new Length(12.0, LengthUnit.INCHES);
        bool expectedOutput = true;

        // Act
        bool output = l1.Equals(l2);

        // Assert
        Assert.IsTrue(output);
    }

    [TestMethod]
    public void Equals_InchesToFeetEquivalent_ReturnsTrue()
    {
        // Arrange
        Length l1 = new Length(12.0, LengthUnit.INCHES);
        Length l2 = new Length(1.0, LengthUnit.FEET);
        bool expectedOutput = true;

        // Act
        bool output = l1.Equals(l2);

        // Assert
        Assert.IsTrue(output);
    }

    [TestMethod]
    public void Equals_DifferentFeetValue_ReturnsFalse()
    {
        // Arrange
        Length l1 = new Length(1.0, LengthUnit.FEET);
        Length l2 = new Length(2.0, LengthUnit.FEET);
        bool expectedOutput = false;

        // Act
        bool output = l1.Equals(l2);

        // Assert
        Assert.IsFalse(output);
    }

    [TestMethod]
    public void Equals_DifferentInchesValue_ReturnsFalse()
    {
        // Arrange
        Length l1 = new Length(1.0, LengthUnit.INCHES);
        Length l2 = new Length(2.0, LengthUnit.INCHES);
        bool expectedOutput = false;

        // Act
        bool output = l1.Equals(l2);

        // Assert
        Assert.IsFalse(output);
    }

    [TestMethod]
    public void Equals_NullComparison_ReturnsFalse()
    {
        // Arrange
        Length l1 = new Length(1.0, LengthUnit.FEET);
        Length l2 = null;
        bool expectedOutput = false;

        // Act
        bool output = l1.Equals(l2);

        // Assert
        Assert.IsFalse(output);
    }

    [TestMethod]
    public void Equals_NonLengthObject_ReturnsFalse()
    {
        // Arrange
        Length l1 = new Length(1.0, LengthUnit.FEET);
        bool expectedOutput = false;

        // Act
        bool output = l1.Equals("abc");

        // Assert
        Assert.IsFalse(output);
    }

    [TestMethod]
    public void Equals_InvalidUnit_ThrowsException()
    {
        Assert.Throws<Exception>(() =>
        {
            var invalid = new Length(5.0, (LengthUnit)10);
        });
    }

    [TestMethod]
    public void Equals_SameReference_ReturnsTrue()
    {
        // Arrange
        Length l1 = new Length(1.0, LengthUnit.FEET);
        bool expectedOutput = true;

        // Act
        bool output = l1.Equals(l1);

        // Assert
        Assert.IsTrue(output);
    }

    [TestMethod]
    public void Equals_YardToYard_SameValue_ReturnsTrue()
    {
        // Arrange
        Length l1 = new Length(1.0, LengthUnit.YARD);
        Length l2 = new Length(1.0, LengthUnit.YARD);

        // Act
        bool output = l1.Equals(l2);

        // Assert
        Assert.IsTrue(output);
    }

    [TestMethod]
    public void Equals_YardToYard_DifferentValue_ReturnsFalse()
    {
        Length l1 = new Length(1.0, LengthUnit.YARD);
        Length l2 = new Length(2.0, LengthUnit.YARD);

        Assert.IsFalse(l1.Equals(l2));
    }

    [TestMethod]
    public void Equals_YardToFeet_EquivalentValue_ReturnsTrue()
    {
        Length yard = new Length(1.0, LengthUnit.YARD);
        Length feet = new Length(3.0, LengthUnit.FEET);

        Assert.IsTrue(yard.Equals(feet));
    }

    [TestMethod]
    public void Equals_FeetToYard_EquivalentValue_ReturnsTrue()
    {
        Length feet = new Length(3.0, LengthUnit.FEET);
        Length yard = new Length(1.0, LengthUnit.YARD);

        Assert.IsTrue(feet.Equals(yard));
    }

    [TestMethod]
    public void Equals_YardToInches_EquivalentValue_ReturnsTrue()
    {
        Length yard = new Length(1.0, LengthUnit.YARD);
        Length inches = new Length(36.0, LengthUnit.INCHES);

        Assert.IsTrue(yard.Equals(inches));
    }

    [TestMethod]
    public void Equals_InchesToYard_EquivalentValue_ReturnsTrue()
    {
        Length inches = new Length(36.0, LengthUnit.INCHES);
        Length yard = new Length(1.0, LengthUnit.YARD);

        Assert.IsTrue(inches.Equals(yard));
    }

    [TestMethod]
    public void Equals_YardToFeet_NonEquivalentValue_ReturnsFalse()
    {
        Length yard = new Length(1.0, LengthUnit.YARD);
        Length feet = new Length(2.0, LengthUnit.FEET);

        Assert.IsFalse(yard.Equals(feet));
    }

    [TestMethod]
    public void Equals_CentimetersToInches_EquivalentValue_ReturnsTrue()
    {
        Length cm = new Length(1.0, LengthUnit.CENTIMETERS);
        Length inches = new Length(0.393701, LengthUnit.INCHES);

        Assert.IsTrue(cm.Equals(inches));
    }

    [TestMethod]
    public void Equals_CentimetersToFeet_NonEquivalentValue_ReturnsFalse()
    {
        Length cm = new Length(1.0, LengthUnit.CENTIMETERS);
        Length feet = new Length(1.0, LengthUnit.FEET);

        Assert.IsFalse(cm.Equals(feet));
    }

    [TestMethod]
    public void Equals_MultiUnit_TransitiveProperty_ReturnsTrue()
    {
        Length yard = new Length(1.0, LengthUnit.YARD);
        Length feet = new Length(3.0, LengthUnit.FEET);
        Length inches = new Length(36.0, LengthUnit.INCHES);

        bool condition = yard.Equals(feet) && feet.Equals(inches) && yard.Equals(inches);

        Assert.IsTrue(condition);
    }

    [TestMethod]
    public void Equals_YardSameReference_ReturnsTrue()
    {
        Length yard = new Length(5.0, LengthUnit.YARD);

        Assert.IsTrue(yard.Equals(yard));
    }

    [TestMethod]
    public void Equals_YardNullComparison_ReturnsFalse()
    {
        Length yard = new Length(1.0, LengthUnit.YARD);

        Assert.IsFalse(yard.Equals(null));
    }

    [TestMethod]
    public void Equals_YardWithInvalidUnit_ThrowsException()
    {
        Assert.Throws<Exception>(() =>
        {
            var invalid = new Length(5.0, (LengthUnit)(-1));
        });
    }

    [TestMethod]
    public void Equals_CentimetersSameReference_ReturnsTrue()
    {
        Length cm = new Length(10.0, LengthUnit.CENTIMETERS);

        Assert.IsTrue(cm.Equals(cm));
    }

    [TestMethod]
    public void Equals_CentimetersWithInvalidUnit_ThrowsException()
    {
        Assert.Throws<Exception>(() =>
        {
            var invalid = new Length(10.0, (LengthUnit)(-5));
        });
    }

    [TestMethod]
    public void Equals_CentimetersNullComparison_ReturnsFalse()
    {
        Length cm = new Length(10.0, LengthUnit.CENTIMETERS);

        Assert.IsFalse(cm.Equals(null));
    }

    [TestMethod]
    public void Equals_AllUnits_ComplexScenario_ReturnsTrue()
    {
        Length yard = new Length(2.0, LengthUnit.YARD);
        Length feet = new Length(6.0, LengthUnit.FEET);
        Length inches = new Length(72.0, LengthUnit.INCHES);

        bool result = yard.Equals(feet) && feet.Equals(inches) && yard.Equals(inches);

        Assert.IsTrue(result);
    }
}