- Họ tên: Trần Văn Hoàn
- MSV: 10125141
- Lớp: 124251

## Bài đã làm

### Bài tập Cây Nhị Phân (Mục 6.7.2)

| Bài | Nội dung                                                                                            |
| --- | --------------------------------------------------------------------------------------------------- |
| 1   | Đếm số nút trên cây nhị phân (`DemSoNut`)                                                           |
| 2   | Tính tổng giá trị các nút trên cây nhị phân (`TinhTong`)                                            |
| 3   | Hiển thị giá trị các nút trên cây nhị phân (`HienThiCacNut`)                                        |
| 4   | Hiển thị giá trị các nút có giá trị chẵn (`HienThiNutChan`)                                         |
| 5   | Đếm số nút có giá trị chẵn (`DemNutChan`)                                                           |
| 6   | Đếm số con trực tiếp của một nút trên cây nhị phân (`DemSoConCuaNut`)                               |
| 7   | Hiển thị giá trị các nút trên cây con trái (`HienThiCayConTrai`)                                    |
| 8   | Duyệt cây nhị phân theo các thứ tự: Pre-order (`N-L-R`), In-order (`L-N-R`) và Post-order (`L-R-N`) |
| 9   | Nhập cây nhị phân tùy chỉnh theo mức (`BuildCustomTree` sử dụng `Queue`)                            |

## Lệnh chạy

```bash
dotnet run
```

## Kết quả chạy

### Mã nguồn (`Program.cs`)

```csharp
using System;
using System.Collections.Generic;
using System.Text;

class Node
{
    public int Value;
    public Node? Left;
    public Node? Right;

    public Node(int value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}

class BinaryTree
{
    public Node? Root;

    // Xây dựng cây mẫu minh họa
    public void BuildSampleTree()
    {
        //         10
        //        /  \
        //       5    16
        //      / \     \
        //     2   8     20
        Root = new Node(10);
        Root.Left = new Node(5);
        Root.Right = new Node(16);
        Root.Left.Left = new Node(2);
        Root.Left.Right = new Node(8);
        Root.Right.Right = new Node(20);
    }

    // Nhập cây nhị phân tùy chỉnh theo mức (Level-order), nhập '#' cho nút rỗng
    public void BuildCustomTree()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Write("Nhập giá trị nút gốc (hoặc '#' nếu rỗng): ");
        string rootStr = (Console.ReadLine() ?? "").Trim();
        if (string.IsNullOrEmpty(rootStr) || rootStr == "#" || !int.TryParse(rootStr, out int rootVal))
        {
            Root = null;
            return;
        }

        Root = new Node(rootVal);
        Queue<Node> queue = new Queue<Node>();
        queue.Enqueue(Root);

        while (queue.Count > 0)
        {
            Node current = queue.Dequeue();

            Console.Write($"Con TRÁI của {current.Value} (nhập '#' nếu không có): ");
            string leftStr = (Console.ReadLine() ?? "").Trim();
            if (int.TryParse(leftStr, out int leftVal))
            {
                current.Left = new Node(leftVal);
                queue.Enqueue(current.Left);
            }

            Console.Write($"Con PHẢI của {current.Value} (nhập '#' nếu không có): ");
            string rightStr = (Console.ReadLine() ?? "").Trim();
            if (int.TryParse(rightStr, out int rightVal))
            {
                current.Right = new Node(rightVal);
                queue.Enqueue(current.Right);
            }
        }
    }

    // Bài 1: Đếm số nút trên cây nhị phân
    public int DemSoNut(Node? node)
    {
        if (node == null) return 0;
        return 1 + DemSoNut(node.Left) + DemSoNut(node.Right);
    }

    // Bài 2: Tính tổng giá trị các nút trên cây nhị phân
    public int TinhTong(Node? node)
    {
        if (node == null) return 0;
        return node.Value + TinhTong(node.Left) + TinhTong(node.Right);
    }

    // Bài 3: Hiển thị giá trị các nút trên cây nhị phân
    public void HienThiCacNut(Node? node)
    {
        if (node == null) return;
        Console.Write(node.Value + " ");
        HienThiCacNut(node.Left);
        HienThiCacNut(node.Right);
    }

    // Bài 4: Hiển thị giá trị các nút có giá trị chẵn
    public void HienThiNutChan(Node? node)
    {
        if (node == null) return;
        if (node.Value % 2 == 0)
            Console.Write(node.Value + " ");
        HienThiNutChan(node.Left);
        HienThiNutChan(node.Right);
    }

    // Bài 5: Đếm số nút có giá trị chẵn
    public int DemNutChan(Node? node)
    {
        if (node == null) return 0;
        int count = (node.Value % 2 == 0) ? 1 : 0;
        return count + DemNutChan(node.Left) + DemNutChan(node.Right);
    }

    // Tìm nút theo giá trị (hỗ trợ Bài 6)
    public Node? TimNut(Node? node, int target)
    {
        if (node == null) return null;
        if (node.Value == target) return node;
        Node? leftFound = TimNut(node.Left, target);
        return leftFound ?? TimNut(node.Right, target);
    }

    // Bài 6: Đếm số con trực tiếp của một nút (0, 1 hoặc 2)
    public int DemSoConCuaNut(Node? node)
    {
        if (node == null) return 0;
        int children = 0;
        if (node.Left != null) children++;
        if (node.Right != null) children++;
        return children;
    }

    // Bài 7: Hiển thị giá trị các nút trên cây con trái
    public void HienThiCayConTrai()
    {
        if (Root?.Left == null)
        {
            Console.Write("(Không có cây con trái)");
            return;
        }
        HienThiCacNut(Root.Left);
    }

    // Bài 8: Duyệt cây theo các thứ tự
    public void DuyetPreOrder(Node? node) // N - L - R
    {
        if (node == null) return;
        Console.Write(node.Value + " ");
        DuyetPreOrder(node.Left);
        DuyetPreOrder(node.Right);
    }

    public void DuyetInOrder(Node? node) // L - N - R
    {
        if (node == null) return;
        DuyetInOrder(node.Left);
        Console.Write(node.Value + " ");
        DuyetInOrder(node.Right);
    }

    public void DuyetPostOrder(Node? node) // L - R - N
    {
        if (node == null) return;
        DuyetPostOrder(node.Left);
        DuyetPostOrder(node.Right);
        Console.Write(node.Value + " ");
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        BinaryTree tree = new BinaryTree();
        tree.BuildSampleTree();

        while (true)
        {
            Console.WriteLine("\n================ MENU BÀI TẬP CÂY NHỊ PHÂN (6.7.2) ================");
            Console.WriteLine("1. Đếm số nút trên cây nhị phân");
            Console.WriteLine("2. Tính tổng giá trị các nút trên cây nhị phân");
            Console.WriteLine("3. Hiển thị giá trị các nút trên cây nhị phân");
            Console.WriteLine("4. Hiển thị giá trị các nút có giá trị chẵn");
            Console.WriteLine("5. Đếm số nút có giá trị chẵn");
            Console.WriteLine("6. Đếm số con của một nút trên cây nhị phân");
            Console.WriteLine("7. Hiển thị giá trị các nút trên cây con trái");
            Console.WriteLine("8. Duyệt cây nhị phân theo các thứ tự (Pre / In / Post)");
            Console.WriteLine("9. Nhập cây nhị phân mới (hoặc dùng cây mẫu hiện tại)");
            Console.WriteLine("0. Thoát (hoặc ấn Enter trống)");
            Console.Write("Chọn (0-9): ");

            string chon = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrEmpty(chon) || chon == "0") break;

            Console.WriteLine();
            switch (chon)
            {
                case "1":
                    Console.WriteLine($"Tổng số nút trên cây: {tree.DemSoNut(tree.Root)}");
                    break;

                case "2":
                    Console.WriteLine($"Tổng giá trị các nút: {tree.TinhTong(tree.Root)}");
                    break;

                case "3":
                    Console.Write("Các nút trên cây: ");
                    tree.HienThiCacNut(tree.Root);
                    Console.WriteLine();
                    break;

                case "4":
                    Console.Write("Các nút có giá trị chẵn: ");
                    tree.HienThiNutChan(tree.Root);
                    Console.WriteLine();
                    break;

                case "5":
                    Console.WriteLine($"Số nút có giá trị chẵn: {tree.DemNutChan(tree.Root)}");
                    break;

                case "6":
                    Console.Write("Nhập giá trị nút cần kiểm tra (Enter trống để hủy): ");
                    string valStr = (Console.ReadLine() ?? "").Trim();
                    if (string.IsNullOrEmpty(valStr)) break;

                    if (int.TryParse(valStr, out int val))
                    {
                        Node? target = tree.TimNut(tree.Root, val);
                        if (target == null)
                            Console.WriteLine($"Không tìm thấy nút có giá trị {val} trên cây.");
                        else
                            Console.WriteLine($"Nút {val} có {tree.DemSoConCuaNut(target)} nút con trực tiếp.");
                    }
                    else
                    {
                        Console.WriteLine("Giá trị không hợp lệ!");
                    }
                    break;

                case "7":
                    Console.Write("Các nút trên cây con trái: ");
                    tree.HienThiCayConTrai();
                    Console.WriteLine();
                    break;

                case "8":
                    Console.Write("Pre-order  (N-L-R): ");
                    tree.DuyetPreOrder(tree.Root);
                    Console.WriteLine();

                    Console.Write("In-order   (L-N-R): ");
                    tree.DuyetInOrder(tree.Root);
                    Console.WriteLine();

                    Console.Write("Post-order (L-R-N): ");
                    tree.DuyetPostOrder(tree.Root);
                    Console.WriteLine();
                    break;

                case "9":
                    tree.BuildCustomTree();
                    Console.WriteLine("Đã cập nhật cây nhị phân mới!");
                    break;

                default:
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    break;
            }
        }
    }
}
```

### Kết quả chạy từng bài (trên cây mẫu: gốc `10`, trái `5 -> (2, 8)`, phải `16 -> (#, 20)`)

#### Bài 1 - Đếm số nút trên cây nhị phân

```text
Chọn (0-9): 1

Tổng số nút trên cây: 6
```

#### Bài 2 - Tính tổng giá trị các nút trên cây nhị phân

```text
Chọn (0-9): 2

Tổng giá trị các nút: 61
```

#### Bài 3 - Hiển thị giá trị các nút trên cây nhị phân

```text
Chọn (0-9): 3

Các nút trên cây: 10 5 2 8 16 20
```

#### Bài 4 - Hiển thị giá trị các nút có giá trị chẵn

```text
Chọn (0-9): 4

Các nút có giá trị chẵn: 10 2 8 16 20
```

#### Bài 5 - Đếm số nút có giá trị chẵn

```text
Chọn (0-9): 5

Số nút có giá trị chẵn: 5
```

#### Bài 6 - Đếm số con trực tiếp của một nút

```text
Chọn (0-9): 6

Nhập giá trị nút cần kiểm tra (Enter trống để hủy): 5
Nút 5 có 2 nút con trực tiếp.
```

#### Bài 7 - Hiển thị giá trị các nút trên cây con trái

```text
Chọn (0-9): 7

Các nút trên cây con trái: 5 2 8
```

#### Bài 8 - Duyệt cây nhị phân theo các thứ tự (`Pre` / `In` / `Post`)

```text
Chọn (0-9): 8

Pre-order  (N-L-R): 10 5 2 8 16 20
In-order   (L-N-R): 2 5 8 10 16 20
Post-order (L-R-N): 2 8 5 20 16 10
```

#### Bài 9 - Nhập cây nhị phân mới theo mức (`Level-order`)

```text
Chọn (0-9): 9

Nhập giá trị nút gốc (hoặc '#' nếu rỗng): 15
Con TRÁI của 15 (nhập '#' nếu không có): 7
Con PHẢI của 15 (nhập '#' nếu không có): 22
Con TRÁI của 7 (nhập '#' nếu không có): #
Con PHẢI của 7 (nhập '#' nếu không có): #
Con TRÁI của 22 (nhập '#' nếu không có): #
Con PHẢI của 22 (nhập '#' nếu không có): #
Đã cập nhật cây nhị phân mới!
```
