using System;
using System.Collections.Generic;
using System.Text;

namespace OOP
{
    // Chương 4
    // Bài 4:
    class GiaoVien
    {
        private string hoten;
        private string Ngaysinh;
        private float namcongtac;

        public string HoTen
        {
            get { return hoten; }
            set { hoten = value; }
        }

        public string NgaySinh
        {
            get { return Ngaysinh; }
            set { Ngaysinh = value; }
        }

        public float NamCongTac
        {
            get { return namcongtac; }
            set { namcongtac = value; }
        }

        public GiaoVien() { }

        public GiaoVien(string hoten, string ngaysinh, float namcongtac)
        {
            this.hoten = hoten;
            this.Ngaysinh = ngaysinh;
            this.namcongtac = namcongtac;
        }

        public void nhap()
        {
            Console.Write("Nhập họ tên giáo viên: ");
            hoten = Console.ReadLine();
            Console.Write("Nhập ngày sinh (dd/MM/yyyy): ");
            Ngaysinh = Console.ReadLine();
            Console.Write("Nhập số năm công tác: ");
            namcongtac = float.Parse(Console.ReadLine());
        }

        public void hienThi()
        {
            Console.WriteLine($"{hoten} {Ngaysinh} {namcongtac}");
        }
    }

    class DsGiaoVien
    {
        private int soLuong;
        private GiaoVien[] gv;

        public int SoLuong
        {
            get { return soLuong; }
        }

        public GiaoVien this[int index]
        {
            get
            {
                if (index >= 0 && index < soLuong)
                    return gv[index];
                throw new IndexOutOfRangeException("Chỉ số vượt quá phạm vi danh sách!");
            }
            set
            {
                if (index >= 0 && index < soLuong)
                    gv[index] = value;
                else
                    throw new IndexOutOfRangeException("Chỉ số vượt quá phạm vi danh sách!");
            }
        }

        public void nhap()
        {
            Console.Write("Nhập số lượng giáo viên: ");
            soLuong = int.Parse(Console.ReadLine());
            gv = new GiaoVien[soLuong];

            for (int i = 0; i < soLuong; i++)
            {
                Console.WriteLine($"\n--- Nhập giáo viên thứ {i + 1} ---");
                gv[i] = new GiaoVien();
                gv[i].nhap();
            }
        }

        public void hienThi()
        {
            for (int i = 0; i < soLuong; i++)
            {
                gv[i].hienThi();
            }
        }

        public void hienThi2()
        {
            bool timThay = false;
            for (int i = 0; i < soLuong; i++)
            {
                if (gv[i].NamCongTac <= 5)
                {
                    gv[i].hienThi();
                    timThay = true;
                }
            }
            if (!timThay)
                Console.WriteLine("Không có giáo viên nào có năm công tác <= 5.");
        }
    }

    class GiaoVienTest
    {
        public static void Chay()
        {
            DsGiaoVien ds = new DsGiaoVien();
            ds.nhap();

            Console.WriteLine("\n=== DANH SÁCH TOÀN BỘ GIÁO VIÊN ===");
            ds.hienThi();

            Console.WriteLine("\n=== DANH SÁCH GIÁO VIÊN CÓ NĂM CÔNG TÁC <= 5 ===");
            ds.hienThi2();

            if (ds.SoLuong > 0)
            {
                Console.WriteLine("\n=== KIỂM TRA CHỈ MỤC PHẦN TỬ ĐẦU TIÊN ===");
                ds[0].hienThi();
            }
        }
    }

    // Bài 5:
    class ThiSinh
    {
        private static int autoId = 1;
        private int maso;
        private string hoten;
        private int d1, d2, d3;

        public ThiSinh()
        {
            this.maso = autoId++;
        }

        public ThiSinh(string hoten, int d1, int d2, int d3)
        {
            this.maso = autoId++;
            this.hoten = hoten;
            this.d1 = d1;
            this.d2 = d2;
            this.d3 = d3;
        }

        public void Nhap()
        {
            Console.Write("Nhập họ tên thí sinh: ");
            hoten = Console.ReadLine();
            Console.Write("Nhập điểm môn 1: ");
            d1 = int.Parse(Console.ReadLine());
            Console.Write("Nhập điểm môn 2: ");
            d2 = int.Parse(Console.ReadLine());
            Console.Write("Nhập điểm môn 3: ");
            d3 = int.Parse(Console.ReadLine());
        }

        public int TongDiem()
        {
            return d1 + d2 + d3;
        }

        public void HienThi()
        {
            Console.WriteLine($"Mã số: {maso} | Họ tên: {hoten} | Tổng điểm: {TongDiem()}");
        }
    }

    class DSThiSinh
    {
        private ThiSinh[] dsThiSinh;

        public void Nhap()
        {
            Console.Write("Nhập số lượng thí sinh: ");
            int n = int.Parse(Console.ReadLine());
            dsThiSinh = new ThiSinh[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhập thí sinh thứ {i + 1} ---");
                dsThiSinh[i] = new ThiSinh();
                dsThiSinh[i].Nhap();
            }
        }

        public void HienThi()
        {
            if (dsThiSinh == null) return;
            foreach (ThiSinh ts in dsThiSinh)
            {
                ts.HienThi();
            }
        }

        public void ThiSinhDo()
        {
            if (dsThiSinh == null) return;
            bool coThiSinhDo = false;
            foreach (ThiSinh ts in dsThiSinh)
            {
                if (ts.TongDiem() >= 15)
                {
                    ts.HienThi();
                    coThiSinhDo = true;
                }
            }
            if (!coThiSinhDo)
                Console.WriteLine("Không có thí sinh nào đỗ (tổng điểm >= 15).");
        }
    }

    // Chương 5
    // Bài 1:
    struct Diem
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Diem(double x, double y)
        {
            X = x;
            Y = y;
        }

        public override string ToString() => $"({X:0.##}, {Y:0.##})";
    }

    class DaGiac
    {
        protected int soDinh;
        protected Diem[] dsDinh;

        public DaGiac(int soDinh)
        {
            this.soDinh = soDinh;
            this.dsDinh = new Diem[soDinh];
        }

        public virtual void Nhap()
        {
            for (int i = 0; i < soDinh; i++)
            {
                Console.WriteLine($"Nhập tọa độ đỉnh thứ {i + 1}:");
                Console.Write("  x = ");
                double x = double.Parse(Console.ReadLine());
                Console.Write("  y = ");
                double y = double.Parse(Console.ReadLine());
                dsDinh[i] = new Diem(x, y);
            }
        }

        public virtual void Ve()
        {
            Console.Write($"Đa giác {soDinh} đỉnh: ");
            for (int i = 0; i < soDinh; i++)
            {
                Console.Write(dsDinh[i] + (i < soDinh - 1 ? " -> " : ""));
            }
            Console.WriteLine();
        }

        public void TinhTien(double dx, double dy)
        {
            for (int i = 0; i < soDinh; i++)
            {
                dsDinh[i] = new Diem(dsDinh[i].X + dx, dsDinh[i].Y + dy);
            }
        }

        public void Quay(double gocDo)
        {
            double rad = gocDo * Math.PI / 180.0;
            double cosA = Math.Cos(rad);
            double sinA = Math.Sin(rad);

            for (int i = 0; i < soDinh; i++)
            {
                double xMoi = dsDinh[i].X * cosA - dsDinh[i].Y * sinA;
                double yMoi = dsDinh[i].X * sinA + dsDinh[i].Y * cosA;
                dsDinh[i] = new Diem(xMoi, yMoi);
            }
        }

        public void PhongToThuNho(double k)
        {
            for (int i = 0; i < soDinh; i++)
            {
                dsDinh[i] = new Diem(dsDinh[i].X * k, dsDinh[i].Y * k);
            }
        }
    }

    class TamGiac : DaGiac
    {
        public TamGiac() : base(3) { }

        public override void Ve()
        {
            Console.Write("[Tam Giác] ");
            base.Ve();
        }
    }

    class TuGiac : DaGiac
    {
        public TuGiac() : base(4) { }

        public override void Ve()
        {
            Console.Write("[Tứ Giác]  ");
            base.Ve();
        }
    }

    // Bài 4:
    class NhanVien
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }

        public NhanVien(string maNV, string tenNV)
        {
            MaNV = maNV;
            TenNV = tenNV;
        }
    }

    class HangHoa
    {
        private string maHang;
        private string tenHang;
        private double giaBan;
        private double giaKhuyenMai;

        public HangHoa(string maHang, string tenHang, double giaBan, double giaKhuyenMai)
        {
            this.maHang = maHang;
            this.tenHang = tenHang;
            this.giaBan = giaBan;
            this.giaKhuyenMai = giaKhuyenMai;
        }

        public string MaHang => maHang;
        public string TenHang => tenHang;

        public double LayGiaBan() => giaBan;
        public double LayGiaKhuyenMai() => giaKhuyenMai;
    }

    class HoaDon
    {
        protected NhanVien nhanVien;
        protected List<HangHoa> dsHangHoa;

        public HoaDon(NhanVien nv)
        {
            this.nhanVien = nv;
            this.dsHangHoa = new List<HangHoa>();
        }

        public void ThemHangHoa(HangHoa hh)
        {
            dsHangHoa.Add(hh);
        }

        public virtual double TinhTongTien()
        {
            double tong = 0;
            foreach (HangHoa hh in dsHangHoa)
            {
                tong += hh.LayGiaBan();
            }
            return tong;
        }

        public virtual void InHoaDon()
        {
            Console.WriteLine("=== THÔNG TIN HÓA ĐƠN ===");
            Console.WriteLine($"Nhân viên lập: {nhanVien.TenNV} (Mã: {nhanVien.MaNV})");
            Console.WriteLine("Danh sách mặt hàng:");
            foreach (HangHoa hh in dsHangHoa)
            {
                Console.WriteLine($"  - [{hh.MaHang}] {hh.TenHang} | Giá bán: {hh.LayGiaBan():N0} đ | Giá KM: {hh.LayGiaKhuyenMai():N0} đ");
            }
            Console.WriteLine($"Tổng tiền hóa đơn: {TinhTongTien():N0} đ");
        }
    }

    class HoaDonKhuyenMai : HoaDon
    {
        public bool DuocApDungKhuyenMai { get; set; }

        public HoaDonKhuyenMai(NhanVien nv, bool duocApDungKM) : base(nv)
        {
            this.DuocApDungKhuyenMai = duocApDungKM;
        }

        public int LaySoMatHangDuocGiamGia()
        {
            if (!DuocApDungKhuyenMai) return 0;

            int dem = 0;
            foreach (HangHoa hh in dsHangHoa)
            {
                if (hh.LayGiaKhuyenMai() < hh.LayGiaBan())
                    dem++;
            }
            return dem;
        }

        public double TinhTongTienDuocGiam()
        {
            if (!DuocApDungKhuyenMai) return 0;

            double tongGiam = 0;
            foreach (HangHoa hh in dsHangHoa)
            {
                if (hh.LayGiaKhuyenMai() < hh.LayGiaBan())
                    tongGiam += (hh.LayGiaBan() - hh.LayGiaKhuyenMai());
            }
            return tongGiam;
        }

        public double TinhPhanTramKhuyenMai()
        {
            double tongChuaKM = base.TinhTongTien();
            if (tongChuaKM == 0) return 0;
            return (TinhTongTienDuocGiam() / tongChuaKM) * 100.0;
        }

        public override double TinhTongTien()
        {
            return base.TinhTongTien() - TinhTongTienDuocGiam();
        }

        public override void InHoaDon()
        {
            base.InHoaDon();
            Console.WriteLine($"Áp dụng khuyến mãi: {(DuocApDungKhuyenMai ? "Có" : "Không")}");
            Console.WriteLine($"Số mặt hàng được giảm giá: {LaySoMatHangDuocGiamGia()}");
            Console.WriteLine($"Tổng tiền được giảm: {TinhTongTienDuocGiam():N0} đ");
            Console.WriteLine($"Tỷ lệ khuyến mãi: {TinhPhanTramKhuyenMai():0.##}%");
            Console.WriteLine($"Tổng tiền thanh toán thực tế: {TinhTongTien():N0} đ");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int chon;
            do
            {
                Console.WriteLine("\nCHỌN BÀI TẬP");
                Console.WriteLine("Chương 4:");
                Console.WriteLine("1. Bài 4");
                Console.WriteLine("2. Bài 5");
                Console.WriteLine("Chương 5:");
                Console.WriteLine("3. Bài 1");
                Console.WriteLine("4. Bài 4");
                Console.WriteLine("0. Thoát chương trình");
                Console.Write("=> Nhập lựa chọn của bạn: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    chon = -1;
                }

                Console.WriteLine();
                switch (chon)
                {
                    case 1:
                        GiaoVienTest.Chay();
                        break;

                    case 2:
                        DSThiSinh dsTS = new DSThiSinh();
                        dsTS.Nhap();
                        Console.WriteLine("\n=== DANH SÁCH TOÀN BỘ THÍ SINH ===");
                        dsTS.HienThi();
                        Console.WriteLine("\n=== DANH SÁCH THÍ SINH ĐỖ (TỔNG ĐIỂM >= 15) ===");
                        dsTS.ThiSinhDo();
                        break;

                    case 3:
                        Console.Write("Chọn hình cần nhập (1 - Tam giác, 2 - Tứ giác): ");
                        int loaiHinh = int.Parse(Console.ReadLine());
                        DaGiac hinh = (loaiHinh == 1) ? new TamGiac() : new TuGiac();

                        hinh.Nhap();
                        Console.WriteLine("\n1. Hình ban đầu:");
                        hinh.Ve();

                        Console.Write("\nNhập vector tịnh tiến (dx, dy):\n  dx = ");
                        double dx = double.Parse(Console.ReadLine());
                        Console.Write("  dy = ");
                        double dy = double.Parse(Console.ReadLine());
                        hinh.TinhTien(dx, dy);
                        Console.WriteLine("2. Sau khi tịnh tiến:");
                        hinh.Ve();

                        Console.Write("\nNhập góc quay quanh gốc O (độ): ");
                        double goc = double.Parse(Console.ReadLine());
                        hinh.Quay(goc);
                        Console.WriteLine("3. Sau khi quay:");
                        hinh.Ve();

                        Console.Write("\nNhập hệ số phóng to/thu nhỏ k: ");
                        double k = double.Parse(Console.ReadLine());
                        hinh.PhongToThuNho(k);
                        Console.WriteLine("4. Sau khi phóng to / thu nhỏ:");
                        hinh.Ve();
                        break;

                    case 4:
                        NhanVien nv = new NhanVien("NV01", "Nguyễn Văn A");
                        HangHoa h1 = new HangHoa("HH01", "Bàn phím cơ", 1200000, 950000);
                        HangHoa h2 = new HangHoa("HH02", "Chuột không dây", 500000, 400000);
                        HangHoa h3 = new HangHoa("HH03", "Lót chuột", 150000, 150000);

                        HoaDon hdThuong = new HoaDon(nv);
                        hdThuong.ThemHangHoa(h1);
                        hdThuong.ThemHangHoa(h2);
                        hdThuong.ThemHangHoa(h3);
                        hdThuong.InHoaDon();

                        Console.WriteLine();

                        HoaDonKhuyenMai hdKM = new HoaDonKhuyenMai(nv, true);
                        hdKM.ThemHangHoa(h1);
                        hdKM.ThemHangHoa(h2);
                        hdKM.ThemHangHoa(h3);
                        hdKM.InHoaDon();
                        break;

                    case 0:
                        Console.WriteLine("Đã thoát chương trình.");
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng chọn lại!");
                        break;
                }
            } while (chon != 0);
        }
    }
}