using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module5hm
{
    public class TemperatureArray
    {
        private double[] temperatures;

        public TemperatureArray()
        {
            temperatures = new double[7];
        }

        public double this[int index]
        {
            get
            {
                if (index >= 0 && index < 7)
                    return temperatures[index];
                throw new IndexOutOfRangeException("Day must be in range 0-6");
            }
            set
            {
                if (index >= 0 && index < 7)
                    temperatures[index] = value;
                else
                    throw new IndexOutOfRangeException("Day must be in range 0-6");
            }
        }

        public double Monday
        {
            get => temperatures[0];
            set => temperatures[0] = value;
        }

        public double Tuesday
        {
            get => temperatures[1];
            set => temperatures[1] = value;
        }

        public double Wednesday
        {
            get => temperatures[2];
            set => temperatures[2] = value;
        }

        public double Thursday
        {
            get => temperatures[3];
            set => temperatures[3] = value;
        }

        public double Friday
        {
            get => temperatures[4];
            set => temperatures[4] = value;
        }

        public double Saturday
        {
            get => temperatures[5];
            set => temperatures[5] = value;
        }

        public double Sunday
        {
            get => temperatures[6];
            set => temperatures[6] = value;
        }

        public double GetAverageTemperature()
        {
            double sum = 0;
            foreach (double temp in temperatures)
            {
                sum += temp;
            }
            return sum / temperatures.Length;
        }

        public void DisplayTemperatures()
        {
            string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

            Console.WriteLine("Weekly temperatures:");
            for (int i = 0; i < temperatures.Length; i++)
            {
                Console.WriteLine($"{days[i]}: {temperatures[i]}°C");
            }
            Console.WriteLine($"Average temperature: {GetAverageTemperature():F2}°C");
        }
    }
}
