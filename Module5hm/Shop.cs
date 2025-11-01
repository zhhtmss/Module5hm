using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module5hm
{
    public class Shop
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Profile { get; set; }
        public string ContactPhone { get; set; }
        public string Email { get; set; }
        public double Area { get; set; } 

        public Shop(string name, string address, string profile, string contactPhone, string email, double area)
        {
            Name = name;
            Address = address;
            Profile = profile;
            ContactPhone = contactPhone;
            Email = email;
            Area = area;
        }

        public static Shop operator +(Shop shop, double area)
        {
            return new Shop(shop.Name, shop.Address, shop.Profile,
                           shop.ContactPhone, shop.Email, shop.Area + area);
        }

        public static Shop operator -(Shop shop, double area)
        {
            double newArea = shop.Area - area;
            if (newArea < 0) newArea = 0;
            return new Shop(shop.Name, shop.Address, shop.Profile,
                           shop.ContactPhone, shop.Email, newArea);
        }

        public static bool operator ==(Shop shop1, Shop shop2)
        {
            if (ReferenceEquals(shop1, shop2)) return true;
            if (shop1 is null || shop2 is null) return false;
            double difference = shop1.Area - shop2.Area;
            return (difference < 0.001 && difference > -0.001);
        }

        public static bool operator !=(Shop shop1, Shop shop2)
        {
            return !(shop1 == shop2);
        }

        public static bool operator <(Shop shop1, Shop shop2)
        {
            return shop1.Area < shop2.Area;
        }

        public static bool operator >(Shop shop1, Shop shop2)
        {
            return shop1.Area > shop2.Area;
        }

        public override bool Equals(object obj)
        {
            if (obj is Shop other)
            {
                double difference = this.Area - other.Area;
                return (difference < 0.001 && difference > -0.001);
            }
            return false;
        }
        public override string ToString()
        {
            return $"Shop: {Name}, Address: {Address}, Area: {Area} m²";
        }
    }
}
