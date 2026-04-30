# 雙向鏈結串列 (Doubly Linked List)

每個節點同時知道「前驅」與「後繼」，因此可雙向走訪、給定節點即可 O(1) 增刪。

## 1. 結構示意

```
       head                                              tail
        ↓                                                 ↓
null ← [Prev | 1 | Next] ⇄ [Prev | 2 | Next] ⇄ [Prev | 3 | Next] → null
```

```csharp
public sealed class DoublyLinkedNode<T>
{
    public T Value;
    public DoublyLinkedNode<T>? Prev;
    public DoublyLinkedNode<T>? Next;
    internal DoublyLinkedList<T>? Owner;  // 用於跨串列驗證
}
```

> `Owner` 欄位確保 `AddBefore`、`AddAfter`、`RemoveNode` 不會誤對其他串列的節點操作。

## 2. 操作時間複雜度

| 操作 | 複雜度 |
|------|--------|
| AddFirst / AddLast | O(1) |
| RemoveFirst / **RemoveLast** | **O(1)**（比單向快） |
| AddBefore(node, v) / AddAfter(node, v) | O(1) |
| RemoveNode(node) | O(1) |
| Remove(value) | O(n) |
| Contains | O(n) |
| ForwardTraverse / BackwardTraverse | O(n) |

## 3. 插入流程逐步圖（在 node 之前插入 X）

```
... ⇄ Prev ⇄ node ⇄ ...
```

1. 建立 X，設 `X.Prev = node.Prev; X.Next = node;`
2. `node.Prev.Next = X;`
3. `node.Prev = X;`

```
... ⇄ Prev ⇄ X ⇄ node ⇄ ...
```

四個指標的更新順序若搞錯，會把串列「斷開」或「自我循環」，務必小心。

## 4. 常見陷阱

1. **頭/尾邊界**：在 head 之前插入時，`X.Prev = null` 並更新 `head`；在 tail 之後插入時類似。本專案以 `AddFirstNode` / `AddLastNode` 子情境統一處理。
2. **跨串列誤用**：將節點傳給「不屬於它」的串列做 `AddBefore` / `RemoveNode` 會破壞兩邊結構。本專案的 `ValidateNode` 直接擲 `InvalidOperationException`。
3. **記憶體洩漏（GC 語言下較不嚴重）**：`Clear` / `RemoveNode` 後將節點指標設為 null，協助 GC 與避免外部繼續使用已移除節點。

## 5. 適用場景

- **LRU Cache**（LeetCode 146）：HashMap + 雙向串列達成 O(1) 讀寫
- 文字編輯器的游標歷史
- 瀏覽器前進/後退
- 多媒體播放清單的下一首/上一首

> 程式碼位置：`DoublyLinkedList.cs` / `DoublyLinkedNode.cs`
