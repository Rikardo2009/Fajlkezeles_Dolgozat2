using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sorDb = 0;
            using (StreamReader olvas = new StreamReader("gyumolcs.txt"))
            {
                while (!olvas.EndOfStream)
                {
                    olvas.ReadLine();
                    sorDb++;
                }
            }
            Console.WriteLine("Sorok száma: " + sorDb);
            Console.ReadKey();
        }
    }
}
