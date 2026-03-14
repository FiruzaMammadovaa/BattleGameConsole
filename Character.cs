using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleGameConsole
{
    internal class Character
    {
        public Character(string name,int health)
        {
            Name= name;
            Health= health;
        }

        public Character()
        {
            
        }


        public string Name { get; set; }
        public int Health { get; set; }


        public virtual void ShowInfo()
        {
            Console.WriteLine($"Name: {Name} Current HP:{Health}");
        }
        public void TakeDamage(int damage)

        {
            Health -= damage;

            if (Health < 0)
            {
                Health = 0;
            }
            Console.WriteLine($"{Name} got {damage}damage. Current HP:{Health}");
        }
    }
}
