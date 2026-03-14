using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleGameConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Characters");

           Warrior warr1 = new Warrior("Hunter",100);
           warr1.ShowInfo();
           
            Mage mage1= new Mage("Lunox",100);
            mage1.ShowInfo();

            Console.WriteLine("========================");


            Console.WriteLine("FightMode");
            Console.WriteLine();
            ////////////// fight
            ///
            warr1.Attack(mage1);
            mage1.Attack(warr1);

            warr1.ShowInfo();
            mage1.ShowInfo();




            Console.ReadKey();

        }



         
    }
}
