using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Text;

namespace Cinema
{
    public static class CinemaUtils
    {
        public static uint CalculatePrice(uint age)
        {
            CinemaPriceCathegory category = new CinemaPriceCathegory(age);
            return category.Price;
        }

        public static string PrintPriceInformation(uint age)
        {
            CinemaPriceCathegory category = new CinemaPriceCathegory(age);
            return category.ToString();
        }
    }
}
