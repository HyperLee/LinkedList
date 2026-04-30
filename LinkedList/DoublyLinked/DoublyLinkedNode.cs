namespace LinkedList.DoublyLinked;

/// <summary>
/// 雙向鏈結串列的節點。同時持有 <see cref="Prev"/> 與 <see cref="Next"/> 指標。
/// </summary>
/// <typeparam name="T">節點儲存的資料型別。</typeparam>
public sealed class DoublyLinkedNode<T>
{
    /// <summary>節點所儲存的資料值。</summary>
    public T Value { get; set; }

    /// <summary>指向前一個節點；若為頭節點則為 <c>null</c>。</summary>
    public DoublyLinkedNode<T>? Prev { get; internal set; }

    /// <summary>指向下一個節點；若為尾節點則為 <c>null</c>。</summary>
    public DoublyLinkedNode<T>? Next { get; internal set; }

    /// <summary>所屬的串列；用以驗證跨串列操作。</summary>
    internal DoublyLinkedList<T>? Owner { get; set; }

    /// <summary>建立節點並指定初始值。</summary>
    public DoublyLinkedNode(T value)
    {
        Value = value;
    }
}
