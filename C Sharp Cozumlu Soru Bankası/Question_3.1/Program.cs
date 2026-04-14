using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question_3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            const int tamBiletFiyati=100, indirimliBiletFiyati=80;
            int tamBiletAdedi, indirimliBiletAdedi;
            Console.WriteLine("*****Bilet Sipariş Ekranı*****");

            Console.WriteLine("Tam bilet adedini giriniz: ");
            tamBiletAdedi = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("İndirimli bilet adedini giriniz: ");
            indirimliBiletAdedi = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Tam bilet adedini: {(tamBiletAdedi)}Adet Tam bilet birim Fiyati:{(tamBiletFiyati)}TL Tam bilet toplam Fiyati: {(tamBiletAdedi * tamBiletFiyati)}TL");
            Console.WriteLine($"İndirimli bilet adedini: {(indirimliBiletAdedi)}Adet İndirimli bilet birim Fiyati:{(indirimliBiletFiyati)}TL İndirimli bilet toplam Fiyati: {(indirimliBiletAdedi * indirimliBiletFiyati)}TL");
            Console.WriteLine($"Genel Toplam Tutar: {(tamBiletAdedi * tamBiletFiyati + indirimliBiletAdedi * indirimliBiletFiyati)}Tl");
        }
    }
}
