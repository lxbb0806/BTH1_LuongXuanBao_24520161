using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Moi nhap ngay, thang, nam (ngay/thang/nam):");
            string s = Console.ReadLine();
            DateTime tmp;
            string[] formats = { "d/M/yyyy", "dd/MM/yyyy" }; //người dùng có thế nhập 1 chữ số
            CultureInfo culture = CultureInfo.InvariantCulture;//đảm bảo việc chương trình sẽ hiểu đúng định dạng ngay/thang/nam
            if (DateTime.TryParseExact(s, formats, culture, DateTimeStyles.None, out tmp))//để kiểm tra chuỗi ngày tháng người dùng nhập vào có đúng với định dạng ngày tháng không
            {
                Console.WriteLine("Ngay hop le");
            }
            else
            {
                Console.WriteLine("Ngay khong hop le");
            }
        }
    }
}
