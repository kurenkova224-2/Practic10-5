using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic10_5
{
    internal class Animal // инструкция 
    {
        private string name; // характеристика
        public string Name // свойство
        {
            get { return name; }
            set { name = value; }
        }

        public Animal(string name) { this.name = name; } //конструктор
        public void Speak() //метод
        {
            Console.WriteLine($"{name} издает звук.");
        }

    }
}
