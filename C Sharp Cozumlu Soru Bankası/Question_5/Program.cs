using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int degiskenA, degiskenB, degiskenC, degiskenD, degiskenE,sonuc;

            degiskenA = 0;degiskenB = 0;degiskenC = 0;degiskenD = 0;degiskenE = 0;sonuc = 0;
            Console.WriteLine("5 adet sayı girmeniz gerekecek.");
            Console.WriteLine("Lütfen 1. değeri giriniz:");
            degiskenA = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Lütfen 2. değeri giriniz:");
            degiskenB = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Lütfen 3. değeri giriniz:");
            degiskenC = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Lütfen 4. değeri giriniz:");
            degiskenD = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Lütfen 5. değeri giriniz:");
            degiskenE = Convert.ToInt32(Console.ReadLine());


            sonuc = ((degiskenA + degiskenB + degiskenC + degiskenD + degiskenE)/5);

            Console.WriteLine(sonuc);
            Console.WriteLine($"Çözüm=({degiskenA}+{degiskenB}+{degiskenC}+{degiskenD}+{degiskenE})/5={sonuc}");
        }
    }
}
