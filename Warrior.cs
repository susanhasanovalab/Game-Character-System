using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    public class Warrior : Character
   
        {
            public Warrior(string name, int health, int mana, int level)
                : base(name, health, mana, level)
            {
            }

            public override void Attack(Character target)
            {
                if (Health == 0)
                {
                    Console.WriteLine($"{Name} ölüdür və attack edə bilməz.");
                    return;
                }

                int damage = 30;
                target.Health -= damage;

                Console.WriteLine($"{Name} qılıncla vurdu! {damage} damage verdi.");
            }
        }
    }

