namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 慣用的單向鏈結串列節點定義（int 值），刻意與專案內部的泛型節點分離，
/// 方便讀者直接對照官方題目樣板。
/// </summary>
public class ListNode
{
    /// <summary>節點儲存的整數值。</summary>
    public int val;

    /// <summary>指向下一個節點。</summary>
    public ListNode? next;

    /// <summary>建構節點。</summary>
    /// <param name="val">節點值，預設 0。</param>
    /// <param name="next">下一個節點，預設 null。</param>
    public ListNode(int val = 0, ListNode? next = null)
    {
        this.val = val;
        this.next = next;
    }

    /// <summary>由 int 陣列建立鏈結串列，回傳頭節點；空陣列回傳 <c>null</c>。</summary>
    public static ListNode? FromArray(params int[] values)
    {
        if (values is null || values.Length == 0)
        {
            return null;
        }

        var head = new ListNode(values[0]);
        var current = head;
        for (int i = 1; i < values.Length; i++)
        {
            current.next = new ListNode(values[i]);
            current = current.next;
        }

        return head;
    }

    /// <summary>把鏈結串列展平成 int 陣列，方便驗證。</summary>
    public static int[] ToArray(ListNode? head)
    {
        var list = new List<int>();
        var current = head;
        while (current is not null)
        {
            list.Add(current.val);
            current = current.next;
        }

        return list.ToArray();
    }
}
