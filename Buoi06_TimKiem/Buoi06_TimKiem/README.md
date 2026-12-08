- Họ tên: Trần Văn Hoàn
- MSV: 10125141
- Lớp: 124251

## Bài đã làm

### Bài tập thực hành Tìm kiếm & Cây nhị phân tìm kiếm (`BaiTapCTDLGT_TimKiem_CayNhiPhan`)

| Bài | Nội dung                                                                                                                                                                                                    |
| --- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | Quản lý danh bạ (`struct NguoiDung`): Nhập danh sách, tìm kiếm tuần tự theo Tên/SĐT, sắp xếp theo Tên (A–Z), tìm kiếm nhị phân theo Tên, thêm (chèn giữ thứ tự), xóa và hiển thị danh bạ                    |
| 2   | Quản lý sinh viên bằng Cây nhị phân tìm kiếm (`CayNhiPhanTimKiemSV` - khóa `MaSV`): Thêm sinh viên (`Insert`), tìm kiếm (`Search`), xóa nút giữ tính chất BST (`Delete`) và duyệt trung thứ tự (`In-order`) |
| 5   | Tìm kiếm trong dãy số nguyên: Cài đặt và đối chiếu Tìm kiếm tuần tự (`Linear Search`) trên mảng gốc và Tìm kiếm nhị phân (`Binary Search`) trên mảng đã sắp xếp tăng dần                                    |
| 6   | Quản lý sinh viên kết hợp lọc dữ liệu và Cây BST: Lọc danh sách sinh viên có `DiemTB > 7`, xây dựng cây BST theo `MaSV`, duyệt tăng dần và tìm kiếm nhanh theo mã                                           |

## Lệnh chạy

```bash
dotnet run
```

## Kết quả chạy

### Bài tập thực hành Tìm kiếm & Cây nhị phân tìm kiếm (`BaiTapCTDLGT_TimKiem_CayNhiPhan`)

### Bài 1 - Quản lý danh bạ (Tìm kiếm, Sắp xếp, Thêm/Xóa)

#### Mã nguồn

```csharp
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
```

#### Kết quả

```text
Chọn bài tập (0, 1, 2, 5, 6): 1

--- BÀI 1: QUẢN LÝ DANH BẠ ---
1. Nhập danh sách người dùng
2. Tìm kiếm tuần tự (theo Tên hoặc SĐT)
3. Sắp xếp danh sách theo Tên (A-Z)
4. Tìm kiếm nhị phân theo Tên (yêu cầu đã sắp xếp)
5. Thêm người dùng (Chèn)
6. Xóa người dùng (theo Tên hoặc SĐT)
7. Hiển thị danh sách
0. Quay lại menu chính
Chọn chức năng: 1
Nhập số lượng người dùng: 3
Người dùng thứ 1:
 - Tên người dùng: Tran Van Hoan
 - Số điện thoại: 0912345678
Người dùng thứ 2:
 - Tên người dùng: Hoang Minh Anh
 - Số điện thoại: 0987654321
Người dùng thứ 3:
 - Tên người dùng: Le Thu Ha
 - Số điện thoại: 0905112233

Chọn chức năng: 3
Đã sắp xếp danh bạ theo Tên (A-Z).

STT  | Tên người dùng            | Số điện thoại
--------------------------------------------------
1    | Hoang Minh Anh            | 0987654321
2    | Le Thu Ha                 | 0905112233
3    | Tran Van Hoan             | 0912345678

Chọn chức năng: 4
Nhập chính xác Tên cần tìm nhị phân: Tran Van Hoan
-> Tìm thấy tại vị trí [2]: Tran Van Hoan - 0912345678

Chọn chức năng: 0
```

### Bài 2 - Quản lý sinh viên bằng Cây nhị phân tìm kiếm (BST)

#### Mã nguồn

```csharp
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
                if (root.Left == null)
                    return root.Right;
                if (root.Right == null)
                    return root.Left;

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
```

#### Kết quả

```text
Chọn bài tập (0, 1, 2, 5, 6): 2

--- BÀI 2: QUẢN LÝ SINH VIÊN (CÂY BST - KHÓA MaSV) ---
1. Thêm sinh viên vào cây
2. Tìm kiếm sinh viên theo Mã SV
3. Xóa sinh viên theo Mã SV
4. Hiển thị danh sách (Duyệt In-order - Mã SV tăng dần)
0. Quay lại menu chính
Chọn chức năng: 1
 - Mã sinh viên: 10125141
 - Tên sinh viên: Tran Van Hoan
 - Điểm trung bình: 8.6
Đã thêm sinh viên vào cây BST.

Chọn chức năng: 1
 - Mã sinh viên: 10125105
 - Tên sinh viên: Nguyen Minh Tu
 - Điểm trung bình: 7.8
Đã thêm sinh viên vào cây BST.

Chọn chức năng: 4
Mã SV        | Tên Sinh Viên             |  Điểm TB
----------------------------------------------------
10125105     | Nguyen Minh Tu            |     7.80
10125141     | Tran Van Hoan             |     8.60

Chọn chức năng: 2
Nhập Mã SV cần tìm: 10125141
-> Tìm thấy: Mã SV = 10125141, Tên = Tran Van Hoan, Điểm TB = 8.60

Chọn chức năng: 0
```

### Bài 5 - Tìm kiếm trong dãy số (Linear Search & Binary Search)

#### Mã nguồn

```csharp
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
```

#### Kết quả

```text
Chọn bài tập (0, 1, 2, 5, 6): 5

--- BÀI 5: TÌM KIẾM TRONG DÃY SỐ NGUYÊN ---
Nhập số lượng phần tử n: 6
arr[0] = 42
arr[1] = 15
arr[2] = 8
arr[3] = 23
arr[4] = 4
arr[5] = 16
Nhập giá trị X cần tìm: 23

[1] Linear Search:
 -> Tìm thấy 23 tại chỉ số 3.

[2] Binary Search (trên mảng đã sắp xếp tăng dần: 4 8 15 16 23 42):
 -> Tìm thấy 23 tại chỉ số 4 của mảng đã sắp xếp.
```

### Bài 6 - Quản lý sinh viên (Lọc Điểm TB > 7 & Cây BST)

#### Mã nguồn

```csharp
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
```

#### Kết quả

```text
Chọn bài tập (0, 1, 2, 5, 6): 6

--- BÀI 6: QUẢN LÝ SINH VIÊN (ĐIỂM TB > 7 & CÂY BST) ---
Nhập số lượng sinh viên: 3

Sinh viên thứ 1:
 - Mã sinh viên: 10125141
 - Tên sinh viên: Tran Van Hoan
 - Điểm trung bình: 8.6

Sinh viên thứ 2:
 - Mã sinh viên: 10125112
 - Tên sinh viên: Pham Van Nam
 - Điểm trung bình: 6.5

Sinh viên thứ 3:
 - Mã sinh viên: 10125130
 - Tên sinh viên: Vu Thi Mai
 - Điểm trung bình: 8.2

--- Danh sách sinh viên có Điểm TB > 7 ---
Mã SV: 10125141 | Tên: Tran Van Hoan | Điểm TB: 8.60
Mã SV: 10125130 | Tên: Vu Thi Mai | Điểm TB: 8.20

--- Duyệt cây BST theo MaSV tăng dần ---
Mã SV        | Tên Sinh Viên             |  Điểm TB
----------------------------------------------------
10125112     | Pham Van Nam              |     6.50
10125130     | Vu Thi Mai                |     8.20
10125141     | Tran Van Hoan             |     8.60

Nhập MaSV cần tìm nhanh trong cây BST: 10125130
-> Tìm thấy: 10125130 - Vu Thi Mai - Điểm TB: 8.20
```
