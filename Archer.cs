using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    public class Archer : Character
    
        {
            public Archer(string name, int health, int mana, int level)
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

                int damage = 20;
                target.Health -= damage;

                Console.WriteLine($"{Name} ox atdı! {damage} damage verdi.");
            }
        }
    }

