using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    public class PowerStrike: Skill
   
        {
            public PowerStrike() : base("PowerStrike")
            {
            }

            public override void UseSkill(Character user, Character target)
            {
                target.Health -= 50;

                Console.WriteLine($"{user.Name} Power Strike istifadə etdi!");
            }
        }
    }

