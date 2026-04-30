using System.Collections;
using System.Text;
using LinkedList.Common;

namespace LinkedList.DoublyLinked;

/// <summary>
/// 雙向鏈結串列 (Doubly Linked List)。
/// <para>每個節點同時知道前驅與後繼，因此可雙向走訪；<see cref="RemoveLast"/> 為 O(1)。</para>
/// <para>缺點：每個節點多一個指標，記憶體開銷較大、操作維護較複雜。</para>
/// </summary>
/// <typeparam name="T">節點儲存的資料型別。</typeparam>
public sealed class DoublyLinkedList<T> : ILinkedList<T>
{
    private DoublyLinkedNode<T>? head;
    private DoublyLinkedNode<T>? tail;
    private readonly IEqualityComparer<T> comparer;

    /// <summary>目前串列內的節點總數。</summary>
    public int Count { get; private set; }

    /// <summary>串列是否為空。</summary>
    public bool IsEmpty => Count == 0;

    /// <summary>串列頭節點（唯讀）。</summary>
    public DoublyLinkedNode<T>? Head => head;

    /// <summary>串列尾節點（唯讀）。</summary>
    public DoublyLinkedNode<T>? Tail => tail;

    /// <summary>建立空的雙向鏈結串列。</summary>
    public DoublyLinkedList() : this(EqualityComparer<T>.Default)
    {
    }

    /// <summary>建立空的雙向鏈結串列並指定自訂比較器。</summary>
    public DoublyLinkedList(IEqualityComparer<T> comparer)
    {
        this.comparer = comparer ?? throw new ArgumentNullException(nameof(comparer));
    }

    /// <summary>於串列開頭加入節點，時間複雜度 O(1)。</summary>
    public void AddFirst(T value) => AddFirstNode(value);

    /// <summary>於串列開頭加入節點並回傳該節點，方便後續以節點為基礎進行操作。</summary>
    public DoublyLinkedNode<T> AddFirstNode(T value)
    {
        var node = new DoublyLinkedNode<T>(value) { Owner = this };
        if (head is null)
        {
            head = tail = node;
        }
        else
        {
            node.Next = head;
            head.Prev = node;
            head = node;
        }

        Count++;
        return node;
    }

    /// <summary>於串列尾端加入節點，時間複雜度 O(1)。</summary>
    public void AddLast(T value) => AddLastNode(value);

    /// <summary>於串列尾端加入節點並回傳該節點。</summary>
    public DoublyLinkedNode<T> AddLastNode(T value)
    {
        var node = new DoublyLinkedNode<T>(value) { Owner = this };
        if (tail is null)
        {
            head = tail = node;
        }
        else
        {
            node.Prev = tail;
            tail.Next = node;
            tail = node;
        }

        Count++;
        return node;
    }

    /// <summary>於指定節點之前插入新節點，時間複雜度 O(1)。</summary>
    /// <param name="node">既有節點，必須屬於本串列。</param>
    /// <param name="value">欲插入的新值。</param>
    /// <returns>新插入的節點。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="node"/> 為 <c>null</c>。</exception>
    /// <exception cref="InvalidOperationException">節點不屬於本串列。</exception>
    public DoublyLinkedNode<T> AddBefore(DoublyLinkedNode<T> node, T value)
    {
        ValidateNode(node);
        if (node == head)
        {
            return AddFirstNode(value);
        }

        var newNode = new DoublyLinkedNode<T>(value)
        {
            Owner = this,
            Prev = node.Prev,
            Next = node,
        };
        node.Prev!.Next = newNode;
        node.Prev = newNode;
        Count++;
        return newNode;
    }

    /// <summary>於指定節點之後插入新節點，時間複雜度 O(1)。</summary>
    public DoublyLinkedNode<T> AddAfter(DoublyLinkedNode<T> node, T value)
    {
        ValidateNode(node);
        if (node == tail)
        {
            return AddLastNode(value);
        }

        var newNode = new DoublyLinkedNode<T>(value)
        {
            Owner = this,
            Prev = node,
            Next = node.Next,
        };
        node.Next!.Prev = newNode;
        node.Next = newNode;
        Count++;
        return newNode;
    }

    /// <summary>移除指定節點，時間複雜度 O(1)。</summary>
    public void RemoveNode(DoublyLinkedNode<T> node)
    {
        ValidateNode(node);

        if (node.Prev is not null)
        {
            node.Prev.Next = node.Next;
        }
        else
        {
            head = node.Next;
        }

        if (node.Next is not null)
        {
            node.Next.Prev = node.Prev;
        }
        else
        {
            tail = node.Prev;
        }

        node.Prev = node.Next = null;
        node.Owner = null;
        Count--;
    }

    /// <summary>移除第一個值等於 <paramref name="value"/> 的節點。</summary>
    public bool Remove(T value)
    {
        var current = head;
        while (current is not null)
        {
            if (comparer.Equals(current.Value, value))
            {
                RemoveNode(current);
                return true;
            }

            current = current.Next;
        }

        return false;
    }

    /// <summary>移除並回傳第一個節點的值。</summary>
    public T RemoveFirst()
    {
        if (head is null)
        {
            throw new InvalidOperationException("串列為空，無法移除。");
        }

        var value = head.Value;
        RemoveNode(head);
        return value;
    }

    /// <summary>移除並回傳最後一個節點的值，時間複雜度 O(1)。</summary>
    public T RemoveLast()
    {
        if (tail is null)
        {
            throw new InvalidOperationException("串列為空，無法移除。");
        }

        var value = tail.Value;
        RemoveNode(tail);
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
        var current = head;
        while (current is not null)
        {
            var next = current.Next;
            current.Prev = current.Next = null;
            current.Owner = null;
            current = next;
        }

        head = tail = null;
        Count = 0;
    }

    /// <summary>由頭走到尾的順向走訪。</summary>
    public IEnumerable<T> ForwardTraverse()
    {
        var current = head;
        while (current is not null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    /// <summary>由尾走到頭的反向走訪。</summary>
    public IEnumerable<T> BackwardTraverse()
    {
        var current = tail;
        while (current is not null)
        {
            yield return current.Value;
            current = current.Prev;
        }
    }

    /// <summary>取得順向走訪器。</summary>
    public IEnumerator<T> GetEnumerator() => ForwardTraverse().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>輸出形如 <c>null &lt;- 1 &lt;-&gt; 2 &lt;-&gt; 3 -&gt; null</c>。</summary>
    public override string ToString()
    {
        if (head is null)
        {
            return "null";
        }

        var sb = new StringBuilder("null <- ");
        var current = head;
        while (current is not null)
        {
            sb.Append(current.Value);
            sb.Append(current.Next is null ? " -> null" : " <-> ");
            current = current.Next;
        }

        return sb.ToString();
    }

    private void ValidateNode(DoublyLinkedNode<T> node)
    {
        if (node is null)
        {
            throw new ArgumentNullException(nameof(node));
        }

        if (!ReferenceEquals(node.Owner, this))
        {
            throw new InvalidOperationException("節點不屬於這個串列。");
        }
    }
}
