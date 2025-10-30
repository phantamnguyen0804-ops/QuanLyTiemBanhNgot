using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace DTO_QuanLyTiemBanhNgot
{
    public abstract class TiemBanhNgotDTO
    {
        protected string tenBanh;
        protected DateTime ngaySX;
        protected int thoiHanSuDung;
        protected double giaBan;
        public string TenBanh
        {
            get { return tenBanh; }
            set { tenBanh = value; }
        }
        public DateTime NgaySX
        {
            get { return ngaySX; }
            set
            {
                if (value.Date < DateTime.Today)
                    ngaySX = value;
                else throw new Exception("Ngay San Xuat phai truoc Ngay Hien Tai!");
            }
        }
        public int ThoiHanSuDung
        {
            get { return thoiHanSuDung; }
            set
            {
                if (value > 0)
                    thoiHanSuDung = value;
                else throw new Exception("Thoi Han Su Dung khong duoc nho hon hoac bang 0");
            }
        }
        public double GiaBan
        {
            get { return giaBan; }
            set
            {
                if (value > 0)
                    giaBan = value;
                else throw new Exception("Gia Ban phai lon hon 0");
            }
        }
        public TiemBanhNgotDTO()
        {

        }
        public TiemBanhNgotDTO(string ten, DateTime ngaysx, int thoihan, double giaban)
        {
            TenBanh = ten;
            NgaySX = ngaysx;
            ThoiHanSuDung = thoihan;
            GiaBan = giaban;
        }
       
        public abstract double GiaSauKhiKhuyenMai();
        public abstract void XuatTT();
    }
}
    