using System;
using System.Text;

namespace Practic
{
    public class Pilot : Human
    {
        public int FlightsCount { get; set; }

        public Pilot(string name, int age, int flightsCount) : base(name, age)
        {
            FlightsCount = flightsCount;
        }

        public override void DoWork()
        {
            Console.WriteLine($"Льотчик {Name} літає!");
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.ToString()).Append(", Flights: ").Append(FlightsCount);
            return sb.ToString();
        }
    }
}
