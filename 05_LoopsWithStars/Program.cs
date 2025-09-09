using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_LoopsWithStars
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Alta Alta 10 tane Yıldız oluşturma

            //for (int i = 1; i <= 10; i++) 
            //{ 
            //    Console.WriteLine("*");
            //}

            #endregion

            #region Yan Yana 10 tane Yıldız Oluşturma

            //for (int i = 1; i <= 10; i++) 
            //{ 
            //    Console.Write("* ");
            //}

            #endregion

            #region 10*10 Yıldız Karesi Oluşturma

            //for (int i = 1; i <= 10; i++)
            //{
            //    Console.WriteLine("**********");

            //}

            #endregion

            #region Yıldızlarla Dik Üçgen

            //for (int i = 1; i <= 10; i++)
            //{
            //    for (int j = 1; j <= i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            #endregion

            #region Yıldızlarla Ters Dik Üçgen

            //for (int i = 10; i>=1 ; i--) 
            //{ 
            //    for(int j = 1;  j<=i ; j++) 
            //    { 
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            #endregion

            #region Yıldızlarla Yarım Elmas 

            for (int i = 1; i <= 10; i++) 
            { 
                for(int j = 1; j <= i; j++) 
                { 
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            for(int i = 10 ;i >= 1 ;i--) 
            {
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            #endregion

            #region Yıldızlarla Baklava Dilimi

            //üst kısım
            //int n = 5;
            //for (int i = 1; i <= n; i++)
            //{
            //    for (int j = n - 1; j > 0; j--)
            //    {
            //        Console.Write(" ");
            //    }

            //    for (int k = 1; k <= 2 * i - 1; k++)
            //    {
            //        Console.Write("*");
            //    }

            //    Console.WriteLine();
            //}

            ////alt kısım

            //for (int i = n - 1; i >= 1; i--)
            //{
            //    for (int j = n - 1; j > 0; j--)
            //    {
            //        Console.Write(" ");
            //    }

            //    for (int k = 1; k <= 2 * i - 1; k++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}

            #endregion

            #region Yıldızlarla Piramit

            //int n = 5;

            //for (int i = 0 ;i <= n; i++) 
            //{ 
            //    //boşluklar
            //    for (int j= n-1; i > 0 ; i--) 
            //    { 
            //        Console.Write(" ");                
            //    }

            //    //yıldızlar
            //    for(int k = 1; k <= 2 * i - 1; k++) 
            //    { 
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();

            #endregion

            #region Yıldızlarla Ters Piramit

            int n = 5;
            for (int i = n; i >= 1; i--)
            {
                //boşluklar
                for (int j = n - i; j > 0; j--)
                {
                    Console.Write(" ");
                }

                //yıldızlar
                for (int k = 1; k <= 2 * i - 1; k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            #endregion

            Console.Read();
        }
    }
}
