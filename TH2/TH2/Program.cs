using System;
using System.Text;

namespace BaiTap
{
    //Bài 2:
    public class ThuVien
    {
        private string tenSach;
        private string maSach;
        private string tacGia;
        private int soLuong;

        public string TenSach { get => tenSach; set => tenSach = value; }
        public string MaSach { get => maSach; set => maSach = value; }
        public string TacGia { get => tacGia; set => tacGia = value; }
        public int SoLuong { get => soLuong; set => soLuong = value >= 0 ? value : 0; }

        // Default constructor
        public ThuVien()
        {
            tenSach = "Chưa xác định";
            maSach = "S000";
            tacGia = "Chưa rõ";
            soLuong = 0;
        }

        // Constructor có tham số
        public ThuVien(string tenSach, string maSach, string tacGia, int soLuong)
        {
            this.tenSach = tenSach;
            this.maSach = maSach;
            this.tacGia = tacGia;
            this.soLuong = soLuong >= 0 ? soLuong : 0;
        }

        // Kiểm tra số lượng sách còn lại trong thư viện
        public int kiemTraSoLuong()
        {
            return soLuong;
        }

        // Thêm số lượng sách vào thư viện
        public void themSach(int soLuongThem)
        {
            if (soLuongThem > 0)
            {
                soLuong += soLuongThem;
                Console.WriteLine($"-> Đã thêm {soLuongThem} cuốn '{tenSach}'. Tổng hiện tại: {soLuong}");
            }
            else
            {
                Console.WriteLine("-> Số lượng sách thêm vào phải lớn hơn 0!");
            }
        }

        // Hiển thị thông tin của sách
        public void hienThiThongTin()
        {
            Console.WriteLine($"Mã sách: {maSach} | Tên sách: {tenSach} | Tác giả: {tacGia} | Số lượng tồn: {soLuong}");
        }
    }

    //Bài 3:
    public class SinhVien
    {
        private string hoTen;
        private string maSV;
        private double diemToan;
        private double diemVan;

        public string HoTen { get => hoTen; set => hoTen = value; }
        public string MaSV { get => maSV; set => maSV = value; }
        public double DiemToan { get => diemToan; set => diemToan = value; }
        public double DiemVan { get => diemVan; set => diemVan = value; }

        // Default constructor
        public SinhVien()
        {
            hoTen = "";
            maSV = "";
            diemToan = 0;
            diemVan = 0;
        }

        // Constructor có tham số
        public SinhVien(string hoTen, string maSV, double diemToan, double diemVan)
        {
            this.hoTen = hoTen;
            this.maSV = maSV;
            this.diemToan = diemToan;
            this.diemVan = diemVan;
        }

        // Tính và trả về điểm trung bình của sinh viên
        public double tinhDiemTrungBinh()
        {
            return (diemToan + diemVan) / 2.0;
        }

        // Hiển thị thông tin sinh viên và điểm trung bình
        public void hienThiThongTin()
        {
            Console.WriteLine($"MSV: {maSV} | Họ tên: {hoTen} | Toán: {diemToan:F1} | Văn: {diemVan:F1} | Điểm TB: {tinhDiemTrungBinh():F2}");
        }
    }

    //Bài 4:
    public class NhanVien
    {
        private string hoTen;
        private string maNV;
        private double luongCoBan;
        private int soNgayCong;

        public string HoTen { get => hoTen; set => hoTen = value; }
        public string MaNV { get => maNV; set => maNV = value; }
        public double LuongCoBan { get => luongCoBan; set => luongCoBan = value; }
        public int SoNgayCong { get => soNgayCong; set => soNgayCong = value; }

        // Default constructor
        public NhanVien()
        {
            hoTen = "";
            maNV = "";
            luongCoBan = 0;
            soNgayCong = 0;
        }

        // Constructor có tham số
        public NhanVien(string hoTen, string maNV, double luongCoBan, int soNgayCong)
        {
            this.hoTen = hoTen;
            this.maNV = maNV;
            this.luongCoBan = luongCoBan;
            this.soNgayCong = soNgayCong;
        }

        // Tính toán và trả về tổng lương dựa trên số ngày làm việc và lương cơ bản
        public double tinhLuong()
        {
            return luongCoBan * soNgayCong;
        }

        // Hiển thị thông tin nhân viên và lương của họ
        public void hienThiThongTin()
        {
            Console.WriteLine($"Mã NV: {maNV} | Họ tên: {hoTen} | Lương CB/ngày: {luongCoBan:N0} VNĐ | Ngày công: {soNgayCong} | Tổng lương: {tinhLuong():N0} VNĐ");
        }
    }

    //Bài 5:
    public class SanPham
    {
        private string tenSP;
        private string maSP;
        private double giaBan;
        private int soLuongTon;

        public string TenSP { get => tenSP; set => tenSP = value; }
        public string MaSP { get => maSP; set => maSP = value; }
        public double GiaBan { get => giaBan; set => giaBan = value; }
        public int SoLuongTon { get => soLuongTon; set => soLuongTon = value; }

        // Default constructor
        public SanPham()
        {
            tenSP = "Chưa đặt tên";
            maSP = "SP00";
            giaBan = 0;
            soLuongTon = 0;
        }

        // Constructor có tham số
        public SanPham(string tenSP, string maSP, double giaBan, int soLuongTon)
        {
            this.tenSP = tenSP;
            this.maSP = maSP;
            this.giaBan = giaBan;
            this.soLuongTon = soLuongTon;
        }

        // Copy constructor
        public SanPham(SanPham other)
        {
            this.tenSP = other.tenSP;
            this.maSP = other.maSP;
            this.giaBan = other.giaBan;
            this.soLuongTon = other.soLuongTon;
        }

        // Kiểm tra xem sản phẩm có cần đặt hàng thêm dựa trên số lượng tồn kho (ngưỡng < 10)
        public bool kiemTraDatHang()
        {
            return soLuongTon < 10;
        }

        // Hiển thị thông tin của sản phẩm
        public void hienThiThongTin()
        {
            string trangThai = kiemTraDatHang() ? "Cần nhập thêm hàng!" : "Tồn kho ổn định";
            Console.WriteLine($"Mã SP: {maSP} | Tên SP: {tenSP} | Giá bán: {giaBan:N0} VNĐ | Tồn kho: {soLuongTon} ({trangThai})");
        }
    }

    //Minh họa
    class Program
    {
        static void ChayBai2()
        {
            Console.WriteLine("\n--- BÀI TẬP 2:---");
            ThuVien sach1 = new ThuVien();
            Console.WriteLine("Sách 1 (Default Constructor):");
            sach1.hienThiThongTin();

            ThuVien sach2 = new ThuVien("Lập trình hướng đối tượng C#", "IT101", "Nguyễn Văn An", 15);
            Console.WriteLine("\nSách 2 (Constructor có tham số):");
            sach2.hienThiThongTin();

            Console.WriteLine($"\nKiểm tra số lượng sách 2 hiện có: {sach2.kiemTraSoLuong()} cuốn");
            sach2.themSach(10);
            sach2.hienThiThongTin();
        }

        static void ChayBai3()
        {
            Console.WriteLine("\n--- BÀI TẬP 3:---");
            SinhVien sv1 = new SinhVien();
            sv1.MaSV = "10125001";
            sv1.HoTen = "Trần Thị Bình";
            sv1.DiemToan = 8.0;
            sv1.DiemVan = 7.5;

            SinhVien sv2 = new SinhVien("Đào Duy Anh", "10125018", 9.0, 8.5);

            sv1.hienThiThongTin();
            sv2.hienThiThongTin();
        }

        static void ChayBai4()
        {
            Console.WriteLine("\n--- BÀI TẬP 4:---");
            NhanVien nv1 = new NhanVien();
            nv1.MaNV = "NV01";
            nv1.HoTen = "Lê Hoàng Nam";
            nv1.LuongCoBan = 350000;
            nv1.SoNgayCong = 24;

            NhanVien nv2 = new NhanVien("Đào Duy Anh", "NV02", 450000, 26);

            nv1.hienThiThongTin();
            nv2.hienThiThongTin();
        }

        static void ChayBai5()
        {
            Console.WriteLine("\n--- BÀI TẬP 5:---");
            SanPham sp1 = new SanPham();
            Console.WriteLine("Sản phẩm 1 (Default Constructor):");
            sp1.hienThiThongTin();

            SanPham sp2 = new SanPham("Bàn phím cơ AKKO", "SP01", 1250000, 6);
            Console.WriteLine("\nSản phẩm 2 (Constructor có tham số):");
            sp2.hienThiThongTin();

            SanPham sp3 = new SanPham(sp2);
            sp3.MaSP = "SP01_COPY";
            sp3.SoLuongTon = 25;
            Console.WriteLine("\nSản phẩm 3 (Copy Constructor từ SP2):");
            sp3.hienThiThongTin();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int chon;

            do
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("            MINH HỌA BÀI TẬP ");
                Console.WriteLine("==========================================");
                Console.WriteLine("  2. Chạy Bài tập 2");
                Console.WriteLine("  3. Chạy Bài tập 3");
                Console.WriteLine("  4. Chạy Bài tập 4");
                Console.WriteLine("  5. Chạy Bài tập 5");
                Console.WriteLine("  1. Chạy lần lượt");
                Console.WriteLine("  0. Thoát");
                Console.Write("Nhập lựa chọn của bạn: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    chon = -1;
                }

                switch (chon)
                {
                    case 1:
                        ChayBai2();
                        ChayBai3();
                        ChayBai4();
                        ChayBai5();
                        break;
                    case 2:
                        ChayBai2();
                        break;
                    case 3:
                        ChayBai3();
                        break;
                    case 4:
                        ChayBai4();
                        break;
                    case 5:
                        ChayBai5();
                        break;
                    case 0:
                        Console.WriteLine("Đã thoát chương trình.");
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng nhập lại!");
                        break;
                }
            } while (chon != 0);
        }
    }
}