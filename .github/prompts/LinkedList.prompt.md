# 鏈結串列教學專案 — 開發規格書

## 1. 專案目標

將現有空殼的 .NET 10 Console 專案 (`LinkedList.sln`) 擴充為一份「鏈結串列」(Linked List) 的全方位教學素材，內容涵蓋：

- 三種鏈結串列的資料結構實作（單向 / 雙向 / 環狀）
- 帶完整繁體中文註解的 C# 範例程式碼
- 互動式 CLI Demo，讓使用者可實際操作每種串列
- 詳盡的 README 教學文件（繁體中文）
- 10+ 題 LeetCode 經典題目，含詳細解題說明與多種解法

最終成品應同時兼具「**可執行的範例程式**」與「**可閱讀的教材**」兩種價值。

---

## 2. 技術規範

| 項目 | 規格 |
|------|------|
| .NET 版本 | net10.0（沿用現有 `LinkedList.csproj`） |
| 語言版本 | C# 14（依 `.github/instructions/csharp.instructions.md`） |
| Nullable | enable |
| ImplicitUsings | enable |
| 命名空間 | file-scoped namespace |
| 命名慣例 | PascalCase（型別、方法、公開成員）、camelCase（私有欄位、區域變數）、`I` 前綴（介面） |
| 註解 | 公開 API 使用 XML doc comments（`<summary>` `<param>` `<returns>` `<example>`），內文採繁體中文 |
| 資料型別 | 全部以**泛型 `<T>`** 實作（`SinglyLinkedList<T>` 等） |
| 例外處理 | 邊界情況需明確擲出 `InvalidOperationException` / `ArgumentOutOfRangeException` / `ArgumentNullException` 等 |
| 測試框架 | xUnit + FluentAssertions（新增測試專案 `LinkedList.Tests`） |
| Solution | 既有 `LinkedList.sln` 加入 Tests 專案 |

---

## 3. 專案結構

```
LinkedList/
├── LinkedList.sln
├── README.md                              ← 主教學文件（繁體中文）
├── LinkedList/                            ← 主程式專案
│   ├── LinkedList.csproj
│   ├── Program.cs                         ← 互動式 CLI 進入點
│   ├── Common/
│   │   └── ILinkedList.cs                 ← 共通介面（Add / Remove / Contains / Count …）
│   ├── SinglyLinked/
│   │   ├── SinglyLinkedNode.cs
│   │   ├── SinglyLinkedList.cs
│   │   └── README.md                      ← 單向串列細節說明
│   ├── DoublyLinked/
│   │   ├── DoublyLinkedNode.cs
│   │   ├── DoublyLinkedList.cs
│   │   └── README.md
│   ├── Circular/
│   │   ├── CircularLinkedNode.cs
│   │   ├── CircularLinkedList.cs          ← 預設單向環狀；說明雙向環狀差異
│   │   └── README.md
│   ├── LeetCode/
│   │   ├── README.md                      ← 題目索引 + 難度 + 技巧分類
│   │   ├── ListNode.cs                    ← LeetCode 題目共用節點
│   │   ├── P206_ReverseLinkedList.cs
│   │   ├── P21_MergeTwoSortedLists.cs
│   │   ├── P141_LinkedListCycle.cs
│   │   ├── P142_LinkedListCycleII.cs
│   │   ├── P160_IntersectionOfTwoLists.cs
│   │   ├── P19_RemoveNthFromEnd.cs
│   │   ├── P234_PalindromeLinkedList.cs
│   │   ├── P2_AddTwoNumbers.cs
│   │   ├── P138_CopyRandomList.cs
│   │   ├── P25_ReverseKGroup.cs           ← Hard
│   │   ├── P23_MergeKSortedLists.cs       ← Hard
│   │   └── P146_LRUCache.cs               ← Medium，雙向串列經典應用
│   └── Demo/
│       ├── IDemo.cs
│       ├── SinglyLinkedDemo.cs
│       ├── DoublyLinkedDemo.cs
│       ├── CircularLinkedDemo.cs
│       └── LeetCodeDemo.cs
└── LinkedList.Tests/                      ← xUnit 測試專案
    ├── LinkedList.Tests.csproj
    ├── SinglyLinkedListTests.cs
    ├── DoublyLinkedListTests.cs
    ├── CircularLinkedListTests.cs
    └── LeetCode/
        ├── P206Tests.cs
        ├── P21Tests.cs
        ├── …（每題一個對應測試類別）
```

---

## 4. 資料結構詳細規格

### 4.1 共通介面 `ILinkedList<T>`

定義所有串列共用的操作（避免雙向與單向方法簽章不一致）：

```csharp
public interface ILinkedList<T>
{
    int Count { get; }
    bool IsEmpty { get; }
    void AddFirst(T value);
    void AddLast(T value);
    bool Remove(T value);
    T RemoveFirst();
    T RemoveLast();
    bool Contains(T value);
    void Clear();
    IEnumerable<T> Traverse();
}
```

### 4.2 單向鏈結串列 `SinglyLinkedList<T>`

| 操作 | 時間複雜度 | 說明 |
|------|----------|------|
| AddFirst | O(1) | 直接接到 head |
| AddLast | O(1) | 維護 tail 指標達成 |
| RemoveFirst | O(1) | |
| RemoveLast | O(n) | 需走訪找前驅 |
| Remove(value) | O(n) | |
| Contains | O(n) | |
| IndexOf / GetAt(i) | O(n) | |
| Reverse | O(n) | 教學重點：迭代與遞迴兩版 |

額外提供：`ToArray()`、`IEnumerable<T>` 實作、`override ToString()`（輸出 `1 -> 2 -> 3 -> null`）。

### 4.3 雙向鏈結串列 `DoublyLinkedList<T>`

- 每個節點含 `Prev` 與 `Next`
- 額外操作：`AddBefore(node, value)`、`AddAfter(node, value)`、`ReverseTraverse()`
- `RemoveLast` 改為 O(1)
- 提供雙向 enumerator：`GetForwardEnumerator()` / `GetBackwardEnumerator()`

### 4.4 環狀鏈結串列 `CircularLinkedList<T>`

- 預設實作為**單向環狀**，尾節點 `Next` 指回 `head`
- 安全的 `Traverse()`（避免無窮迴圈，以走訪 `Count` 次或 `node == head` 為終止條件）
- 教學經典應用：**約瑟夫問題 (Josephus Problem)** 提供於 Demo
- 在 README 中對照說明「雙向環狀」的差異與使用情境（OS 排程、輪流遊戲）

### 4.5 邊界情況處理

| 情境 | 行為 |
|------|------|
| 空串列呼叫 RemoveFirst/RemoveLast | 擲出 `InvalidOperationException("串列為空")` |
| Remove 不存在的值 | 回傳 `false`（不擲例外） |
| GetAt 索引越界 | 擲出 `ArgumentOutOfRangeException` |
| AddBefore/AddAfter 傳入非本串列節點 | 擲出 `InvalidOperationException` |
| 泛型 T 為參考型別且傳入 null | 統一以 `EqualityComparer<T>.Default` 處理 |

---

## 5. CLI 互動式 Demo 規格

`Program.cs` 提供主選單，使用方向鍵或數字鍵操作（採用簡易 `Console.ReadLine` 數字選單，不引入第三方套件）：

```
===== 鏈結串列教學 Demo =====
1. 單向鏈結串列 (Singly Linked List)
2. 雙向鏈結串列 (Doubly Linked List)
3. 環狀鏈結串列 (Circular Linked List)
4. LeetCode 題目練習
0. 離開
請選擇：
```

進入子選單後可進行：
- 加入頭 / 加入尾 / 依值刪除 / 反轉 / 顯示目前內容 / 清空
- 環狀串列額外提供：「執行約瑟夫問題」
- LeetCode 子選單列出題號，選定後印出題目敘述、輸入範例、執行結果與時/空複雜度

退出條件：使用者輸入 `0` 或按 Ctrl+C。輸入錯誤時回到當前層選單並提示。

---

## 6. LeetCode 題目清單（共 12 題）

| 題號 | 題名 | 難度 | 重點技巧 |
|------|------|------|---------|
| 206 | Reverse Linked List | Easy | 迭代 / 遞迴反轉 |
| 21  | Merge Two Sorted Lists | Easy | 雙指標合併 |
| 141 | Linked List Cycle | Easy | 快慢指標 |
| 142 | Linked List Cycle II | Medium | 快慢指標 + 數學推導 |
| 160 | Intersection of Two Linked Lists | Easy | 雙指標換軌 |
| 19  | Remove Nth From End | Medium | 雙指標 + dummy node |
| 234 | Palindrome Linked List | Easy | 反轉後半 + 比對 |
| 2   | Add Two Numbers | Medium | 進位處理 |
| 138 | Copy List with Random Pointer | Medium | HashMap / 原地複製 |
| 25  | Reverse Nodes in k-Group | **Hard** | 分段反轉 |
| 23  | Merge k Sorted Lists | **Hard** | 最小堆 / 分治 |
| 146 | LRU Cache | Medium | 雙向串列 + HashMap |

每題檔案結構：

```csharp
/// <summary>
/// LeetCode 206. Reverse Linked List
/// 難度：Easy
/// 連結：https://leetcode.com/problems/reverse-linked-list/
/// </summary>
public static class P206_ReverseLinkedList
{
    // 解法一：迭代  O(n) / O(1)
    public static ListNode? ReverseIterative(ListNode? head) { … }

    // 解法二：遞迴  O(n) / O(n)
    public static ListNode? ReverseRecursive(ListNode? head) { … }
}
```

每題在程式碼開頭以 XML doc 註明：題目敘述（中文翻譯）、輸入/輸出範例、思路、複雜度。LeetCode README 提供索引表、學習路徑（Easy → Medium → Hard）建議。

---

## 7. 文件規格

### 7.1 主 README.md（繁體中文）

章節：

1. 專案簡介
2. 環境需求 / 如何執行 (`dotnet run --project LinkedList`)
3. 鏈結串列概念總覽（含原需求大綱中的對比表，重新排版）
4. 三種串列詳細介紹（圖示用 ASCII 或 mermaid）
   - 結構示意
   - 各操作時間複雜度表
   - 優缺點與適用情境
5. 程式碼導覽（連結到各子資料夾 README）
6. CLI Demo 操作指南（含截圖式輸出範例）
7. LeetCode 題目索引（連結 `LinkedList/LeetCode/README.md`）
8. 測試執行方式 (`dotnet test`)
9. 延伸閱讀與參考資料

### 7.2 子資料夾 README

每個 `SinglyLinked/`、`DoublyLinked/`、`Circular/`、`LeetCode/` 目錄下放一份子 README，深入該主題的細節（含節點圖示、操作步驟動畫式 ASCII、常見陷阱）。

---

## 8. 測試規格

- 新增 `LinkedList.Tests` 專案（xUnit + FluentAssertions），加入到 `LinkedList.sln`
- 三種串列分別測試：空串列邊界、加入/刪除、走訪順序、反轉、Count 維護、例外擲出
- 每道 LeetCode 題目至少 3 組測試（含邊界：空輸入、單節點、極端情況）
- 目標：核心資料結構分支覆蓋率 ≥ 90%
- 註解規範：依 csharp.instructions.md，**測試方法不寫 Arrange/Act/Assert 註解**

---

## 9. 開發階段（Todos）

採用 SQL todos 表追蹤，依以下順序執行：

1. **scaffold-structure** — 建立資料夾骨架、共通介面 `ILinkedList<T>`、Tests 專案
2. **impl-singly** — 實作 `SinglyLinkedList<T>` + 單元測試
3. **impl-doubly** — 實作 `DoublyLinkedList<T>` + 單元測試
4. **impl-circular** — 實作 `CircularLinkedList<T>` + 約瑟夫問題 + 單元測試
5. **impl-leetcode** — 實作 12 題 LeetCode + 各題測試
6. **impl-cli-demo** — 實作互動式 CLI 主選單與各子 Demo
7. **write-readmes** — 撰寫主 README 與 4 份子 README
8. **verify-build-test** — `dotnet build` / `dotnet test` 全部通過後，執行 CLI 手動驗證

依賴：2/3/4 並行可（彼此獨立），5 依賴 1，6 依賴 2/3/4/5，7 可在 6 完成後或並行，8 為最後。

---

## 10. 驗收標準

- [ ] `dotnet build LinkedList.sln` 0 warning / 0 error
- [ ] `dotnet test` 全部測試通過
- [ ] `dotnet run --project LinkedList` 可進入 CLI 選單，三種串列與 LeetCode 子選單皆可操作
- [ ] 每個公開類別 / 方法皆有繁體中文 XML doc
- [ ] 主 README 與 4 份子 README 內容完整、無斷章取義
- [ ] LeetCode 12 題皆可獨立呼叫並通過自帶測試
- [ ] 任何邊界情境（空串列、null、越界）皆有明確處理

---

## 11. 注意事項與決策紀錄

- **不引入第三方 CLI 套件**（如 Spectre.Console），保持專案輕量、易於閱讀；CLI 僅以 `Console.ReadLine` + 數字選單實作。
- **泛型 vs 教學易讀性**：以 `<T>` 為主，但 README 與 Demo 範例以 `int` / `string` 為示範資料型別，兼顧專業性與易學性。
- **環狀串列**主實作為單向環狀（最常見且教學上最具代表性）；雙向環狀以 README 說明替代，避免類別爆炸。
- **LeetCode 共用節點**：使用 LeetCode 慣例的 `public class ListNode { public int val; public ListNode? next; }`，與專案內部泛型節點刻意分離，方便對照官方題目。
- **不修改既有 .editorconfig 與 csharp.instructions.md**。
