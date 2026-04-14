using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Qestion_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConsoleKeyInfo tus;
            Console.WriteLine("Bir tuşa basınız...");
            tus = Console.ReadKey(true);    
            Console.WriteLine($"Bastığınız tuş: {tus.Key.ToString()} "); //tus.Key.ToString()Tuşun adı"Enter" Key özelliği, basılan tuşun adını verir (örneğin, "A", "Enter", "Spacebar").
            Console.WriteLine($"Bastığınız tuş: {tus.KeyChar} " );//tus.KeyCharTuşun karakteri'\r' (görünmez). KeyChar özelliği, basılan tuşun karakterini verir (örneğin, 'A', '\r' (Enter tuşu için), ' ' (Spacebar için)).

        }
    }
}
