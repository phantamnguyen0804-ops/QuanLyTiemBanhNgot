using DAL_QuanLyTiemBanhNgot;
using DTO_QuanLyTiemBanhNgot;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
namespace BLL_QuanLyTiemBanhNgot
{
    public class TiemBanhNgotBLL
    {
        
        private TiemBanhNgotDAL TBNDAL = new TiemBanhNgotDAL();
        private List<TiemBanhNgotDTO> dsSanPham = new List<TiemBanhNgotDTO>();
        private List <KhachHang> kh =new List<KhachHang>();
        public TiemBanhNgotDAL TBNDAL1 { get => TBNDAL; set => TBNDAL = value; }
        public List<KhachHang> XUATDSKH()
        {
            return TBNDAL1.DOCFILE(@"../../../Data/SanPhams.xml");
        }
        public void ThemSanPham(TiemBanhNgotDTO sp)
        {
            dsSanPham.Add(sp);
        }
        public void XuatSanPham()
        {
            foreach (var sp in dsSanPham)
            {
                sp.XuatTT();
            }
        }
        public List<TiemBanhNgotDTO> XuatDSSanPham()
        {
            return TBNDAL.LayDanhSachSanPham(@"../../../Data/SanPhams.xml");    
        }
        public List<TiemBanhNgotDTO> TimKiemSanPham(string ten)
        {
           return XuatDSSanPham().Where(x => !string.IsNullOrEmpty(x.TenBanh) && x.TenBanh.ToLower().Contains(ten.ToLower())).ToList();
        }
        public List<KhachHang> XuatDSSanPhamDaMuaKhiBietTenKhach(string ten)
        {
            return XUATDSKH().Where(x => !string.IsNullOrEmpty(x.TenKH) && x.TenKH.ToLower().Contains(ten.ToLower())).ToList();
        }
        public List<TiemBanhNgotDTO> CapNhatGiaBanHandmadeTang()
        {
            var dssp=XuatDSSanPham();
            foreach(var x in dssp)
            {
                if (x is BanhHandmade)
                    x.GiaBan *= 1.03;
            }
            return dssp;
        }
        public List<TiemBanhNgotDTO> DSLoaiBanhCoGiaBanHon150()
        {
            return XuatDSSanPham().Where(x => x.GiaBan > 150000).ToList();
        }
        public List <TiemBanhNgotDTO> DSThuocLoaiBanhKem()
        {
            return XuatDSSanPham().Where(x=>x is BanhKem).ToList();
        }
        public List<TiemBanhNgotDTO> DSThuocLoaiBanhHandmade()
        {
            return XuatDSSanPham().Where(x => x is BanhHandmade).ToList();
        }
        public List<TiemBanhNgotDTO> DSThuocLoaiBanhNgot()
        {
            return XuatDSSanPham().Where(x => x is BanhNgot).ToList();
        }
        public List<KhachHang> DSKhachHangMuaHon3SP()
        {   
            return XUATDSKH().Where(x => x.DSBANHMUA.Count > 3).ToList();
        }
        public List<TiemBanhNgotDTO> NSXTren3Thang()    
        {
            return XuatDSSanPham().Where(sp => sp.NgaySX.AddMonths(3) < DateTime.Now).ToList();
        }
        public List<TiemBanhNgotDTO> SanPhamSapHetHanDuoi5ngay()
        {
           return XuatDSSanPham().Where(x=>x.ThoiHanSuDung<=5).ToList();
        }
        public List<TiemBanhNgotDTO> SapXepTangSanPhamTheoGiaBan()
        {
            return XuatDSSanPham().OrderBy(x => x.GiaBan).ToList();
        }
        public List<TiemBanhNgotDTO>SapXepTangTheoThoiHanNeuTrungThiGiamDanTheoGiaKM()
        {
            return XuatDSSanPham().OrderBy(x=>x.ThoiHanSuDung).ThenByDescending(x=>x.GiaSauKhiKhuyenMai()).ToList();
        }
        public double TongThanhTienNeuBanHetCacLoaiBanh()
        {
            var tong= XuatDSSanPham().Sum(x=>x.GiaSauKhiKhuyenMai());
            return tong ;
        }
    }
}
          