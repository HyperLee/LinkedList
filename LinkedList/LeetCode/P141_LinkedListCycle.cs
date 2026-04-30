namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 141. Linked List Cycle（判斷鏈結串列是否有環）。難度：Easy。
/// <para>連結：https://leetcode.com/problems/linked-list-cycle/</para>
/// <para>經典「龜兔賽跑（Floyd 快慢指標）」：若有環，快指標終會追上慢指標。</para>
/// </summary>
public static class P141_LinkedListCycle
{
    /// <summary>時間 O(n)，空間 O(1)。</summary>
    public static bool HasCycle(ListNode? head)
    {
        var slow = head;
        var fast = head;
        while (fast is not null && fast.next is not null)
        {
            slow = slow!.next;
            fast = fast.next.next;
            if (ReferenceEquals(slow, fast))
            {
                return true;
            }
        }

        return false;
    }
}
