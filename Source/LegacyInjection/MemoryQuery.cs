using System.Collections.Generic;

namespace RimTalk.Memory;

/// <summary>
/// 记忆查询参数
/// </summary>
public class MemoryQuery
{
    public MemoryLayer? layer;
    public MemoryType? type;
    public string relatedPawn;
    public List<string> tags;
    public List<string> keywords;
    public int maxCount = 10;
    public bool includeContext = true;

    public MemoryQuery()
    {
        tags = new List<string>();
        keywords = new List<string>();
    }
}
