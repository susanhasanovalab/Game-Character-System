using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    public class Mage : Character
    
        {
            public Mage(string name, int health, int mana, int level)
                : base(name, health, mana, level)
            {
            }

            public override void Attack(Character target)
            {
                if (Health == 0)
                {
                    Console.WriteLine($"{Name} ölüdür.");
                    return;
                }

                if (Mana >= 20)
                {
                    Mana -= 20;
                    target.Health -= 25;

                    Console.WriteLine($"{Name} magic attack etdi!");
                }
                else
                {
                    Console.WriteLine($"{Name} kifayət qədər mana yoxdur.");
                }
            }
        }
    }
