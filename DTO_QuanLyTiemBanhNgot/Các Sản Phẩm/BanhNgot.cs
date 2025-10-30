using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLyTiemBanhNgot
{
    public class BanhNgot : TiemBanhNgotDTO, ITroGia
    {
        private bool cachBaoQuan;
        public bool CachBaoQuan
        {
            get { return cachBaoQuan; }
            set { cachBaoQuan = value; }
        }
        public BanhNgot(string ten, DateTime ngaysx, int thoihan, double giaban, bool cach) : base(ten, ngaysx, thoihan, giaban)
        {
            CachBaoQuan = cach;
        }
        
        public override double GiaSauKhiKhuyenMai()
        {
            if (ThoiHanSuDung<= 2)
                return 0.7 * GiaBan - TroGia();
            return GiaBan - TroGia();

        }
        public double TroGia()
        {
            return 1000;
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
            Console.ForegroundColor = GiaSauKhiKhuyenMai() <= giaBan ? ConsoleColor.Green : ConsoleColor.Red;
            Console.Write($"{GiaSauKhiKhuyenMai(),-24:N0} ");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("│");
            Console.ResetColor();
        }
    }
}
    