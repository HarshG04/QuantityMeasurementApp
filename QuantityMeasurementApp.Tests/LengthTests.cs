namespace QuantityMeasurementApp.Tests
{
    [TestClass]
    public class LengthTests
    {
        private IQuantityLength _utility;

        [TestInitialize]
        public void TestInitialize()
        {
            _utility = new QuantityLengthUtilityImpl();
        }

        [TestCleanup]
        public void TestCleanUp()
        {
            _utility = null;
        }

        [TestMethod]
        public void DemonstrateLengthConversion_FeetToInch_ReturnsConvertedInches()
        {
            double value = 1.0;
            var fromUnit = LengthUnitEnums.LengthUnit.FEET;
            var toUnit = LengthUnitEnums.LengthUnit.INCHES;
            Length expectedResult = new Length(12, toUnit);

            Length output1 = _utility.DemonstrateLengthConversion(value, fromUnit, toUnit);
            Length output2 = _utility.DemonstrateLengthConversion(new Length(value, fromUnit), toUnit);

            Assert.AreEqual(expectedResult, output1, "Method With Raw Parameters Failed");
            Assert.AreEqual(expectedResult, output2, "Method With Object Parameter Failed");
        }

        [TestMethod]
        public void DemonstrateLengthConversion_InchesToFeet_ReturnsConvertedFeet()
        {
            double value = 24.0;
            var fromUnit = LengthUnitEnums.LengthUnit.INCHES;
            var toUnit = LengthUnitEnums.LengthUnit.FEET;
            Length expectedResult = new Length(2, toUnit);

            Length output1 = _utility.DemonstrateLengthConversion(value, fromUnit, toUnit);
            Length output2 = _utility.DemonstrateLengthConversion(new Length(value, fromUnit), toUnit);

            Assert.AreEqual(expectedResult, output1);
            Assert.AreEqual(expectedResult, output2);
        }

        [TestMethod]
        public void DemonstrateLengthConversion_YardToInches_ReturnsConvertedInches()
        {
            double value = 1.0;
            var fromUnit = LengthUnitEnums.LengthUnit.YARDS;
            var toUnit = LengthUnitEnums.LengthUnit.INCHES;
            Length expectedResult = new Length(36, toUnit);

            Length output1 = _utility.DemonstrateLengthConversion(value, fromUnit, toUnit);
            Length output2 = _utility.DemonstrateLengthConversion(new Length(value, fromUnit), toUnit);

            Assert.AreEqual(expectedResult, output1);
            Assert.AreEqual(expectedResult, output2);
        }

        [TestMethod]
        public void DemonstrateLengthConversion_InchesToYard_ReturnsConvertedYard()
        {
            double value = 72.0;
            var fromUnit = LengthUnitEnums.LengthUnit.INCHES;
            var toUnit = LengthUnitEnums.LengthUnit.YARDS;
            Length expectedResult = new Length(2, toUnit);

            Length output1 = _utility.DemonstrateLengthConversion(value, fromUnit, toUnit);
            Length output2 = _utility.DemonstrateLengthConversion(new Length(value, fromUnit), toUnit);

            Assert.AreEqual(expectedResult, output1);
            Assert.AreEqual(expectedResult, output2);
        }

        [TestMethod]
        public void DemonstrateLengthConversion_CentimeterToInches_ReturnsConvertedInches()
        {
            double value = 2.54;
            var fromUnit = LengthUnitEnums.LengthUnit.CENTIMETERS;
            var toUnit = LengthUnitEnums.LengthUnit.INCHES;
            Length expectedResult = new Length(1, toUnit);

            Length output1 = _utility.DemonstrateLengthConversion(value, fromUnit, toUnit);
            Length output2 = _utility.DemonstrateLengthConversion(new Length(value, fromUnit), toUnit);

            Assert.AreEqual(expectedResult, output1);
            Assert.AreEqual(expectedResult, output2);
        }

        [TestMethod]
        public void DemonstrateLengthConversion_FeetToYard_ReturnsConvertedYard()
        {
            double value = 6.0;
            var fromUnit = LengthUnitEnums.LengthUnit.FEET;
            var toUnit = LengthUnitEnums.LengthUnit.YARDS;
            Length expectedResult = new Length(2, toUnit);

            Length output1 = _utility.DemonstrateLengthConversion(value, fromUnit, toUnit);
            Length output2 = _utility.DemonstrateLengthConversion(new Length(value, fromUnit), toUnit);

            Assert.AreEqual(expectedResult, output1);
            Assert.AreEqual(expectedResult, output2);
        }

        [TestMethod]
        public void DemonstrateLengthConversion_RoundTrip_ReturnsOriginalValue()
        {
            double value = 5.0;
            var unitA = LengthUnitEnums.LengthUnit.FEET;
            var unitB = LengthUnitEnums.LengthUnit.INCHES;

            Length first = _utility.DemonstrateLengthConversion(value, unitA, unitB);
            Length second = _utility.DemonstrateLengthConversion(first, unitA);

            Length expectedResult = new Length(value, unitA);

            Assert.AreEqual(expectedResult, second);
        }

        [TestMethod]
        public void DemonstrateLengthConversion_ZeroValue_ReturnsZero()
        {
            double value = 0.0;
            var fromUnit = LengthUnitEnums.LengthUnit.FEET;
            var toUnit = LengthUnitEnums.LengthUnit.INCHES;
            Length expectedResult = new Length(0, toUnit);

            Length output1 = _utility.DemonstrateLengthConversion(value, fromUnit, toUnit);
            Length output2 = _utility.DemonstrateLengthConversion(new Length(value, fromUnit), toUnit);

            Assert.AreEqual(expectedResult, output1);
            Assert.AreEqual(expectedResult, output2);
        }

        [TestMethod]
        public void DemonstrateLengthConversion_NegativeValue_ReturnsConvertedNegative()
        {
            double value = -1.0;
            var fromUnit = LengthUnitEnums.LengthUnit.FEET;
            var toUnit = LengthUnitEnums.LengthUnit.INCHES;
            Length expectedResult = new Length(-12, toUnit);

            Length output1 = _utility.DemonstrateLengthConversion(value, fromUnit, toUnit);
            Length output2 = _utility.DemonstrateLengthConversion(new Length(value, fromUnit), toUnit);

            Assert.AreEqual(expectedResult, output1);
            Assert.AreEqual(expectedResult, output2);
        }

        [TestMethod]
        public void DemonstrateLengthConversion_InvalidUnit_ThrowsArgumentException()
        {
            double value = 1.0;
            var invalidUnit = (LengthUnitEnums.LengthUnit)(-1);

            Assert.Throws<ArgumentException>(() =>
            {
                _utility.DemonstrateLengthConversion(value, invalidUnit, LengthUnitEnums.LengthUnit.FEET);
            });
        }

        [TestMethod]
        public void DemonstrateLengthConversion_NaNOrInfinite_ThrowsArgumentException()
        {
            double value = double.NaN;

            Assert.Throws<ArgumentException>(() =>
            {
                _utility.DemonstrateLengthConversion(
                    value,
                    LengthUnitEnums.LengthUnit.FEET,
                    LengthUnitEnums.LengthUnit.INCHES);
            });
        }
    }
}