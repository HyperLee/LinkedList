namespace LinkedList.Circular;

/// <summary>
/// 環狀鏈結串列的節點（單向環狀）。最後一個節點的 <see cref="Next"/> 會指回頭節點。
/// </summary>
/// <typeparam name="T">節點儲存的資料型別。</typeparam>
public sealed class CircularLinkedNode<T>
{
    /// <summary>節點所儲存的資料值。</summary>
    public T Value { get; set; }

    /// <summary>指向下一個節點；尾節點則指回頭節點。</summary>
    public CircularLinkedNode<T>? Next { get; internal set; }

    /// <summary>建立節點並指定初始值。</summary>
    public CircularLinkedNode(T value)
    {
        Value = value;
    }
}
