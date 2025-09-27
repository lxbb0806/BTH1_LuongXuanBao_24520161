using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Bai02
{
    internal class Bai02
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhap so nguyen n: ");
            int n=int.Parse(Console.ReadLine());
            int tongSongto = 0;
            for(int i = 1; i < n; i++)
            {
                if (SoNguyenTo(i))
                {
                    tongSongto += i;
                }
            }
            Console.WriteLine("tong cac so nguyen to < n: "+tongSongto);
        }

        static bool SoNguyenTo(int x)
        {
            if (x == 2) return true;
            if (x == 1 || x % 2 == 0) return false;
            for (int i = 3; i * i <= x; i += 2)
            {
                if (x % i == 0) return false;
            }
            return true;
        }
    }
}
