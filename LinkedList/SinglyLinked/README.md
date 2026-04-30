# 單向鏈結串列 (Singly Linked List)

最簡單也最基礎的鏈結串列：每個節點只記錄「下一個是誰」。

## 1. 結構示意

```
head
 ↓
[1 | next] → [2 | next] → [3 | next] → null
                                  ↑
                                 tail
```

```csharp
public sealed class SinglyLinkedNode<T>
{
    public T Value;
    public SinglyLinkedNode<T>? Next;
}
```

本專案另外維護一個 `tail` 指標，因此 `AddLast` 也是 O(1)。

## 2. 操作時間複雜度

| 操作 | 時間複雜度 | 說明 |
|------|----------|------|
| AddFirst | O(1) | 新節點接到 head |
| AddLast | O(1) | 透過 tail 指標 |
| RemoveFirst | O(1) | head 往後挪一格 |
| RemoveLast | **O(n)** | 必須走訪找出 tail 的前驅 |
| Remove(value) | O(n) | 比對值並重接指標 |
| Contains / IndexOf / GetAt | O(n) | 必須走訪 |
| Reverse | O(n) / O(1) 空間 | 經典面試題 |

## 3. 反轉演算法（迭代版本）逐步圖解

初始：

```
head → 1 → 2 → 3 → null
prev = null
```

每一步將 `current.next` 指回 `prev`，再把 `prev` 與 `current` 同步往後挪：

```
1 → null
2 → 1 → null
3 → 2 → 1 → null
```

完成後 `prev` 即為新的 head。

## 4. 常見陷阱

1. **忘記更新 `tail`**：`RemoveLast`、`Reverse`、`Remove(value)` 命中尾節點時都需更新 `tail`。
2. **遺失節點**：交換指標前，務必先用區域變數暫存 `next`，否則會把後半段串列丟掉。
3. **空串列邊界**：`RemoveFirst` / `RemoveLast` 在空串列必須擲例外，而不是悄悄回傳預設值。

## 5. 適用場景

- 函式語言風格的不可變資料結構（cons list）
- 雜湊表的鏈結拉鏈 (separate chaining)
- 不需要回頭走訪、且記憶體寶貴的環境

> 程式碼位置：`SinglyLinkedList.cs` / `SinglyLinkedNode.cs`
