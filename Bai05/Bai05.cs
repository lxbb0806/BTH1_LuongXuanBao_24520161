using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Bai05
{
    internal class Bai05
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Moi nhap ngay thang nam (ngay/thang/nam)");
            string s=Console.ReadLine();
            DateTime tmp;
            string[] formats = { "d/M/yyyy", "dd/MM/yyyy" };
            CultureInfo culture = CultureInfo.InvariantCulture;
            if(DateTime.TryParseExact(s,formats,culture,DateTimeStyles.None,out tmp))
            {
                string thu = tmp.ToString("dddd", new CultureInfo("vi-VN"));//dddd la thu trong tuan, dung vi-VN de doi thanh tieng Viet 
                Console.WriteLine(thu);
            }
        }
    }
}
