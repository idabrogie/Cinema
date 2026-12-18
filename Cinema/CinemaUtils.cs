using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Text;

namespace Cinema
{
    public static class CinemaUtils
    {
        public static uint CalculateFee(uint age)
        {
            uint fee = 0;
            if (age < 20 || age > 64)
            {
                if (age > 64)
                {
                    fee = 90;
                }
                else
                {
                    fee = 80;
                }
            }
            else
            {
                fee = 120;
            }
            return fee;
        }

        public static string PrintFee(uint age)
        {
            if (age < 20 || age > 64)
            {
                if (age > 64)
                {
                    return "Pensionärspris: 90 kr";
                }
                else
                {
                    return "Ungdomspris: 80 kr";
                }
            }
            else
            {
                return "Standardpris: 120 kr";
            }
        }
    }
}
