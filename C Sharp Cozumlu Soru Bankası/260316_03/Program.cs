using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _260316_03
{
    internal class Program
    {
        static void Main(string[] args)

        {
            int a;
            Console.Write("1 Değer giriniz: ");
            a = Convert.ToInt32(Console.ReadLine());
            // a= int.Parse(Console.ReadLine());

            if (a == 0)
            {
                Console.WriteLine("Sıfır");
            }
            else if (a > 0)
            {
                Console.WriteLine("Pozitif");
            }
            else
            {
                Console.WriteLine("Negatif");

            }
        }
    }
}
