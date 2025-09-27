using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Bai06
{
    internal class Bai06
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhap n dong cua ma tran:");
            int n=int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap m cot cua ma tran:");
            int m=int.Parse(Console.ReadLine());
            int[,] a=new int[n,m];
            //a.
            Random random = new Random();
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    a[i, j] = random.Next(-100, 101);
                }
            }
            Console.WriteLine("Ma tran chua cac so ngau nhien:");
            Xuat(a, n, m);
            //b.
            Console.WriteLine("Phan tu lon nhat: "+MaxVal(a));
            Console.WriteLine("Phan tu be nhat: "+MinVal(a));
            //c.
            int tongMax = 0;
            Console.WriteLine("Dong {0} co tong lon nhat va tong bang {1} ",DongCoTongLonNhat(a,n,m,ref tongMax),tongMax);
            //d.
            int tong = 0;
            foreach(int i in a)
            {
                if (!SoNguyenTo(i))
                {
                    tong += i;
                }
            }
            Console.WriteLine("Tong cac so khong phai la so nguyen to: "+tong);
            //e.
            Console.WriteLine("Nhap dong can xoa:");
            int k=int.Parse(Console.ReadLine());
            XoaDongThuK(ref a, ref n, m, k);
            Console.WriteLine("Ma tran sau khi xoa dong thu {0}:",k);
            Xuat(a, n, m);
            //f.
            XoaCotChuaMaxVal(ref a, n, ref m, MaxVal(a));
            Console.WriteLine("Ma tran sau khi xoa cot chua phan tu lon nhat");
            Xuat(a, n, m);
        }
        static void Xuat(int[,] a,int n,int m)//hàm xuất ma trận
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"{a[i, j],-6}");
                }
                Console.WriteLine();
            }
        }

        static int MaxVal(int[,] a)//hàm tìm số lớn nhất
        {
            int maxval = -101;
            foreach(int i in a)
            {
                if(i > maxval)
                {
                    maxval = i; 
                }
            }
            return maxval;
        }

        static int MinVal(int[,] a)//hàm tìm số nhỏ nhất
        {
            int minval = 101;
            foreach (int i in a)
            {
                if (i < minval)
                {
                    minval = i;
                }
            }
            return minval;
        }

        static int DongCoTongLonNhat(int[,] a,int n,int m,ref int tongMax)//hàm tìm dòng có tổng lớn nhất
        {
            int dong = 0;
            for(int i = 0; i < n; i++)
            {
                int tongMaxtmp = 0;
                for(int j = 0; j < m; j++)
                {
                    tongMaxtmp += a[i, j];
                }
                if(tongMaxtmp > tongMax)
                {
                    tongMax = tongMaxtmp;
                    dong = i + 1;
                }
            }
            return dong;
        }

        static bool SoNguyenTo(int x)//hàm kiểm tra số nguyên tố
        {
            if (x == 2) return true;
            if (x <= 0 || x == 1 || x % 2 == 0) return false;
            for (int i = 3; i * i <= x; i += 2)
            {
                if (x % i == 0) return false;
            }
            return true;
        }

        static void XoaDongThuK(ref int[,] a,ref int n,int m,int k)//hàm xóa dòng thứ k
        {
            for(int i = 0; i < n; i++)
            {
                if (i == k - 1)
                {
                    for(int j = i; j < n - 1; j++)
                    {
                        for(int l=0;l < m; l++)
                        {
                            a[j, l] = a[j + 1, l];
                        }
                    }
                    n--;
                    break;
                }
            }
        }

        static void XoaCotChuaMaxVal(ref int[,] a,int n,ref int m,int maxval)//hàm xóa cột chứa phần tử lớn nhất
        {
            int[] cotMaxval = new int[m];
            int chiso = 0;
            for(int i = 0; i < n; i++)
            {
                for(int j = 0; j < m; j++)
                {
                    if (maxval == a[i, j])
                    {
                        cotMaxval[chiso++] = j;
                    }
                }
            }
            chiso = 0;
            for(int i = 0; i < m; i++)
            {
                if (cotMaxval[chiso] == i)
                {
                    for(int j = i; j < m - 1; j++)
                    {
                        for(int l = 0; l < n; l++)
                        {
                            a[l, j] = a[l, j + 1];
                        }
                    }
                    m--;
                    chiso++;
                }
            }
        }
    }
}
