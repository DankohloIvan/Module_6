using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mosdule_6
{
    internal class Program
    {
        static void Main()
        {
            // 1

            Device[] devices =
            {
                new Kettle("Kettle", "Electric kettle 2200W"),
                new Microwave("Microwave", "Power 800W, 20L volume"),
                new Car("Car", "Sedan, 150 HP"),
                new Steamboat("Steamboat", "River steamboat, 5000 HP")
            };

            foreach (var d in devices)
            {
                d.Show();
                d.Desc();
                d.Sound();
                Console.WriteLine();
            }

            // 2

            Worker[] staff =
            {
                new President("Ivan Petrov"),
                new Security("Oleh Bondar"),
                new Manager("Sergiy Melnyk"),
                new Engineer("Andriy Kovalenko")
            };

            foreach (var w in staff)
            {
                w.Print();
            }
        }
    }
}
