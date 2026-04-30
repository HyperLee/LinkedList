# 環狀鏈結串列 (Circular Linked List)

把單向（或雙向）串列的尾節點 `Next` 從 `null` 改成指回頭節點，就形成了環狀串列。

## 1. 結構示意

```
head
 ↓
[1] → [2] → [3] → [4] ─┐
 ↑                     │
 └─────────────────────┘   (tail.Next == head)
```

本專案實作為**單向環狀**；雙向環狀的概念類似，只是再加一條反向的指標環。

## 2. 操作時間複雜度

| 操作 | 複雜度 |
|------|--------|
| AddFirst / AddLast | O(1)（透過 tail 指標） |
| RemoveFirst | O(1) |
| RemoveLast | O(n) |
| Remove(value) | O(n) |
| Contains | O(n) |
| Traverse（安全的單圈走訪） | O(n) |
| Josephus(k) | O(n × k) |

## 3. 走訪終止條件

⚠️ **環狀串列最容易出錯的地方**：

```csharp
// ❌ 錯誤：永遠不會結束
var node = head;
while (node != null)
{
    Console.WriteLine(node.Value);
    node = node.Next;
}

// ✅ 正確：以走訪 Count 次或回到 head 為界
var node = head;
for (int i = 0; i < Count; i++)
{
    Console.WriteLine(node.Value);
    node = node.Next;
}
```

本專案的 `Traverse()` 採前者；當你拿 `Head` 自行走訪時，請務必加上終止條件。

## 4. 經典應用：約瑟夫問題 (Josephus Problem)

> n 個人圍成一圈編號 1 ~ n。從第 1 號開始報數，每數到第 k 個人就移除；剩下的人繼續從下一個位置重新開始報數。最後留下哪一位？

範例（n=7, k=3）：

```
1 2 3 4 5 6 7    ← 起始
1 2 _ 4 5 6 7    ← 移除 3
1 2 _ 4 5 _ 7    ← 移除 6
1 2 _ 4 5 _ _    ← 移除 7（從 7 → 1 → 2，數到 2 是 2，再下一輪從 4 開始）
...
最後倖存：4
```

`CircularLinkedList<T>.Josephus(int k)` 回傳依序被移除的清單，最後一筆即為倖存者。

## 5. 常見陷阱

1. **無窮迴圈**：忘記終止條件最常見的 bug。
2. **單節點移除時忘記重設 head/tail**：必須將 `head = tail = null`。
3. **AddFirst 之後忘記更新 tail.Next**：tail 永遠要指向新的 head。

## 6. 適用場景

- 多人輪流遊戲的玩家排序
- 作業系統的時間片輪轉排程 (Round-Robin)
- 環形緩衝區 (Circular Buffer) 的概念基礎
- 任何具有「週期性」、「無頭無尾」性質的問題

> 程式碼位置：`CircularLinkedList.cs` / `CircularLinkedNode.cs`
