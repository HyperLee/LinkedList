using LinkedList.Demo;

namespace LinkedList;

/// <summary>
/// 鏈結串列教學專案的互動式 CLI 進入點。
/// 提供主選單，使用者可選擇要操作三種鏈結串列或執行 LeetCode 範例。
/// </summary>
internal static class Program
{
    private static readonly IDemo[] Demos =
    {
        new SinglyLinkedDemo(),
        new DoublyLinkedDemo(),
        new CircularLinkedDemo(),
        new LeetCodeDemo(),
    };

    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== 鏈結串列教學 Demo =====");
            for (int i = 0; i < Demos.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Demos[i].Title}");
            }

            Console.WriteLine("0. 離開");
            Console.Write("請選擇：");
            var choice = Console.ReadLine()?.Trim();

            if (choice == "0")
            {
                Console.WriteLine("再見！");
                return;
            }

            if (int.TryParse(choice, out var idx) && idx >= 1 && idx <= Demos.Length)
            {
                Demos[idx - 1].Run();
            }
            else
            {
                Console.WriteLine("無效選項，請重新輸入。");
            }
        }
    }
}
