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

        // Act
        bool output = l1.Equals(l1);

        // Assert
        Assert.IsTrue(output);
    }
}