using System;
using System.Text;

namespace BaiTapSapXep_CTDLGT
{
    // Cấu trúc Sinh viên dùng chung cho Bài 1 và Bài 2
    struct SinhVienB12
    {
        public string MaSV;
        public string HoTen;
        public double Diem1;
        public double Diem2;
        public double Diem3;

        public double DiemTB
        {
            get { return (Diem1 + Diem2 + Diem3) / 3.0; }
        }
    }

    // Cấu trúc Sinh viên dùng cho Bài 4
    struct SinhVienB4
    {
        public string MaSV;
        public string Ten;
        public string NgaySinh;
        public string QueQuan;
        public string Lop;
        public double DiemTB;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=======================================================");
                Console.WriteLine("   BÀI TẬP THỰC HÀNH CẤU TRÚC DỮ LIỆU & GIẢI THUẬT");
                Console.WriteLine("=======================================================");
                Console.WriteLine("1. Bài 1: Sắp xếp điểm trung bình sinh viên (Giảm dần)");
                Console.WriteLine("2. Bài 2: Sắp xếp danh sách sinh viên theo Họ Tên (A-Z)");
                Console.WriteLine("3. Bài 3: Sắp xếp dãy số nguyên tăng dần");
                Console.WriteLine("4. Bài 4: Quản lý sinh viên (Sắp xếp đa tiêu chí)");
                Console.WriteLine("0. Thoát chương trình");
                Console.WriteLine("=======================================================");
                Console.Write("Chọn bài tập muốn chạy (0-4): ");

                string chon = Console.ReadLine();
                Console.WriteLine();

                switch (chon)
                {
                    case "1":
                        ChayBai1();
                        break;
                    case "2":
                        ChayBai2();
                        break;
                    case "3":
                        ChayBai3();
                        break;
                    case "4":
                        ChayBai4();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }

                Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu chính...");
                Console.ReadKey();
            }
        }

        // =====================================================================
        // BÀI 1: SẮP XẾP ĐIỂM TRUNG BÌNH CỦA SINH VIÊN (GIẢM DẦN - SELECTION SORT)
        // =====================================================================
        static void ChayBai1()
        {
            Console.WriteLine("--- BÀI 1: SẮP XẾP ĐIỂM TRUNG BÌNH SINH VIÊN (CAO -> THẤP) ---");
            SinhVienB12[] ds = NhapDanhSachB12();

            Console.WriteLine("\nDanh sách trước khi sắp xếp:");
            XuatDanhSachB12(ds);

            // Thuật toán Selection Sort sắp xếp giảm dần theo DiemTB
            for (int i = 0; i < ds.Length - 1; i++)
            {
                int maxIdx = i;
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[j].DiemTB > ds[maxIdx].DiemTB)
                    {
                        maxIdx = j;
                    }
                }
                if (maxIdx != i)
                {
                    HoanDoiB12(ref ds[i], ref ds[maxIdx]);
                }
            }

            Console.WriteLine("\nDanh sách SAU KHI sắp xếp theo Điểm TB giảm dần:");
            XuatDanhSachB12(ds);
        }

        // =====================================================================
        // BÀI 2: SẮP XẾP THEO HỌ TÊN CỦA SINH VIÊN (BUBBLE SORT + CompareTo)
        // =====================================================================
        static void ChayBai2()
        {
            Console.WriteLine("--- BÀI 2: SẮP XẾP SINH VIÊN THEO HỌ TÊN (A -> Z) ---");
            SinhVienB12[] ds = NhapDanhSachB12();

            Console.WriteLine("\nDanh sách trước khi sắp xếp:");
            XuatDanhSachB12(ds);

            // Thuật toán Bubble Sort sử dụng string.CompareTo
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = 0; j < ds.Length - i - 1; j++)
                {
                    // So sánh chuỗi không phân biệt hoa thường
                    if (string.Compare(ds[j].HoTen, ds[j + 1].HoTen, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        HoanDoiB12(ref ds[j], ref ds[j + 1]);
                    }
                }
            }

            Console.WriteLine("\nDanh sách SAU KHI sắp xếp theo Họ Tên (Alphabet):");
            XuatDanhSachB12(ds);
        }

        // Các hàm hỗ trợ chung cho Bài 1 & Bài 2
        static SinhVienB12[] NhapDanhSachB12()
        {
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine());
            SinhVienB12[] arr = new SinhVienB12[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhập thông tin sinh viên thứ {i + 1}:");
                Console.Write(" - Mã SV: ");
                arr[i].MaSV = Console.ReadLine();
                Console.Write(" - Họ tên: ");
                arr[i].HoTen = Console.ReadLine();
                Console.Write(" - Điểm môn 1: ");
                arr[i].Diem1 = double.Parse(Console.ReadLine());
                Console.Write(" - Điểm môn 2: ");
                arr[i].Diem2 = double.Parse(Console.ReadLine());
                Console.Write(" - Điểm môn 3: ");
                arr[i].Diem3 = double.Parse(Console.ReadLine());
            }
            return arr;
        }

        static void XuatDanhSachB12(SinhVienB12[] arr)
        {
            Console.WriteLine("{0,-12} | {1,-25} | {2,6} | {3,6} | {4,6} | {5,8}",
                "Mã SV", "Họ Tên", "Môn 1", "Môn 2", "Môn 3", "Điểm TB");
            Console.WriteLine(new string('-', 76));
            foreach (var sv in arr)
            {
                Console.WriteLine("{0,-12} | {1,-25} | {2,6:F1} | {3,6:F1} | {4,6:F1} | {5,8:F2}",
                    sv.MaSV, sv.HoTen, sv.Diem1, sv.Diem2, sv.Diem3, sv.DiemTB);
            }
        }

        static void HoanDoiB12(ref SinhVienB12 a, ref SinhVienB12 b)
        {
            SinhVienB12 temp = a;
            a = b;
            b = temp;
        }

        // =====================================================================
        // BÀI 3: SẮP XẾP DÃY SỐ NGUYÊN (INSERTION SORT)
        // =====================================================================
        static void ChayBai3()
        {
            Console.WriteLine("--- BÀI 3: SẮP XẾP DÃY SỐ NGUYÊN TĂNG DẦN ---");
            Console.Write("Nhập số lượng phần tử của mảng: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"arr[{i}] = ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("\nMảng ban đầu: ");
            InMangNguyen(arr);

            // Gọi hàm sắp xếp (Insertion Sort)
            InsertionSort(arr);

            Console.Write("Mảng sau khi sắp xếp tăng dần: ");
            InMangNguyen(arr);
        }

        static void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        static void InMangNguyen(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }

        // =====================================================================
        // BÀI 4: QUẢN LÝ SINH VIÊN (SẮP XẾP THEO TÊN, MÃ SV, ĐIỂM TB)
        // =====================================================================
        static void ChayBai4()
        {
            SinhVienB4[] dsSV = null;

            while (true)
            {
                Console.WriteLine("\n--- BÀI 4: QUẢN LÝ SINH VIÊN ---");
                Console.WriteLine("1. Nhập danh sách sinh viên");
                Console.WriteLine("2. Hiển thị danh sách sinh viên");
                Console.WriteLine("3. Sắp xếp theo Tên (Alphabet)");
                Console.WriteLine("4. Sắp xếp theo Mã SV (Tăng dần)");
                Console.WriteLine("5. Sắp xếp theo Điểm TB (Giảm dần)");
                Console.WriteLine("0. Quay lại menu chính");
                Console.Write("Chọn chức năng: ");
                string chon = Console.ReadLine();

                if (chon == "0") break;

                switch (chon)
                {
                    case "1":
                        dsSV = NhapDanhSachB4();
                        break;
                    case "2":
                        HienThiDanhSachB4(dsSV);
                        break;
                    case "3":
                        if (KiemTraRong(dsSV))
                        {
                            SapXepTheoTenB4(dsSV);
                            Console.WriteLine("\nĐã sắp xếp theo Tên (A-Z):");
                            HienThiDanhSachB4(dsSV);
                        }
                        break;
                    case "4":
                        if (KiemTraRong(dsSV))
                        {
                            SapXepTheoMaSVB4(dsSV);
                            Console.WriteLine("\nĐã sắp xếp theo Mã SV (Tăng dần):");
                            HienThiDanhSachB4(dsSV);
                        }
                        break;
                    case "5":
                        if (KiemTraRong(dsSV))
                        {
                            SapXepTheoDiemTBB4(dsSV);
                            Console.WriteLine("\nĐã sắp xếp theo Điểm TB (Giảm dần):");
                            HienThiDanhSachB4(dsSV);
                        }
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }

        static bool KiemTraRong(SinhVienB4[] ds)
        {
            if (ds == null || ds.Length == 0)
            {
                Console.WriteLine("Danh sách đang trống! Vui lòng chọn chức năng 1 để nhập trước.");
                return false;
            }
            return true;
        }

        static SinhVienB4[] NhapDanhSachB4()
        {
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine());
            SinhVienB4[] ds = new SinhVienB4[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nNhập sinh viên thứ {i + 1}:");
                Console.Write(" - Mã sinh viên: ");
                ds[i].MaSV = Console.ReadLine();
                Console.Write(" - Tên: ");
                ds[i].Ten = Console.ReadLine();
                Console.Write(" - Ngày sinh: ");
                ds[i].NgaySinh = Console.ReadLine();
                Console.Write(" - Quê quán: ");
                ds[i].QueQuan = Console.ReadLine();
                Console.Write(" - Lớp: ");
                ds[i].Lop = Console.ReadLine();
                Console.Write(" - Điểm TB: ");
                ds[i].DiemTB = double.Parse(Console.ReadLine());
            }
            return ds;
        }

        static void HienThiDanhSachB4(SinhVienB4[] ds)
        {
            if (!KiemTraRong(ds)) return;

            Console.WriteLine("\n{0,-12} | {1,-20} | {2,-12} | {3,-15} | {4,-10} | {5,8}",
                "Mã SV", "Tên", "Ngày sinh", "Quê quán", "Lớp", "Điểm TB");
            Console.WriteLine(new string('-', 90));
            foreach (var sv in ds)
            {
                Console.WriteLine("{0,-12} | {1,-20} | {2,-12} | {3,-15} | {4,-10} | {5,8:F2}",
                    sv.MaSV, sv.Ten, sv.NgaySinh, sv.QueQuan, sv.Lop, sv.DiemTB);
            }
        }

        static void HoanDoiB4(ref SinhVienB4 a, ref SinhVienB4 b)
        {
            SinhVienB4 temp = a;
            a = b;
            b = temp;
        }

        // Sắp xếp theo Tên (Alphabet) - Selection Sort
        static void SapXepTheoTenB4(SinhVienB4[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (string.Compare(ds[j].Ten, ds[minIdx].Ten, StringComparison.CurrentCultureIgnoreCase) < 0)
                    {
                        minIdx = j;
                    }
                }
                if (minIdx != i) HoanDoiB4(ref ds[i], ref ds[minIdx]);
            }
        }

        // Sắp xếp theo Mã SV (Tăng dần) - Bubble Sort
        static void SapXepTheoMaSVB4(SinhVienB4[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = 0; j < ds.Length - i - 1; j++)
                {
                    if (string.Compare(ds[j].MaSV, ds[j + 1].MaSV, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        HoanDoiB4(ref ds[j], ref ds[j + 1]);
                    }
                }
            }
        }

        // Sắp xếp theo Điểm TB (Giảm dần) - Selection Sort
        static void SapXepTheoDiemTBB4(SinhVienB4[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                int maxIdx = i;
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[j].DiemTB > ds[maxIdx].DiemTB)
                    {
                        maxIdx = j;
                    }
                }
                if (maxIdx != i) HoanDoiB4(ref ds[i], ref ds[maxIdx]);
            }
        }
    }
}