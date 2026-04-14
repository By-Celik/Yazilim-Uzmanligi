using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace _260316_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine("Sayı: " + i);
            }
            //```

            //**Çıktı:**
            //```
            //Sayı: 1
            //Sayı: 2
            //Sayı: 3
            //Sayı: 4
            //Sayı: 5
            //```

            //**Yapısı:**
            //```
            //for (başlangıç; koşul; artış)
            //       ↓            ↓       ↓
            //    int i = 1      i <= 5    i++
            int c = 1;

            while (c<= 5)
            {
                Console.WriteLine("Sayı: " + c);
                c++;
            }


            int o = 1;

            do
            {
                Console.WriteLine("Sayı: " + o);
                o++;
            } while (o <= 5);



            int sonuc=0;
            for (int i = 1; i <= 10; i++)
            {
               sonuc += i;
                if (i==10)
                {
                 Console.WriteLine($"sonuç: {sonuc} ");
                }
              
            }
            Console.WriteLine("ayraç");

            int d = 1;
            int toplam = 0;

            while (d <= 10)
            {
           toplam += d;
                
                if(d==10)
                {
                Console.WriteLine($"Toplam: {toplam} ");

                }
           
                d++;
            }
            Console.WriteLine($"Toplam: {toplam} ");


            //Görev
            //Kullanıcıdan sayı girmesini isteyen bir program yaz:
            //Kullanıcı negatif bir sayı girene kadar sayı almaya devam etsin
            //Her girilen sayıyı toplama ekle
            //Negatif sayı girildiğinde toplamı ekrana yazdır ve program bitsin

            int x = 0;
            int yeniToplam = 0;
            do
            {
                x= Convert.ToInt32(Console.ReadLine());
               yeniToplam += x;
                x++;
            } while (0 <= x);
              Console.WriteLine("Sayı: " + x);
        }
    }
}
