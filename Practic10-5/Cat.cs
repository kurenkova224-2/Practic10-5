using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Practic10_5
{
    internal class Cat : Animal // инструкция
    {
        private int lives; //характеристика
        public int Lives // свойство
        {
            get { return lives; }
            set
            {
                if (value >= 1 && value <= 9)
                    lives = value; ;
            }
        }
        public Cat(string name, int lives) : base(name) // конструкторы
        {
            this.lives = lives;
        }
        public Cat(string name) : this(name, 5) { }
        public void Meow() // метод
        {
            if (lives > 1)
            {
                lives--;
            }
            Console.WriteLine($"{Name} мяукнул, осталось жизней: {lives}");
        }
    }
}
