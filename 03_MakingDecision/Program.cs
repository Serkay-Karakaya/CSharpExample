using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_MakingDecision
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region If Else

            //Console.Write("Şifre giriniz: ");
            //string password = Console.ReadLine();

            //if(password == "seko")
            //{
            //    Console.WriteLine("Şifre Doğru");
            //}
            //else
            //{
            //    Console.WriteLine("Şifre yanlış");
            //}

            //int exam1, exam2, exam3, result;;

            //Console.Write("1.Sınav sonucu: ");
            //exam1 = int.Parse(Console.ReadLine());

            //Console.Write("2.Sınav sonucu: ");
            //exam2 = int.Parse(Console.ReadLine());

            //Console.Write("3.Sınav sonucu: ");
            //exam3 = int.Parse(Console.ReadLine());

            //result = (exam1 + exam2 + exam3) / 3;

            //Console.WriteLine();
            //Console.WriteLine("Sınav Ortalaması: " + result);

            //if (result > 0 & result <= 50)
            //{
            //    Console.WriteLine("Kaldı");
            //}
            //else if (result > 50 & result <= 100)
            //{
            //    Console.WriteLine("Geçti");
            //}
            //else
            //{
            //    Console.WriteLine("Geçerli sayı giriniz");
            //}

            #endregion

            #region Mod İşlemleri

            //int number1, number2, result;

            //Console.Write("1.Sayıyı giriniz: ");
            //number1 = int.Parse(Console.ReadLine());

            //Console.Write("2.Sayıyı giriniz: ");
            //number2 = int.Parse(Console.ReadLine());

            //Console.WriteLine();

            //result = number1 % number2;
            //Console.WriteLine("1.Sayının 2.Sayıdan bölümünden kalan değer: " + result );

            //int number;

            //Console.Write("Sayı Giriniz: ");
            //number = int.Parse(Console.ReadLine());

            //if (number % 2 == 0)
            //{
            //    Console.WriteLine("Çift sayı");
            //}
            //else
            //{
            //    Console.WriteLine("Tek sayı");
            //}
            #endregion

            #region Char İşlemleri
            //char team;
            //Console.Write("Tuttuğunuz takımın baş harfini giriniz: ");
            //team = char.Parse(Console.ReadLine());

            //if (team == 'f' | team == 'F')
            //{
            //    Console.WriteLine("Fenerbahçe");
            //}
            //else if (team == 'g' | team == 'G')
            //{
            //    Console.WriteLine("Galatasaray");
            //}
            //else if (team == 'b' | team=='B')
            //{
            //    Console.WriteLine("Beşiktaş");
            //}
            //else if ( team == 't' | team == 'T')
            //{
            //    Console.WriteLine("Trabzonspor");
            //}
            #endregion

            #region Örnek Uygulama

            //Console.WriteLine("***** E-Ticaret Sitesi *****");
            //Console.WriteLine();
            //Console.WriteLine("1-Elektronik");
            //Console.WriteLine("2-Mobilya");
            //Console.WriteLine("3-Kırtasiye");
            //Console.WriteLine();

            //Console.Write("Seçiniz: ");
            //int number = int.Parse(Console.ReadLine());
            //Console.WriteLine();

            //if (number == 1)
            //{
            //    Console.WriteLine("*** Elektronik ***");
            //    Console.WriteLine();
            //    Console.WriteLine("1-Televizyon");
            //    Console.WriteLine("2-Bilgisayar");
            //    Console.WriteLine("3-Telefon");
            //    Console.WriteLine();
            //    Console.Write("Seçiniz: ");

            //    number = int.Parse(Console.ReadLine());
            //    Console.WriteLine();

            //    if (number == 1) 
            //    {
            //        Console.WriteLine("* Televizyon *");
            //        Console.WriteLine();
            //        Console.WriteLine("1-LG");
            //        Console.WriteLine("2-Samsung");
            //        Console.WriteLine("3-Arçelik");
            //    }
            //    if (number == 2)
            //    {
            //        Console.WriteLine("* Bilgisayar *");
            //        Console.WriteLine();
            //        Console.WriteLine("1-Acer");
            //        Console.WriteLine("2-Samsung");
            //        Console.WriteLine("3-Asus");
            //    }
            //    if (number == 3)
            //    {
            //        Console.WriteLine("* Telefon *");
            //        Console.WriteLine();
            //        Console.WriteLine("1-İphone");
            //        Console.WriteLine("2-Samsung");
            //        Console.WriteLine("3-Xiaomi");
            //    }
            //}


            #endregion

            #region Switch Case 

            //Console.Write("Kaçıncı ay: ");
            //int monthNumber = int.Parse(Console.ReadLine());

            //switch (monthNumber)
            //{
            //    case 1: Console.WriteLine("Ocak"); break;
            //    case 2: Console.WriteLine("Şubat"); break;
            //    case 3: Console.WriteLine("Mart"); break;
            //    case 4: Console.WriteLine("Nisan"); break;
            //    case 5: Console.WriteLine("Mayıs"); break;
            //    case 6: Console.WriteLine("Haziran"); break;
            //    case 7: Console.WriteLine("Temmuz"); break;
            //    case 8: Console.WriteLine("Ağustos"); break;
            //    case 9: Console.WriteLine("Eylül"); break;
            //    case 10: Console.WriteLine("Ekim"); break;
            //    case 11: Console.WriteLine("Kasım"); break;
            //    case 12: Console.WriteLine("Aralık"); break;
            //        default: Console.WriteLine("Hatalı veri girişi"); break;
            //}

            #endregion

            #region Switch Case Hesap Makinesi

            //int result; 

            //Console.Write("1.Sayıyı Giriniz: ");
            //int number1 = int.Parse(Console.ReadLine());

            //Console.Write("2.Sayıyı Giriniz: ");
            //int number2 = int.Parse(Console.ReadLine());

            //Console.Write("İşlem işaretini giriniz: ");
            //char symbol = char.Parse(Console.ReadLine());

            //switch (symbol) 
            //{
            //    case '+':
            //        result = number1 + number2;
            //        Console.WriteLine("Toplama Sonucu: " + result); break;
            //    case '-':
            //        result = number1 - number2;
            //        Console.WriteLine("Çıkarma Sonucu: " + result); break;
            //    case '*':
            //        result = number1 * number2;
            //        Console.WriteLine("Carpma Sonucu: " + result); break;
            //    case '/':
            //        result = number1 / number2;
            //        Console.WriteLine("Bölme Sonucu: " + result); break;

            //    default: Console.WriteLine("Hatalı Giriş yaptınız."); break;

            //}

            #endregion

            Console.ReadLine();
        }
    }
}
