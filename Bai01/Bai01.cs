using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Bai01
{
    internal class Bai01
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhap so nguyen n:");
            int n = int.Parse(Console.ReadLine());
            Random random = new Random();
            int[] a = new int[n];
            Console.WriteLine("Mang 1 chieu gom n so nguyen ngau nhien: ");
            for (int i = 0; i < n; i++)
            {
                a[i] = random.Next(-100,101);//tạo số ngẫu nhiên từ -100 đến 100 
                Console.Write(a[i]+" ");
            }
            Console.WriteLine();
            //a.
            int tongLe = TongLe(a);
            Console.WriteLine("Tong cac so le trong mang: "+tongLe);
            //b.
            int demSongto = 0;
            foreach(int i in a)
            {
                if(SoNguyenTo(i)) demSongto++;
            }
            Console.WriteLine("So luong so nguyen to trong mang: "+demSongto);
            //c.
            int soChinhphuongmin = SoChinhPhuongNhoNhat(a);
            if (soChinhphuongmin == -1)
            {
                Console.WriteLine(-1);
            }
            else
            {
                Console.WriteLine("So chinh phuong nho nhat trong mang: "+soChinhphuongmin);
            }
        }
        static int TongLe(int[] a)//hàm tính tổng các số lẻ
        {
            int tong=0;
            foreach(int i in a)
            {
                if (i % 2 != 0)
                {
                    tong += i;
                }
            }
            return tong;
        }

        static bool SoNguyenTo(int x)//hàm kiểm tra số nguyên tố
        {
            if (x == 2) return true;
            if(x<=0||x==1||x%2==0) return false;
            for(int i = 3; i * i <= x; i+=2)
            {
                if (x % i == 0) return false;
            }
            return true; 
        }

        static int SoChinhPhuongNhoNhat(int[] a)//hàm tìm số chính phương nhỏ nhất
        {
            int soChinhphuongmin = 101;
            foreach (int i in a)
            {
                for (int j = 0; j * j <= i; j++)
                {
                    if (i == j * j)
                    {
                        if (i < soChinhphuongmin)
                        {
                            soChinhphuongmin = i;
                            continue;
                        }
                    }
                }
            }
            if (soChinhphuongmin == 101)
            {
                return -1;
            }
            return soChinhphuongmin;
        }
    }
}
