using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLyTiemBanhNgot
{
    public class BanhKem : TiemBanhNgotDTO
    {
        private int kichThuocBanh;
        public int KichThuocBanh
        {
            get { return kichThuocBanh; }
            set
            {
                if (value == 18 || value == 20 || value == 24 || value == 28 || value == 32)
                    kichThuocBanh = value;
                else throw new Exception("Kich Thuoc Banh bi sai!!");
            }
        }
        public BanhKem(string ten, DateTime ngaysx, int thoihansd, double giaban, int kthuoc)
            : base(ten, ngaysx, thoihansd, giaban)
        {
            KichThuocBanh = kthuoc;
        }

        public BanhKem()
        {
        }

        public override double GiaSauKhiKhuyenMai()
        {
            if (KichThuocBanh >= 28||KichThuocBanh==32)
                return 0.93 * GiaBan;
            return GiaBan;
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
            Console.Write($"{0,-15:N0}");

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

