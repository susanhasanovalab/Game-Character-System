using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    public class Heal : Skill
   
        {
            public Heal() : base("Heal")
            {
            }

            public override void UseSkill(Character user, Character target)
            {
                target.Health += 30;

                Console.WriteLine($"{target.Name} heal olundu!");
            }
        }
    }

