namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 138. Copy List with Random Pointer（深拷貝含隨機指標的串列）。難度：Medium。
/// <para>連結：https://leetcode.com/problems/copy-list-with-random-pointer/</para>
/// <para>解法：使用 HashMap 將舊節點對應到新節點，第二次走訪時連接 next 與 random。</para>
/// </summary>
public static class P138_CopyRandomList
{
    /// <summary>含 random 指標的節點。</summary>
    public class Node
    {
        /// <summary>節點值。</summary>
        public int val;

        /// <summary>下一個節點。</summary>
        public Node? next;

        /// <summary>隨機指向的節點，可為 null 或自身。</summary>
        public Node? random;

        /// <summary>建構子。</summary>
        public Node(int val)
        {
            this.val = val;
        }
    }

    /// <summary>時間 O(n)，空間 O(n)。</summary>
    public static Node? CopyRandomList(Node? head)
    {
        if (head is null)
        {
            return null;
        }

        var map = new Dictionary<Node, Node>();

        var current = head;
        while (current is not null)
        {
            map[current] = new Node(current.val);
            current = current.next;
        }

        current = head;
        while (current is not null)
        {
            var clone = map[current];
            clone.next = current.next is null ? null : map[current.next];
            clone.random = current.random is null ? null : map[current.random];
            current = current.next;
        }

        return map[head];
    }
}
