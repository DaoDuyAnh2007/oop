using System;
using System.Collections.Generic;

public class DiemDanh
{
    private DateTime ngayDiemDanh;
    private List<string> danhSachHocSinh;

    public DiemDanh(DateTime ngayDiemDanh)
    {
        this.ngayDiemDanh = ngayDiemDanh;
        this.danhSachHocSinh = new List<string>();
    }

    public void themHocSinh(string hocSinh)
    {
        if (!string.IsNullOrWhiteSpace(hocSinh) && !danhSachHocSinh.Contains(hocSinh))
        {
            danhSachHocSinh.Add(hocSinh);
        }
    }

    public List<string> kiemTraVangMat(List<string> danhSachLop)
    {
        List<string> dsVang = new List<string>();
        foreach (string hs in danhSachLop)
        {
            if (!danhSachHocSinh.Contains(hs))
            {
                dsVang.Add(hs);
            }
        }
        return dsVang;
    }

    public void hienThiDanhSach()
    {
        Console.WriteLine($"--- ĐIỂM DANH NGÀY {ngayDiemDanh:dd/MM/yyyy} ---");
        Console.WriteLine("Danh sách học sinh có mặt:");
        foreach (string hs in danhSachHocSinh)
        {
            Console.WriteLine($" - {hs}");
        }
    }
}
public class SinhVien
{
    private string hoTen;
    private string maSV;
    private double diemToan;
    private double diemVan;

    public SinhVien(string hoTen, string maSV, double diemToan, double diemVan)
    {
        this.hoTen = hoTen;
        this.maSV = maSV;
        this.diemToan = diemToan;
        this.diemVan = diemVan;
    }

    public double tinhDiemTrungBinh()
    {
        return (diemToan + diemVan) / 2.0;
    }

    public void hienThiThongTin()
    {
        Console.WriteLine("--- THÔNG TIN SINH VIÊN ---");
        Console.WriteLine($"Mã SV: {maSV} | Họ tên: {hoTen}");
        Console.WriteLine($"Điểm Toán: {diemToan} | Điểm Văn: {diemVan} | ĐTB: {tinhDiemTrungBinh():F2}");
    }
}

public class NhanVien
{
    private string hoTen;
    private string maNV;
    private double luongCoBan;
    private int soNgayCong;

    public NhanVien(string hoTen, string maNV, double luongCoBan, int soNgayCong)
    {
        this.hoTen = hoTen;
        this.maNV = maNV;
        this.luongCoBan = luongCoBan;
        this.soNgayCong = soNgayCong;
    }

    public double tinhLuong()
    {
        return luongCoBan * soNgayCong;
    }

    public void hienThiThongTin()
    {
        Console.WriteLine("--- THÔNG TIN NHÂN VIÊN ---");
        Console.WriteLine($"Mã NV: {maNV} | Họ tên: {hoTen}");
        Console.WriteLine($"Lương cơ bản: {luongCoBan:N0} đ | Số ngày công: {soNgayCong} | Tổng lương: {tinhLuong():N0} đ");
    }
}

public class SanPham
{
    private string tenSP;
    private string maSP;
    private double giaBan;
    private int soLuongTon;

    public SanPham(string tenSP, string maSP, double giaBan, int soLuongTon)
    {
        this.tenSP = tenSP;
        this.maSP = maSP;
        this.giaBan = giaBan;
        this.soLuongTon = soLuongTon;
    }

    public bool kiemTraDatHang()
    {
        return soLuongTon < 10;
    }

    public void hienThiThongTin()
    {
        Console.WriteLine("--- THÔNG TIN SẢN PHẨM ---");
        Console.WriteLine($"Mã SP: {maSP} | Tên SP: {tenSP}");
        Console.WriteLine($"Giá bán: {giaBan:N0} đ | Tồn kho: {soLuongTon}");
        Console.WriteLine($"Trạng thái: {(kiemTraDatHang() ? "Cần đặt hàng thêm!" : "Đủ hàng trong kho")}");
    }
}

public class HocPhan
{
    private string tenHP;
    private string maHP;
    private int soTinChi;
    private double diemThi;

    public HocPhan(string tenHP, string maHP, int soTinChi, double diemThi)
    {
        this.tenHP = tenHP;
        this.maHP = maHP;
        this.soTinChi = soTinChi;
        this.diemThi = diemThi;
    }

    public bool kiemTraQuaMon()
    {
        return diemThi >= 4.0;
    }

    public void hienThiThongTin()
    {
        Console.WriteLine("--- THÔNG TIN HỌC PHẦN ---");
        Console.WriteLine($"Mã HP: {maHP} | Tên HP: {tenHP} | Số tín chỉ: {soTinChi}");
        Console.WriteLine($"Điểm thi: {diemThi:F1} | Kết quả: {(kiemTraQuaMon() ? "Qua môn" : "Trượt môn")}");
    }
}

class Program
{
    public static void Bai1()
    {
        List<string> dsLop = new List<string> { "Nguyễn Viết An", "Đào Duy Anh", "Vũ Đức Anh", "Lê Hải Nam" };
        DiemDanh dd = new DiemDanh(DateTime.Now);
        dd.themHocSinh("Đào Duy Anh");
        dd.themHocSinh("Vũ Đức Anh");
        dd.hienThiDanhSach();
        Console.WriteLine("Học sinh vắng mặt: " + string.Join(", ", dd.kiemTraVangMat(dsLop)) + "\n");
    }

    public static void Bai2()
    {
        SinhVien sv = new SinhVien("Đào Duy Anh", "10125018", 8.5, 7.5);
        sv.hienThiThongTin();
        Console.WriteLine();
    }

    public static void Bai3()
    {
        NhanVien nv = new NhanVien("Đào Duy Anh", "NV01", 500000, 22);
        nv.hienThiThongTin();
        Console.WriteLine();
    }

    public static void Bai4()
    {
        SanPham sp = new SanPham("Bàn phím cơ", "SP01", 1200000, 5);
        sp.hienThiThongTin();
        Console.WriteLine();
    }

    public static void Bai5()
    {
        HocPhan hp = new HocPhan("Lập trình Hướng đối tượng", "OOP202", 3, 8.0);
        hp.hienThiThongTin();
    }

    static void Main(string[] args)
    {
        Console.WriteLine("                           Bài 1                               ");
        Console.WriteLine();
        Bai1();
        Console.WriteLine("==============================================");
        Console.WriteLine("                           Bài 2                               ");
        Console.WriteLine();
        Bai2();
        Console.WriteLine("==============================================");
        Console.WriteLine("                           Bài 3                               ");
        Console.WriteLine();
        Bai3();
        Console.WriteLine("==============================================");
        Console.WriteLine("                           Bài 4                               ");
        Console.WriteLine();
        Bai4();
        Console.WriteLine("==============================================");
        Console.WriteLine("                           Bài 5                               ");
        Console.WriteLine();
        Bai5();


        Console.ReadKey();
    }
}