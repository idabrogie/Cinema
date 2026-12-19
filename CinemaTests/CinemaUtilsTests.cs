using Cinema;

namespace CinemaTests
{
    public class CinemaUtilsTests
    {
        [Fact]
        public void CalculateFee_SholudReturnSeniorPriceForSeniors()
        {
            uint seniorAge = 75;
            uint actual = CinemaUtils.CalculateFee(seniorAge);
            uint expected = 90;
            Assert.Equal(actual, expected);
        }

        [Fact]
        public void CalculateFee_SholudReturnYouthPriceForYouth()
        {
            uint youthAge = 15;
            uint actual = CinemaUtils.CalculateFee(youthAge);
            uint expected = 80;
            Assert.Equal(actual, expected);
        }

        [Fact]
        public void CalculateFee_SholudReturnStandardPriceForAdults()
        {
            uint standardAge = 45;
            uint actual = CinemaUtils.CalculateFee(standardAge);
            uint expected = 120;
            Assert.Equal(actual, expected);
        }

        [Fact]
        public void PrintFee_SholudRetrunSeniorPriceString()
        {
            uint seniorAge = 75;
            string actual = CinemaUtils.PrintFee(seniorAge);
            string expected = "Pensionärspris: 90 kr";
            Assert.Equal(actual, expected);
        }

        [Fact]
        public void PrintFee_SholudReturnYouthPriceString()
        {
            uint youthAge = 18;
            string actual = CinemaUtils.PrintFee(youthAge);
            string expected = "Ungdomspris: 80 kr";
            Assert.Equal(actual, expected);
        }

        [Fact]
        public void PrintFee_SholudReturnStandardPriceString()
        {
            uint standardAge = 45;
            string actual = CinemaUtils.PrintFee(standardAge);
            string expected = "Standardpris: 120 kr";
            Assert.Equal(actual, expected);
        }
    }
}
