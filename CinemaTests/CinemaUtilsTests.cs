using Cinema;

namespace CinemaTests
{
    public class CinemaUtilsTests
    {
        public const uint YouthAge = 18;
        public const uint YouthPrice = 80;
        public const uint SeniorAge = 75;
        public const uint SeniorPrice = 90;
        public const uint StandardAge = 45;
        public const uint StandardPrice = 120;

        [Fact]
        public void CalculateFee_SholudReturnSeniorPriceForSeniors()
        {
            uint actual = CinemaUtils.CalculatePrice(SeniorAge);
            uint expected = SeniorPrice;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void CalculateFee_SholudReturnYouthPriceForYouth()
        {
            uint actual = CinemaUtils.CalculatePrice(YouthAge);
            uint expected = YouthPrice;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void CalculateFee_SholudReturnStandardPriceForAdults()
        {
            uint actual = CinemaUtils.CalculatePrice(StandardAge);
            uint expected = StandardPrice;
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void PrintFee_SholudRetrunSeniorPriceString()
        {
            string actual = CinemaUtils.PrintPriceInformation(SeniorAge);
            string expected = "Pensionärspris: 90 kr";
            Assert.Equal(expected,actual);
        }

        [Fact]
        public void PrintFee_SholudReturnYouthPriceString()
        {
            string actual = CinemaUtils.PrintPriceInformation(YouthAge);
            string expected = "Ungdomspris: 80 kr";
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void PrintFee_SholudReturnStandardPriceString()
        {
            // Arrange
            uint standardAge = StandardAge;
            // Act
            string actual = CinemaUtils.PrintPriceInformation(standardAge);
            // Assert
            string expected = "Standardpris: 120 kr";
            Assert.Equal(expected,actual);
        }
    }
}
