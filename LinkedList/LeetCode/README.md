# LeetCode 鏈結串列題目集

收錄 12 題鏈結串列經典題目，涵蓋 Easy / Medium / Hard 三種難度。每題皆以 C# 實作，附中文註解、多種解法、時/空間複雜度分析。

## 題目索引

| # | 題目 | 難度 | 檔案 | 重點技巧 |
|---|------|------|------|---------|
| 206 | [Reverse Linked List](https://leetcode.com/problems/reverse-linked-list/) | Easy | `P206_ReverseLinkedList.cs` | 迭代 / 遞迴反轉 |
| 21  | [Merge Two Sorted Lists](https://leetcode.com/problems/merge-two-sorted-lists/) | Easy | `P21_MergeTwoSortedLists.cs` | 雙指標 + dummy node |
| 141 | [Linked List Cycle](https://leetcode.com/problems/linked-list-cycle/) | Easy | `P141_LinkedListCycle.cs` | 快慢指標 |
| 142 | [Linked List Cycle II](https://leetcode.com/problems/linked-list-cycle-ii/) | Medium | `P142_LinkedListCycleII.cs` | 快慢指標 + 數學推導 |
| 160 | [Intersection of Two Linked Lists](https://leetcode.com/problems/intersection-of-two-linked-lists/) | Easy | `P160_IntersectionOfTwoLists.cs` | 雙指標換軌 |
| 19  | [Remove Nth From End](https://leetcode.com/problems/remove-nth-node-from-end-of-list/) | Medium | `P19_RemoveNthFromEnd.cs` | 雙指標 + dummy node |
| 234 | [Palindrome Linked List](https://leetcode.com/problems/palindrome-linked-list/) | Easy | `P234_PalindromeLinkedList.cs` | 反轉後半 + 比對 |
| 2   | [Add Two Numbers](https://leetcode.com/problems/add-two-numbers/) | Medium | `P2_AddTwoNumbers.cs` | 進位處理 |
| 138 | [Copy List with Random Pointer](https://leetcode.com/problems/copy-list-with-random-pointer/) | Medium | `P138_CopyRandomList.cs` | HashMap 對映 |
| 25  | [Reverse Nodes in k-Group](https://leetcode.com/problems/reverse-nodes-in-k-group/) | **Hard** | `P25_ReverseKGroup.cs` | 分段反轉 |
| 23  | [Merge k Sorted Lists](https://leetcode.com/problems/merge-k-sorted-lists/) | **Hard** | `P23_MergeKSortedLists.cs` | 分治法 |
| 146 | [LRU Cache](https://leetcode.com/problems/lru-cache/) | Medium | `P146_LRUCache.cs` | 雙向串列 + HashMap |

## 學習路徑建議

```
入門：206 → 21 → 141
進階：19 → 234 → 142 → 160 → 2
高階：146 → 138 → 25 → 23
```

## 共通工具

`ListNode.cs` 採用 LeetCode 官方樣板（`val` 與 `next`，刻意小寫且非泛型），方便對照原題。

```csharp
public class ListNode
{
    public int val;
    public ListNode? next;
    public ListNode(int val = 0, ListNode? next = null) { ... }
}
```

兩個輔助方法：
- `ListNode.FromArray(params int[] values)` — 由陣列快速建立串列
- `ListNode.ToArray(ListNode? head)` — 將串列展平為陣列，方便驗證

## 解題思維模板

1. **多畫圖** — 鏈結串列的 bug 通常來自指標弄錯，寫程式前先把每一步畫在紙上。
2. **善用 dummy node** — 當「頭可能被刪除」或「需在頭前面插入」時，建立 `dummy.next = head`，最後回傳 `dummy.next` 即可避免特例。
3. **快慢指標** — 找中點、判斷環、找倒數第 n 個節點都會用到。
4. **變數命名** — 用 `prev/curr/next` 而不是 `a/b/c`，閱讀時更直覺。

## 在 CLI 中實際執行

```bash
dotnet run --project LinkedList
# 主選單選 4. LeetCode 題目練習
```

每題都會印出輸入、解答與預期結果，方便對照閱讀程式碼。
