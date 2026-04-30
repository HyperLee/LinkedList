# 鏈結串列教學專案 (Linked List Tutorial)

> 一份以 .NET 10 / C# 14 撰寫的鏈結串列全方位教學素材，涵蓋三種主要結構（單向 / 雙向 / 環狀）、互動式 CLI Demo、12 題 LeetCode 經典題目與單元測試。

---

## 目錄

- [專案簡介](#專案簡介)
- [環境需求](#環境需求)
- [快速開始](#快速開始)
- [鏈結串列概念總覽](#鏈結串列概念總覽)
- [三種鏈結串列詳細介紹](#三種鏈結串列詳細介紹)
  - [單向鏈結串列 Singly Linked List](#單向鏈結串列-singly-linked-list)
  - [雙向鏈結串列 Doubly Linked List](#雙向鏈結串列-doubly-linked-list)
  - [環狀鏈結串列 Circular Linked List](#環狀鏈結串列-circular-linked-list)
- [專案結構與程式碼導覽](#專案結構與程式碼導覽)
- [CLI Demo 操作指南](#cli-demo-操作指南)
- [LeetCode 題目練習](#leetcode-題目練習)
- [測試](#測試)
- [延伸閱讀](#延伸閱讀)

---

## 專案簡介

**鏈結串列 (Linked List)** 是一種非連續儲存的線性資料結構：每一筆資料（節點）透過「指標」與下一筆資料相連，因此插入與刪除不需要像陣列那樣搬移大量元素。本專案提供三種最常見的鏈結串列：

| 結構 | 特色 | 經典應用 |
|------|------|----------|
| 單向 (Singly) | 結構最簡單、空間最省 | 堆疊、雜湊鏈結 |
| 雙向 (Doubly) | 雙向走訪、O(1) 移除尾節點 | LRU Cache、瀏覽器歷史 |
| 環狀 (Circular) | 尾節點回到頭節點 | 約瑟夫問題、輪轉排程 |

每種結構皆以**泛型 `<T>`** 實作，並附 XML 文件註解、邊界例外處理、互動式 Demo 與單元測試，兼具「**可學習**」與「**可使用**」兩種價值。

---

## 環境需求

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- 任何支援 C# 的編輯器（Visual Studio / VS Code / Rider）

驗證安裝：

```bash
dotnet --version  # 應為 10.x
```

---

## 快速開始

```bash
# 還原與建置
dotnet build

# 執行互動式 CLI
dotnet run --project LinkedList

# 執行所有單元測試
dotnet test
```

---

## 鏈結串列概念總覽

以陣列做對比：

```
陣列 (Array)：     [A][B][C][D]      ← 連續記憶體
鏈結串列 (List)：  A → B → C → D     ← 任意位置，靠指標相連
```

| 特性 | 陣列 | 鏈結串列 |
|------|------|----------|
| 隨機存取 (a[i]) | O(1) | O(n) |
| 頭部插入 / 刪除 | O(n) | O(1) |
| 中間插入 / 刪除（已知節點） | O(n) | O(1) |
| 記憶體連續性 | 連續 | 不連續（多了指標開銷） |
| 大小是否可動態調整 | 視語言而定 | 是 |

> **思考點**：當操作以「頭尾插入/刪除」為主、不需頻繁隨機存取時，鏈結串列往往是更合適的選擇。

---

## 三種鏈結串列詳細介紹

### 單向鏈結串列 Singly Linked List

每個節點只持有一個「下一個」指標。

```
head
 ↓
[1 | next] → [2 | next] → [3 | next] → null
                                  ↑
                                 tail
```

**結構**

```csharp
class SinglyLinkedNode<T>
{
    public T Value;
    public SinglyLinkedNode<T>? Next;
}
```

**操作複雜度**

| 操作 | 複雜度 | 備註 |
|------|--------|------|
| AddFirst | O(1) | |
| AddLast | O(1) | 透過維護 tail 指標 |
| RemoveFirst | O(1) | |
| RemoveLast | **O(n)** | 需走訪找前驅 |
| Remove(value) | O(n) | |
| Contains | O(n) | |
| Reverse | O(n) | |

**優缺點**

- ✅ 空間最省（每節點僅 1 個指標）
- ✅ 結構簡單、適合學習
- ❌ 無法回頭走訪
- ❌ 刪除指定節點通常需從頭找前驅

> 詳見：[`LinkedList/SinglyLinked/`](LinkedList/SinglyLinked/README.md)

---

### 雙向鏈結串列 Doubly Linked List

每個節點同時持有「前一個」與「下一個」指標。

```
       head                              tail
        ↓                                 ↓
null ← [Prev | 1 | Next] ⇄ [Prev | 2 | Next] ⇄ [Prev | 3 | Next] → null
```

**結構**

```csharp
class DoublyLinkedNode<T>
{
    public T Value;
    public DoublyLinkedNode<T>? Prev;
    public DoublyLinkedNode<T>? Next;
}
```

**操作複雜度**

| 操作 | 複雜度 | 備註 |
|------|--------|------|
| AddFirst / AddLast | O(1) | |
| RemoveFirst / **RemoveLast** | **O(1)** | 比單向更快 |
| AddBefore / AddAfter（已知節點） | O(1) | |
| RemoveNode（已知節點） | O(1) | |
| ForwardTraverse / BackwardTraverse | O(n) | 雙向走訪 |

**優缺點**

- ✅ 雙向走訪
- ✅ 給定節點即可 O(1) 插入或刪除
- ❌ 每節點多 1 個指標，記憶體開銷較大
- ❌ 操作時需維護更多指標，邏輯較複雜

> 詳見：[`LinkedList/DoublyLinked/`](LinkedList/DoublyLinked/README.md)

---

### 環狀鏈結串列 Circular Linked List

最後一個節點的 `Next` 不再是 `null`，而是指回頭節點。

```
head
 ↓
[1] → [2] → [3] → [4] ─┐
 ↑                     │
 └─────────────────────┘
```

**結構**：可為單向環狀或雙向環狀；本專案實作為**單向環狀**，雙向環狀僅在概念上說明。

**操作複雜度** 與單向相同；惟須注意：

- **遍歷必須有終止條件**：以「走訪 Count 次」或「節點 == head」為界，否則會陷入無窮迴圈。
- 本專案的 `Traverse()` 已內建安全終止。

**優缺點**

- ✅ 可從任一節點走遍整個串列
- ✅ 適合**週期性**任務（輪轉排程、輪流遊戲）
- ❌ 程式碼錯誤容易造成無窮迴圈

**經典應用：約瑟夫問題 (Josephus Problem)**

> n 個人圍成一圈，從第 1 人開始報數，每數到第 k 個人就出列；最後留下哪一位？

本專案在 `CircularLinkedList<T>.Josephus(int k)` 提供完整實作，可在 CLI Demo 中互動體驗。

> 詳見：[`LinkedList/Circular/`](LinkedList/Circular/README.md)

---

## 對比總表

| 特性 | 單向 | 雙向 | 環狀 |
|------|------|------|------|
| 指標方向 | 僅後向 | 前後雙向 | 尾連回頭 |
| 記憶體 | 最省 | 最耗（多一組指標） | 與單/雙向同等 |
| 遍歷靈活性 | 低（只能往後） | 高（可前可後） | 高（可循環） |
| RemoveLast | O(n) | **O(1)** | O(n) |
| 結尾判斷 | `Next == null` | `Next == null` | `Next == Head` |

---

## 專案結構與程式碼導覽

```
LinkedList/
├── LinkedList.sln
├── README.md                   ← 本檔案
├── LinkedList/                 ← 主程式專案
│   ├── Program.cs              ← CLI 進入點
│   ├── Common/
│   │   └── ILinkedList.cs      ← 共通介面
│   ├── SinglyLinked/           ← 單向鏈結串列
│   ├── DoublyLinked/           ← 雙向鏈結串列
│   ├── Circular/               ← 環狀鏈結串列
│   ├── LeetCode/               ← 12 題 LeetCode 解答
│   └── Demo/                   ← 互動式 CLI Demo
└── LinkedList.Tests/           ← xUnit 單元測試
```

每個子資料夾都附有 `README.md`，深入講解該結構的細節、ASCII 圖示與常見陷阱。

---

## CLI Demo 操作指南

執行：

```bash
dotnet run --project LinkedList
```

主選單：

```
===== 鏈結串列教學 Demo =====
1. 單向鏈結串列 (Singly Linked List)
2. 雙向鏈結串列 (Doubly Linked List)
3. 環狀鏈結串列 (Circular Linked List)
4. LeetCode 題目練習
0. 離開
請選擇：
```

子選單範例（單向）：

```
=== 單向鏈結串列 (Singly Linked List) ===
目前內容：1 -> 2 -> 3 -> null  (Count=3)
1. AddFirst   2. AddLast   3. RemoveFirst   4. RemoveLast
5. Remove(value)   6. Contains(value)   7. Reverse(迭代)
8. Reverse(遞迴)   9. Clear
0. 返回主選單
請選擇：
```

> **錯誤輸入或操作（例：對空串列 RemoveFirst）會被優雅地捕捉並顯示中文錯誤訊息**，不會中斷 Demo。

---

## LeetCode 題目練習

共收錄 **12 題**，涵蓋 Easy / Medium / Hard 三種難度。每題附中文題目敘述、輸入/輸出範例、多種解法、時/空間複雜度說明。

| # | 題目 | 難度 | 重點技巧 |
|---|------|------|---------|
| [206](https://leetcode.com/problems/reverse-linked-list/) | Reverse Linked List | Easy | 迭代 / 遞迴反轉 |
| [21](https://leetcode.com/problems/merge-two-sorted-lists/)  | Merge Two Sorted Lists | Easy | 雙指標 + dummy node |
| [141](https://leetcode.com/problems/linked-list-cycle/) | Linked List Cycle | Easy | 快慢指標 |
| [142](https://leetcode.com/problems/linked-list-cycle-ii/) | Linked List Cycle II | Medium | 快慢指標 + 數學推導 |
| [160](https://leetcode.com/problems/intersection-of-two-linked-lists/) | Intersection of Two Lists | Easy | 雙指標換軌 |
| [19](https://leetcode.com/problems/remove-nth-node-from-end-of-list/)  | Remove Nth From End | Medium | 雙指標 + dummy node |
| [234](https://leetcode.com/problems/palindrome-linked-list/) | Palindrome Linked List | Easy | 反轉後半 + 比對 |
| [2](https://leetcode.com/problems/add-two-numbers/)   | Add Two Numbers | Medium | 進位處理 |
| [138](https://leetcode.com/problems/copy-list-with-random-pointer/) | Copy List with Random Pointer | Medium | HashMap 對映 |
| [25](https://leetcode.com/problems/reverse-nodes-in-k-group/)  | Reverse Nodes in k-Group | **Hard** | 分段反轉 |
| [23](https://leetcode.com/problems/merge-k-sorted-lists/)  | Merge k Sorted Lists | **Hard** | 分治法 |
| [146](https://leetcode.com/problems/lru-cache/) | LRU Cache | Medium | 雙向串列 + HashMap |

📂 程式碼位置：[`LinkedList/LeetCode/`](LinkedList/LeetCode/README.md)

**建議學習順序**：206 → 21 → 141 → 19 → 234 → 142 → 160 → 2 → 146 → 138 → 25 → 23

---

## 測試

```bash
dotnet test
```

> 共 83 個測試案例（截至本版本），涵蓋空串列邊界、加入/刪除、走訪、反轉、約瑟夫問題、各 LeetCode 題目的正常與邊界情境。

---

## 延伸閱讀

- 《Introduction to Algorithms (CLRS)》第 10 章 — 基本資料結構
- [LeetCode Tag: Linked List](https://leetcode.com/tag/linked-list/)
- [Visualgo - Linked List 動畫](https://visualgo.net/en/list)

---

## 授權

本專案僅作教學用途，可自由閱讀、修改、改寫為個人筆記。
