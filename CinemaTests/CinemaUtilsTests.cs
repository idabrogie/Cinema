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
    }
}
