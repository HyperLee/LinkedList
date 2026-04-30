using System.Collections;
using System.Text;
using LinkedList.Common;

namespace LinkedList.Circular;

/// <summary>
/// 環狀鏈結串列 (Circular Linked List)，本實作為單向環狀。
/// <para>結尾節點的 <c>Next</c> 指向頭節點，因此可從任一節點走遍整個串列。</para>
/// <para>遍歷時務必以「走訪 <see cref="Count"/> 次」或「節點 == head」作為終止條件，避免無窮迴圈。</para>
/// </summary>
/// <typeparam name="T">節點儲存的資料型別。</typeparam>
public sealed class CircularLinkedList<T> : ILinkedList<T>
{
    private CircularLinkedNode<T>? head;
    private CircularLinkedNode<T>? tail;
    private readonly IEqualityComparer<T> comparer;

    /// <summary>目前串列內的節點總數。</summary>
    public int Count { get; private set; }

    /// <summary>串列是否為空。</summary>
    public bool IsEmpty => Count == 0;

    /// <summary>串列頭節點（唯讀）。</summary>
    public CircularLinkedNode<T>? Head => head;

    /// <summary>建立空的環狀鏈結串列。</summary>
    public CircularLinkedList() : this(EqualityComparer<T>.Default)
    {
    }

    /// <summary>建立空的環狀鏈結串列並指定自訂比較器。</summary>
    public CircularLinkedList(IEqualityComparer<T> comparer)
    {
        this.comparer = comparer ?? throw new ArgumentNullException(nameof(comparer));
    }

    /// <summary>於串列開頭加入節點，時間複雜度 O(1)。</summary>
    public void AddFirst(T value)
    {
        var node = new CircularLinkedNode<T>(value);
        if (head is null)
        {
            head = tail = node;
            node.Next = node;
        }
        else
        {
            node.Next = head;
            tail!.Next = node;
            head = node;
        }

        Count++;
    }

    /// <summary>於串列尾端加入節點，時間複雜度 O(1)。</summary>
    public void AddLast(T value)
    {
        var node = new CircularLinkedNode<T>(value);
        if (tail is null)
        {
            head = tail = node;
            node.Next = node;
        }
        else
        {
            node.Next = head;
            tail.Next = node;
            tail = node;
        }

        Count++;
    }

    /// <summary>移除第一個值等於 <paramref name="value"/> 的節點。</summary>
    public bool Remove(T value)
    {
        if (head is null)
        {
            return false;
        }

        CircularLinkedNode<T> prev = tail!;
        var current = head;
        for (int i = 0; i < Count; i++)
        {
            if (comparer.Equals(current.Value, value))
            {
                RemoveInternal(prev, current);
                return true;
            }

            prev = current;
            current = current.Next!;
        }

        return false;
    }

    /// <summary>移除並回傳串列開頭的值。</summary>
    public T RemoveFirst()
    {
        if (head is null)
        {
            throw new InvalidOperationException("串列為空，無法移除。");
        }

        var value = head.Value;
        RemoveInternal(tail!, head);
        return value;
    }

    /// <summary>移除並回傳串列尾端的值。
    /// <para>因須走訪到 tail 的前驅，時間複雜度為 O(n)。</para>
    /// </summary>
    public T RemoveLast()
    {
        if (tail is null)
        {
            throw new InvalidOperationException("串列為空，無法移除。");
        }

        var value = tail.Value;

        if (Count == 1)
        {
            head = tail = null;
            Count = 0;
            return value;
        }

        var prev = head!;
        while (prev.Next != tail)
        {
            prev = prev.Next!;
        }

        prev.Next = head;
        tail = prev;
        Count--;
        return value;
    }

    /// <summary>判斷串列是否包含指定值。</summary>
    public bool Contains(T value)
    {
        if (head is null)
        {
            return false;
        }

        var current = head;
        for (int i = 0; i < Count; i++)
        {
            if (comparer.Equals(current.Value, value))
            {
                return true;
            }

            current = current.Next!;
        }

        return false;
    }

    /// <summary>清空串列。</summary>
    public void Clear()
    {
        head = tail = null;
        Count = 0;
    }

    /// <summary>安全的單圈走訪：從 head 出發，剛好回傳 <see cref="Count"/> 個值。</summary>
    public IEnumerable<T> Traverse()
    {
        if (head is null)
        {
            yield break;
        }

        var current = head;
        for (int i = 0; i < Count; i++)
        {
            yield return current.Value;
            current = current.Next!;
        }
    }

    /// <summary>取得單圈走訪器。</summary>
    public IEnumerator<T> GetEnumerator() => Traverse().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// 約瑟夫問題 (Josephus Problem)：以本串列的順序，從 head 開始，每次跳過 <paramref name="k"/>-1 個人，
    /// 移除第 <paramref name="k"/> 個人，直到剩下最後一人。
    /// </summary>
    /// <param name="k">每次間隔 k 個人，必須 ≥ 1。</param>
    /// <returns>依序被移除的順序與最後倖存者，最後一筆即為倖存者。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="k"/> 小於 1。</exception>
    /// <exception cref="InvalidOperationException">串列為空。</exception>
    public IReadOnlyList<T> Josephus(int k)
    {
        if (k < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(k), "k 必須大於等於 1。");
        }

        if (head is null)
        {
            throw new InvalidOperationException("串列為空，無法執行約瑟夫問題。");
        }

        var removed = new List<T>(Count);
        var prev = tail!;
        var current = head;

        while (Count > 0)
        {
            // 前進 k-1 步抵達被移除的節點。
            for (int step = 1; step < k; step++)
            {
                prev = current;
                current = current.Next!;
            }

            removed.Add(current.Value);
            var next = current.Next!;
            RemoveInternal(prev, current);

            if (Count == 0)
            {
                break;
            }

            current = next;
            // prev 維持不變：剛剛 RemoveInternal 已將 prev.Next 指到 next。
        }

        return removed;
    }

    /// <summary>輸出形如 <c>1 -> 2 -> 3 -> (back to head)</c>。</summary>
    public override string ToString()
    {
        if (head is null)
        {
            return "(empty)";
        }

        var sb = new StringBuilder();
        var current = head;
        for (int i = 0; i < Count; i++)
        {
            sb.Append(current.Value);
            sb.Append(" -> ");
            current = current.Next!;
        }

        sb.Append("(back to head)");
        return sb.ToString();
    }

    private void RemoveInternal(CircularLinkedNode<T> prev, CircularLinkedNode<T> node)
    {
        if (Count == 1)
        {
            head = tail = null;
            Count = 0;
            return;
        }

        prev.Next = node.Next;
        if (node == head)
        {
            head = node.Next;
        }

        if (node == tail)
        {
            tail = prev;
        }

        Count--;
    }
}
