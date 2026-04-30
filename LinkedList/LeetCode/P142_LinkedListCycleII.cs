namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 142. Linked List Cycle II（找出環的入口節點）。難度：Medium。
/// <para>連結：https://leetcode.com/problems/linked-list-cycle-ii/</para>
/// <para>數學推導：相遇後將其中一指標重設回 head，兩者每次各走一步，再次相遇處即為環入口。</para>
/// </summary>
public static class P142_LinkedListCycleII
{
    /// <summary>找不到環則回傳 <c>null</c>。時間 O(n)，空間 O(1)。</summary>
    public static ListNode? DetectCycle(ListNode? head)
    {
        var slow = head;
        var fast = head;
        while (fast is not null && fast.next is not null)
        {
            slow = slow!.next;
            fast = fast.next.next;
            if (ReferenceEquals(slow, fast))
            {
                // 找到相遇點後，由 head 與 slow 同時各走一步直到再次相遇。
                var ptr = head;
                while (!ReferenceEquals(ptr, slow))
                {
                    ptr = ptr!.next;
                    slow = slow!.next;
                }

                return ptr;
            }
        }

        return null;
    }
}
