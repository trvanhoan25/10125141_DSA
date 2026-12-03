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