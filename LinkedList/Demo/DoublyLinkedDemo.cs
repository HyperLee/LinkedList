using LinkedList.DoublyLinked;

namespace LinkedList.Demo;

/// <summary>雙向鏈結串列的互動式 Demo。</summary>
public sealed class DoublyLinkedDemo : IDemo
{
    private readonly DoublyLinkedList<int> list = new();

    /// <inheritdoc/>
    public string Title => "雙向鏈結串列 (Doubly Linked List)";

    /// <inheritdoc/>
    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {Title} ===");
            Console.WriteLine($"目前內容：{list}  (Count={list.Count})");
            Console.WriteLine("1. AddFirst   2. AddLast   3. RemoveFirst   4. RemoveLast");
            Console.WriteLine("5. Remove(value)   6. Contains(value)");
            Console.WriteLine("7. 順向走訪   8. 反向走訪   9. Clear");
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
                        Console.WriteLine("順向：" + string.Join(", ", list.ForwardTraverse()));
                        break;
                    case "8":
                        Console.WriteLine("反向：" + string.Join(", ", list.BackwardTraverse()));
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
