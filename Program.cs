using ConsoleApp14;
using System;

class Program
{
    static void Main(string[] args)
    {
        Warrior warrior = new Warrior("Thor", 100, 50, 5);
        Mage mage = new Mage("Merlin", 80, 100, 6);
        Archer archer = new Archer("Legolas", 90, 60, 4);
        Skill fireball = new Fireball();
        Skill heal = new Heal();
        Skill powerStrike = new PowerStrike();

        Console.WriteLine(" Attack hissəsi ");

        warrior.Attack(mage);
        mage.Attack(warrior);
        archer.Attack(warrior);

        Console.WriteLine();

        Console.WriteLine(" Skill hissəsi ");

        fireball.UseSkill(mage, warrior);
        heal.UseSkill(mage, mage);
        powerStrike.UseSkill(warrior, archer);

        Console.WriteLine();

        Console.WriteLine(" Final nəticə");

        Console.WriteLine($"{warrior.Name} Health: {warrior.Health}");
        Console.WriteLine($"{mage.Name} Health: {mage.Health}");
        Console.WriteLine($"{archer.Name} Health: {archer.Health}");

        Console.ReadLine();
    }
}