namespace LinkedList.Demo;

/// <summary>所有 Demo 子選單共通的介面。</summary>
public interface IDemo
{
    /// <summary>顯示在主選單上的標題。</summary>
    string Title { get; }

    /// <summary>進入此 Demo 的互動式子選單；使用者選擇「返回」後即退出。</summary>
    void Run();
}
