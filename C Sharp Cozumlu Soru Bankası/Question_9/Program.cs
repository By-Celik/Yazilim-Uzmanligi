using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_9
{
    internal class Program
    {
#pragma warning disable IDE0060 // Remove unused parameter
        static void Main(string[] args)
#pragma warning restore IDE0060 // Remove unused parameter
        {
            Random random = new Random();
            Console.SetWindowSize(30, 20);
            Console.SetBufferSize(30, 20);
           

            for (int i = 0; i < 100; i++)
            {
                int satir = random.Next(0, 19);
                int sutun = random.Next(0, 29);
                Console.SetCursorPosition(sutun, satir);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("*");  
                System.Threading.Thread.Sleep(100);
            }
        }
    }
}
