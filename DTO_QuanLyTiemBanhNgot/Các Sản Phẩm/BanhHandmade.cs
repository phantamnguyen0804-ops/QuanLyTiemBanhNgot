using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLyTiemBanhNgot
{
    public class BanhHandmade : TiemBanhNgotDTO, ITroGia
    {
        private string thongTinNuocSX;
        private int soLuongBanh;
        public string ThongTinNuocSX
        {
            get { return thongTinNuocSX; }
            set { thongTinNuocSX = value; }
        }
        public int SoLuongBanh
        {
            get { return soLuongBanh; }
            set { soLuongBanh = value; }
        }
        public BanhHandmade(string ten, DateTime ngaysx, int thoihansd, double giaban, string thongtin, int sl)
            : base(ten, ngaysx, thoihansd, giaban)
        {
            ThongTinNuocSX = thongtin;
            SoLuongBanh = sl;
        }

        public override double GiaSauKhiKhuyenMai()
        {
            if (SoLuongBanh > 5)
                return (0.95 * GiaBan)-TroGia();
            return GiaBan-TroGia();  
        }
        public double TroGia()
        {
            return 2000;
        }
        
        public override void XuatTT()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("│ ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"{TenBanh,-18}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(" │ ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write($"{NgaySX,-21:dd/MM/yyyy}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(" │ ");
            Console.ForegroundColor = ThoiHanSuDung >= 7 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.Write($"{ThoiHanSuDung,-24}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(" │ ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"{GiaBan,-25:N0}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(" │ ");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write($"{TroGia(),-15:N0}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(" │ ");
            Console.ForegroundColor = GiaSauKhiKhuyenMai() < giaBan ? ConsoleColor.Green : ConsoleColor.Red;
            Console.Write($"{GiaSauKhiKhuyenMai(),-24:N0} ");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("│");
            Console.ResetColor();
        }


    }
}
