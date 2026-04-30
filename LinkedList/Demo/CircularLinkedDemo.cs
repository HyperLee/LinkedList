using LinkedList.Circular;

namespace LinkedList.Demo;

/// <summary>環狀鏈結串列的互動式 Demo（單向環狀）。</summary>
public sealed class CircularLinkedDemo : IDemo
{
    private readonly CircularLinkedList<int> list = new();

    /// <inheritdoc/>
    public string Title => "環狀鏈結串列 (Circular Linked List)";

    /// <inheritdoc/>
    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {Title} ===");
            Console.WriteLine($"目前內容：{list}  (Count={list.Count})");
            Console.WriteLine("1. AddFirst   2. AddLast   3. RemoveFirst   4. RemoveLast");
            Console.WriteLine("5. Remove(value)   6. Contains(value)   7. 安全走訪一圈");
            Console.WriteLine("8. 約瑟夫問題 (以目前內容)   9. Clear");
            Console.WriteLine("0. 返回主選單");
            Console.Write("請選擇：");
            var choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1":
                        list.AddFirst(ReadInt("請輸入要插入的整數："));
                        break;
                    case "2":
                        list.AddLast(ReadInt("請輸入要插入的整數："));
                        break;
                    case "3":
                        Console.WriteLine($"已移除：{list.RemoveFirst()}");
                        break;
                    case "4":
                        Console.WriteLine($"已移除：{list.RemoveLast()}");
                        break;
                    case "5":
                        Console.WriteLine(list.Remove(ReadInt("請輸入要移除的值：")) ? "移除成功" : "找不到該值");
                        break;
                    case "6":
                        Console.WriteLine(list.Contains(ReadInt("請輸入要查詢的值：")) ? "存在" : "不存在");
                        break;
                    case "7":
                        Console.WriteLine("走訪：" + string.Join(", ", list.Traverse()));
                        break;
                    case "8":
                        var k = ReadInt("請輸入間隔 k (>=1)：");
                        var snapshot = string.Join(", ", list.Traverse());
                        var order = list.Josephus(k);
                        Console.WriteLine($"原內容：{snapshot}");
                        Console.WriteLine("移除順序：" + string.Join(" -> ", order));
                        Console.WriteLine($"倖存者：{order[^1]}（注意：執行後串列已被清空）");
                        break;
                    case "9":
                        list.Clear();
                        Console.WriteLine("已清空");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("無效選項，請重新輸入。");
                        break;
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException or FormatException)
            {
                Console.WriteLine($"錯誤：{ex.Message}");
            }
        }
    }

    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        var line = Console.ReadLine();
        if (!int.TryParse(line, out var value))
        {
            throw new FormatException($"無法將 '{line}' 解析為整數。");
        }

        return value;
    }
}
