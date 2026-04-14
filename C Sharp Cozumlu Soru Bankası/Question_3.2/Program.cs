using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ESKİ: Tipi hem solda hem sağda açıkça belirtmek zorunluydu.
            List<Ogrenci> Ogrenciler = new List<Ogrenci>();

            // ESKİ: Verileri tek tek Add ile eklemek yaygındı (Collection Initializer öncesi/sırası).

            Ogrenci ogr1 = new Ogrenci();

            ogr1.Ad = "Ali";
            ogr1.Not = 85;
            Ogrenciler.Add(ogr1);
            Ogrenci ogr2 = new Ogrenci();
            ogr2.Ad = "Ayşe";
            ogr2.Not = 90;
            Ogrenciler.Add(ogr2);
            Ogrenci ogr3 = new Ogrenci();
            ogr3.Ad = "Mehmet";
            ogr3.Not = 78;
            Ogrenciler.Add(ogr3);

            var basariliOgrenciler = Ogrenciler.Where(o => o.Not >= 80).ToList();
            Console.WriteLine("Başarılı Öğrenciler:");
            foreach (var ogr in basariliOgrenciler)
            {
                Console.WriteLine($"{ogr.Ad} - Not: {ogr.Not}");




            }
        }
    }
}