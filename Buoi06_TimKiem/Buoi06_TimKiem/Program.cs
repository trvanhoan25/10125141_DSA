using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapCTDLGT_TimKiem_CayNhiPhan
{
    // =========================================================================
    // CẤU TRÚC DỮ LIỆU BÀI 1: DANH BẠ
    // =========================================================================
    struct NguoiDung
    {
        public string Ten;
        public string SoDienThoai;
    }

    // =========================================================================
    // CẤU TRÚC DỮ LIỆU BÀI 2 & BÀI 6: SINH VIÊN VÀ CÂY NHỊ PHÂN TÌM KIẾM (BST)
    // =========================================================================
    struct SinhVien
    {
        public string MaSV;
        public string TenSV;
        public double DiemTB;
    }

    class NodeSV
    {
        public SinhVien Data;
        public NodeSV Left;
        public NodeSV Right;

        public NodeSV(SinhVien sv)
        {
            Data = sv;
            Left = null;
            Right = null;
        }
    }

    class CayNhiPhanTimKiemSV
    {
        public NodeSV Root;

        public CayNhiPhanTimKiemSV()
        {
            Root = null;
        }

        // Chèn sinh viên vào cây theo khóa MaSV
        public void Insert(SinhVien sv)
        {
            Root = InsertRec(Root, sv);
        }

        private NodeSV InsertRec(NodeSV root, SinhVien sv)
        {
            if (root == null)
                return new NodeSV(sv);

            int cmp = string.Compare(sv.MaSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0)
                root.Left = InsertRec(root.Left, sv);
            else if (cmp > 0)
                root.Right = InsertRec(root.Right, sv);
            else
                Console.WriteLine($"[!] Mã SV '{sv.MaSV}' đã tồn tại trong cây, bỏ qua chèn trùng.");

            return root;
        }

        // Tìm kiếm sinh viên theo MaSV
        public NodeSV Search(string maSV)
        {
            return SearchRec(Root, maSV);
        }

        private NodeSV SearchRec(NodeSV root, string maSV)
        {
            if (root == null)
                return null;

            int cmp = string.Compare(maSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp == 0)
                return root;
            else if (cmp < 0)
                return SearchRec(root.Left, maSV);
            else
                return SearchRec(root.Right, maSV);
        }

        // Xóa sinh viên khỏi cây theo MaSV (vẫn giữ tính chất BST)
        public void Delete(string maSV)
        {
            Root = DeleteRec(Root, maSV);
        }

        private NodeSV DeleteRec(NodeSV root, string maSV)
        {
            if (root == null)
                return null;

            int cmp = string.Compare(maSV, root.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0)
            {
                root.Left = DeleteRec(root.Left, maSV);
            }
            else if (cmp > 0)
            {
                root.Right = DeleteRec(root.Right, maSV);
            }
            else
            {
                // Trường hợp 1: Node lá hoặc chỉ có 1 con
                if (root.Left == null)
                    return root.Right;
                if (root.Right == null)
                    return root.Left;

                // Trường hợp 2: Node có 2 con -> lấy node nhỏ nhất bên cây con phải (In-order Successor)
                NodeSV minRight = FindMin(root.Right);
                root.Data = minRight.Data;
                root.Right = DeleteRec(root.Right, minRight.Data.MaSV);
            }
            return root;
        }

        private NodeSV FindMin(NodeSV node)
        {
            while (node.Left != null)
                node = node.Left;
            return node;
        }

        // Duyệt trung thứ tự (In-order: Left -> Root -> Right) => MaSV tăng dần
        public void InOrderPrint()
        {
            if (Root == null)
            {
                Console.WriteLine("Cây hiện đang rỗng.");
                return;
            }
            Console.WriteLine("{0,-12} | {1,-25} | {2,8}", "Mã SV", "Tên Sinh Viên", "Điểm TB");
            Console.WriteLine(new string('-', 52));
            InOrderRec(Root);
        }

        private void InOrderRec(NodeSV root)
        {
            if (root == null) return;
            InOrderRec(root.Left);
            Console.WriteLine("{0,-12} | {1,-25} | {2,8:F2}", root.Data.MaSV, root.Data.TenSV, root.Data.DiemTB);
            InOrderRec(root.Right);
        }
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
                Console.WriteLine("     BÀI TẬP CẤU TRÚC DỮ LIỆU & GIẢI THUẬT (PHẦN 2)");
                Console.WriteLine("=======================================================");
                Console.WriteLine("1. Bài 1: Quản lý danh bạ (Tìm kiếm, Sắp xếp, Thêm/Xóa)");
                Console.WriteLine("2. Bài 2: Quản lý sinh viên bằng cây nhị phân tìm kiếm (BST)");
                Console.WriteLine("5. Bài 5: Tìm kiếm trong dãy số (Linear & Binary Search)");
                Console.WriteLine("6. Bài 6: Quản lý sinh viên (Lọc Điểm TB > 7 + BST)");
                Console.WriteLine("0. Thoát");
                Console.WriteLine("=======================================================");
                Console.Write("Chọn bài tập (0, 1, 2, 5, 6): ");
                string chon = Console.ReadLine();
                Console.WriteLine();

                switch (chon)
                {
                    case "1":
                        ChayBai1_DanhBa();
                        break;
                    case "2":
                        ChayBai2_BSTSinhVien();
                        break;
                    case "5":
                        ChayBai5_TimKiemDaySo();
                        break;
                    case "6":
                        ChayBai6_SinhVienVaBST();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }

                Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
                Console.ReadKey();
            }
        }

        // =====================================================================
        // BÀI 1: QUẢN LÝ DANH BẠ
        // =====================================================================
        static void ChayBai1_DanhBa()
        {
            List<NguoiDung> danhBa = new List<NguoiDung>();
            bool daSapXepTheoTen = false;

            while (true)
            {
                Console.WriteLine("\n--- BÀI 1: QUẢN LÝ DANH BẠ ---");
                Console.WriteLine("1. Nhập danh sách người dùng");
                Console.WriteLine("2. Tìm kiếm tuần tự (theo Tên hoặc SĐT)");
                Console.WriteLine("3. Sắp xếp danh sách theo Tên (A-Z)");
                Console.WriteLine("4. Tìm kiếm nhị phân theo Tên (yêu cầu đã sắp xếp)");
                Console.WriteLine("5. Thêm người dùng (Chèn)");
                Console.WriteLine("6. Xóa người dùng (theo Tên hoặc SĐT)");
                Console.WriteLine("7. Hiển thị danh sách");
                Console.WriteLine("0. Quay lại menu chính");
                Console.Write("Chọn chức năng: ");
                string c = Console.ReadLine();

                if (c == "0") break;

                switch (c)
                {
                    case "1":
                        Console.Write("Nhập số lượng người dùng: ");
                        int n = int.Parse(Console.ReadLine());
                        danhBa.Clear();
                        for (int i = 0; i < n; i++)
                        {
                            Console.WriteLine($"Người dùng thứ {i + 1}:");
                            NguoiDung nd = NhapMotNguoiDung();
                            danhBa.Add(nd);
                        }
                        daSapXepTheoTen = false;
                        break;

                    case "2":
                        Console.Write("Nhập Tên hoặc SĐT cần tìm: ");
                        string key = Console.ReadLine().Trim();
                        bool found = false;
                        for (int i = 0; i < danhBa.Count; i++)
                        {
                            if (danhBa[i].Ten.IndexOf(key, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                                danhBa[i].SoDienThoai.Equals(key, StringComparison.OrdinalIgnoreCase))
                            {
                                Console.WriteLine($"-> Tìm thấy tại vị trí [{i}]: {danhBa[i].Ten} - {danhBa[i].SoDienThoai}");
                                found = true;
                            }
                        }
                        if (!found) Console.WriteLine("Không tìm thấy người dùng phù hợp.");
                        break;

                    case "3":
                        SapXepDanhBaTheoTen(danhBa);
                        daSapXepTheoTen = true;
                        Console.WriteLine("Đã sắp xếp danh bạ theo Tên (A-Z).");
                        InDanhBa(danhBa);
                        break;

                    case "4":
                        if (!daSapXepTheoTen)
                        {
                            Console.WriteLine("Danh sách chưa được sắp xếp theo Tên! Đang tự động sắp xếp trước...");
                            SapXepDanhBaTheoTen(danhBa);
                            daSapXepTheoTen = true;
                        }
                        Console.Write("Nhập chính xác Tên cần tìm nhị phân: ");
                        string tenCanTim = Console.ReadLine().Trim();
                        int idx = TimKiemNhiPhanDanhBa(danhBa, tenCanTim);
                        if (idx != -1)
                            Console.WriteLine($"-> Tìm thấy tại vị trí [{idx}]: {danhBa[idx].Ten} - {danhBa[idx].SoDienThoai}");
                        else
                            Console.WriteLine("Không tìm thấy tên này trong danh bạ.");
                        break;

                    case "5":
                        NguoiDung moi = NhapMotNguoiDung();
                        if (daSapXepTheoTen)
                        {
                            Console.Write("Chèn giữ thứ tự sắp xếp (y/n)? ");
                            if (Console.ReadLine().Trim().ToLower() == "y")
                            {
                                int pos = 0;
                                while (pos < danhBa.Count &&
                                       string.Compare(danhBa[pos].Ten, moi.Ten, StringComparison.CurrentCultureIgnoreCase) < 0)
                                {
                                    pos++;
                                }
                                danhBa.Insert(pos, moi);
                                Console.WriteLine($"Đã chèn vào vị trí [{pos}].");
                                break;
                            }
                        }
                        danhBa.Add(moi);
                        daSapXepTheoTen = false;
                        Console.WriteLine("Đã thêm người dùng vào danh bạ.");
                        break;

                    case "6":
                        Console.Write("Nhập Tên hoặc SĐT người dùng cần xóa: ");
                        string xoaKey = Console.ReadLine().Trim();
                        int removed = danhBa.RemoveAll(x =>
                            x.Ten.Equals(xoaKey, StringComparison.CurrentCultureIgnoreCase) ||
                            x.SoDienThoai.Equals(xoaKey, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(removed > 0 ? $"Đã xóa {removed} mục." : "Không tìm thấy mục để xóa.");
                        break;

                    case "7":
                        InDanhBa(danhBa);
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }

        static NguoiDung NhapMotNguoiDung()
        {
            NguoiDung nd = new NguoiDung();
            Console.Write(" - Tên người dùng: ");
            nd.Ten = Console.ReadLine().Trim();
            Console.Write(" - Số điện thoại: ");
            nd.SoDienThoai = Console.ReadLine().Trim();
            return nd;
        }

        static void SapXepDanhBaTheoTen(List<NguoiDung> list)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (string.Compare(list[j].Ten, list[j + 1].Ten, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        NguoiDung temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        static int TimKiemNhiPhanDanhBa(List<NguoiDung> list, string ten)
        {
            int left = 0, right = list.Count - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int cmp = string.Compare(list[mid].Ten, ten, StringComparison.CurrentCultureIgnoreCase);
                if (cmp == 0) return mid;
                if (cmp < 0) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }

        static void InDanhBa(List<NguoiDung> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Danh bạ trống.");
                return;
            }
            Console.WriteLine("\n{0,-4} | {1,-25} | {2,-15}", "STT", "Tên người dùng", "Số điện thoại");
            Console.WriteLine(new string('-', 50));
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine("{0,-4} | {1,-25} | {2,-15}", i + 1, list[i].Ten, list[i].SoDienThoai);
            }
        }

        // =====================================================================
        // BÀI 2: QUẢN LÝ SINH VIÊN BẰNG CÂY NHỊ PHÂN TÌM KIẾM (BST)
        // =====================================================================
        static void ChayBai2_BSTSinhVien()
        {
            CayNhiPhanTimKiemSV bst = new CayNhiPhanTimKiemSV();

            while (true)
            {
                Console.WriteLine("\n--- BÀI 2: QUẢN LÝ SINH VIÊN (CÂY BST - KHÓA MaSV) ---");
                Console.WriteLine("1. Thêm sinh viên vào cây");
                Console.WriteLine("2. Tìm kiếm sinh viên theo Mã SV");
                Console.WriteLine("3. Xóa sinh viên theo Mã SV");
                Console.WriteLine("4. Hiển thị danh sách (Duyệt In-order - Mã SV tăng dần)");
                Console.WriteLine("0. Quay lại menu chính");
                Console.Write("Chọn chức năng: ");
                string c = Console.ReadLine();

                if (c == "0") break;

                switch (c)
                {
                    case "1":
                        SinhVien sv = NhapMotSinhVien();
                        bst.Insert(sv);
                        Console.WriteLine("Đã thêm sinh viên vào cây BST.");
                        break;

                    case "2":
                        Console.Write("Nhập Mã SV cần tìm: ");
                        string maTim = Console.ReadLine().Trim();
                        NodeSV kq = bst.Search(maTim);
                        if (kq != null)
                            Console.WriteLine($"-> Tìm thấy: Mã SV = {kq.Data.MaSV}, Tên = {kq.Data.TenSV}, Điểm TB = {kq.Data.DiemTB:F2}");
                        else
                            Console.WriteLine("Không tìm thấy sinh viên có mã này.");
                        break;

                    case "3":
                        Console.Write("Nhập Mã SV cần xóa: ");
                        string maXoa = Console.ReadLine().Trim();
                        if (bst.Search(maXoa) != null)
                        {
                            bst.Delete(maXoa);
                            Console.WriteLine("Đã xóa sinh viên và duy trì tính chất cây BST.");
                        }
                        else
                        {
                            Console.WriteLine("Không tìm thấy sinh viên để xóa.");
                        }
                        break;

                    case "4":
                        bst.InOrderPrint();
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }

        static SinhVien NhapMotSinhVien()
        {
            SinhVien sv = new SinhVien();
            Console.Write(" - Mã sinh viên: ");
            sv.MaSV = Console.ReadLine().Trim();
            Console.Write(" - Tên sinh viên: ");
            sv.TenSV = Console.ReadLine().Trim();
            Console.Write(" - Điểm trung bình: ");
            sv.DiemTB = double.Parse(Console.ReadLine());
            return sv;
        }

        // =====================================================================
        // BÀI 5: TÌM KIẾM TRONG DÃY SỐ (LINEAR SEARCH & BINARY SEARCH)
        // =====================================================================
        static void ChayBai5_TimKiemDaySo()
        {
            Console.WriteLine("--- BÀI 5: TÌM KIẾM TRONG DÃY SỐ NGUYÊN ---");
            Console.Write("Nhập số lượng phần tử n: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"arr[{i}] = ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("Nhập giá trị X cần tìm: ");
            int x = int.Parse(Console.ReadLine());

            // 1. Linear Search
            int viTriLinear = LinearSearch(arr, x);
            Console.WriteLine("\n[1] Linear Search:");
            if (viTriLinear != -1)
                Console.WriteLine($" -> Tìm thấy {x} tại chỉ số {viTriLinear}.");
            else
                Console.WriteLine($" -> Không tồn tại {x} trong mảng.");

            // 2. Binary Search (cần mảng tăng dần)
            int[] sortedArr = (int[])arr.Clone();
            Array.Sort(sortedArr);
            Console.WriteLine("\n[2] Binary Search (trên mảng đã sắp xếp tăng dần: " + string.Join(" ", sortedArr) + "):");
            int viTriBinary = BinarySearch(sortedArr, x);
            if (viTriBinary != -1)
                Console.WriteLine($" -> Tìm thấy {x} tại chỉ số {viTriBinary} của mảng đã sắp xếp.");
            else
                Console.WriteLine($" -> Không tồn tại {x} trong mảng.");
        }

        static int LinearSearch(int[] arr, int x)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x) return i;
            }
            return -1;
        }

        static int BinarySearch(int[] arr, int x)
        {
            int left = 0, right = arr.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (arr[mid] == x) return mid;
                if (arr[mid] < x) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }

        // =====================================================================
        // BÀI 6: QUẢN LÝ SINH VIÊN (TÌM KIẾM + CÂY NHỊ PHÂN)
        // =====================================================================
        static void ChayBai6_SinhVienVaBST()
        {
            Console.WriteLine("--- BÀI 6: QUẢN LÝ SINH VIÊN (ĐIỂM TB > 7 & CÂY BST) ---");
            Console.Write("Nhập số lượng sinh viên: ");
            int n = int.Parse(Console.ReadLine());
            List<SinhVien> danhSach = new List<SinhVien>();

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nSinh viên thứ {i + 1}:");
                danhSach.Add(NhapMotSinhVien());
            }

            // 1. In danh sách sinh viên có Điểm TB > 7
            Console.WriteLine("\n--- Danh sách sinh viên có Điểm TB > 7 ---");
            bool coSV = false;
            foreach (var sv in danhSach)
            {
                if (sv.DiemTB > 7)
                {
                    Console.WriteLine($"Mã SV: {sv.MaSV} | Tên: {sv.TenSV} | Điểm TB: {sv.DiemTB:F2}");
                    coSV = true;
                }
            }
            if (!coSV) Console.WriteLine("Không có sinh viên nào có Điểm TB > 7.");

            // 2. Xây dựng cây nhị phân tìm kiếm (BST) từ danh sách theo MaSV
            CayNhiPhanTimKiemSV bst = new CayNhiPhanTimKiemSV();
            foreach (var sv in danhSach)
            {
                bst.Insert(sv);
            }

            Console.WriteLine("\n--- Duyệt cây BST theo MaSV tăng dần ---");
            bst.InOrderPrint();

            // 3. Tìm kiếm nhanh theo MaSV trong cây
            Console.Write("\nNhập MaSV cần tìm nhanh trong cây BST: ");
            string maCanTim = Console.ReadLine().Trim();
            NodeSV kq = bst.Search(maCanTim);
            if (kq != null)
                Console.WriteLine($"-> Tìm thấy: {kq.Data.MaSV} - {kq.Data.TenSV} - Điểm TB: {kq.Data.DiemTB:F2}");
            else
                Console.WriteLine("-> Không tìm thấy sinh viên với mã đã nhập.");
        }
    }
}