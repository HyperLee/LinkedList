namespace LinkedList.Common;

/// <summary>
/// 鏈結串列共通介面：定義單向／雙向／環狀串列共用的基本操作。
/// </summary>
/// <typeparam name="T">節點儲存的資料型別。</typeparam>
public interface ILinkedList<T> : IEnumerable<T>
{
    /// <summary>目前串列內的節點總數。</summary>
    int Count { get; }

    /// <summary>串列是否為空。</summary>
    bool IsEmpty { get; }

    /// <summary>於串列開頭加入一個值，時間複雜度 O(1)。</summary>
    void AddFirst(T value);

    /// <summary>於串列尾端加入一個值。實作上應為 O(1)（透過維護 tail 指標）。</summary>
    void AddLast(T value);

    /// <summary>移除第一個出現的指定值，找不到時回傳 <c>false</c>。</summary>
    bool Remove(T value);

    /// <summary>移除並回傳第一個節點的值；空串列時擲出 <see cref="InvalidOperationException"/>。</summary>
    T RemoveFirst();

    /// <summary>移除並回傳最後一個節點的值；空串列時擲出 <see cref="InvalidOperationException"/>。</summary>
    T RemoveLast();

    /// <summary>判斷串列中是否包含指定值。</summary>
    bool Contains(T value);

    /// <summary>清空串列，將 <see cref="Count"/> 重設為 0。</summary>
    void Clear();
}
