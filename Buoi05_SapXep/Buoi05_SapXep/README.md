- Họ tên: Trần Văn Hoàn
- MSV: 10125141
- Lớp: 124251

## Bài đã làm

### Bài tập thực hành Sắp xếp (`BaiTapSapXep_CTDLGT`)

| Bài | Nội dung                                                                                                                                                                                    |
| --- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | Sắp xếp điểm trung bình sinh viên giảm dần (`Selection Sort`): Nhập danh sách sinh viên gồm 3 đầu điểm, tính điểm trung bình và sắp xếp từ cao xuống thấp                                   |
| 2   | Sắp xếp danh sách sinh viên theo Họ Tên từ A–Z (`Bubble Sort` + `string.Compare`): Nhập danh sách sinh viên và sắp xếp theo thứ tự bảng chữ cái không phân biệt hoa thường                  |
| 3   | Sắp xếp dãy số nguyên tăng dần (`Insertion Sort`): Nhập mảng số nguyên, hiển thị mảng ban đầu và mảng sau khi sắp xếp tăng dần                                                              |
| 4   | Quản lý sinh viên — Sắp xếp đa tiêu chí (`struct SinhVienB4`): Menu quản lý cho phép nhập, hiển thị và sắp xếp danh sách sinh viên theo Tên (A–Z), Mã SV (tăng dần) hoặc Điểm TB (giảm dần) |

## Lệnh chạy

```bash
dotnet run
```

## Kết quả chạy

### Bài tập thực hành Sắp xếp (`BaiTapSapXep_CTDLGT`)

### Bài 1 - Sắp xếp điểm trung bình sinh viên (Giảm dần - Selection Sort)

#### Mã nguồn

```csharp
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
```

#### Kết quả

```text
Chọn bài tập muốn chạy (0-4): 1

--- BÀI 1: SẮP XẾP ĐIỂM TRUNG BÌNH SINH VIÊN (CAO -> THẤP) ---
Nhập số lượng sinh viên: 3

Nhập thông tin sinh viên thứ 1:
 - Mã SV: SV01
 - Họ tên: Nguyen Van An
 - Điểm môn 1: 7.5
 - Điểm môn 2: 8.0
 - Điểm môn 3: 7.0

Nhập thông tin sinh viên thứ 2:
 - Mã SV: SV02
 - Họ tên: Tran Thi Binh
 - Điểm môn 1: 9.0
 - Điểm môn 2: 8.5
 - Điểm môn 3: 9.5

Nhập thông tin sinh viên thứ 3:
 - Mã SV: SV03
 - Họ tên: Le Van Cuong
 - Điểm môn 1: 6.0
 - Điểm môn 2: 6.5
 - Điểm môn 3: 7.0

Danh sách trước khi sắp xếp:
Mã SV        | Họ Tên                    |  Môn 1 |  Môn 2 |  Môn 3 |  Điểm TB
----------------------------------------------------------------------------
SV01         | Nguyen Van An             |    7.5 |    8.0 |    7.0 |     7.50
SV02         | Tran Thi Binh             |    9.0 |    8.5 |    9.5 |     9.00
SV03         | Le Van Cuong              |    6.0 |    6.5 |    7.0 |     6.50

Danh sách SAU KHI sắp xếp theo Điểm TB giảm dần:
Mã SV        | Họ Tên                    |  Môn 1 |  Môn 2 |  Môn 3 |  Điểm TB
----------------------------------------------------------------------------
SV02         | Tran Thi Binh             |    9.0 |    8.5 |    9.5 |     9.00
SV01         | Nguyen Van An             |    7.5 |    8.0 |    7.0 |     7.50
SV03         | Le Van Cuong              |    6.0 |    6.5 |    7.0 |     6.50
```

### Bài 2 - Sắp xếp danh sách sinh viên theo Họ Tên (A-Z - Bubble Sort)

#### Mã nguồn

```csharp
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
```

#### Kết quả

```text
Chọn bài tập muốn chạy (0-4): 2

--- BÀI 2: SẮP XẾP SINH VIÊN THEO HỌ TÊN (A -> Z) ---
Nhập số lượng sinh viên: 3

Nhập thông tin sinh viên thứ 1:
 - Mã SV: SV01
 - Họ tên: Tran Van Hoan
 - Điểm môn 1: 8.0
 - Điểm môn 2: 8.5
 - Điểm môn 3: 9.0

Nhập thông tin sinh viên thứ 2:
 - Mã SV: SV02
 - Họ tên: Hoang Minh Anh
 - Điểm môn 1: 7.5
 - Điểm môn 2: 8.0
 - Điểm môn 3: 8.5

Nhập thông tin sinh viên thứ 3:
 - Mã SV: SV03
 - Họ tên: Pham Thu Ha
 - Điểm môn 1: 9.0
 - Điểm môn 2: 8.0
 - Điểm môn 3: 8.5

Danh sách trước khi sắp xếp:
Mã SV        | Họ Tên                    |  Môn 1 |  Môn 2 |  Môn 3 |  Điểm TB
----------------------------------------------------------------------------
SV01         | Tran Van Hoan             |    8.0 |    8.5 |    9.0 |     8.50
SV02         | Hoang Minh Anh            |    7.5 |    8.0 |    8.5 |     8.00
SV03         | Pham Thu Ha               |    9.0 |    8.0 |    8.5 |     8.50

Danh sách SAU KHI sắp xếp theo Họ Tên (Alphabet):
Mã SV        | Họ Tên                    |  Môn 1 |  Môn 2 |  Môn 3 |  Điểm TB
----------------------------------------------------------------------------
SV02         | Hoang Minh Anh            |    7.5 |    8.0 |    8.5 |     8.00
SV03         | Pham Thu Ha               |    9.0 |    8.0 |    8.5 |     8.50
SV01         | Tran Van Hoan             |    8.0 |    8.5 |    9.0 |     8.50
```

### Bài 3 - Sắp xếp dãy số nguyên tăng dần (Insertion Sort)

#### Mã nguồn

```csharp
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
```

#### Kết quả

```text
Chọn bài tập muốn chạy (0-4): 3

--- BÀI 3: SẮP XẾP DÃY SỐ NGUYÊN TĂNG DẦN ---
Nhập số lượng phần tử của mảng: 6
arr[0] = 25
arr[1] = 10
arr[2] = 42
arr[3] = 5
arr[4] = 18
arr[5] = 31

Mảng ban đầu: 25 10 42 5 18 31
Mảng sau khi sắp xếp tăng dần: 5 10 18 25 31 42
```

### Bài 4 - Quản lý sinh viên (Sắp xếp đa tiêu chí)

#### Mã nguồn

```csharp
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
```

#### Kết quả

```text
Chọn bài tập muốn chạy (0-4): 4

--- BÀI 4: QUẢN LÝ SINH VIÊN ---
1. Nhập danh sách sinh viên
2. Hiển thị danh sách sinh viên
3. Sắp xếp theo Tên (Alphabet)
4. Sắp xếp theo Mã SV (Tăng dần)
5. Sắp xếp theo Điểm TB (Giảm dần)
0. Quay lại menu chính
Chọn chức năng: 1
Nhập số lượng sinh viên: 3

Nhập sinh viên thứ 1:
 - Mã sinh viên: 10125141
 - Tên: Hoan
 - Ngày sinh: 15/05/2006
 - Quê quán: Hai Phong
 - Lớp: 124251
 - Điểm TB: 8.6

Nhập sinh viên thứ 2:
 - Mã sinh viên: 10125102
 - Tên: An
 - Ngày sinh: 20/08/2006
 - Quê quán: Ha Noi
 - Lớp: 124251
 - Điểm TB: 7.9

Nhập sinh viên thứ 3:
 - Mã sinh viên: 10125125
 - Tên: Dung
 - Ngày sinh: 10/11/2006
 - Quê quán: Nam Dinh
 - Lớp: 124251
 - Điểm TB: 9.1

Chọn chức năng: 3

Đã sắp xếp theo Tên (A-Z):

Mã SV        | Tên                  | Ngày sinh    | Quê quán        | Lớp        |  Điểm TB
------------------------------------------------------------------------------------------
10125102     | An                   | 20/08/2006   | Ha Noi          | 124251     |     7.90
10125125     | Dung                 | 10/11/2006   | Nam Dinh        | 124251     |     9.10
10125141     | Hoan                 | 15/05/2006   | Hai Phong       | 124251     |     8.60

Chọn chức năng: 4

Đã sắp xếp theo Mã SV (Tăng dần):

Mã SV        | Tên                  | Ngày sinh    | Quê quán        | Lớp        |  Điểm TB
------------------------------------------------------------------------------------------
10125102     | An                   | 20/08/2006   | Ha Noi          | 124251     |     7.90
10125125     | Dung                 | 10/11/2006   | Nam Dinh        | 124251     |     9.10
10125141     | Hoan                 | 15/05/2006   | Hai Phong       | 124251     |     8.60

Chọn chức năng: 5

Đã sắp xếp theo Điểm TB (Giảm dần):

Mã SV        | Tên                  | Ngày sinh    | Quê quán        | Lớp        |  Điểm TB
------------------------------------------------------------------------------------------
10125125     | Dung                 | 10/11/2006   | Nam Dinh        | 124251     |     9.10
10125141     | Hoan                 | 15/05/2006   | Hai Phong       | 124251     |     8.60
10125102     | An                   | 20/08/2006   | Ha Noi          | 124251     |     7.90

Chọn chức năng: 0
```
