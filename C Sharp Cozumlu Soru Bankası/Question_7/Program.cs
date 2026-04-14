using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //bacground color ve foreground color metodları kullanarak ekrana renkli yazı yazdıran bir program yazınız.
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Bu yazı kırmızı arka plan ve sarı renkte yazılmıştır.");

            Console.ReadKey();
        }
    }
}
