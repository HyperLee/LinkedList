namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 146. LRU Cache（最近最少使用快取）。難度：Medium。
/// <para>連結：https://leetcode.com/problems/lru-cache/</para>
/// <para>經典應用：HashMap + 雙向鏈結串列，<see cref="Get(int)"/> 與 <see cref="Put(int, int)"/> 皆為 O(1)。</para>
/// </summary>
public sealed class P146_LRUCache
{
    private sealed class CacheNode
    {
        public int Key;
        public int Value;
        public CacheNode? Prev;
        public CacheNode? Next;

        public CacheNode(int key, int value)
        {
            Key = key;
            Value = value;
        }
    }

    private readonly int capacity;
    private readonly Dictionary<int, CacheNode> map;

    // 使用 head/tail 哨兵節點簡化邊界處理：head.Next 為最新使用、tail.Prev 為最久未用。
    private readonly CacheNode head = new(0, 0);
    private readonly CacheNode tail = new(0, 0);

    /// <summary>建立指定容量的 LRU 快取。</summary>
    /// <param name="capacity">最大容量，必須為正整數。</param>
    /// <exception cref="ArgumentOutOfRangeException">容量小於 1。</exception>
    public P146_LRUCache(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "容量必須大於等於 1。");
        }

        this.capacity = capacity;
        map = new Dictionary<int, CacheNode>(capacity);
        head.Next = tail;
        tail.Prev = head;
    }

    /// <summary>取得指定 key 的值；不存在則回傳 -1。命中時將節點移到最前。</summary>
    public int Get(int key)
    {
        if (!map.TryGetValue(key, out var node))
        {
            return -1;
        }

        MoveToFront(node);
        return node.Value;
    }

    /// <summary>寫入 key/value；超過容量時淘汰最久未用節點。</summary>
    public void Put(int key, int value)
    {
        if (map.TryGetValue(key, out var existing))
        {
            existing.Value = value;
            MoveToFront(existing);
            return;
        }

        var node = new CacheNode(key, value);
        AddToFront(node);
        map[key] = node;

        if (map.Count > capacity)
        {
            var lru = tail.Prev!;
            RemoveNode(lru);
            map.Remove(lru.Key);
        }
    }

    private void AddToFront(CacheNode node)
    {
        node.Prev = head;
        node.Next = head.Next;
        head.Next!.Prev = node;
        head.Next = node;
    }

    private static void RemoveNode(CacheNode node)
    {
        node.Prev!.Next = node.Next;
        node.Next!.Prev = node.Prev;
    }

    private void MoveToFront(CacheNode node)
    {
        RemoveNode(node);
        AddToFront(node);
    }
}
