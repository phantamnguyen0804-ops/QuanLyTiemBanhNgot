using DTO_QuanLyTiemBanhNgot;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace DAL_QuanLyTiemBanhNgot
{
    public class TiemBanhNgotDAL
    {
        private List<TiemBanhNgotDTO> dssp = new List<TiemBanhNgotDTO>();
        List<TiemBanhNgotDAL> TBNDAL= new List<TiemBanhNgotDAL> ();
        public List<KhachHang> DOCFILE(string filename)
        {
            List<KhachHang> dsKhachHang = new List<KhachHang>();

            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(filename);
                XmlNodeList nodeKHList = doc.DocumentElement.SelectNodes("KhachHang");
                foreach (XmlNode nodekh in nodeKHList)
                {
                    KhachHang kh = new KhachHang();
                    kh.MaKH = nodekh["MaKH"].InnerText; 
                    kh.TenKH = nodekh["TenKH"].InnerText;
                    kh.SDT = nodekh["SDT"].InnerText;

                    XmlNodeList nodesBanhmua = nodekh.SelectNodes("DanhSachBanhMua/Banh");
                    foreach (XmlNode node in nodesBanhmua)
                    {
                        TiemBanhNgotDTO sp = null;
                        string tenbanh = node["TenBanh"].InnerText;
                        DateTime ngaysanxuat = DateTime.Parse(node["NgaySX"].InnerText);
                        int hansudung = int.Parse(node["HanSuDung"].InnerText);
                        double giaban = double.Parse(node["GiaBan"].InnerText);
                        if (node.Attributes["loai"].Value == "NGOT")
                        {
                            bool cachbaoquan = bool.Parse(node["CachBaoQuan"].InnerText);
                            sp = new BanhNgot(tenbanh, ngaysanxuat, hansudung, giaban, cachbaoquan);
                        }
                        else if (node.Attributes["loai"].Value == "HANDMADE")
                        {
                            string thongtinnuocsx = node["DongBanh"].InnerText;
                            int soluong = int.Parse(node["SoLuong"].InnerText);
                            sp = new BanhHandmade(tenbanh, ngaysanxuat, hansudung, giaban, thongtinnuocsx, soluong);
                        }
                        else if (node.Attributes["loai"].Value == "KEM")
                        {
                            int kt = int.Parse(node["KichThuoc"].InnerText);
                            sp = new BanhKem(tenbanh, ngaysanxuat, hansudung, giaban, kt);
                        }
                        kh.DSBANHMUA.Add(sp);
                    }
                    dsKhachHang.Add(kh);
                }
                return dsKhachHang;
            }

            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi đọc file XML: " + ex.Message);
                return null;
            }   
        }
        public List<TiemBanhNgotDTO> LayDanhSachSanPham( string filename)
        {
           dssp.Clear();
            XmlDocument doc = new XmlDocument();
            doc.Load(filename);

            XmlNodeList nodesp = doc.SelectNodes("DS/SanPham/Banh");
            foreach (XmlNode node in nodesp)
            {
                TiemBanhNgotDTO sp = null;
                string tenbanh = node["TenBanh"].InnerText;
                DateTime ngaysanxuat = DateTime.Parse(node["NgaySX"].InnerText);
                int hansudung = int.Parse(node["HanSuDung"].InnerText);
                double giaban = double.Parse(node["GiaBan"].InnerText);
                if (node.Attributes["loai"].Value == "NGOT")
                {
                    bool cachbaoquan = bool.Parse(node["CachBaoQuan"].InnerText);
                    sp = new BanhNgot(tenbanh, ngaysanxuat, hansudung, giaban, cachbaoquan);
                }
                else if (node.Attributes["loai"].Value == "HANDMADE")
                {
                    string thongtinnuocsx = node["DongBanh"].InnerText;
                    int soluong = int.Parse(node["SoLuong"].InnerText);
                    sp = new BanhHandmade(tenbanh, ngaysanxuat, hansudung, giaban, thongtinnuocsx, soluong);
                }
                else if (node.Attributes["loai"].Value == "KEM")
                {
                    int kt = int.Parse(node["KichThuoc"].InnerText);
                    sp = new BanhKem(tenbanh, ngaysanxuat, hansudung, giaban, kt);
                }
                dssp.Add(sp);
            }
            return dssp;
        }
       
    }
}


