using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    public class Fireball : Skill
   
        {
            public Fireball() : base("Fireball")
            {
            }

            public override void UseSkill(Character user, Character target)
            {
                target.Health -= 40;
                user.Mana -= 30;

                Console.WriteLine($"{user.Name} Fireball istifadə etdi!");
            }
        }
    }

