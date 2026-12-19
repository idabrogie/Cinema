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
                if (age > 64)
                {
                    Price = 90;
                    Description = "Pensionärspris";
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
