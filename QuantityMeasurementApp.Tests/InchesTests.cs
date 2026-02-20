using QuantityMeasurementApp;

[TestClass]
public class InchesTests
{
    [TestMethod]
    public void Equals_SameInchesValue_ReturnsTrue()
    {
        // Arrange
        Inches f1 = new Inches(1.0);
        Inches f2 = new Inches(1.0);

        //act
        bool output = f1.Equals(f2);

        // assert
        Assert.IsTrue(output);
    }

    [TestMethod]
    public void Equals_DifferentInchesValue_ReturnsFalse()
    {
        // Arrange
        Inches f1 = new Inches(1.0);
        Inches f2 = new Inches(2.0);

        //act
        bool output = f1.Equals(f2);

        // assert
        Assert.IsFalse(output);
    }

    [TestMethod]
    public void Equals_NullComparison_ReturnsFalse()
    {
        // Arrange
        Inches f1 = new Inches(1.0);
        Inches f2 = null;

        //act
        bool output = f1.Equals(f2);

        // assert
        Assert.IsFalse(output);
    }

    [TestMethod]
    public void Equals_NonNumericInput_ReturnsFalse()
    {
        // Arrange
        Inches f1 = new Inches(1.0);

        //act
        bool output = f1.Equals("abc");

        // assert
        Assert.IsFalse(output);
    }

    [TestMethod]
    public void Equals_SameInchesReference_ReturnsTrue()
    {
        // Arrange
        Inches f1 = new Inches(1.0);

        //act
        bool output = f1.Equals(f1);

        // assert
        Assert.IsTrue(output);
    }
}