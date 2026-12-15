using System;
using System.Collections.Generic;
using System.Text;

namespace DaoDuyAnh_10125018_OOP
{
    //Bài 1
    abstract class MonHoc
    {
        public string MaMon { get; set; }
        public string TenMon { get; set; }
        public string HeDaoTao { get; set; }
        public double DiemThi { get; set; }

        public virtual void Nhap()
        {
            Console.Write("Nhập mã môn: ");
            MaMon = Console.ReadLine();
            Console.Write("Nhập tên môn: ");
            TenMon = Console.ReadLine();
            Console.Write("Nhập điểm thi (DT): ");
            DiemThi = double.Parse(Console.ReadLine());
        }

        public abstract double TinhDiem();
        public abstract string LayCongThuc();

        public void Xuat()
        {
            Console.WriteLine($"{MaMon}\t{TenMon}\t{HeDaoTao}\t{LayCongThuc()}\t=> Điểm: {TinhDiem():0.##}");
        }
    }

    class MonHocDaiHocCaoDang : MonHoc
    {
        public double TBCTP { get; set; }

        public MonHocDaiHocCaoDang()
        {
            HeDaoTao = "Đại học - Cao đẳng";
        }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập trung bình điểm thành phần (TBCTP): ");
            TBCTP = double.Parse(Console.ReadLine());
        }

        public override double TinhDiem()
        {
            return (TBCTP + DiemThi) / 2.0;
        }

        public override string LayCongThuc()
        {
            return "(TBCTP + DT) / 2";
        }
    }

    class MonHocTrungCap : MonHoc
    {
        public double TBCKT { get; set; }

        public MonHocTrungCap()
        {
            HeDaoTao = "Trung cấp chuyên nghiệp";
        }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập trung bình kiểm tra (TBCKT): ");
            TBCKT = double.Parse(Console.ReadLine());
        }

        public override double TinhDiem()
        {
            return (TBCKT + 2 * DiemThi) / 3.0;
        }

        public override string LayCongThuc()
        {
            return "(TBCKT + 2 * DT) / 3";
        }
    }

    //Bài 2
    abstract class CaNhan
    {
        public string HoTen { get; set; }
        public string NgaySinh { get; set; }

        public virtual void Nhap()
        {
            Console.Write("Nhập họ tên: ");
            HoTen = Console.ReadLine();
            Console.Write("Nhập ngày sinh (dd/MM/yyyy): ");
            NgaySinh = Console.ReadLine();
        }

        public abstract bool DuocKhenThuong();
        public abstract void Xuat();
    }

    class GiaoVienKT : CaNhan
    {
        public string Khoa { get; set; }
        public int SoDeTaiCapTruongTroLen { get; set; }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập khoa công tác: ");
            Khoa = Console.ReadLine();
            Console.Write("Nhập số đề tài NCKH cấp trường trở lên: ");
            SoDeTaiCapTruongTroLen = int.Parse(Console.ReadLine());
        }

        public override bool DuocKhenThuong()
        {
            return SoDeTaiCapTruongTroLen >= 1;
        }

        public override void Xuat()
        {
            Console.WriteLine($"Giáo viên\t{HoTen}\t{NgaySinh}\tKhoa: {Khoa}\tSố đề tài: {SoDeTaiCapTruongTroLen}");
        }
    }

    class SinhVienKT : CaNhan
    {
        public string Lop { get; set; }
        public double DiemTrungBinh { get; set; }

        public override void Nhap()
        {
            base.Nhap();
            Console.Write("Nhập lớp: ");
            Lop = Console.ReadLine();
            Console.Write("Nhập điểm trung bình cả năm: ");
            DiemTrungBinh = double.Parse(Console.ReadLine());
        }

        public override bool DuocKhenThuong()
        {
            return DiemTrungBinh >= 9.0;
        }

        public override void Xuat()
        {
            Console.WriteLine($"Sinh viên\t{HoTen}\t{NgaySinh}\tLớp: {Lop}\tĐTB: {DiemTrungBinh:0.##}");
        }
    }

    //Bài 3
    abstract class HangHoaTapHoa
    {
        public string TenHang { get; set; }
        public double GiaNhap { get; set; }
        public int SoLuong { get; set; }

        public virtual void Nhap()
        {
            Console.Write("Nhập tên hàng: ");
            TenHang = Console.ReadLine();
            Console.Write("Nhập giá nhập: ");
            GiaNhap = double.Parse(Console.ReadLine());
            Console.Write("Nhập số lượng: ");
            SoLuong = int.Parse(Console.ReadLine());
        }

        public abstract double TinhGiaBan();

        // b) Tính lãi của mặt hàng = (giá bán - giá nhập) * số lượng
        public double TinhLai()
        {
            return (TinhGiaBan() - GiaNhap) * SoLuong;
        }

        // c) Phương thức InThongTin
        public virtual void InThongTin()
        {
            Console.WriteLine($"Tên hàng: {TenHang} | Giá nhập: {GiaNhap:N0} | Giá bán: {TinhGiaBan():N0} | SL: {SoLuong} | Tiền lãi: {TinhLai():N0}");
        }
    }

    class HangCongTy : HangHoaTapHoa
    {
        public override double TinhGiaBan()
        {
            return GiaNhap * (1 + 0.1);
        }

        public override void InThongTin()
        {
            Console.Write("[Hàng công ty] ");
            base.InThongTin();
        }
    }

    class HangTuDo : HangHoaTapHoa
    {
        public override double TinhGiaBan()
        {
            return GiaNhap + 10;
        }

        public override void InThongTin()
        {
            Console.Write("[Hàng tự do]   ");
            base.InThongTin();
        }
    }

    //Bài 4
    abstract class GiaoVienCap3
    {
        public string HoTen { get; set; }
        public double HeSoLuong { get; set; }
        public double PhuCap { get; set; }
        public double SoNamCongTac { get; set; }

        public virtual void Nhap()
        {
            Console.Write("Nhập họ tên giáo viên: ");
            HoTen = Console.ReadLine();
            Console.Write("Nhập hệ số lương: ");
            HeSoLuong = double.Parse(Console.ReadLine());
            Console.Write("Nhập phụ cấp: ");
            PhuCap = double.Parse(Console.ReadLine());
            Console.Write("Nhập số năm công tác: ");
            SoNamCongTac = double.Parse(Console.ReadLine());
        }

        public abstract double TinhLuong();
        public abstract string LayLoaiGiaoVien();

        public void Xuat()
        {
            Console.WriteLine($"{HoTen}\t{SoNamCongTac}\t{LayLoaiGiaoVien()}\t{TinhLuong():N0} đ");
        }
    }

    class GiaoVienBienChe : GiaoVienCap3
    {
        public override double TinhLuong()
        {
            return (1 + PhuCap) * 1800000;
        }

        public override string LayLoaiGiaoVien()
        {
            return "Giáo viên biên chế";
        }
    }

    class GiaoVienHopDong : GiaoVienCap3
    {
        public override double TinhLuong()
        {
            return (1 + PhuCap) * 1800000 * 0.8;
        }

        public override string LayLoaiGiaoVien()
        {
            return "Giáo viên hợp đồng";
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
                Console.WriteLine("\n------Hãy chọn bài------");
                Console.WriteLine("1. Bài 1");
                Console.WriteLine("2. Bài 2");
                Console.WriteLine("3. Bài 3");
                Console.WriteLine("4. Bài 4");
                Console.WriteLine("0. Thoát");
                Console.Write("=> Nhập lựa chọn của bạn: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    chon = -1;
                }

                Console.WriteLine();
                switch (chon)
                {
                    case 1:
                        ChayBai1();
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
                    case 0:
                        Console.WriteLine("Đã thoát chương trình.");
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng nhập lại!");
                        break;
                }
            } while (chon != 0);
        }

        static void ChayBai1()
        {
            List<MonHoc> dsMonHoc = new List<MonHoc>();
            Console.Write("Nhập số lượng môn học: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhập môn học thứ {i + 1} ---");
                Console.Write("Chọn hệ đào tạo (1 - Đại học/Cao đẳng, 2 - Trung cấp chuyên nghiệp): ");
                int loai = int.Parse(Console.ReadLine());

                MonHoc mh = (loai == 1) ? new MonHocDaiHocCaoDang() : new MonHocTrungCap();
                mh.Nhap();
                dsMonHoc.Add(mh);
            }

            Console.WriteLine("\nDanh sách thông tin các môn học");
            Console.WriteLine("Mã môn\tTên môn\tHệ đào tạo\tCông thức tính điểm");
            foreach (MonHoc mh in dsMonHoc)
            {
                mh.Xuat();
            }
        }

        static void ChayBai2()
        {
            List<CaNhan> dsCaNhan = new List<CaNhan>();
            Console.Write("Nhập số lượng cá nhân (Giáo viên & Sinh viên): ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhập cá nhân thứ {i + 1} ---");
                Console.Write("Đối tượng (1 - Giáo viên, 2 - Sinh viên): ");
                int loai = int.Parse(Console.ReadLine());

                CaNhan cn = (loai == 1) ? new GiaoVienKT() : new SinhVienKT();
                cn.Nhap();
                dsCaNhan.Add(cn);
            }

            Console.WriteLine("\nDanh sách cá nhân khen thưởng");
            bool coKhenThuong = false;
            foreach (CaNhan cn in dsCaNhan)
            {
                if (cn.DuocKhenThuong())
                {
                    cn.Xuat();
                    coKhenThuong = true;
                }
            }

            if (!coKhenThuong)
            {
                Console.WriteLine("Không có cá nhân nào đạt điều kiện khen thưởng.");
            }
        }

        static void ChayBai3()
        {
            List<HangHoaTapHoa> dsHang = new List<HangHoaTapHoa>();
            Console.Write("Nhập số lượng mặt hàng: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhập mặt hàng thứ {i + 1} ---");
                Console.Write("Loại hàng (1 - Hàng công ty, 2 - Hàng tự do): ");
                int loai = int.Parse(Console.ReadLine());

                HangHoaTapHoa hh = (loai == 1) ? new HangCongTy() : new HangTuDo();
                hh.Nhap();
                dsHang.Add(hh);
            }

            Console.WriteLine("\nDanh sách hàng hóa trong cửa hàng");
            double tongLai = 0;
            foreach (HangHoaTapHoa hh in dsHang)
            {
                hh.InThongTin();
                tongLai += hh.TinhLai();
            }
            Console.WriteLine($"=> Tổng tiền lãi của tất cả mặt hàng: {tongLai:N0}");
        }

        static void ChayBai4()
        {
            List<GiaoVienCap3> dsGV = new List<GiaoVienCap3>();
            Console.Write("Nhập số lượng giáo viên: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhập giáo viên thứ {i + 1} ---");
                Console.Write("Loại giáo viên (1 - Biên chế, 2 - Hợp đồng): ");
                int loai = int.Parse(Console.ReadLine());

                GiaoVienCap3 gv = (loai == 1) ? new GiaoVienBienChe() : new GiaoVienHopDong();
                gv.Nhap();
                dsGV.Add(gv);
            }

            Console.WriteLine("\nDanh sách thông tin giáo viên");
            Console.WriteLine("Họ tên\tSố năm công tác\tLoại giáo viên\tLương");
            foreach (GiaoVienCap3 gv in dsGV)
            {
                gv.Xuat();
            }
        }
    }
}