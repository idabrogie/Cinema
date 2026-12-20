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
        public const uint OldSeniorAge = 103;
        public const uint ChildAge = 4;
        public const uint NoPrice = 0;

        [Theory(DisplayName ="Should return correct price for age")]
        [InlineData(SeniorAge,SeniorPrice)]
        [InlineData(YouthAge, YouthPrice)]
        [InlineData(StandardAge, StandardPrice)]
        [InlineData(ChildAge, NoPrice)]
        [InlineData(OldSeniorAge,NoPrice)]
        public void CalculatePrice_SholudReturnCorrectPriceForAge(uint age, uint price)
        {
            uint actual = CinemaUtils.CalculatePrice(age);
            uint expected = price;
            Assert.Equal(expected, actual);
        }

        [Theory(DisplayName = "Should return correct priceinfo for age")]
        [InlineData(SeniorAge, "Pensionärspris: 90 kr")]
        [InlineData(YouthAge, "Ungdomspris: 80 kr")]
        [InlineData(StandardAge, "Standardpris: 120 kr")]
        [InlineData(ChildAge, "Barnpris: 0 kr")]
        [InlineData(OldSeniorAge, "Äldre pensionärspris: 0 kr")]
        public void PrintPriceInforamtion_SholudRetrunCorrectPriceString(uint age, string priceInformation)
        {
            string actual = CinemaUtils.PrintPriceInformation(age);
            string expected = priceInformation;
            Assert.Equal(expected,actual);
        }
    }
}
