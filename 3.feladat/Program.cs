using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _3.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> szamok = new List<int>();
            using (StreamReader olvas = new StreamReader("szamok.txt"))
            {
                while (!olvas.EndOfStream)
                {
                    string sor = olvas.ReadLine();
                    szamok.Add(int.Parse(sor));
                }
            }

            Console.WriteLine("A fájl tartalma egysorban:");
            Console.WriteLine(string.Join(" ", szamok));


            Console.WriteLine($"\nA számok átlaga: \n{szamok.Average()}");


            Console.WriteLine("\nPáros számok: ");
            foreach (var item in szamok)
            {
                if (item % 2 == 0)
                {
                    Console.Write($"{item} ");
                }
            }



            Console.WriteLine("\n\nPáratlan számok: ");
            foreach (var item in szamok)
            {
                if (item % 2 == 1)
                {
                    Console.Write($"{item} ");
                }
            }


            Console.WriteLine($"\n\nA számok összege: {szamok.Sum()}");


            Console.WriteLine("\nPozitív számok: ");
            foreach (var item in szamok)
            {
                if (item >= 0)
                {
                    Console.Write($"{item} ");
                }
            }

            Console.WriteLine("\n\nNegatív számok: ");
            foreach (var item in szamok)
            {
                if (item < 0)
                {
                    Console.Write($"{item} ");
                }
            }

            using (StreamWriter iro = new StreamWriter("darab.txt"))
            {
                iro.WriteLine($"A számok mennyisége: {szamok.Count()}");
            }

            Console.ReadKey();
        }
    }
}
