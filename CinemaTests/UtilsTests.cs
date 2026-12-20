using Cinema;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTests
{
    public class UtilsTests
    {
        [Fact(DisplayName = "Should return third word")]
        public void GetWordInSentence_SholudReturnThirdWord()
        {
            string sentence = "Jag har en dröm";
            string actual = Utils.GetWordInSentence(sentence, 3);
            string expected = "en";
            Assert.Equal(expected, actual);
        }

        [Fact(DisplayName ="Sholud return third word with multiple whitespaces")]
        public void GetWordInSentence_SholudReturnThirdWordWithMultipleWhitepsaces()
        {
            string sentence = "Jag     har en    dröm";
            string actual = Utils.GetWordInSentence(sentence, 3);
            string expected = "en";
            Assert.Equal(expected, actual);
        }

        [Fact(DisplayName = "Should return empty string if the sentence has too few words")]
        public void GetWordInSentence_SholudReturnEmptyStringForTooFewWords()
        {
            string sentence = "Jag drömmer";
            string actual = Utils.GetWordInSentence(sentence, 4);
            string expected = string.Empty;
            Assert.Equal(expected, actual);
        }

        [Fact(DisplayName = "Should return second word in sentence")]
        public void GetWordInSentence_SholudReturnSecondWord()
        {
            string sentence = "Jag har en dröm";
            string actual = Utils.GetWordInSentence(sentence,2);
            string expected = "har";
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void RepeatTenTimes_ShouldReturnTextTenTimes()
        {
            string text = "Dröm";
            string actual = Utils.RepeatTenTimes(text);
            string expected = "1.Dröm 2.Dröm 3.Dröm 4.Dröm 5.Dröm 6.Dröm 7.Dröm 8.Dröm 9.Dröm 10.Dröm";
            Assert.Equal(expected,actual);
        }

        [Fact]
        public void RepeatTenTimes_ShouldReturnEmptyStringIfTextIsNullOrEmpty()
        {
            string text = "";
            string actual = Utils.RepeatTenTimes(text);
            string expected = string.Empty;
            Assert.Equal(expected, actual);
        }

    }
}
