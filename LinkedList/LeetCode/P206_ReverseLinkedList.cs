namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 206. Reverse Linked List（反轉鏈結串列）。難度：Easy。
/// <para>輸入 1->2->3->4->5，輸出 5->4->3->2->1。</para>
/// <para>連結：https://leetcode.com/problems/reverse-linked-list/</para>
/// </summary>
public static class P206_ReverseLinkedList
{
    /// <summary>解法一：迭代。時間 O(n)，空間 O(1)。</summary>
    public static ListNode? ReverseIterative(ListNode? head)
    {
        ListNode? prev = null;
        var current = head;
        while (current is not null)
        {
            // 暫存下一個，再把當前節點的 next 指向 prev。
            var next = current.next;
            current.next = prev;
            prev = current;
            current = next;
        }

        return prev;
    }

    /// <summary>解法二：遞迴。時間 O(n)，空間 O(n)（呼叫堆疊）。</summary>
    public static ListNode? ReverseRecursive(ListNode? head)
    {
        if (head is null || head.next is null)
        {
            return head;
        }

        var newHead = ReverseRecursive(head.next);
        head.next.next = head;
        head.next = null;
        return newHead;
    }
}
