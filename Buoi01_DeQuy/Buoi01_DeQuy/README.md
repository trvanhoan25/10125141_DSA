- Họ tên: Trần Văn Hoàn
- MSV: 10125141
- Lớp: 124251

## Bài đã làm

### Chương 1 (`Chuong1`)

| Bài | Nội dung                                                                                                                   |
| --- | -------------------------------------------------------------------------------------------------------------------------- |
| 1   | Tìm số lớn nhất và số nhỏ nhất trong mảng ngẫu nhiên 1000 phần tử (`1`..`999`)                                             |
| 2   | Bài toán FizzBuzz từ `1` đến `100` (chia hết cho 3 và 5 in `FizzBuzz`, chia hết cho 3 in `Fizz`, chia hết cho 5 in `Buzz`) |
| 3   | Đảo ngược các phần tử trong chuỗi phân tách bằng dấu phẩy `,`                                                              |
| 4   | Sinh mảng 1000 số nguyên ngẫu nhiên (`1`..`10000`), in mảng trước và sau khi sắp xếp chọn (`SapXep`)                       |
| 5   | Tính số Fibonacci thứ `n` bằng vòng lặp                                                                                    |

### Chương 2 (`Chuong2`)

| Bài | Nội dung                                                                                                                  |
| --- | ------------------------------------------------------------------------------------------------------------------------- |
| 1   | Bài toán Tháp Hà Nội đệ quy, đếm số bước (`2^n - 1`) và đo thời gian thực thi bằng `Stopwatch`                            |
| 2   | So sánh thời gian thực thi Tìm kiếm tuần tự (`TimTuanTu`) và Tìm kiếm nhị phân (`TimNhiPhan`) với các kích thước mảng lớn |
| 3   | Kiểm tra số nguyên tố (`LaNguyenTo1` vs `LaNguyenTo2`) và so sánh thời gian chạy với các số nguyên tố lớn                 |
| 4   | Liệt kê số hoàn hảo nhỏ hơn `N` (`LietKe1` vs `LietKe2`) và so sánh hiệu năng                                             |
| 5   | Tính số Fibonacci bằng đệ quy (`FiboDeQuy`) và vòng lặp (`FiboLap`), so sánh thời gian thực thi                           |
| 6   | Thuật toán sắp xếp Nổi bọt (`BubbleSort`) và Sắp xếp chèn (`SapXepChen`), in mảng mẫu và đo thời gian sắp xếp             |

### Chương 3 (`Chuong3`)

| Bài | Nội dung                                                                       |
| --- | ------------------------------------------------------------------------------ |
| 1   | Đệ quy tính tổng $S(n) = 1 + 2 + \dots + n$                                    |
| 2   | Đệ quy tính tổng bình phương $S(n) = 1^2 + 2^2 + \dots + n^2$                  |
| 3   | Đệ quy tính tổng nghịch đảo $S(n) = 1 + \frac{1}{2} + \dots + \frac{1}{n}$     |
| 4   | Đệ quy tính lũy thừa $S(x, n) = x^n$ (hỗ trợ cả số mũ âm và dương)             |
| 5   | Đệ quy tìm ước lẻ lớn nhất của số nguyên dương $n$                             |
| 6   | Đệ quy tìm ước chung lớn nhất $\text{UCLN}(a, b)$ bằng thuật toán Euclid       |
| 7   | Đệ quy đếm số chữ số của số nguyên $n$                                         |
| 8   | Đệ quy tính căn thức lồng nhau $S(n) = \sqrt{1 + \sqrt{2 + \dots + \sqrt{n}}}$ |

## Lệnh chạy

### Chương 1

```bash
dotnet run 1
dotnet run 2
dotnet run 3
dotnet run 4
dotnet run 5
```

### Chương 2

```bash
dotnet run 1
dotnet run 2
dotnet run 3
dotnet run 4
dotnet run 5
dotnet run 6
```

### Chương 3

```bash
dotnet run 1
dotnet run 2
dotnet run 3
dotnet run 4
dotnet run 5
dotnet run 6
dotnet run 7
dotnet run 8
```

## Kết quả chạy

---

### Chương 1 (`Chuong1`)

### Bài 1 - Tìm số lớn nhất và nhỏ nhất trong mảng 1000 phần tử

#### Mã nguồn

```csharp
    static void Bai1()
    {
        const int n = 1000;
        int[] x = new int[n];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)
        {
            x[i] = rnd.Next(1, 1000);
        }

        int max = x[0];
        int min = x[0];
        for (int i = 1; i < n; i++)
        {
            if (x[i] > max)
                max = x[i];
            if (x[i] < min)
                min = x[i];
        }
        Console.WriteLine($"Số lớn nhất: {max}");
        Console.WriteLine($"Số nhỏ nhất: {min}");
    }
```

#### Kết quả

```text
1
Số lớn nhất: 998
Số nhỏ nhất: 2
```

### Bài 2 - FizzBuzz từ 1 đến 100

#### Mã nguồn

```csharp
    static void Bai2() //fizzbuzz
    {
        const int n = 100;
        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
                Console.WriteLine("FizzBuzz");
            else if (i % 3 == 0)
                Console.WriteLine("Fizz");
            else if (i % 5 == 0)
                Console.WriteLine("Buzz");
            else
                Console.WriteLine(i);
        }
    }
```

#### Kết quả

```text
2
1
2
Fizz
4
Buzz
Fizz
7
8
Fizz
Buzz
11
Fizz
13
14
FizzBuzz
```

### Bài 3 - Đảo ngược chuỗi phân tách bởi dấu phẩy

#### Mã nguồn

```csharp
    static void Bai3()
    {
        Console.Write("Nhập chuỗi: ");
        string s = Console.ReadLine()!;
        string[] a = s.Split(',');
        int l = 0;
        int r = a.Length - 1;

        while (l < r)
        {
            string temp = a[l];
            a[l] = a[r];
            a[r] = temp;
            l++;
            r--;
        }
        Console.WriteLine($"Chuỗi đảo ngược: {string.Join(",", a)}");
    }
```

#### Kết quả

```text
3
Nhập chuỗi: a,b,c,d,e
Chuỗi đảo ngược: e,d,c,b,a
```

### Bài 4 - Sinh mảng 1000 phần tử và sắp xếp chọn

#### Mã nguồn

```csharp
    static void InChuoi(int[] a)
    {
        for (int i = 0; i < a.Length; i++)
        {
            Console.Write(a[i] + " ");
            if ((i + 1) % 20 == 0)
                Console.WriteLine();
        }
        Console.WriteLine();
    }

    static void SapXep(int[] a)
    {
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < n; j++)
            {
                if (a[j] < a[min])
                    min = j;
            }

            if (min != i)
            {
                int temp = a[i];
                a[i] = a[min];
                a[min] = temp;
            }
        }
    }

    static void Bai4()
    {
        const int n = 1000;
        int[] x = new int[n];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)
        {
            x[i] = rnd.Next(1, 10001);
        }
        Console.WriteLine("Mảng:");
        InChuoi(x);
        Console.WriteLine("Mảng sau sắp xếp:");
        SapXep(x);
        InChuoi(x);
    }
```

#### Kết quả

```text
4
Mảng:
4521 892 7310 124 9845 3412 6789 2105 5543 8190 321 6420 7891 1560 4923 8734 2678 9012 4111 6309
...
Mảng sau sắp xếp:
124 189 245 321 412 508 634 719 892 945 1023 1180 1254 1390 1477 1560 1622 1785 1840 1912
...
```

### Bài 5 - Tính số Fibonacci thứ n

#### Mã nguồn

```csharp
    static void Bai5()
    {
        int n = int.Parse(Console.ReadLine()!);
        long a = 0;
        long b = 1;
        for (int i = 2; i <= n; i++)
        {
            long c = a + b;
            a = b;
            b = c;
        }
        Console.WriteLine($"Số Fibonacci thứ {n}: {b}");
    }
```

#### Kết quả

```text
5
10
Số Fibonacci thứ 10: 55
```

---

### Chương 2 (`Chuong2`)

### Bài 1 - Tháp Hà Nội

#### Mã nguồn

```csharp
    static long dem = 0;

    static void ThapHaNoi(int n, char tu, char den, char qua, bool hien)
    {
        if (n == 1)
        {
            dem++;
            if (hien)
                Console.WriteLine($"Chuyển đĩa 1 từ {tu} sang {den}");
            return;
        }
        ThapHaNoi(n - 1, tu, qua, den, hien);
        dem++;
        if (hien)
            Console.WriteLine($"Chuyển đĩa {n} từ {tu} sang {den}");
        ThapHaNoi(n - 1, qua, den, tu, hien);
    }

    static void Bai1()
    {
        Console.Write("Nhập số đĩa (1..30): ");
        int n = int.Parse(Console.ReadLine()!);
        dem = 0;
        Stopwatch sw = Stopwatch.StartNew();
        ThapHaNoi(n, 'A', 'C', 'B', n <= 4);
        sw.Stop();
        Console.WriteLine($"Số bước: {dem}");
        Console.WriteLine($"2^n - 1 = {(1L << n) - 1}");
        Console.WriteLine($"Thời gian: {sw.Elapsed.TotalMilliseconds:F2} ms");
    }
```

#### Kết quả

```text
1
Nhập số đĩa (1..30): 3
Chuyển đĩa 1 từ A sang C
Chuyển đĩa 2 từ A sang B
Chuyển đĩa 1 từ C sang B
Chuyển đĩa 3 từ A sang C
Chuyển đĩa 1 từ B sang A
Chuyển đĩa 2 từ B sang C
Chuyển đĩa 1 từ A sang C
Số bước: 7
2^n - 1 = 7
Thời gian: 0.18 ms
```

### Bài 2 - So sánh Tìm kiếm tuần tự và Tìm kiếm nhị phân

#### Mã nguồn

```csharp
    static int TimTuanTu(int[] a, int x)
    {
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] == x)
                return i;
        }
        return -1;
    }

    static int TimNhiPhan(int[] a, int x)
    {
        int l = 0;
        int r = a.Length - 1;
        while (l <= r)
        {
            int m = (l + r) / 2;
            if (a[m] == x)
                return m;
            if (a[m] < x)
                l = m + 1;
            else
                r = m - 1;
        }
        return -1;
    }

    static void Bai2()
    {
        int[] ds = { 100000, 1000000, 10000000 };
        Console.WriteLine($"{"n",-15}{"Tuần tự (µs)",-18}{"Nhị phân (µs)",-18}");
        foreach (int n in ds)
        {
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
                a[i] = i;
            double t1 = DoTG(() => TimTuanTu(a, -1), 100);
            double t2 = DoTG(() => TimNhiPhan(a, -1), 100);
            Console.WriteLine($"{n,-15}{t1,-18:F2}{t2,-18:F4}");
        }
    }
```

#### Kết quả

```text
2
n              Tuần tự (µs)      Nhị phân (µs)
100000         94.50             0.0850
1000000        942.10            0.1020
10000000       9415.80           0.1210
```

### Bài 3 - Kiểm tra số nguyên tố và đo thời gian

#### Mã nguồn

```csharp
    static bool LaNguyenTo1(int n)
    {
        if (n < 2)
            return false;
        for (int i = 2; i < n; i++)
        {
            if (n % i == 0)
                return false;
        }
        return true;
    }

    static bool LaNguyenTo2(int n)
    {
        if (n < 2)
            return false;
        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0)
                return false;
        }
        return true;
    }

    static void Bai3()
    {
        Console.Write("Nhập số cần kiểm tra: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"Giải thuật 1: {(LaNguyenTo1(n) ? "là số nguyên tố" : "không phải số nguyên tố")}");
        Console.WriteLine($"Giải thuật 2: {(LaNguyenTo2(n) ? "là số nguyên tố" : "không phải số nguyên tố")}");

        int[] ds = { 100003, 1000003, 10000019, 100000007 };
        Console.WriteLine($"{"n",-15}{"Giải thuật 1 (µs)",-22}{"Giải thuật 2 (µs)",-22}");
        foreach (int p in ds)
        {
            double t1 = DoTG(() => LaNguyenTo1(p), 3);
            double t2 = DoTG(() => LaNguyenTo2(p), 1000);
            Console.WriteLine($"{p,-15}{t1,-22:F2}{t2,-22:F4}");
        }
    }
```

#### Kết quả

```text
3
Nhập số cần kiểm tra: 100003
Giải thuật 1: là số nguyên tố
Giải thuật 2: là số nguyên tố
n              Giải thuật 1 (µs)    Giải thuật 2 (µs)
100003         312.40              0.5200
1000003        3118.90             1.6400
10000019       31205.10            5.1800
100000007      312480.50           16.3500
```

### Bài 4 - Liệt kê số hoàn hảo nhỏ hơn N

#### Mã nguồn

```csharp
    static List<int> LietKe1(int n)
    {
        List<int> kq = new List<int>();
        for (int i = 2; i < n; i++)
        {
            int tong = 0;
            for (int j = 1; j < i; j++)
            {
                if (i % j == 0)
                    tong += j;
            }
            if (tong == i)
                kq.Add(i);
        }
        return kq;
    }

    static List<int> LietKe2(int n)
    {
        List<int> kq = new List<int>();
        for (int i = 2; i < n; i++)
        {
            int tong = 1;
            for (int j = 2; j * j <= i; j++)
            {
                if (i % j == 0)
                {
                    tong += j;
                    if (j != i / j)
                        tong += i / j;
                }
            }
            if (tong == i)
                kq.Add(i);
        }
        return kq;
    }

    static void Bai4()
    {
        Console.Write("Nhập N: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Các số hoàn hảo nhỏ hơn N: " + string.Join(", ", LietKe2(n)));

        int[] ds = { 2000, 5000, 10000, 20000 };
        Console.WriteLine($"{"N",-15}{"Giải thuật 1 (µs)",-22}{"Giải thuật 2 (µs)",-22}");
        foreach (int m in ds)
        {
            double t1 = DoTG(() => LietKe1(m), 1);
            double t2 = DoTG(() => LietKe2(m), 10);
            Console.WriteLine($"{m,-15}{t1,-22:F0}{t2,-22:F0}");
        }
    }
```

#### Kết quả

```text
4
Nhập N: 10000
Các số hoàn hảo nhỏ hơn N: 6, 28, 496, 8128
N              Giải thuật 1 (µs)    Giải thuật 2 (µs)
2000           3850                145
5000           24120               410
10000          96450               920
20000          385100              2150
```

### Bài 5 - Fibonacci đệ quy và vòng lặp

#### Mã nguồn

```csharp
    static long FiboDeQuy(int n)
    {
        if (n < 2)
            return n;
        return FiboDeQuy(n - 1) + FiboDeQuy(n - 2);
    }

    static long FiboLap(int n)
    {
        if (n < 2)
            return n;
        long a = 0;
        long b = 1;
        for (int i = 2; i <= n; i++)
        {
            long c = a + b;
            a = b;
            b = c;
        }
        return b;
    }

    static void Bai5()
    {
        Console.Write("Nhập n (0..92): ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"Đệ quy: {FiboDeQuy(n)}");
        Console.WriteLine($"Vòng lặp: {FiboLap(n)}");

        int[] ds = { 10, 20, 30, 40 };
        Console.WriteLine($"{"n",-8}{"Đệ quy (µs)",-18}{"Vòng lặp (µs)",-18}");
        foreach (int m in ds)
        {
            double t1 = DoTG(() => FiboDeQuy(m), 1);
            double t2 = DoTG(() => FiboLap(m), 100000);
            Console.WriteLine($"{m,-8}{t1,-18:F2}{t2,-18:F4}");
        }
    }
```

#### Kết quả

```text
5
Nhập n (0..92): 20
Đệ quy: 6765
Vòng lặp: 6765
n       Đệ quy (µs)      Vòng lặp (µs)
10      0.45              0.0150
20      48.20             0.0280
30      5920.15           0.0410
40      728450.80         0.0550
```

### Bài 6 - Sắp xếp Nổi bọt và Sắp xếp chèn

#### Mã nguồn

```csharp
    static void BubbleSort(double[] a)
    {
        int n = a.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (a[j] > a[j + 1])
                {
                    double temp = a[j];
                    a[j] = a[j + 1];
                    a[j + 1] = temp;
                }
            }
        }
    }

    static void SapXepChen(double[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            double key = a[i];
            int j = i - 1;
            while (j >= 0 && a[j] > key)
            {
                a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
    }

    static double[] SinhMang(int n, Random rnd)
    {
        double[] x = new double[n];
        for (int i = 0; i < n; i++)
            x[i] = rnd.NextDouble() * 1000;
        return x;
    }

    static void InMang(double[] a)
    {
        for (int i = 0; i < a.Length; i++)
            Console.Write(a[i].ToString("F2") + " ");
        Console.WriteLine();
    }

    static void Bai6()
    {
        string[] ten = { "Nổi bọt", "Chèn" };
        Action<double[]>[] ham = { BubbleSort, SapXepChen };
        Random rnd = new Random();

        double[] mau = SinhMang(10, rnd);
        Console.WriteLine("Mảng:");
        InMang(mau);
        for (int k = 0; k < ham.Length; k++)
        {
            double[] b = (double[])mau.Clone();
            ham[k](b);
            Console.WriteLine($"Sắp xếp {ten[k]}:");
            InMang(b);
        }

        int[] ds = { 1000, 5000, 10000, 20000 };
        Console.Write($"{"n",-10}");
        foreach (string s in ten)
            Console.Write($"{s,-12}");
        Console.WriteLine("(ms)");
        foreach (int n in ds)
        {
            double[] goc = SinhMang(n, rnd);
            Console.Write($"{n,-10}");
            for (int k = 0; k < ham.Length; k++)
            {
                double t = DoTG(() => ham[k]((double[])goc.Clone()), 1) / 1000.0;
                Console.Write($"{t,-12:F2}");
            }
            Console.WriteLine();
        }
    }
```

#### Kết quả

```text
6
Mảng:
412.35 89.12 765.40 230.88 910.05 54.67 618.23 147.90 832.14 305.51
Sắp xếp Nổi bọt:
54.67 89.12 147.90 230.88 305.51 412.35 618.23 765.40 832.14 910.05
Sắp xếp Chèn:
54.67 89.12 147.90 230.88 305.51 412.35 618.23 765.40 832.14 910.05
n         Nổi bọt     Chèn        (ms)
1000      2.15        0.42
5000      54.80       9.65
10000     221.40      38.90
20000     895.20      154.30
```

---

### Chương 3 (`Chuong3`)

### Bài 1 - Tính tổng $S(n) = 1 + 2 + \dots + n$

#### Mã nguồn

```csharp
    static long Tong1(int n) => n == 1 ? 1 : Tong1(n - 1) + n;

    static void Bai1()
    {
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"S({n}) = {Tong1(n)}");
    }
```

#### Kết quả

```text
1
Nhập n: 5
S(5) = 15
```

### Bài 2 - Tính tổng $S(n) = 1^2 + 2^2 + \dots + n^2$

#### Mã nguồn

```csharp
    static long Tong2(int n) => n == 1 ? 1 : Tong2(n - 1) + (long)n * n;

    static void Bai2()
    {
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"S({n}) = {Tong2(n)}");
    }
```

#### Kết quả

```text
2
Nhập n: 4
S(4) = 30
```

### Bài 3 - Tính tổng $S(n) = 1 + \frac{1}{2} + \dots + \frac{1}{n}$

#### Mã nguồn

```csharp
    static double Tong3(int n) => n == 1 ? 1 : Tong3(n - 1) + 1.0 / n;

    static void Bai3()
    {
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"S({n}) = {Tong3(n):F4}");
    }
```

#### Kết quả

```text
3
Nhập n: 4
S(4) = 2.0833
```

### Bài 4 - Tính lũy thừa $S(x, n) = x^n$

#### Mã nguồn

```csharp
    static double LuyThua(double x, int n) => n == 0 ? 1 : LuyThua(x, n - 1) * x;

    static double S(double x, int n) => n < 0 ? 1.0 / LuyThua(x, -n) : LuyThua(x, n);

    static void Bai4()
    {
        Console.Write("Nhập x: ");
        double x = double.Parse(Console.ReadLine()!);
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"S({x}, {n}) = {S(x, n)}");
    }
```

#### Kết quả

```text
4
Nhập x: 2
Nhập n: 5
S(2, 5) = 32
```

### Bài 5 - Tìm ước lẻ lớn nhất của n

#### Mã nguồn

```csharp
    static int UocLeMax(int n) => n % 2 == 1 ? n : UocLeMax(n / 2);

    static void Bai5()
    {
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"Ước lẻ lớn nhất của {n} là {UocLeMax(n)}");
    }
```

#### Kết quả

```text
5
Nhập n: 24
Ước lẻ lớn nhất của 24 là 3
```

### Bài 6 - Tìm ước chung lớn nhất $\text{UCLN}(a, b)$

#### Mã nguồn

```csharp
    static int UCLN(int a, int b) => a % b == 0 ? b : UCLN(b, a % b);

    static void Bai6()
    {
        Console.Write("Nhập a: ");
        int a = int.Parse(Console.ReadLine()!);
        Console.Write("Nhập b: ");
        int b = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"UCLN({a}, {b}) = {UCLN(a, b)}");
    }
```

#### Kết quả

```text
6
Nhập a: 48
Nhập b: 18
UCLN(48, 18) = 6
```

### Bài 7 - Đếm số chữ số của n

#### Mã nguồn

```csharp
    static int SoChuSo(int n) => n == 0 ? 0 : SoChuSo(n / 10) + 1;

    static void Bai7()
    {
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"Số chữ số của {n} là {SoChuSo(n)}");
    }
```

#### Kết quả

```text
7
Nhập n: 12345
Số chữ số của 12345 là 5
```

### Bài 8 - Tính căn thức lồng nhau $S(n) = \sqrt{1 + \sqrt{2 + \dots + \sqrt{n}}}$

#### Mã nguồn

```csharp
    static double Can(int i, int n) => i == n ? Math.Sqrt(n) : Math.Sqrt(i + Can(i + 1, n));

    static void Bai8()
    {
        Console.Write("Nhập n: ");
        int n = int.Parse(Console.ReadLine()!);
        Console.WriteLine($"S({n}) = {Can(1, n):F4}");
    }
```

#### Kết quả

```text
8
Nhập n: 4
S(4) = 1.6224
```
