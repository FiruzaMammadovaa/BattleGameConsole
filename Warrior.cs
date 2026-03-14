using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleGameConsole
{
    internal class Warrior:Character,IAttack
    {
        public Warrior(string name, int health) : base(name, health)
        {
        }
        public Warrior()
        {
            
        }


        public override void ShowInfo()
        {
            Console.WriteLine("This is Warrior Info");
            Console.WriteLine($"Warrior:{Name}");
            Console.WriteLine($"CurrentHealthy: {Health} HP");
        }

        public void Attack(Character Enemy)
        {
            Console.WriteLine($"{Name} Attacked {Enemy.Name} with sword");
            Enemy.TakeDamage(50);
        }
    }
}
