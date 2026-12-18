using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    public static class CinemaUtils
    {
        public static uint CalculateFee(uint age)
        {
            //if (age < 20 || age > 64)
            //{
            //    if (age > 64)
            //    {
            //        return "Pensionärspris: 90 kr";
            //    }
            //    else
            //    {
            //        _ui.Print($"Ungdomspris: 80 kr");
            //    }
            //}
            //else
            //{
            //    _ui.Print("Standardpris: 120 kr");
            //}
            return 80;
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
