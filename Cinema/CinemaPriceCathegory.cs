using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    public class CinemaPriceCathegory
    {
        public uint Price { get; set; }
        public string Description { get; set; }
        public uint Age { get; set; }
        public CinemaPriceCathegory(uint age)
        { 
            Age = age;
            if (age < 20 || age > 64)
            {
                if (age > 100)
                {
                    Price = 0;
                    Description = "Äldre pensionärspris";
                }
                else if (age > 64 )
                {
                    Price = 90;
                    Description = "Pensionärspris";
                }
                else if (age < 5)
                {
                    Price = 0;
                    Description = "Barnpris";
                }
                else
                {
                    Price = 80;
                    Description = "Ungdomspris";
                }
            }
            else
            {
                Price = 120;
                Description = "Standardpris";
            }
        }

        public override string ToString()
        {
            return $"{Description}: {Price} kr";
        }
    }
}
