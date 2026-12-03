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