using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    
        public abstract class Skill
        {
            public string SkillName { get; set; }

            public Skill(string skillName)
            {
                SkillName = skillName;
            }

            public abstract void UseSkill(Character user, Character target);
        }
    }

