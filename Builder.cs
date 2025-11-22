using System;
using System.Text;

namespace Practic
{
    public class Builder : Human
    {
        public string Position { get; set; }

        public Builder(string name, int age, string position) : base(name, age)
        {
            Position = position;
        }

        public override void DoWork()
        {
            Console.WriteLine($"Будівельник {Name} будує!");
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(base.ToString()).Append(", Position: ").Append(Position);
            return sb.ToString();
        }
    }
}
