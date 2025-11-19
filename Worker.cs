using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mosdule_6
{
    abstract class Worker
    {
        public string Name;

        public Worker(string name)
        {
            Name = name;
        }

        public abstract void Print();
    }

    class President : Worker
    {
        public President(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"President: {Name} — the head of the company.");
        }
    }

    class Security : Worker
    {
        public Security(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"Security: {Name} — responsible for protection and safety.");
        }
    }

    class Manager : Worker
    {
        public Manager(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"Manager: {Name} — manages the department.");
        }
    }

    class Engineer : Worker
    {
        public Engineer(string name) : base(name) { }

        public override void Print()
        {
            Console.WriteLine($"Engineer: {Name} — solves technical tasks.");
        }
    }
}
