using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mosdule_6
{
    using System;

    class Device
    {
        protected string Name;
        protected string Description;

        public Device(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public virtual void Sound() { }

        public virtual void Show()
        {
            Console.WriteLine("Device: " + Name);
        }

        public virtual void Desc()
        {
            Console.WriteLine("Description: " + Description);
        }
    }

    class Kettle : Device
    {
        public Kettle(string name, string description) : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine("Kettle sound: Shhhhhh...");
        }
    }

    class Microwave : Device
    {
        public Microwave(string name, string description) : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine("Microwave sound: Beep-beep!");
        }
    }

    class Car : Device
    {
        public Car(string name, string description) : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine("Car sound: Vroom-vroom!");
        }
    }

    class Steamboat : Device
    {
        public Steamboat(string name, string description) : base(name, description) { }

        public override void Sound()
        {
            Console.WriteLine("Steamboat sound: Tuuuuuuuu!");
        }
    }
}
