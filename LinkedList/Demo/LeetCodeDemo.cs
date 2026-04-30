using LinkedList.LeetCode;

namespace LinkedList.Demo;

/// <summary>LeetCode 12 題的互動式展示。</summary>
public sealed class LeetCodeDemo : IDemo
{
    /// <inheritdoc/>
    public string Title => "LeetCode 題目練習";

    private readonly (string Id, string Name, Action Runner)[] problems;

    /// <summary>建構並註冊所有題目展示。</summary>
    public LeetCodeDemo()
    {
        problems = new (string, string, Action)[]
        {
            ("206", "Reverse Linked List (Easy)", Run206),
            ("21",  "Merge Two Sorted Lists (Easy)", Run21),
            ("141", "Linked List Cycle (Easy)", Run141),
            ("142", "Linked List Cycle II (Medium)", Run142),
            ("160", "Intersection of Two Lists (Easy)", Run160),
            ("19",  "Remove Nth From End (Medium)", Run19),
            ("234", "Palindrome Linked List (Easy)", Run234),
            ("2",   "Add Two Numbers (Medium)", Run2),
            ("138", "Copy Random List (Medium)", Run138),
            ("25",  "Reverse Nodes in k-Group (Hard)", Run25),
            ("23",  "Merge k Sorted Lists (Hard)", Run23),
            ("146", "LRU Cache (Medium)", Run146),
        };
    }

    /// <inheritdoc/>
    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {Title} ===");
            for (int i = 0; i < problems.Length; i++)
            {
                Console.WriteLine($"{i + 1,2}. P{problems[i].Id} - {problems[i].Name}");
            }

            Console.WriteLine(" 0. 返回主選單");
            Console.Write("請選擇：");
            var choice = Console.ReadLine()?.Trim();
            if (choice == "0")
            {
                return;
            }

            if (int.TryParse(choice, out var idx) && idx >= 1 && idx <= problems.Length)
            {
                Console.WriteLine();
                problems[idx - 1].Runner();
            }
            else
            {
                Console.WriteLine("無效選項。");
            }
        }
    }

    private static string Format(ListNode? head) => head is null ? "null" : string.Join(" -> ", ListNode.ToArray(head));

    private static void Run206()
    {
        var head = ListNode.FromArray(1, 2, 3, 4, 5);
        Console.WriteLine($"輸入：{Format(head)}");
        var reversed = P206_ReverseLinkedList.ReverseIterative(head);
        Console.WriteLine($"迭代反轉：{Format(reversed)}");

        var head2 = ListNode.FromArray(1, 2, 3, 4, 5);
        var rec = P206_ReverseLinkedList.ReverseRecursive(head2);
        Console.WriteLine($"遞迴反轉：{Format(rec)}");
    }

    private static void Run21()
    {
        var l1 = ListNode.FromArray(1, 2, 4);
        var l2 = ListNode.FromArray(1, 3, 4);
        Console.WriteLine($"l1={Format(l1)}, l2={Format(l2)}");
        Console.WriteLine($"合併：{Format(P21_MergeTwoSortedLists.MergeTwoLists(l1, l2))}");
    }

    private static void Run141()
    {
        var head = ListNode.FromArray(3, 2, 0, -4)!;
        // 製造環：尾節點指向第二個節點
        var tail = head;
        while (tail.next is not null)
        {
            tail = tail.next;
        }

        tail.next = head.next;
        Console.WriteLine("輸入：3->2->0->-4，尾接到 index=1");
        Console.WriteLine($"HasCycle = {P141_LinkedListCycle.HasCycle(head)}");
    }

    private static void Run142()
    {
        var head = ListNode.FromArray(3, 2, 0, -4)!;
        var tail = head;
        while (tail.next is not null)
        {
            tail = tail.next;
        }

        var entry = head.next!;
        tail.next = entry;
        var detected = P142_LinkedListCycleII.DetectCycle(head);
        Console.WriteLine($"環入口節點 val = {detected?.val}（預期 2）");
    }

    private static void Run160()
    {
        var common = ListNode.FromArray(8, 4, 5);
        var a = ListNode.FromArray(4, 1);
        var b = ListNode.FromArray(5, 6, 1);
        ListNode tailOf(ListNode h) { while (h.next is not null) { h = h.next; } return h; }
        tailOf(a!).next = common;
        tailOf(b!).next = common;
        var node = P160_IntersectionOfTwoLists.GetIntersectionNode(a, b);
        Console.WriteLine($"交會節點 val = {node?.val}（預期 8）");
    }

    private static void Run19()
    {
        var head = ListNode.FromArray(1, 2, 3, 4, 5);
        Console.WriteLine($"輸入：{Format(head)}, n=2");
        Console.WriteLine($"輸出：{Format(P19_RemoveNthFromEnd.RemoveNthFromEnd(head, 2))}");
    }

    private static void Run234()
    {
        var h1 = ListNode.FromArray(1, 2, 2, 1);
        var h2 = ListNode.FromArray(1, 2, 3);
        Console.WriteLine($"1->2->2->1 是迴文？{P234_PalindromeLinkedList.IsPalindrome(h1)}");
        Console.WriteLine($"1->2->3   是迴文？{P234_PalindromeLinkedList.IsPalindrome(h2)}");
    }

    private static void Run2()
    {
        var l1 = ListNode.FromArray(2, 4, 3);
        var l2 = ListNode.FromArray(5, 6, 4);
        Console.WriteLine($"342 + 465 = ?  結果（逆序）：{Format(P2_AddTwoNumbers.AddTwoNumbers(l1, l2))}（預期 7->0->8 = 807）");
    }

    private static void Run138()
    {
        var n1 = new P138_CopyRandomList.Node(1);
        var n2 = new P138_CopyRandomList.Node(2);
        n1.next = n2;
        n1.random = n2;
        n2.random = n2;
        var clone = P138_CopyRandomList.CopyRandomList(n1)!;
        Console.WriteLine($"clone.val={clone.val}, clone.next.val={clone.next!.val}, clone.random.val={clone.random!.val}");
        Console.WriteLine($"是否為深拷貝？{!ReferenceEquals(clone, n1)}（預期 True）");
    }

    private static void Run25()
    {
        var head = ListNode.FromArray(1, 2, 3, 4, 5);
        Console.WriteLine($"輸入：1->2->3->4->5, k=2");
        Console.WriteLine($"輸出：{Format(P25_ReverseKGroup.ReverseKGroup(head, 2))}（預期 2->1->4->3->5）");

        var head2 = ListNode.FromArray(1, 2, 3, 4, 5);
        Console.WriteLine($"輸入：1->2->3->4->5, k=3");
        Console.WriteLine($"輸出：{Format(P25_ReverseKGroup.ReverseKGroup(head2, 3))}（預期 3->2->1->4->5）");
    }

    private static void Run23()
    {
        var lists = new ListNode?[]
        {
            ListNode.FromArray(1, 4, 5),
            ListNode.FromArray(1, 3, 4),
            ListNode.FromArray(2, 6),
        };
        Console.WriteLine($"合併 [[1,4,5],[1,3,4],[2,6]]：{Format(P23_MergeKSortedLists.MergeKLists(lists))}");
    }

    private static void Run146()
    {
        var cache = new P146_LRUCache(2);
        cache.Put(1, 1);
        cache.Put(2, 2);
        Console.WriteLine($"Get(1) = {cache.Get(1)} (預期 1)");
        cache.Put(3, 3); // 淘汰 key=2
        Console.WriteLine($"Get(2) = {cache.Get(2)} (預期 -1)");
        cache.Put(4, 4); // 淘汰 key=1
        Console.WriteLine($"Get(1) = {cache.Get(1)} (預期 -1)");
        Console.WriteLine($"Get(3) = {cache.Get(3)} (預期 3)");
        Console.WriteLine($"Get(4) = {cache.Get(4)} (預期 4)");
    }
}
