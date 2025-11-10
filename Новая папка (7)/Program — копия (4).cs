using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace _5
{
    public class Player
    {
        public virtual void Attack()
        {
            Console.WriteLine("Атакую.");
        }
    }
    public class Warrior : Player {
        public override void Attack() { Console.WriteLine("Рублю мечом."); }
    }
    public class Archer : Player {
        public override void Attack() { Console.WriteLine("Стреляю из лука."); }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Player[] team = { new Warrior(), new Archer(), new Player() };
            foreach (var p in team) p.Attack();

        }
    }
}
