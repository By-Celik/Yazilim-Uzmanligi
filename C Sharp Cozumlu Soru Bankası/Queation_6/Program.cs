using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queation_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int tus;
            Console.WriteLine("Bir tuşa basınız:");
            tus = Console.Read();
            Console.WriteLine($"Basılan tuşun ASCII değeri: {tus} ");
        }
    }
}
