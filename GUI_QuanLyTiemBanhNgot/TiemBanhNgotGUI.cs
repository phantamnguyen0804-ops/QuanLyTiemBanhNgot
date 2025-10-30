    using BLL_QuanLyTiemBanhNgot;
    using DTO_QuanLyTiemBanhNgot;
    using Spectre.Console;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Policy;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;

    namespace GUI_QuanLyTiemBanhNgot
    {
        internal class TiemBanhNgotGUI
        {
            private TiemBanhNgotBLL TBNBLL = new TiemBanhNgotBLL();
            private List<TiemBanhNgotDTO> TBNDTO=new List<TiemBanhNgotDTO>();
            public void InTieuDeBang()
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("┌────────────────────┬───────────────────────┬──────────────────────────┬───────────────────────────┬─────────────────┬──────────────────────────┐");
                Console.WriteLine("│      Tên Bánh      │     Ngày Sản Xuất     │     Thời Hạn Sử Dụng     │          Giá Bán          │     Trợ Giá     │  Giá Sau Khi Giảm Giá    │");
                Console.WriteLine("├────────────────────┼───────────────────────┼──────────────────────────┼───────────────────────────┼─────────────────┼──────────────────────────┤");
            }
            public void InChanBang()
            {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("└────────────────────┴───────────────────────┴──────────────────────────┴───────────────────────────┴─────────────────┴──────────────────────────┘");
            Console.ResetColor();
            }
            public void Menu()
            {
                bool tiepTuc = true;

                while (tiepTuc)
                {
                    AnsiConsole.Clear();
                    AnsiConsole.Write(
                        new FigletText(" Tiem Banh Ngot ")
                        .Centered()
                        .Color(Color.Yellow));
                    var chon = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("[green]Chọn chức năng[/]")
                            .PageSize(10)
                            .AddChoices(new[] {
                                "1.  XUẤT DANH SÁCH KHÁCH HÀNG VÀ CÁC LOẠI BÁNH KHÁCH HÀNG ĐÃ MUA",
                                "2.  THÊM SẢN PHẨM BẰNG BÀN PHÍM",
                                "    XUẤT DANH SÁCH SẢN PHẨM VỪA THÊM",
                                "3.  XUẤT DANH SÁCH SẢN PHẨM CÓ TRONG CỬA HÀNG",
                                "4.  TÌM KIẾM SẢN PHẨM BẰNG TÊN BÁNH",
                                "5.  XUẤT DANH SÁCH CÁC SẢN PHẨM ĐÃ MUA KHI BIẾT TÊN KHÁCH HÀNG",
                                "6.  CẬP NHẬT GIÁ BÁN CHO CÁC LOẠI BÁNH HANDMDADE TĂNG 3%",
                                "7.  XUẤT DANH SÁCH CÁC LOẠI BÁNH CÓ GIÁ TRÊN 150K",
                                "8.  XUẤT DANH SÁCH CÁC SẢN PHẨM LÀ LOẠI BÁNH KEM ",
                                "9.  XUẤT DANH SÁCH CÁC SẢN PHẨM LÀ LOẠI BÁNH NGỌT ",
                                "10. XUẤT DANH SÁCH CÁC SẢN PHẨM LÀ LOẠI BÁNH HANDMADE ",
                                "11. XUẤT DANH SÁCH KHÁCH HÀNG ĐÃ MUA NHIỀU HƠN 3 SẢN PHẨM",
                                "12. XUẤT DANH SÁCH SẢN PHẨM CÓ NGÀY SẢN XUẤT NHIỀU HƠN 3 THÁNG",
                                "13. XUẤT DANH SÁCH CÁC SẢN PHẨM SẮP HẾT DATE && <5 NGÀY ",
                                "14. SẮP XẾP GIÁ BÁN TĂNG DẦN ",
                                "15. SẮP XẾP TĂNG THEO THỜI HẠN SỬ DỤNG, TRÙNG THÌ GIẢM DẦN THEO GIÁ KHUYẾN MÃI",
                                "16. TỔNG THÀNH TIỀN KHI BÁN HẾT TẤT CẢ LOẠI BÁNH ",
                                "THOÁT"

                            }));

                    switch (chon)
                    {
                        case "1.  XUẤT DANH SÁCH KHÁCH HÀNG VÀ CÁC LOẠI BÁNH KHÁCH HÀNG ĐÃ MUA":
                            var dskh = TBNBLL.XUATDSKH();

                            foreach (var kh in dskh)
                            {

                                AnsiConsole.Write(
                                    new Panel(new Markup("[bold yellow]DANH SÁCH CÁC KHÁCH HÀNG VÀ BÁNH KHÁCH HÀNG ĐÃ MUA[/]").Centered())
                                        .Border(BoxBorder.Double)
                                        .Header("[bold blue]THÔNG TIN[/]", Justify.Center)
                                        .Expand()
                                        .BorderColor(Color.White)
                                );

                                kh.XuatKH();

                                InTieuDeBang();
                                foreach (var spham in kh.DSBANHMUA)
                                    spham.XuatTT();

                                InChanBang();
                            }
                            break;

                        case "2.  THÊM SẢN PHẨM BẰNG BÀN PHÍM":
                            Console.Write("Chọn loại bánh cần thêm (1-Ngot, 2-Handmade, 3-Kem): "); int loai = int.Parse(Console.ReadLine());
                            Console.Write("Nhập Tên Bánh : "); string ten = Console.ReadLine();
                            Console.Write("Nhập Ngày Sản Xuất (MM/dd/yyyy) : "); DateTime ngaysx = DateTime.Parse(Console.ReadLine());
                            Console.Write("Nhập Thời Hạn Sử Dụng : "); int thoihan = int.Parse(Console.ReadLine());
                            Console.Write("Nhập Giá Bán : "); double giaban = double.Parse(Console.ReadLine());
                            TiemBanhNgotDTO sp = null;
                            switch (loai)
                            {
                                case 1:
                                    Console.Write("Cách bảo quản (true/false)(True=Lạnh||False=Không Lạnh): ");
                                    bool cachBaoQuan = bool.Parse(Console.ReadLine());
                                    sp = new BanhNgot(ten, ngaysx, thoihan, giaban, cachBaoQuan);
                                    break;

                                case 2:
                                    Console.Write("Thông tin nước sản xuất: ");
                                    string nuocSX = Console.ReadLine();
                                    Console.Write("Số lượng: ");
                                    int soluong = int.Parse(Console.ReadLine());
                                    sp = new BanhHandmade(ten, ngaysx, thoihan, giaban, nuocSX, soluong);
                                    break;

                                case 3:
                                    Console.Write("Kích thước: ");
                                    int kt = int.Parse(Console.ReadLine());
                                    sp = new BanhKem(ten, ngaysx, thoihan, giaban, kt);
                                    break;

                                default:
                                    Console.WriteLine("Loại bánh không hợp lệ!");
                                    return;

                            }
                            TBNDTO.Add(sp);
                            TBNBLL.ThemSanPham(sp);
                            AnsiConsole.MarkupLine("[yellow]ĐÃ THÊM SẢN PHẨM THÀNH CÔNG![/]");
                            AnsiConsole.Write(new string('-', 50));
                            AnsiConsole.WriteLine();
                            break;

                        case "    XUẤT DANH SÁCH SẢN PHẨM VỪA THÊM":
                            InTieuDeBang();
                            foreach (var spham in TBNDTO)
                                spham.XuatTT();
                            InChanBang();
                            AnsiConsole.Write(new string('-', 50));
                            AnsiConsole.WriteLine();
                            break;
                        
                        case "3.  XUẤT DANH SÁCH SẢN PHẨM CÓ TRONG CỬA HÀNG":
                        AnsiConsole.Write(
                               new Panel(new Markup("[bold yellow]DANH SÁCH CÁC SẢN PHẨM CÓ TRONG CỬA HÀNG[/]").Centered())
                                                    .Border(BoxBorder.Double)
                                                    .Header("[bold blue]THÔNG TIN[/]", Justify.Center)
                                                    .Expand()
                                                    .BorderColor(Color.White)
                               );
                        TBNDTO = TBNBLL.XuatDSSanPham();
                        InTieuDeBang();
                        foreach (var spham in TBNDTO)
                            spham.XuatTT();
                        InChanBang(); 
                        break;

                        case "4.  TÌM KIẾM SẢN PHẨM BẰNG TÊN BÁNH":
                            Console.WriteLine("Nhập tên Sản Phẩm Bạn muốn tìm : ");
                            string tenbanh = Console.ReadLine();
                            var kq = TBNBLL.TimKiemSanPham(tenbanh);
                            if (kq == null || kq.Count == 0)
                            {
                                Console.WriteLine("❌ Không tìm thấy tên bánh mà bạn muốn tìm!");
                                return;
                            }
                            Console.WriteLine("✅ Đã tìm thấy Tên Bánh bạn muốn tìm : ");
                            InTieuDeBang();
                            foreach (var spham in kq)
                                spham.XuatTT();
                            InChanBang(); 
                             break;

                        case "5.  XUẤT DANH SÁCH CÁC SẢN PHẨM ĐÃ MUA KHI BIẾT TÊN KHÁCH HÀNG":
                            Console.WriteLine("Nhập tên Khách Hàng Bạn muốn tìm : ");
                            string tenkh = Console.ReadLine();
                            var kqua = TBNBLL.XuatDSSanPhamDaMuaKhiBietTenKhach(tenkh);
                            if (kqua == null || kqua.Count == 0)
                            {
                                Console.WriteLine("❌ Không tìm thấy tên Khách Hàng mà bạn muốn tìm!");
                                return;
                            }

                            foreach (var kh in kqua)
                            {
                                kh.XuatKH();
                                AnsiConsole.Write(
                                    new Panel(new Markup("[bold yellow]DANH SÁCH BÁNH KHÁCH HÀNG ĐÃ MUA[/]").Centered())
                                        .Border(BoxBorder.Double)
                                        .Header("[bold blue]THÔNG TIN[/]", Justify.Center)
                                        .Expand()
                                        .BorderColor(Color.White)
                                );
                                InTieuDeBang();
                                foreach (var spham in kh.DSBANHMUA)
                                {
                                    spham.XuatTT();
                                }
                                InChanBang();
                            }
                            break;
                        case "6.  CẬP NHẬT GIÁ BÁN CHO CÁC LOẠI BÁNH HANDMDADE TĂNG 3%":
                            TBNDTO = TBNBLL.CapNhatGiaBanHandmadeTang();

                            AnsiConsole.Write(
                                new Panel(new Markup("[bold yellow]DANH SÁCH BÁNH Handmade SAU KHI TĂNG 3%[/]").Centered())
                                    .Border(BoxBorder.Double)
                                    .Header("[bold blue]THÔNG TIN[/]", Justify.Center)
                                    .Expand()
                                    .BorderColor(Color.White)
                            );
                            InTieuDeBang();
                            foreach (var spham in TBNDTO)
                            {
                                if (spham is BanhHandmade)
                                {
                                    spham.XuatTT();
                                }
                            }
                            InChanBang();
                            break;
                        case "7.  XUẤT DANH SÁCH CÁC LOẠI BÁNH CÓ GIÁ TRÊN 150K":
                            TBNDTO = TBNBLL.DSLoaiBanhCoGiaBanHon150();
                            InTieuDeBang();
                            foreach (var spham in TBNDTO)
                                spham.XuatTT();
                            InChanBang(); 
                            break;
                        case "8.  XUẤT DANH SÁCH CÁC SẢN PHẨM LÀ LOẠI BÁNH KEM ":
                            TBNDTO = TBNBLL.DSThuocLoaiBanhKem();
                            AnsiConsole.Write(
                               new Panel(new Markup("[bold yellow]DANH SÁCH CÁC LOẠI BÁNH KEM[/]").Centered())
                                   .Border(BoxBorder.Double)
                                   .Header("[bold blue]THÔNG TIN[/]", Justify.Center)
                                   .Expand()
                                   .BorderColor(Color.White)
                           );
                            InTieuDeBang();
                            foreach (var x in TBNDTO)
                            {
                                x.XuatTT();
                            }
                            InChanBang();
                            break;
                        case "9.  XUẤT DANH SÁCH CÁC SẢN PHẨM LÀ LOẠI BÁNH NGỌT ":
                            TBNDTO = TBNBLL.DSThuocLoaiBanhNgot();
                            AnsiConsole.Write(
                               new Panel(new Markup("[bold yellow]DANH SÁCH CÁC LOẠI BÁNH NGỌT[/]").Centered())
                                   .Border(BoxBorder.Double)
                                   .Header("[bold blue]THÔNG TIN[/]", Justify.Center)
                                   .Expand()
                                   .BorderColor(Color.White)
                           );
                            InTieuDeBang();
                            foreach (var x in TBNDTO)
                            {
                                x.XuatTT();
                            }
                            InChanBang();
                            break;
                        case "10. XUẤT DANH SÁCH CÁC SẢN PHẨM LÀ LOẠI BÁNH HANDMADE ":
                            TBNDTO = TBNBLL.DSThuocLoaiBanhHandmade();
                            AnsiConsole.Write(
                               new Panel(new Markup("[bold yellow]DANH SÁCH CÁC LOẠI BÁNH HANDMADE[/]").Centered())
                                   .Border(BoxBorder.Double)
                                   .Header("[bold blue]THÔNG TIN[/]", Justify.Center)
                                   .Expand()
                                   .BorderColor(Color.White)
                           );
                            InTieuDeBang();
                            foreach (var x in TBNDTO)
                            {
                                x.XuatTT();
                            }
                            InChanBang();
                            break;
                        case "11. XUẤT DANH SÁCH KHÁCH HÀNG ĐÃ MUA NHIỀU HƠN 3 SẢN PHẨM":
                            var ds = TBNBLL.DSKhachHangMuaHon3SP();
                            foreach (var kh in ds)
                            {
                                kh.XuatKH();
                                InTieuDeBang();
                                foreach (var spham in kh.DSBANHMUA)
                                {
                                    spham.XuatTT();
                                }
                                InChanBang();
                            }
                            break;
                        case "12. XUẤT DANH SÁCH SẢN PHẨM CÓ NGÀY SẢN XUẤT NHIỀU HƠN 3 THÁNG":
                            TBNDTO = TBNBLL.NSXTren3Thang();
                            InTieuDeBang();
                            foreach (var spham in TBNDTO)
                                spham.XuatTT();
                            InChanBang();
                            break;
                        case "13. XUẤT DANH SÁCH CÁC SẢN PHẨM SẮP HẾT DATE && <5 NGÀY ":
                            TBNDTO = TBNBLL.SanPhamSapHetHanDuoi5ngay();
                            InTieuDeBang();
                            foreach (var spham in TBNDTO)
                                spham.XuatTT();
                            InChanBang();
                            break;
                    case "14. SẮP XẾP GIÁ BÁN TĂNG DẦN ":
                        TBNDTO = TBNBLL.SapXepTangSanPhamTheoGiaBan();
                        InTieuDeBang();
                        foreach (var spham in TBNDTO)
                            spham.XuatTT();
                        InChanBang();
                        break;
                    case "15. SẮP XẾP TĂNG THEO THỜI HẠN SỬ DỤNG, TRÙNG THÌ GIẢM DẦN THEO GIÁ KHUYẾN MÃI":
                        TBNDTO = TBNBLL.SapXepTangTheoThoiHanNeuTrungThiGiamDanTheoGiaKM();
                        InTieuDeBang();
                        foreach (var spham in TBNDTO)
                            spham.XuatTT();
                        InChanBang();
                        break;
                    case "16. TỔNG THÀNH TIỀN KHI BÁN HẾT TẤT CẢ LOẠI BÁNH ":
                        AnsiConsole.MarkupLine($"[green]Tổng giá sau khuyến mãi là: [/][yellow]{TBNBLL.TongThanhTienNeuBanHetCacLoaiBanh():N0}[/]");
                        break; 
                        case "THOÁT":
                            tiepTuc = false;
                            break;
                    }
                    if (tiepTuc)
                    {
                        AnsiConsole.MarkupLine("[grey]Nhấn phím bất kỳ để tiếp tục...[/]");
                        Console.ReadKey();
                    }
                }
        }
        


        
        }
    }
