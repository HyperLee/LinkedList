namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 2. Add Two Numbers（兩數相加，逆序儲存）。難度：Medium。
/// <para>連結：https://leetcode.com/problems/add-two-numbers/</para>
/// <para>每位數字以串列節點儲存且最低位在前。模擬國小直式加法 + 進位。</para>
/// </summary>
public static class P2_AddTwoNumbers
{
    /// <summary>時間 O(max(n, m))，空間 O(max(n, m))。</summary>
    public static ListNode? AddTwoNumbers(ListNode? l1, ListNode? l2)
    {
        var dummy = new ListNode();
        var tail = dummy;
        int carry = 0;

        while (l1 is not null || l2 is not null || carry > 0)
        {
            int sum = carry;
            if (l1 is not null)
            {
                sum += l1.val;
                l1 = l1.next;
            }

            if (l2 is not null)
            {
                sum += l2.val;
                l2 = l2.next;
            }

            carry = sum / 10;
            tail.next = new ListNode(sum % 10);
            tail = tail.next;
        }

        return dummy.next;
    }
}
