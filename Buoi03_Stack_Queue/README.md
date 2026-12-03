- Họ tên: Trần Văn Hoàn
- MSV: 10125141
- Lớp: 124251

## Bài đã làm

### Phần 1: Mảng 1 chiều, Struct, Ma trận & Danh sách liên kết đơn (`Program.cs`)

| Bài | Nội dung                                                                                                                                                                                                           |
| --- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1   | Mảng 1 chiều số nguyên: Nhập mảng, hiển thị danh sách ban đầu, chèn giá trị `x` vào vị trí `k` và in danh sách sau khi chèn                                                                                        |
| 2   | Quản lý danh sách `NhanVien` (`struct`): Tính tổng thực lĩnh, tìm nhân viên lương cơ bản thấp nhất, đếm thưởng `>= 1.200.000`, sắp xếp theo phòng ban (giảm dần theo mã NV nếu cùng phòng) và tăng 5% lương cơ bản |
| 3   | Ma trận vuông `n x n` (`0 <= n < 100`): Tính tổng ma trận, tìm giá trị dương nhỏ nhất, tính tổng đường chéo phụ và kiểm tra đường chéo chính tăng dần                                                              |
| 4   | Danh sách liên kết đơn số nguyên dương (`pHead`): Thêm cuối, hiển thị danh sách, đếm số phần tử bằng `x`, tìm số dương nhỏ nhất và xóa phần tử `x` đầu tiên                                                        |
| 5   | Danh sách liên kết đơn số nguyên (`l`): Tìm giá trị lớn nhất, tính tổng, đếm số nguyên tố, thống kê số âm / `0` / số dương, đếm số phần tử bằng `x` và tìm số dương nhỏ nhất                                       |

### Phần 2: Bài tập cuối chương 5 — Stack & Queue (`BaiCuoiTrang / Chuong5StackQueue`)

| Bài | Nội dung                                                                                                                                           |
| --- | -------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | Kiểm tra dấu ngoặc biểu thức (`Stack<char>`): Kiểm tra tính hợp lệ của các cặp ngoặc `()`, `[]`, `{}`                                              |
| 2   | Mô phỏng lịch sử trình duyệt web (`backStack`, `forwardStack`): Truy cập trang mới, `Back`, `Forward` và hiển thị trang hiện tại                   |
| 3   | Mô phỏng Function Call Stack (`Stack<CallFrame>`): Đẩy khung gọi hàm (`Push`) và kết thúc hàm (`Pop`) theo nguyên tắc LIFO                         |
| 4   | Mô phỏng hệ thống in ấn (`Queue<string>`): Thêm yêu cầu in (`Enqueue`), in tài liệu đầu hàng (`Dequeue`) và xem hàng đợi                           |
| 5   | Mô phỏng đường truyền gói tin (`Queue<string>`): Gửi gói tin vào bộ đệm, xử lý gói tin theo FIFO kèm độ trễ và trạng thái truyền                   |
| 6   | Mô phỏng hàng đợi khách hàng (`Queue<ThongTinKhachHang>`): Khách đến kèm thời gian/loại dịch vụ, phục vụ khách theo FIFO và hiển thị danh sách chờ |

## Lệnh chạy

```bash
dotnet run
```

## Kết quả chạy

### Phần 1: `Program.cs`

#### Mã nguồn

```csharp
using System;

struct NhanVien
{
    public string MaNV;
    public string HoTen;
    public int NamSinh;
    public string PhongBan;
    public int LuongCoBan;
    public int Thuong;

    public int ThucLinh => LuongCoBan + Thuong;
}

class Node
{
    public int Data;
    public Node Link;
    public Node(int x)
    {
        Data = x;
        Link = null;
    }
}

class IntNode
{
    public int Value;
    public IntNode Next;
    public IntNode(int v)
    {
        Value = v;
        Next = null;
    }
}

class Program
{
    static Node pHead = null;
    static IntNode l = null;

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n================ MENU BAI TAP C# ================");
            Console.WriteLine("1. Bai 1: Mang 1 chieu - Nhap, hien thi, chen x tai vi tri k");
            Console.WriteLine("2. Bai 2: Danh sach NhanVien (struct)");
            Console.WriteLine("3. Bai 3: Ma tran vuong n x n (0 <= n < 100)");
            Console.WriteLine("4. Bai 4: Danh sach lien ket don so nguyen duong (pHead)");
            Console.WriteLine("5. Bai 5: Danh sach lien ket don so nguyen (l)");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon bai: ");

            string chon = Console.ReadLine();
            Console.WriteLine();

            switch (chon)
            {
                case "1":
                    Bai1();
                    break;
                case "2":
                    Bai2();
                    break;
                case "3":
                    Bai3();
                    break;
                case "4":
                    Bai4();
                    break;
                case "5":
                    Bai5();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    break;
            }
        }
    }

    // ==================== BAI 1 ====================
    static void Bai1()
    {
        Console.Write("Nhap n: ");
        int n = int.Parse(Console.ReadLine());
        int[] a = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"a[{i}] = ");
            a[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Danh sach ban dau:");
        for (int i = 0; i < n; i++)
            Console.Write(a[i] + " ");
        Console.WriteLine();

        Console.Write("Nhap gia tri x can chen: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("Nhap vi tri k (0 <= k <= n): ");
        int k = int.Parse(Console.ReadLine());

        if (k < 0) k = 0;
        if (k > n) k = n;

        int[] tmp = new int[n + 1];
        for (int i = 0; i < k; i++)
            tmp[i] = a[i];

        tmp[k] = x;

        for (int i = k; i < n; i++)
            tmp[i + 1] = a[i];

        a = tmp;
        n++;

        Console.WriteLine("Danh sach sau khi chen:");
        for (int i = 0; i < n; i++)
            Console.Write(a[i] + " ");
        Console.WriteLine();
    }

    // ==================== BAI 2 ====================
    static void Bai2()
    {
        Console.Write("Nhap so luong nhan vien: ");
        int n = int.Parse(Console.ReadLine());
        NhanVien[] ds = new NhanVien[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"--- Nhan vien thu {i + 1} ---");
            Console.Write("Ma NV: ");
            ds[i].MaNV = Console.ReadLine();
            Console.Write("Ho va ten: ");
            ds[i].HoTen = Console.ReadLine();
            Console.Write("Nam sinh: ");
            ds[i].NamSinh = int.Parse(Console.ReadLine());
            Console.Write("Phong ban: ");
            ds[i].PhongBan = Console.ReadLine();
            Console.Write("Luong co ban: ");
            ds[i].LuongCoBan = int.Parse(Console.ReadLine());
            Console.Write("Thuong: ");
            ds[i].Thuong = int.Parse(Console.ReadLine());
        }

        long tongThucLinh = 0;
        for (int i = 0; i < n; i++)
            tongThucLinh += ds[i].ThucLinh;
        Console.WriteLine($"a. Tong thuc linh thang: {tongThucLinh}");

        if (n > 0)
        {
            int minLuong = ds[0].LuongCoBan;
            for (int i = 1; i < n; i++)
                if (ds[i].LuongCoBan < minLuong)
                    minLuong = ds[i].LuongCoBan;

            Console.WriteLine("b. Nhan vien co luong co ban thap nhat:");
            for (int i = 0; i < n; i++)
                if (ds[i].LuongCoBan == minLuong)
                    Console.WriteLine($"   {ds[i].MaNV} - {ds[i].HoTen} - Luong CB: {ds[i].LuongCoBan}");
        }

        int demThuongCao = 0;
        for (int i = 0; i < n; i++)
            if (ds[i].Thuong >= 1200000)
                demThuongCao++;
        Console.WriteLine($"c. So nhan vien co thuong >= 1200000: {demThuongCao}");

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                int cmpPB = string.Compare(ds[i].PhongBan, ds[j].PhongBan, StringComparison.OrdinalIgnoreCase);
                bool doiCho = false;

                if (cmpPB > 0)
                    doiCho = true;
                else if (cmpPB == 0 && string.Compare(ds[i].MaNV, ds[j].MaNV, StringComparison.OrdinalIgnoreCase) < 0)
                    doiCho = true;

                if (doiCho)
                {
                    NhanVien temp = ds[i];
                    ds[i] = ds[j];
                    ds[j] = temp;
                }
            }
        }

        Console.WriteLine("d. Danh sach sau khi sap xep:");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"   Phong: {ds[i].PhongBan} | Ma: {ds[i].MaNV} | Ten: {ds[i].HoTen}");

        for (int i = 0; i < n; i++)
            ds[i].LuongCoBan = (int)Math.Round(ds[i].LuongCoBan * 1.05);

        Console.WriteLine("e. Da cap nhat tang 5% luong co ban cho tat ca nhan vien.");
    }

    // ==================== BAI 3 ====================
    static int TinhTongMaTran(int[,] a, int n)
    {
        int tong = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                tong += a[i, j];
        return tong;
    }

    static int TimDuongNhoNhat(int[,] a, int n)
    {
        int minDuong = int.MaxValue;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if (a[i, j] > 0 && a[i, j] < minDuong)
                    minDuong = a[i, j];
        return minDuong;
    }

    static int TinhTongCheoPhu(int[,] a, int n)
    {
        int tong = 0;
        for (int i = 0; i < n; i++)
            tong += a[i, n - 1 - i];
        return tong;
    }

    static bool KiemTraCheoChinhTangDan(int[,] a, int n)
    {
        for (int i = 0; i < n - 1; i++)
            if (a[i, i] >= a[i + 1, i + 1])
                return false;
        return true;
    }

    static void Bai3()
    {
        int n;
        do
        {
            Console.Write("Nhap n (0 <= n < 100): ");
            n = int.Parse(Console.ReadLine());
        } while (n < 0 || n >= 100);

        int[,] a = new int[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                Console.Write($"a[{i},{j}] = ");
                a[i, j] = int.Parse(Console.ReadLine());
            }

        Console.WriteLine("a. Tong tat ca phan tu: " + TinhTongMaTran(a, n));

        int minDuong = TimDuongNhoNhat(a, n);
        if (minDuong == int.MaxValue)
            Console.WriteLine("b. Ma tran khong co phan tu duong.");
        else
            Console.WriteLine("b. Gia tri duong nho nhat: " + minDuong);

        Console.WriteLine("c. Tong duong cheo phu: " + TinhTongCheoPhu(a, n));
        Console.WriteLine("d. Duong cheo chinh tang dan: " + (KiemTraCheoChinhTangDan(a, n) ? "Co" : "Khong"));
    }

    // ==================== BAI 4 ====================
    static void ThemCuoi4(int x)
    {
        Node moi = new Node(x);
        if (pHead == null)
        {
            pHead = moi;
            return;
        }
        Node p = pHead;
        while (p.Link != null)
            p = p.Link;
        p.Link = moi;
    }

    static void InDanhSach4()
    {
        Node p = pHead;
        while (p != null)
        {
            Console.Write(p.Data + " ");
            p = p.Link;
        }
        Console.WriteLine();
    }

    static int DemBangX4(int x)
    {
        int dem = 0;
        Node p = pHead;
        while (p != null)
        {
            if (p.Data == x) dem++;
            p = p.Link;
        }
        return dem;
    }

    static int TimDuongNhoNhat4()
    {
        int minDuong = int.MaxValue;
        Node p = pHead;
        while (p != null)
        {
            if (p.Data > 0 && p.Data < minDuong)
                minDuong = p.Data;
            p = p.Link;
        }
        return minDuong;
    }

    static bool XoaXChinhDau4(int x)
    {
        if (pHead == null) return false;

        if (pHead.Data == x)
        {
            pHead = pHead.Link;
            return true;
        }

        Node truoc = pHead;
        Node hienTai = pHead.Link;
        while (hienTai != null)
        {
            if (hienTai.Data == x)
            {
                truoc.Link = hienTai.Link;
                return true;
            }
            truoc = hienTai;
            hienTai = hienTai.Link;
        }
        return false;
    }

    static void Bai4()
    {
        pHead = null;
        Console.Write("Nhap so luong nut: ");
        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhap so nguyen duong thu {i + 1}: ");
            ThemCuoi4(int.Parse(Console.ReadLine()));
        }

        Console.Write("Danh sach: ");
        InDanhSach4();

        Console.Write("Nhap x can dem: ");
        int xDem = int.Parse(Console.ReadLine());
        Console.WriteLine($"a. So luong phan tu bang {xDem}: {DemBangX4(xDem)}");

        int minD = TimDuongNhoNhat4();
        Console.WriteLine(minD == int.MaxValue ? "b. Khong co so duong." : $"b. Phan tu duong nho nhat: {minD}");

        Console.Write("Nhap x can xoa dau tien: ");
        int xXoa = int.Parse(Console.ReadLine());
        if (XoaXChinhDau4(xXoa))
        {
            Console.Write("c. Danh sach sau khi xoa: ");
            InDanhSach4();
        }
        else
        {
            Console.WriteLine("c. Khong tim thay x de xoa.");
        }
    }

    // ==================== BAI 5 ====================
    static void ThemVaoL(int val)
    {
        IntNode node = new IntNode(val);
        if (l == null)
        {
            l = node;
            return;
        }
        IntNode p = l;
        while (p.Next != null)
            p = p.Next;
        p.Next = node;
    }

    static bool LaSoNguyenTo(int k)
    {
        if (k < 2) return false;
        for (int i = 2; i * i <= k; i++)
            if (k % i == 0) return false;
        return true;
    }

    static void Bai5()
    {
        l = null;
        Console.Write("Nhap so phan tu cua danh sach l: ");
        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Phan tu {i + 1}: ");
            ThemVaoL(int.Parse(Console.ReadLine()));
        }

        if (l == null)
        {
            Console.WriteLine("Danh sach rong.");
            return;
        }

        int maxVal = int.MinValue;
        long tong = 0;
        int demNT = 0, demAm = 0, demKhong = 0, demDuong = 0;
        int minDuong = int.MaxValue;

        IntNode p = l;
        while (p != null)
        {
            if (p.Value > maxVal) maxVal = p.Value;
            tong += p.Value;
            if (LaSoNguyenTo(p.Value)) demNT++;

            if (p.Value < 0) demAm++;
            else if (p.Value == 0) demKhong++;
            else
            {
                demDuong++;
                if (p.Value < minDuong) minDuong = p.Value;
            }

            p = p.Next;
        }

        Console.WriteLine($"a. Phan tu lon nhat: {maxVal}");
        Console.WriteLine($"b. Tong cac phan tu: {tong}");
        Console.WriteLine($"c. So luong so nguyen to: {demNT}");
        Console.WriteLine($"d. So am: {demAm} | So 0: {demKhong} | So duong: {demDuong}");

        Console.Write("Nhap x can dem: ");
        int x = int.Parse(Console.ReadLine());
        int demX = 0;
        p = l;
        while (p != null)
        {
            if (p.Value == x) demX++;
            p = p.Next;
        }
        Console.WriteLine($"e. So phan tu bang {x}: {demX}");
        Console.WriteLine(minDuong == int.MaxValue ? "f. Khong co so duong." : $"f. Phan tu duong nho nhat: {minDuong}");
    }
}
```

#### Kết quả chạy từng bài (Phần 1)

##### Bài 1 - Mảng 1 chiều (Chèn `x` vào vị trí `k`)

```text
Chon bai: 1

Nhap n: 3
a[0] = 10
a[1] = 20
a[2] = 30
Danh sach ban dau:
10 20 30
Nhap gia tri x can chen: 99
Nhap vi tri k (0 <= k <= n): 1
Danh sach sau khi chen:
10 99 20 30
```

##### Bài 2 - Danh sách `NhanVien` (`struct`)

```text
Chon bai: 2

Nhap so luong nhan vien: 2
--- Nhan vien thu 1 ---
Ma NV: NV01
Ho va ten: Tran Van Hoan
Nam sinh: 2005
Phong ban: IT
Luong co ban: 10000000
Thuong: 1500000
--- Nhan vien thu 2 ---
Ma NV: NV02
Ho va ten: Le Minh Anh
Nam sinh: 2004
Phong ban: IT
Luong co ban: 8000000
Thuong: 1000000
a. Tong thuc linh thang: 20500000
b. Nhan vien co luong co ban thap nhat:
   NV02 - Le Minh Anh - Luong CB: 8000000
c. So nhan vien co thuong >= 1200000: 1
d. Danh sach sau khi sap xep:
   Phong: IT | Ma: NV02 | Ten: Le Minh Anh
   Phong: IT | Ma: NV01 | Ten: Tran Van Hoan
e. Da cap nhat tang 5% luong co ban cho tat ca nhan vien.
```

##### Bài 3 - Ma trận vuông `n x n`

```text
Chon bai: 3

Nhap n (0 <= n < 100): 2
a[0,0] = 1
a[0,1] = 4
a[1,0] = -2
a[1,1] = 5
a. Tong tat ca phan tu: 8
b. Gia tri duong nho nhat: 1
c. Tong duong cheo phu: 2
d. Duong cheo chinh tang dan: Co
```

##### Bài 4 - Danh sách liên kết đơn số nguyên dương (`pHead`)

```text
Chon bai: 4

Nhap so luong nut: 4
Nhap so nguyen duong thu 1: 5
Nhap so nguyen duong thu 2: 2
Nhap so nguyen duong thu 3: 5
Nhap so nguyen duong thu 4: 8
Danh sach: 5 2 5 8
Nhap x can dem: 5
a. So luong phan tu bang 5: 2
b. Phan tu duong nho nhat: 2
Nhap x can xoa dau tien: 5
c. Danh sach sau khi xoa: 2 5 8
```

##### Bài 5 - Danh sách liên kết đơn số nguyên (`l`)

```text
Chon bai: 5

Nhap so phan tu cua danh sach l: 5
Phan tu 1: -3
Phan tu 2: 0
Phan tu 3: 2
Phan tu 4: 7
Phan tu 5: 2
a. Phan tu lon nhat: 7
b. Tong cac phan tu: 8
c. So luong so nguyen to: 3
d. So am: 1 | So 0: 1 | So duong: 3
Nhap x can dem: 2
e. So phan tu bang 2: 2
f. Phan tu duong nho nhat: 2
```

---

### Phần 2: `BaiCuoiTrang` (`Chuong5StackQueue`)

#### Mã nguồn

```csharp
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace BaiCuoiTrang
{
    public struct CallFrame
    {
        public string TenHam;
        public string ThamSo;
        public string DiaChiTraVe;
    }

    public struct ThongTinKhachHang
    {
        public string Ten;
        public string ThoiGianDen;
        public string LoaiDichVu;
    }

    public class Chuong5StackQueue
    {
        // Đổi tên từ Main() thành ChayMenu() để không trùng với Main() bên Program.cs
        public static void ChayMenu()
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
            }
            catch { }

            while (true)
            {
                Console.WriteLine("\n================ MENU BAI TAP STACK & QUEUE ================");
                Console.WriteLine("1. Bai 1: Kiem tra dau ngoac bieu thuc (Stack)");
                Console.WriteLine("2. Bai 2: Mo phong lich su trinh duyet Back/Forward (2 Stack)");
                Console.WriteLine("3. Bai 3: Mo phong Function Call Stack (Stack)");
                Console.WriteLine("4. Bai 4: Mo phong he thong in an FIFO (Queue)");
                Console.WriteLine("5. Bai 5: Mo phong duong truyen goi tin (Queue)");
                Console.WriteLine("6. Bai 6: Mo phong hang doi Trung tam DVKH / Ngan hang (Queue)");
                Console.WriteLine("0. Thoat (hoac nhan Enter de thoat)");
                Console.Write("Chon bai: ");

                string chon = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                if (chon == "0" || chon == "")
                    return;

                switch (chon)
                {
                    case "1":
                        Bai1_KiemTraNgoac();
                        break;
                    case "2":
                        Bai2_TrinhDuyetWeb();
                        break;
                    case "3":
                        Bai3_FunctionCallStack();
                        break;
                    case "4":
                        Bai4_HeThongInAn();
                        break;
                    case "5":
                        Bai5_DuongTruyenDuLieu();
                        break;
                    case "6":
                        Bai6_HangDoiKhachHang();
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }
            }
        }

        // ==================== BAI 1 ====================
        static bool KiemTraNgoac(string bieuThuc)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in bieuThuc)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0)
                        return false;

                    char dinh = stack.Pop();
                    if ((c == ')' && dinh != '(') ||
                        (c == ']' && dinh != '[') ||
                        (c == '}' && dinh != '{'))
                    {
                        return false;
                    }
                }
            }

            return stack.Count == 0;
        }

        static void Bai1_KiemTraNgoac()
        {
            Console.Write("Nhap bieu thuc toan hoc (Enter de quay lai): ");
            string bt = Console.ReadLine() ?? "";
            if (bt.Trim().Length == 0)
                return;

            if (KiemTraNgoac(bt))
                Console.WriteLine("=> Bieu thuc HOP LE.");
            else
                Console.WriteLine("=> Bieu thuc KHONG HOP LE.");
        }

        // ==================== BAI 2 ====================
        static void Bai2_TrinhDuyetWeb()
        {
            Stack<string> backStack = new Stack<string>();
            Stack<string> forwardStack = new Stack<string>();
            string trangHienTai = "about:blank";

            while (true)
            {
                Console.WriteLine($"\n[Trang hien tai]: {trangHienTai}");
                Console.WriteLine("1. Truy cap trang moi | 2. Back | 3. Forward | 0. Quay lai");
                Console.Write("Chon thao tac: ");
                string op = (Console.ReadLine() ?? "").Trim();

                if (op == "1")
                {
                    Console.Write("Nhap URL trang moi (Enter de huy): ");
                    string url = (Console.ReadLine() ?? "").Trim();
                    if (string.IsNullOrEmpty(url))
                    {
                        Console.WriteLine("Da huy truy cap trang moi.");
                        continue;
                    }

                    backStack.Push(trangHienTai);
                    trangHienTai = url;
                    forwardStack.Clear();
                }
                else if (op == "2")
                {
                    if (backStack.Count == 0)
                        Console.WriteLine("Khong co trang truoc do de quay lai!");
                    else
                    {
                        forwardStack.Push(trangHienTai);
                        trangHienTai = backStack.Pop();
                    }
                }
                else if (op == "3")
                {
                    if (forwardStack.Count == 0)
                        Console.WriteLine("Khong co trang nao de chuyen tiep!");
                    else
                    {
                        backStack.Push(trangHienTai);
                        trangHienTai = forwardStack.Pop();
                    }
                }
                else if (op == "0" || op == "")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Lua chon khong hop le!");
                }
            }
        }

        // ==================== BAI 3 ====================
        static void Bai3_FunctionCallStack()
        {
            Stack<CallFrame> callStack = new Stack<CallFrame>();

            while (true)
            {
                Console.WriteLine("\n--- CALL STACK HIEN TAI ---");
                if (callStack.Count == 0)
                {
                    Console.WriteLine("(Rong)");
                }
                else
                {
                    foreach (var frame in callStack)
                    {
                        Console.WriteLine($"  [Ham: {frame.TenHam} | Tham so: {frame.ThamSo} | Tra ve: {frame.DiaChiTraVe}]");
                    }
                }

                Console.WriteLine("1. Goi ham (Push) | 2. Ket thuc ham (Pop) | 0. Quay lai");
                Console.Write("Chon: ");
                string op = (Console.ReadLine() ?? "").Trim();

                if (op == "1")
                {
                    Console.Write("Ten ham (Enter de huy): ");
                    string tenHam = (Console.ReadLine() ?? "").Trim();
                    if (string.IsNullOrEmpty(tenHam))
                    {
                        Console.WriteLine("Da huy goi ham.");
                        continue;
                    }

                    Console.Write("Tham so: ");
                    string thamSo = Console.ReadLine() ?? "";

                    string diaChiTraVe = callStack.Count == 0 ? "Main" : callStack.Peek().TenHam;

                    callStack.Push(new CallFrame
                    {
                        TenHam = tenHam,
                        ThamSo = thamSo,
                        DiaChiTraVe = diaChiTraVe
                    });

                    Console.WriteLine($"-> Da day khung ngan xep '{tenHam}' vao Stack.");
                }
                else if (op == "2")
                {
                    if (callStack.Count == 0)
                    {
                        Console.WriteLine("Call Stack dang rong!");
                    }
                    else
                    {
                        CallFrame ketThuc = callStack.Pop();
                        Console.WriteLine($"<- Ham '{ketThuc.TenHam}' ket thuc, tra ve '{ketThuc.DiaChiTraVe}'.");
                    }
                }
                else if (op == "0" || op == "")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Lua chon khong hop le!");
                }
            }
        }

        // ==================== BAI 4 ====================
        static void Bai4_HeThongInAn()
        {
            Queue<string> hangDoiIn = new Queue<string>();

            while (true)
            {
                Console.WriteLine($"\nSo tai lieu dang cho in: {hangDoiIn.Count}");
                Console.WriteLine("1. Them yeu cau in (Enqueue) | 2. In tai lieu dau hang (Dequeue) | 3. Xem hang doi | 0. Quay lai");
                Console.Write("Chon: ");
                string op = (Console.ReadLine() ?? "").Trim();

                if (op == "1")
                {
                    Console.Write("Nhap ten tai lieu (Enter de huy): ");
                    string doc = (Console.ReadLine() ?? "").Trim();
                    if (string.IsNullOrEmpty(doc))
                    {
                        Console.WriteLine("Da huy them yeu cau in.");
                        continue;
                    }

                    hangDoiIn.Enqueue(doc);
                    Console.WriteLine($"-> Da them '{doc}' vao hang doi in.");
                }
                else if (op == "2")
                {
                    if (hangDoiIn.Count == 0)
                        Console.WriteLine("Hang doi in dang trong!");
                    else
                        Console.WriteLine($"=> Da in xong: {hangDoiIn.Dequeue()}");
                }
                else if (op == "3")
                {
                    if (hangDoiIn.Count == 0)
                    {
                        Console.WriteLine("(Trong)");
                    }
                    else
                    {
                        int stt = 1;
                        foreach (var d in hangDoiIn)
                            Console.WriteLine($"  {stt++}. {d}");
                    }
                }
                else if (op == "0" || op == "")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Lua chon khong hop le!");
                }
            }
        }

        // ==================== BAI 5 ====================
        static void Bai5_DuongTruyenDuLieu()
        {
            Queue<string> boDem = new Queue<string>();
            Random rnd = new Random();

            while (true)
            {
                Console.WriteLine($"\nGoi tin dang cho truyen: {boDem.Count}");
                Console.WriteLine("1. Gui goi tin (Enqueue) | 2. Xu ly goi tin (Dequeue) | 0. Quay lai");
                Console.Write("Chon: ");
                string op = (Console.ReadLine() ?? "").Trim();

                if (op == "1")
                {
                    Console.Write("Nhap du lieu goi tin (Enter de huy): ");
                    string packet = (Console.ReadLine() ?? "").Trim();
                    if (string.IsNullOrEmpty(packet))
                    {
                        Console.WriteLine("Da huy gui goi tin.");
                        continue;
                    }

                    boDem.Enqueue(packet);
                    Console.WriteLine($"-> Da dua goi tin '{packet}' vao Queue.");
                }
                else if (op == "2")
                {
                    if (boDem.Count == 0)
                    {
                        Console.WriteLine("Khong co goi tin nao trong Queue!");
                        continue;
                    }

                    string packet = boDem.Dequeue();
                    int treMs = rnd.Next(200, 700);
                    Console.Write($"Dang truyen '{packet}' (tre {treMs}ms)...");
                    Thread.Sleep(treMs);

                    if (rnd.Next(1, 101) <= 20)
                        Console.WriteLine(" [LOI DUONG TRUYEN]");
                    else
                        Console.WriteLine(" [THANH CONG]");
                }
                else if (op == "0" || op == "")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Lua chon khong hop le!");
                }
            }
        }

        // ==================== BAI 6 ====================
        static void Bai6_HangDoiKhachHang()
        {
            Queue<ThongTinKhachHang> hangDoiKH = new Queue<ThongTinKhachHang>();

            while (true)
            {
                Console.WriteLine($"\n--- HANG DOI KHACH HANG (Dang cho: {hangDoiKH.Count}) ---");
                Console.WriteLine("1. Khach den (Enqueue) | 2. Phuc vu khach (Dequeue) | 3. Hien thi danh sach | 0. Quay lai");
                Console.Write("Chon: ");
                string op = (Console.ReadLine() ?? "").Trim();

                if (op == "1")
                {
                    Console.Write("Ten khach hang (Enter de huy): ");
                    string ten = (Console.ReadLine() ?? "").Trim();
                    if (string.IsNullOrEmpty(ten))
                    {
                        Console.WriteLine("Da huy them khach hang.");
                        continue;
                    }

                    Console.Write("Loai dich vu: ");
                    string dv = (Console.ReadLine() ?? "").Trim();
                    if (string.IsNullOrEmpty(dv))
                        dv = "Tong quat";

                    ThongTinKhachHang kh = new ThongTinKhachHang
                    {
                        Ten = ten,
                        ThoiGianDen = DateTime.Now.ToString("HH:mm:ss"),
                        LoaiDichVu = dv
                    };

                    hangDoiKH.Enqueue(kh);
                    Console.WriteLine($"-> Da xep hang cho '{kh.Ten}' luc {kh.ThoiGianDen}.");
                }
                else if (op == "2")
                {
                    if (hangDoiKH.Count == 0)
                    {
                        Console.WriteLine("Khong co khach hang nao dang cho!");
                    }
                    else
                    {
                        ThongTinKhachHang kh = hangDoiKH.Dequeue();
                        Console.WriteLine($"=> Dang phuc vu: {kh.Ten} | Den luc: {kh.ThoiGianDen} | Dich vu: {kh.LoaiDichVu}");
                    }
                }
                else if (op == "3")
                {
                    if (hangDoiKH.Count == 0)
                    {
                        Console.WriteLine("(Hang doi trong)");
                    }
                    else
                    {
                        int stt = 1;
                        foreach (var kh in hangDoiKH)
                            Console.WriteLine($"  {stt++}. {kh.Ten} | Den: {kh.ThoiGianDen} | DV: {kh.LoaiDichVu}");
                    }
                }
                else if (op == "0" || op == "")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Lua chon khong hop le!");
                }
            }
        }
    }
}
```

#### Kết quả chạy từng bài (Phần 2)

##### Bài 1 - Kiểm tra dấu ngoặc biểu thức (`Stack`)

```text
Chon bai: 1

Nhap bieu thuc toan hoc (Enter de quay lai): {[a + b] * (c - d)}
=> Bieu thuc HOP LE.
```

##### Bài 2 - Mô phỏng lịch sử trình duyệt Back/Forward (`2 Stack`)

```text
Chon bai: 2

[Trang hien tai]: about:blank
1. Truy cap trang moi | 2. Back | 3. Forward | 0. Quay lai
Chon thao tac: 1
Nhap URL trang moi (Enter de huy): google.com

[Trang hien tai]: google.com
1. Truy cap trang moi | 2. Back | 3. Forward | 0. Quay lai
Chon thao tac: 1
Nhap URL trang moi (Enter de huy): youtube.com

[Trang hien tai]: youtube.com
1. Truy cap trang moi | 2. Back | 3. Forward | 0. Quay lai
Chon thao tac: 2

[Trang hien tai]: google.com
1. Truy cap trang moi | 2. Back | 3. Forward | 0. Quay lai
Chon thao tac: 3

[Trang hien tai]: youtube.com
1. Truy cap trang moi | 2. Back | 3. Forward | 0. Quay lai
Chon thao tac: 0
```

##### Bài 3 - Mô phỏng Function Call Stack (`Stack`)

```text
Chon bai: 3

--- CALL STACK HIEN TAI ---
(Rong)
1. Goi ham (Push) | 2. Ket thuc ham (Pop) | 0. Quay lai
Chon: 1
Ten ham (Enter de huy): TinhTong
Tham so: a=5, b=10
-> Da day khung ngan xep 'TinhTong' vao Stack.

--- CALL STACK HIEN TAI ---
  [Ham: TinhTong | Tham so: a=5, b=10 | Tra ve: Main]
1. Goi ham (Push) | 2. Ket thuc ham (Pop) | 0. Quay lai
Chon: 2
<- Ham 'TinhTong' ket thuc, tra ve 'Main'.

--- CALL STACK HIEN TAI ---
(Rong)
1. Goi ham (Push) | 2. Ket thuc ham (Pop) | 0. Quay lai
Chon: 0
```

##### Bài 4 - Mô phỏng hệ thống in ấn FIFO (`Queue`)

```text
Chon bai: 4

So tai lieu dang cho in: 0
1. Them yeu cau in (Enqueue) | 2. In tai lieu dau hang (Dequeue) | 3. Xem hang doi | 0. Quay lai
Chon: 1
Nhap ten tai lieu (Enter de huy): BaoCao_CTDL.docx
-> Da them 'BaoCao_CTDL.docx' vao hang doi in.

So tai lieu dang cho in: 1
1. Them yeu cau in (Enqueue) | 2. In tai lieu dau hang (Dequeue) | 3. Xem hang doi | 0. Quay lai
Chon: 3
  1. BaoCao_CTDL.docx

So tai lieu dang cho in: 1
1. Them yeu cau in (Enqueue) | 2. In tai lieu dau hang (Dequeue) | 3. Xem hang doi | 0. Quay lai
Chon: 2
=> Da in xong: BaoCao_CTDL.docx

So tai lieu dang cho in: 0
1. Them yeu cau in (Enqueue) | 2. In tai lieu dau hang (Dequeue) | 3. Xem hang doi | 0. Quay lai
Chon: 0
```

##### Bài 5 - Mô phỏng đường truyền gói tin (`Queue`)

```text
Chon bai: 5

Goi tin dang cho truyen: 0
1. Gui goi tin (Enqueue) | 2. Xu ly goi tin (Dequeue) | 0. Quay lai
Chon: 1
Nhap du lieu goi tin (Enter de huy): Packet_01
-> Da dua goi tin 'Packet_01' vao Queue.

Goi tin dang cho truyen: 1
1. Gui goi tin (Enqueue) | 2. Xu ly goi tin (Dequeue) | 0. Quay lai
Chon: 2
Dang truyen 'Packet_01' (tre 340ms)... [THANH CONG]

Goi tin dang cho truyen: 0
1. Gui goi tin (Enqueue) | 2. Xu ly goi tin (Dequeue) | 0. Quay lai
Chon: 0
```

##### Bài 6 - Mô phỏng hàng đợi khách hàng (`Queue`)

```text
Chon bai: 6

--- HANG DOI KHACH HANG (Dang cho: 0) ---
1. Khach den (Enqueue) | 2. Phuc vu khach (Dequeue) | 3. Hien thi danh sach | 0. Quay lai
Chon: 1
Ten khach hang (Enter de huy): Tran Van Hoan
Loai dich vu: Mo tai khoan
-> Da xep hang cho 'Tran Van Hoan' luc 19:45:10.

--- HANG DOI KHACH HANG (Dang cho: 1) ---
1. Khach den (Enqueue) | 2. Phuc vu khach (Dequeue) | 3. Hien thi danh sach | 0. Quay lai
Chon: 3
  1. Tran Van Hoan | Den: 19:45:10 | DV: Mo tai khoan

--- HANG DOI KHACH HANG (Dang cho: 1) ---
1. Khach den (Enqueue) | 2. Phuc vu khach (Dequeue) | 3. Hien thi danh sach | 0. Quay lai
Chon: 2
=> Dang phuc vu: Tran Van Hoan | Den luc: 19:45:10 | Dich vu: Mo tai khoan

--- HANG DOI KHACH HANG (Dang cho: 0) ---
1. Khach den (Enqueue) | 2. Phuc vu khach (Dequeue) | 3. Hien thi danh sach | 0. Quay lai
Chon: 0
```
