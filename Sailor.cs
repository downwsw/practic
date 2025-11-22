using System;
using System.Text;

namespace Practic
{
    public class Sailor : Human
    {
        public string Rank { get; set; }

        public Sailor(string name, int age, string rank) : base(name, age)
        {
            Rank = rank;
        }

        public override void DoWork()
        {
            Console.WriteLine($"Моряк {Name} пливе!");
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.ToString()).Append(", Rank: ").Append(Rank);
            return sb.ToString();
        }
    }
}
