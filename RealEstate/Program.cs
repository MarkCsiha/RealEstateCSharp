using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Ad> lingatlanok = new List<Ad>();
            Ad a = new Ad();
            lingatlanok = a.LoadFromCSV("realestates.csv");
            //Console.WriteLine(lingatlanok.Count);

            double db = 0;
            double atlag = 0;
            for (int i = 0; i < lingatlanok.Count; i++)
            {
                if (lingatlanok[i].Floors == 0)
                {
                    atlag += lingatlanok[i].Area;
                    db++;
                }
            }
            atlag = Math.Round(atlag / db, 2);
            Console.WriteLine($"Átlag terület: {atlag}");

            Console.ReadKey();
        }

        eturn tavolsag;
        }
    }
}
