using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double Değişkenler

            //double applePrice, orangePrice, tomatoPrice, potatoPrice;

            //applePrice = 14.85;
            //orangePrice = 20.95;
            //tomatoPrice = 6.88;
            //potatoPrice = 9.74;

            //Console.WriteLine("***** Fiyat Listesi *****");
            //Console.WriteLine("Elma: " + applePrice);
            //Console.WriteLine("Portakal: " + orangePrice);
            //Console.WriteLine("Domates: " + tomatoPrice);
            //Console.WriteLine("Patates: " + potatoPrice);

            //Console.WriteLine();

            //double appleGram, orangeGram, tomatoGram, potatoGram;

            //appleGram = 1.250;
            //orangeGram = 2.125;
            //tomatoGram = 3.565;
            //potatoGram = 0.755;

            //double appleTotal, orangeTotal, tomatoTotal, potatoTotal;

            //appleTotal = applePrice * appleGram;
            //orangeTotal = orangePrice * orangeGram;
            //tomatoTotal = tomatoPrice * orangeGram;
            //potatoTotal =potatoPrice * potatoGram;

            //Console.WriteLine("Toplam Elma Fiyatı: " + appleTotal);
            //Console.WriteLine("Toplam Portakaş Fiyatı: " + orangeTotal);
            //Console.WriteLine("Toplam Domates Fiyatı: " + tomatoTotal);
            //Console.WriteLine("Toplam Patates Fiyatı: " + potatoTotal);
            //Console.WriteLine();

            //double shoppingTotal = appleTotal + orangeTotal + tomatoTotal + potatoTotal;

            //Console.WriteLine("Toplam Alışveriş Tutarı: " + shoppingTotal);

            #endregion

            #region Char Değişkenler

            //char symbol;
            //symbol = 'a';

            //Console.WriteLine(symbol);

            #endregion

            #region Klavyeden String Veri Girişleri

            //Console.WriteLine("***** CHARP HAVA YOLLARI *****");
            //Console.WriteLine();

            //string passengerId, passengerName, passengerSurname;

            //Console.Write("Yolcu Id: ");
            //passengerId = Console.ReadLine();
            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();
            //Console.Write("Yolcu Soyadı: ");
            //passengerSurname = Console.ReadLine();
            //Console.WriteLine();

            //Console.WriteLine("*** Yolcu Bilgileri ***");
            //Console.WriteLine("Yolcu Id: " + passengerId);
            //Console.WriteLine("Yolcu Adı: " + passengerName);
            //Console.WriteLine("Yolcu Soyadı: " + passengerSurname);

            #endregion

            #region Klavyeden Tam Sayı Veri Girişleri ve Dönüşümler

            //int computerPrice, tablePrice, tvPrice;

            //Console.Write("Bilgisayar Fiyatı: ");
            //computerPrice = int.Parse(Console.ReadLine());

            //Console.Write("Masa Fiyatı: ");
            //tablePrice = int.Parse(Console.ReadLine());

            //Console.Write("Televizyon Fiyatı: ");
            //tvPrice = int.Parse(Console.ReadLine());

            //Console.WriteLine();

            //int computerCount, tableCount, tvCount;

            //Console.Write("Kaç adet bilgisayar: ");
            //computerCount = int.Parse(Console.ReadLine());

            //Console.Write("Kaç adet masa: ");
            //tableCount = int.Parse(Console.ReadLine());

            //Console.Write("Kaç adet televizyon: ");
            //tvCount = int.Parse(Console.ReadLine());

            //Console.WriteLine();

            //int computerTotal, tableTotal, tvTotal;

            //computerTotal = computerPrice * computerCount;
            //tableTotal = tablePrice * tableCount;
            //tvTotal = tvPrice * tvCount;

            //Console.WriteLine("Toplam Bilgisayar Fiyatı: " + computerTotal);
            //Console.WriteLine("Toplam Masa Fiyatı: " + tableTotal);
            //Console.WriteLine("Toplam Televizyon Fiyatı: " + tvTotal);

            //Console.WriteLine();

            //int shoppingTotal = computerTotal + tableTotal + tvTotal;

            //Console.WriteLine("Toplam alışveriş tutarı: " + shoppingTotal);

            #endregion

            #region Klavyeden Ondalıklı Veri Girişleri

            //double exam1, exam2, exam3, result;

            //Console.Write("1.Sınav Sonucu: ");
            //exam1 = double.Parse(Console.ReadLine());

            //Console.Write("2.Sınav Sonucu: ");
            //exam2 = double.Parse(Console.ReadLine());

            //Console.Write("3.Sınav Sonucu: ");
            //exam3 = double.Parse(Console.ReadLine());

            //result = (exam1 + exam2 + exam3) / 3 ;

            //Console.WriteLine();
            //Console.WriteLine("Sınav Ortalamanız: " + result);

            #endregion

            #region Klavyeden Karakter Girişleri

            //char gender;

            //Console.Write("Cinsiyetinizi giriniz: ");
            //gender = char.Parse(Console.ReadLine());

            //Console.WriteLine("Cinsiyetiniz: " + gender);

            #endregion

            Console.ReadLine(); 
        }
    }
}
