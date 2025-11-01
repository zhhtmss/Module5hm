using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module5hm
{
    public class Magazine
    {
        public string Name { get; set; }
        public int YearFounded { get; set; }
        public string Description { get; set; }
        public string ContactPhone { get; set; }
        public string Email { get; set; }
        public int EmployeesCount { get; set; }

        public Magazine(string name, int yearFounded, string description, string contactPhone, string email, int employeesCount)
        {
            Name = name;
            YearFounded = yearFounded;
            Description = description;
            ContactPhone = contactPhone;
            Email = email;
            EmployeesCount = employeesCount;
        }

        public static Magazine operator +(Magazine magazine, int count)
        {
            return new Magazine(magazine.Name, magazine.YearFounded, magazine.Description,
                               magazine.ContactPhone, magazine.Email, magazine.EmployeesCount + count);
        }

        public static Magazine operator -(Magazine magazine, int count)
        {
            int newCount = magazine.EmployeesCount - count;
            if (newCount < 0) newCount = 0;
            return new Magazine(magazine.Name, magazine.YearFounded, magazine.Description,
                               magazine.ContactPhone, magazine.Email, newCount);
        }

        public static bool operator ==(Magazine mag1, Magazine mag2)
        {
            if (ReferenceEquals(mag1, mag2)) return true;
            if (mag1 is null || mag2 is null) return false;
            return mag1.EmployeesCount == mag2.EmployeesCount;
        }

        public static bool operator !=(Magazine mag1, Magazine mag2)
        {
            return !(mag1 == mag2);
        }

        public static bool operator <(Magazine mag1, Magazine mag2)
        {
            return mag1.EmployeesCount < mag2.EmployeesCount;
        }

        public static bool operator >(Magazine mag1, Magazine mag2)
        {
            return mag1.EmployeesCount > mag2.EmployeesCount;
        }

        public override bool Equals(object obj)
        {
            if (obj is Magazine other)
            {
                return this.EmployeesCount == other.EmployeesCount;
            }
            return false;
        }

        public override string ToString()
        {
            return $"Magazine: {Name}, Year Founded: {YearFounded}, Employees: {EmployeesCount}";
        }
    }
}
