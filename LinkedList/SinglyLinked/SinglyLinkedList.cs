using System.Collections;
using System.Text;
using LinkedList.Common;

namespace LinkedList.SinglyLinked;

/// <summary>
/// 單向鏈結串列 (Singly Linked List)。
/// <para>節點僅持有 <c>Next</c> 指標，因此走訪只能由前往後。</para>
/// <para>本類別額外維護 <c>tail</c> 指標讓 <see cref="AddLast(T)"/> 達成 O(1)。</para>
/// </summary>
/// <typeparam name="T">節點儲存的資料型別。</typeparam>
/// <example>
/// <code>
/// var list = new SinglyLinkedList&lt;int&gt;();
/// list.AddLast(1);
/// list.AddLast(2);
/// list.AddFirst(0);
/// // 結果：0 -> 1 -> 2 -> null
/// </code>
/// </example>
public sealed class SinglyLinkedList<T> : ILinkedList<T>
{
    private SinglyLinkedNode<T>? head;
    private SinglyLinkedNode<T>? tail;
    private readonly IEqualityComparer<T> comparer;

    /// <summary>目前串列內的節點總數。</summary>
    public int Count { get; private set; }

    /// <summary>串列是否為空。</summary>
    public bool IsEmpty => Count == 0;

    /// <summary>串列頭節點（唯讀）。空串列時為 <c>null</c>。</summary>
    public SinglyLinkedNode<T>? Head => head;

    /// <summary>串列尾節點（唯讀）。空串列時為 <c>null</c>。</summary>
    public SinglyLinkedNode<T>? Tail => tail;

    /// <summary>建立空的單向鏈結串列，使用預設的 <see cref="EqualityComparer{T}.Default"/>。</summary>
    public SinglyLinkedList() : this(EqualityComparer<T>.Default)
    {
    }

    /// <summary>建立空的單向鏈結串列並指定自訂比較器。</summary>
    /// <param name="comparer">用於 <see cref="Contains(T)"/> 與 <see cref="Remove(T)"/> 的比較器。</param>
    public SinglyLinkedList(IEqualityComparer<T> comparer)
    {
        this.comparer = comparer ?? throw new ArgumentNullException(nameof(comparer));
    }

    /// <summary>於串列開頭加入節點，時間複雜度 O(1)。</summary>
    /// <param name="value">欲加入的值。</param>
    public void AddFirst(T value)
    {
        var node = new SinglyLinkedNode<T>(value)
        {
            Next = head,
        };
        head = node;
        // 若原本是空串列，新節點同時也是 tail。
        tail ??= node;
        Count++;
    }

    /// <summary>於串列尾端加入節點，時間複雜度 O(1)。</summary>
    /// <param name="value">欲加入的值。</param>
    public void AddLast(T value)
    {
        var node = new SinglyLinkedNode<T>(value);
        if (tail is null)
        {
            head = tail = node;
        }
        else
        {
            tail.Next = node;
            tail = node;
        }

        Count++;
    }

    /// <summary>取得指定索引位置的值，索引從 0 開始。</summary>
    /// <param name="index">索引值。</param>
    /// <returns>該位置的節點值。</returns>
    /// <exception cref="ArgumentOutOfRangeException">索引超出範圍時。</exception>
    public T GetAt(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), $"索引 {index} 超出範圍 [0, {Count - 1}]。");
        }

        var current = head!;
        for (int i = 0; i < index; i++)
        {
            current = current.Next!;
        }

        return current.Value;
    }

    /// <summary>移除第一個值等於 <paramref name="value"/> 的節點。</summary>
    /// <param name="value">欲移除的值。</param>
    /// <returns>是否成功找到並移除。</returns>
    public bool Remove(T value)
    {
        SinglyLinkedNode<T>? prev = null;
        var current = head;
        while (current is not null)
        {
            if (comparer.Equals(current.Value, value))
            {
                if (prev is null)
                {
                    // 移除的是頭節點。
                    head = current.Next;
                }
                else
                {
                    prev.Next = current.Next;
                }

                if (current == tail)
                {
                    tail = prev;
                }

                Count--;
                return true;
            }

            prev = current;
            current = current.Next;
        }

        return false;
    }

    /// <summary>移除並回傳串列開頭的值，時間複雜度 O(1)。</summary>
    /// <returns>被移除節點的值。</returns>
    /// <exception cref="InvalidOperationException">串列為空時。</exception>
    public T RemoveFirst()
    {
        if (head is null)
        {
            throw new InvalidOperationException("串列為空，無法移除。");
        }

        var value = head.Value;
        head = head.Next;
        if (head is null)
        {
            tail = null;
        }

        Count--;
        return value;
    }

    /// <summary>移除並回傳串列尾端的值。
    /// <para>因須走訪找前驅節點，時間複雜度為 O(n)；這正是單向串列的限制之一。</para>
    /// </summary>
    /// <returns>被移除節點的值。</returns>
    /// <exception cref="InvalidOperationException">串列為空時。</exception>
    public T RemoveLast()
    {
        if (head is null)
        {
            throw new InvalidOperationException("串列為空，無法移除。");
        }

        // 只有一個節點。
        if (head.Next is null)
        {
            var only = head.Value;
            head = tail = null;
            Count--;
            return only;
        }

        var prev = head;
        while (prev.Next!.Next is not null)
        {
            prev = prev.Next;
        }

        var value = prev.Next.Value;
        prev.Next = null;
        tail = prev;
        Count--;
        return value;
    }

    /// <summary>判斷串列是否包含指定值。</summary>
    public bool Contains(T value)
    {
        var current = head;
        while (current is not null)
        {
            if (comparer.Equals(current.Value, value))
            {
                return true;
            }

            current = current.Next;
        }

        return false;
    }

    /// <summary>清空串列。</summary>
    public void Clear()
    {
        head = tail = null;
        Count = 0;
    }

    /// <summary>反轉串列（迭代版本），時間 O(n)、空間 O(1)。</summary>
    public void Reverse()
    {
        SinglyLinkedNode<T>? prev = null;
        var current = head;
        tail = head;
        while (current is not null)
        {
            var next = current.Next;
            current.Next = prev;
            prev = current;
            current = next;
        }

        head = prev;
    }

    /// <summary>反轉串列（遞迴版本，僅作教學示範）。</summary>
    /// <remarks>遞迴深度等於串列長度，串列極長時可能造成 StackOverflow，實務上仍以迭代為主。</remarks>
    public void ReverseRecursive()
    {
        tail = head;
        head = ReverseRecursiveCore(head);
    }

    private static SinglyLinkedNode<T>? ReverseRecursiveCore(SinglyLinkedNode<T>? node)
    {
        if (node is null || node.Next is null)
        {
            return node;
        }

        var newHead = ReverseRecursiveCore(node.Next);
        node.Next.Next = node;
        node.Next = null;
        return newHead;
    }

    /// <summary>以陣列形式回傳所有節點的值。</summary>
    public T[] ToArray()
    {
        var result = new T[Count];
        var current = head;
        int i = 0;
        while (current is not null)
        {
            result[i++] = current.Value;
            current = current.Next;
        }

        return result;
    }

    /// <summary>取得串列的可列舉走訪器。</summary>
    public IEnumerator<T> GetEnumerator()
    {
        var current = head;
        while (current is not null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>輸出形如 <c>1 -> 2 -> 3 -> null</c> 的字串，方便 Demo 顯示。</summary>
    public override string ToString()
    {
        if (head is null)
        {
            return "null";
        }

        var sb = new StringBuilder();
        var current = head;
        while (current is not null)
        {
            sb.Append(current.Value);
            sb.Append(" -> ");
            current = current.Next;
        }

        sb.Append("null");
        return sb.ToString();
    }
}
