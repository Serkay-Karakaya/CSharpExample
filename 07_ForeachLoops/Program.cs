using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _07_ForeachLoops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Foreach Döngüsü

            //string[] cities = { "İzmir", "Ankara", "İstanbul" };

            //foreach (string city in cities) 
            //{
            //    Console.WriteLine(city);
            //}

            //int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };

            //foreach (int i in numbers) 
            //{
            //    if(i % 2 == 0) 
            //    { 
            //        Console.WriteLine(i);
            //    }
            //}

            //int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };
            //int total = 0;

            //foreach (int i in numbers)
            //{
            //    total += i;
            //}
            //Console.WriteLine(total);

            //List<int> numbers = new List<int>() {1,2,3,4,5 };

            //foreach (int i in numbers) 
            //{
            //    Console.WriteLine(i);
            //}

            //string word = "MERHABA";

            //foreach (char i in word) 
            //{
            //    Console.WriteLine(i);
            //}




            #endregion

            #region Örnek Sınav Sistemi Uygulaması

            //Console.Write("****** Sınav Uygulaması *****");
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine();

            ////Sınıftaki öğrenci sayısını kullanıcadan alma
            //Console.Write("Toplam Öğrenci sayısını giriniz: ");
            //int studentCount = int.Parse(Console.ReadLine());
            //Console.WriteLine();

            ////Öğrenci isimlerini ve not ort saklıcak diziler
            //string[] studentNames = new string[studentCount];
            //double[] studentExamAvg = new double[studentCount];

            //for (int i = 0; i < studentCount; i++) 
            //{
            //    Console.Write((i + 1) + ". Öğrencinin ismini giriniz: ");
            //    studentNames[i] = Console.ReadLine();

            //    double totalExamResult = 0;

            //    //her öğrencinin3 sınav not girişi
            //    for (int j = 0; j < 3; j++)
            //    {
            //        Console.Write(studentNames[i] + " isimli öğrencinin " + (j + 1) + ". sınav notunu  giriniz: ");
            //        double value = double.Parse(Console.ReadLine());
            //        totalExamResult += value; // notları topluyoruz
            //    }

            //    studentExamAvg[i] = totalExamResult / 3;
            //}

            ////Sınav ortalamaları
            //for (int i = 0; i < studentCount; i++)
            //{
            //    Console.WriteLine(studentNames[i] + " adlı öğrencinin ortlaması: " + studentExamAvg[i]);

            //    //öğrenicilerin geçip kalma durumları
            //    if (studentExamAvg[i] >= 50)
            //    {
            //        Console.WriteLine(studentNames[i] + " adlı öğrenci dersi geçti");
            //    }
            //    else
            //    {
            //        Console.WriteLine(studentNames[i] + " adlı öğrenci dersten kaldı");
            //    }
            //}

            #endregion

            Console.Read();
        }
    }
}
