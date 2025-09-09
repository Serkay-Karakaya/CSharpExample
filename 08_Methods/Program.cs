using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Void Metotlar

            //geriye değer döndürmeyen metodlar
            //void CustomerList()
            //{
            //    Console.WriteLine("Serkay Karakaya");
            //    Console.WriteLine("Berkay Karakaya");
            //}

            //CustomerList();

            //void Sum()
            //{
            //    int x = 1;
            //    int y = 2;
            //    int z = x + y;
            //    Console.WriteLine(z);
            //}

            //Sum();

            #endregion

            #region Geriye Değer Döndürmeyen String Parametreli Metotlat

            //void WriteMethod(string customerName)
            //{
            //    Console.WriteLine(customerName);
            //}

            //WriteMethod("Seko");

            //void CustomerCard(string name, string surname)
            //{
            //    Console.WriteLine("Müşteri: " + name + " " + surname);
            //}

            //CustomerCard("Serkay", "Karakaya");
            //CustomerCard("Berkay", "Karakaya");

            #endregion

            #region Geriye Değer Döndürmeyen int Parametreli Metotlat

            //void Sum(int number1, int number2,int number3) 
            //{
            //    int result = number1 + number2 + number3;
            //    Console.WriteLine(result);
            //}

            //Sum(3, 4, 5);

            #endregion

            #region Geriye Değer Döndüren Metotlar

            //string StudentCard()
            //{
            //    string name = "Serkay";
            //    string surname = "Karakaya";

            //    return name + " " + surname;
            //}

            //Console.WriteLine(StudentCard());

            #endregion

            #region Geriye Değer Döndüren String Parametreli Metotlar

            //string CountryCard(string countryName, string capital) 
            //{
            //    string cardInfo = countryName + " - " + capital;
            //    return cardInfo;
            //}

            //Console.Write("ülke adını giriniz: ");
            //string x = Console.ReadLine();

            //Console.Write("başkent giriniz: ");
            //string y = Console.ReadLine();

            //Console.WriteLine(CountryCard(x, y));

            #endregion

            #region Geriye Değer Döndüren int Parametreli Metotlar

            //int Sum(int number1,int number2) 
            //{
            //   int result = number1 + number2;
            //    return result;
            //}

            //Console.WriteLine(Sum(30,70));

            #endregion

            #region Örnek Uygulama

            //string ExamResult(string student, int exam1, int  exam2,int exam3) 
            //{
            //    int result = (exam1 + exam2 + exam3) / 3;
            //    if (result >= 50)
            //    {
            //        return student + " isimli öğrenci geçti " + "Ortalama: " + result;
            //    }
            //    else
            //    {
            //        return student + " isimli öğrenci kaldı " + "Ortalama: " + result;
            //    }
            //}

            //Console.WriteLine(ExamResult("seko",30,50,70));
            //Console.WriteLine(ExamResult("beko",60,90,70));

            #endregion

            Console.Read();
        }
    }
}
