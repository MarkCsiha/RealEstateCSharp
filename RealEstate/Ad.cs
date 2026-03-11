using System;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate
{
    internal class Ad
    {
        public int Area { get; set; }
        public Category Category { get; set; }
        public DateTime CreateAt { get; set; }
        public string Description { get; set; }
        public int Floors { get; set; }
        public bool FreeOfCharge { get; set; }
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public string LatLong { get; set; }
        public int Rooms { get; set; }
        public Seller Seller { get; set; }

        public Ad()
        {

        }

        //id;rooms;latlong;floors;area;description;freeOfCharge;imageUrl;createAt;sellerId;sellerName;sellerPhone;categoryId;categoryName
        public Ad(string sor)
        {
            string[] darabok = sor.Split(';');
            Id = Convert.ToInt32(darabok[0]);
            Rooms = Convert.ToInt32(darabok[1]);
            LatLong = darabok[2];
            Floors = Convert.ToInt32(darabok[3]);
            Area = Convert.ToInt32(darabok[4]);
            Description = darabok[5];
            if (darabok[6] == "0")
            {
                FreeOfCharge = false;
            }
            else
            {
                FreeOfCharge = true;
            }
            ImageUrl = darabok[7];
            CreateAt = Convert.ToDateTime(darabok[8]);
            Seller = new Seller(Convert.ToInt32(darabok[9]), darabok[10], darabok[11]);
            Category = new Category(Convert.ToInt32(darabok[12]), darabok[13]);
        }

        public List<Ad> LoadFromCSV(string filename)
        {
            List<Ad> ladatok = new List<Ad>();
            FileStream fs = new FileStream(filename, FileMode.Open);
            StreamReader sr = new StreamReader(fs);

            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                Ad a = new Ad(sr.ReadLine());
                ladatok.Add(a);
            }
            sr.Close();
            fs.Close();
            return ladatok;
        }

        public double DistanceTo(double x, double y)
        {
            double tavolsag = 0;
            return tavolsag;
        }
    }
}
