namespace LinkedList.SinglyLinked;

/// <summary>
/// 單向鏈結串列的節點。每個節點僅持有指向下一個節點的指標 <see cref="Next"/>。
/// </summary>
/// <typeparam name="T">節點儲存的資料型別。</typeparam>
public sealed class SinglyLinkedNode<T>
{
    /// <summary>節點所儲存的資料值。</summary>
    public T Value { get; set; }

    /// <summary>指向下一個節點；若為串列尾端則為 <c>null</c>。</summary>
    public SinglyLinkedNode<T>? Next { get; internal set; }

    /// <summary>建立節點並指定初始值。</summary>
    /// <param name="value">節點儲存的值。</param>
    public SinglyLinkedNode(T value)
    {
        Value = value;
        Next = null;
    }
}
