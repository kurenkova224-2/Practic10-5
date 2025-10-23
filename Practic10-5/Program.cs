using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic10_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cat cat = new Cat("Черныш", 9);
            Cat cat1 = new Cat("Граф");
            cat.Speak();
            cat.Meow();
            cat1.Speak();
            cat1.Meow();
        }
    }
}
