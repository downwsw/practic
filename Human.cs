using System;
using System.Text;

namespace Practic
{
    public abstract class Human
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Human(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public abstract void DoWork();

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Name: ").Append(Name).Append(", Age: ").Append(Age);
            return sb.ToString();
        }
    }
}
