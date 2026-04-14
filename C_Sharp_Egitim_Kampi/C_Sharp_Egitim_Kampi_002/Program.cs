using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Sharp_Egitim_Kampi_002
{
    internal class Program
    {
#pragma warning disable IDE0060 // Remove unused parameter
        static void Main(string[] args)
#pragma warning restore IDE0060 // Remove unused parameter
        {
            #region degiskenler devam ediyor
            /* Değişken tipleri devam ediyor
            String ifadeler-- "string" anahtar kelimesi ile tanımlanır.- Metinleri tutar.
            İnteger ifadeler-- "int" anahtar kelimesi ile tanımlanır.- Tamsayıları tutar.
            Boolean ifadeler-- "bool" anahtar kelimesi ile tanımlanır.- Doğru veya yanlış değerleri tutar.(true or fols and doğru ve yanlış)
            Character ifadeler-- "char" anahtar kelimesi ile tanımlanır.- Tek karakterleri tutar. ('A', 'B', '1', '?', 'a', 'b')
            Double ifadeler-- "double" anahtar kelimesi ile tanımlanır.- Ondalıklı sayıları tutar. (virgüllü sayılar) (3.14, 0.5, -2.7)
            Decimal ifadeler-- "decimal" anahtar kelimesi ile tanımlanır.- Yüksek hassasiyetli ondalıklı sayıları tutar. (para birimleri için kullanılır) (19.99m, 0.01m) 
            Float ifadeler-- "float" anahtar kelimesi ile tanımlanır.- Ondalıklı sayıları tutar. (3.14f, 0.5f, -2.7f)(daha az hassasiyetli)(sonuna f eklenir)(virgüllü sayılar)
            Byte ifadeler-- "byte" anahtar kelimesi ile tanımlanır.- 0 ile 255 arasında değerleri tutar. (0-255)(8 bit)(pozitif tamsayılar)(0 dahil 255 dahil)(örneğin: resim dosyalarında renk değerleri için kullanılır)
            Short ifadeler-- "short" anahtar kelimesi ile tanımlanır.- -32,768 ile 32,767 arasında değerleri tutar. (16 bit)(örneğin: küçük aralıkta sayılar için kullanılır)(-32,768 dahil 32,767 dahil)(pozitif ve negatif tamsayılar)(örneğin: yaş, sıcaklık gibi değerler için kullanılır)
            Long ifadeler-- "long" anahtar kelimesi ile tanımlanır.- Çok büyük tamsayıları tutar. (-9,223,372,036,854,775,808 ile 9,223,372,036,854,775,807 arasında)(64 bit)(pozitif ve negatif tamsayılar)(örneğin: dünya nüfusu gibi çok büyük sayılar için kullanılır)(-9,223,372,036,854,775,808 dahil 9,223,372,036,854,775,807 dahil)(sonuna L eklenir)(örneğin: dosya boyutları için kullanılır)    
            Var ifadeler-- "var" anahtar kelimesi ile tanımlanır.- Derleyici tarafından otomatik olarak türü belirlenen değişkenlerdir. (örneğin: var sayi = 10; burada sayi değişkeni int türünde olur)(tür çıkarımı yapar)(değişkenin türü atanan değere göre belirlenir)(örneğin: var metin = "Merhaba"; burada metin değişkeni string türünde olur)(örneğin: var ondalikliSayi = 3.14; burada ondalikliSayi değişkeni double türünde olur)
             */

            #endregion
            #region donuble degisken ornegi

            double sayı1= 10.5;
            Console.WriteLine("Double Değişken Değeri: " + sayı1);


            #endregion

            Console.Read();
        }
    }
}
