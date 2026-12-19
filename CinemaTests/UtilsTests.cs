using Cinema;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTests
{
    public class UtilsTests
    {
        [Fact]
        public void GetWordInSentence_SholudReturnThirdWord()
        {
            string sentence = "Jag har en dröm";
            string actual = Utils.GetThirdWord(sentence);
            string expected = "en";
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GetWordInSentence_SholudReturnThirdWordWithMultipleWhitepsaces()
        {
            string sentence = "Jag     har en    dröm";
            string actual = Utils.GetThirdWord(sentence);
            string expected = "en";
            Assert.Equal(expected, actual);
        }


        [Fact]
        public void GetWordInSentence_SholudReturnEmptyStringForTooFewWords()
        {
            string sentence = "Jag drömmer";
            string actual = Utils.GetThirdWord(sentence);
            string expected = string.Empty;
            Assert.Equal(expected, actual);
        }


        [Fact]
        public void GetWordInSentence_SholudReturnSecondWord()
        {
            string sentence = "Jag har en dröm";
            string actual = Utils.GetThirdWord(sentence);
            string expected = "har";
            Assert.Equal(expected, actual);
        }
    }
}
