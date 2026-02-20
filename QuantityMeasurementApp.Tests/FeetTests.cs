using QuantityMeasurementApp;


[TestClass]
public class FeetTests
{
    [TestMethod]
    public void Equals_SameFeetValue_ReturnsTrue()
    {
        // Arrange
        Feet f1 = new Feet(1.0);
        Feet f2 = new Feet(1.0);

        //act
        bool output = f1.Equals(f2);

        // assert
        Assert.IsTrue(output);
    }

    [TestMethod]
    public void Equals_DifferentFeetValue_ReturnsFalse()
    {
        // Arrange
        Feet f1 = new Feet(1.0);
        Feet f2 = new Feet(2.0);

        //act
        bool output = f1.Equals(f2);

        // assert
        Assert.IsFalse(output);
    }

    [TestMethod]
    public void Equals_NullComparison_ReturnsFalse()
    {
        // Arrange
        Feet f1 = new Feet(1.0);

        //act
        bool output = f1.Equals(null);

        // assert
        Assert.IsFalse(output);
    }

    [TestMethod]
    public void Equals_NonNumericInput_ReturnsFalse()
    {
        // Arrange
        Feet f1 = new Feet(1.0);

        //act
        bool output = f1.Equals("abc");

        // assert
        Assert.IsFalse(output);
    }

    [TestMethod]
    public void Equals_SameFeetReference_ReturnsTrue()
    {
        // Arrange
        Feet f1 = new Feet(1.0);

        //act
        bool output = f1.Equals(f1);

        // assert
        Assert.IsTrue(output);
    }


}