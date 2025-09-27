using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai04
{
    internal class Bai04
    {
        static void Main(string[] args)
        {
            int thang, nam;
            Console.WriteLine("Nhap thang: ");
            thang=int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap nam: ");
            nam=int.Parse(Console.ReadLine());
            int[] thang31 = { 1, 3, 5, 7, 8, 10, 12 };
            int[] thang30 = { 4, 6, 9, 11 };
            foreach(int i in thang31)
            {
                if (thang == i)
                {
                    Console.WriteLine("Co 31 ngay");
                    break;
                }
            }
            foreach(int i in thang30)
            {
                if (thang == i)
                {
                    Console.WriteLine("Co 30 ngay");
                    break;
                }
            }
            if (thang == 2)
            {
                if ((nam % 4 == 0 && nam % 100 != 0) || nam % 400 == 0)
                {
                    Console.WriteLine("Co 29 ngay");
                }
                else
                {
                    Console.WriteLine("Co 28 ngay");
                }
            }
        }
    }
}
