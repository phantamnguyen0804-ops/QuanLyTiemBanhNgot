using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLyTiemBanhNgot
{
    public class KhachHang
    {
        private string maKH;
        private string tenKH;
        private string sDT;
        private List<TiemBanhNgotDTO> dsbanhdamua = new List<TiemBanhNgotDTO>();
        public string MaKH
        {
            get { return maKH; }
            set
            {
                if (value.Length == 5 && value.StartsWith("KH") && value.Substring(2).All(char.IsDigit))
                    maKH = value;
                else maKH = "KH000";
            }
        }
        public string TenKH
        {
            get { return tenKH; }
            set { tenKH = value; }
        }
        public string SDT
        {
            get { return sDT; }
            set
            {
                if (value.Length == 10 && value.StartsWith("09") && value.Substring(2).All(char.IsDigit))
                    sDT = value;
                else throw new Exception("So Dien Thoai Khach Hang saii!");
            }
        }
        public List<TiemBanhNgotDTO> DSBANHMUA
        {
            get { return dsbanhdamua; }
            set { dsbanhdamua = value; }
        }
        public int TongSoLuongBanhKhachDaMua()
        {
            return DSBANHMUA.Count;
        }
        public void XuatKH()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("┌────────────────────┬─────────────────────────────┬───────────────────────┬───────────────────────────────────────┐");
            Console.WriteLine("│       Mã KH        │          Tên KH             │        SĐT            │    Tổng Số Lượng Bánh Khách Đã Mua    │");
            Console.WriteLine("├────────────────────┼─────────────────────────────┼───────────────────────┼───────────────────────────────────────┤");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("│ ");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write($"{MaKH,-18}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(" │ ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"{TenKH,-27}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(" │ ");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.Write($"{SDT,-21}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(" │");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.Write($"{TongSoLuongBanhKhachDaMua(),-38}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(" │");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("└────────────────────┴─────────────────────────────┴───────────────────────┴───────────────────────────────────────┘");

        }
    }
}
