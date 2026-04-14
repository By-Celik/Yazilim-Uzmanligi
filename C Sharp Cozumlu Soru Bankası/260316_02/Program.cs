using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _260316_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            Console.WriteLine("Sizden 2 sayı talep edilecektir!");
            Console.Write("1. sayıyı giriniz: ");
            a = int.Parse(Console.ReadLine());
            Console.Write("2. sayıyı giriniz: ");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine($"Toplam değer: {a + b}");
            Console.ReadKey();
        }
    }
}
