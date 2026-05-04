using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    public class Character

    {
        private string name;
        private int health;
        private int mana;
        private int level;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Health
        {
            get { return health; }
            set
            {
                if (value < 0)
                {
                    health = 0;
                }
                else
                {
                    health = value;
                }
            }
        }

        public int Mana
        {
            get { return mana; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Mana mənfi ola bilməz!");
                }
                else
                {
                    mana = value;
                }
            }
        }

        public int Level
        {
            get { return level; }
            set { level = value; }
        }

        public Character(string name, int health, int mana, int level)
        {
            Name = name;
            Health = health;
            Mana = mana;
            Level = level;
        }

        public virtual void Attack(Character target)
        {
            Console.WriteLine($"{Name} attacks!");
        }
    }
}

