using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleGameConsole
{
    internal class Mage:Character,IAttack
    {
      public  void Attack(Character Enemy)
        {
            Console.WriteLine($"{Name}Attacked {Enemy.Name} with Magic power");
            Enemy.TakeDamage(60);
        }
        public override void ShowInfo()
        {
            Console.WriteLine("This is Mage Info");
            Console.WriteLine($"MageName:{Name}");
            Console.WriteLine($"Current Health: {Health} HP");
        }
        public Mage(string name, int health) : base(name, health)
        {
        }
        public Mage()
        {
            
        }
        



    }
}
