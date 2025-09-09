using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace _06_Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Temel Dizi Örnekleri

            //Değişken türü [] Dizi adı = new Değişken türü [Elemen sayısı]

            //string[] colors = new string[4];
            //colors[0] = "mavi";
            //colors[1] = "sarı";
            //colors[2] = "beyaz";
            //colors[3] = "siyah";

            //Console.WriteLine(colors[0]);

            //string[] city = new string[3];
            //city[0] = "İzmir";
            //city[1] = "İstanbul";
            //city[2] = "Ankara";

            //Console.WriteLine(city[2]);

            //int[] numbers = new int[10]; 
            //numbers[0] = 10;
            //numbers[5] = 20;
            //numbers[7] = 30;
            //numbers[10] = 40;

            //Console.WriteLine(numbers[8]); // default 0 geliyor

            //string[] cities = { "İzmir", "Ankara", "İstanbul" };

            //Console.WriteLine(cities[1]);

            #endregion

            #region Dizideki tüm elemanları listeleme

            //string[] colors = { "Sarı", "Beyaz", "Mavi", "Siyah" };

            //for (int i = 0; i < colors.Length; i++) 
            //{ 
            //    Console.WriteLine(colors[i]);
            //}

            //int[] numbers = { 151, 234, 354, 454, 566, 675, 732, 8235 };

            //for (int i = 0; i < numbers.Length; i++) 
            //{
            //    if (numbers[i] % 3 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}

            //char[] symbols = { '*', '-', '+' };

            //for (int i = 0; i < symbols.Length; i++)
            //{
            //    Console.WriteLine(symbols[i]);
            //}





            #endregion

            #region Dizi Alıştımaları

            //int[] numbers = { 243, 456, 79, 234, 576, 678, 789, 980, 23 };

            //int maxnumber = numbers[0];

            //int minnumber = numbers[0];

            //for (int i = 0; i < numbers.Length; i++) 
            //{
            //    if (numbers[i] > maxnumber)
            //    {
            //        maxnumber = numbers[i];
            //    }               
            //}

            //Console.WriteLine(maxnumber);

            //for (int j = 0; j < numbers.Length; j++) 
            //{
            //    if ((numbers[j] < minnumber)) 
            //    {
            //        minnumber = numbers[j];
            //    }
            //}

            //Console.WriteLine(minnumber);



            #endregion

            #region Dizi Metotları 

            //int[] numbers = { 3487, 7223, 3454, 234, 345, 3453, 7675, 665, 9655 };

            //Array.Sort(numbers); //Kücükden büyüğe sıralıyor
            //Array.Reverse(numbers); //diziyi tam tersten yazar,,
            //Array.IndexOf(numbers, 234); //234 kacıncı indexde odluğunu verir
            //numbers.Max(); //dizinin en büyük elemanını bulur
            //numbers.Min(); //dizinin en küçük elemanını bulur
            #endregion

            #region Kullanıcıdan Değer Alma

            //string[] cities = new string[3];

            //for (int i = 0; i < cities.Length; i++) 
            //{
            //    Console.Write((i+1) + ". şehri girin: ");
            //    cities[i] = Console.ReadLine();
            //}

            //Console.WriteLine();

            //for (int i = 0; i < cities.Length; i++) 
            //{
            //    Console.WriteLine(cities[i]);           
            //}

            //int[] number = {10,20,30};
            //int sum = 0;

            //for (int i = 0; i < number.Length; i++) 
            //{
            //    sum += number[i]; //dizinin toplamı
            //}
            //Console.WriteLine(sum);

            //int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            //for (int i = 0; i < numbers.Length; i++) 
            //{
            //    if (numbers[i] % 2 == 0)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }
            //}

            //Console.WriteLine("-----------------");

            //for (int i = 0; i < numbers.Length; i++) 
            //{ 
            //    if (numbers[i] % 2 != 0) 
            //    { 
            //        Console.WriteLine(numbers[i]);
            //    }
            //}

            #endregion

            Console.Read();
        }
    }
}
