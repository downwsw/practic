using System;
using System.Text;

namespace Practic
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Human[] humans = new Human[]
            {
                new Builder("Ivan", 30, "Foreman"),
                new Sailor("Petro", 25, "Captain"),
                new Pilot("Oleg", 40, 150)
            };

            foreach (var human in humans)
            {
                Console.WriteLine(human.ToString());
                human.DoWork();
                Console.WriteLine();
            }
        }
    }
}
