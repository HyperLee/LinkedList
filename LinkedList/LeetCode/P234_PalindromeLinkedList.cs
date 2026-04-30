namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 234. Palindrome Linked List（迴文鏈結串列）。難度：Easy。
/// <para>連結：https://leetcode.com/problems/palindrome-linked-list/</para>
/// <para>O(1) 空間解法：找中點 → 反轉後半段 → 與前半段逐一比對。</para>
/// </summary>
public static class P234_PalindromeLinkedList
{
    /// <summary>時間 O(n)，空間 O(1)。注意：此解法會修改原串列結構。</summary>
    public static bool IsPalindrome(ListNode? head)
    {
        if (head is null || head.next is null)
        {
            return true;
        }

        // 1. 以快慢指標找到中點。
        var slow = head;
        var fast = head;
        while (fast.next is not null && fast.next.next is not null)
        {
            slow = slow.next!;
            fast = fast.next.next;
        }

        // 2. 反轉後半段（從 slow.next 開始）。
        var second = ReverseList(slow.next);

        // 3. 雙端逐一比對。
        var p1 = head;
        var p2 = second;
        bool result = true;
        while (p2 is not null)
        {
            if (p1!.val != p2.val)
            {
                result = false;
                break;
            }

            p1 = p1.next;
            p2 = p2.next;
        }

        return result;
    }

    private static ListNode? ReverseList(ListNode? head)
    {
        ListNode? prev = null;
        var curr = head;
        while (curr is not null)
        {
            var next = curr.next;
            curr.next = prev;
            prev = curr;
            curr = next;
        }

        return prev;
    }
}
