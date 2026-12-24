using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace RimTalk.Memory;

/// <summary>
/// 旧版记忆查询与评分。与记忆存储组件分离，供兼容注入路径使用。
/// </summary>
public static class LegacyMemoryRetrieval
{
    /// <summary>
    /// ⭐ v4.0: 更新检索逻辑
    /// - ABM: 按 conversationId 去重后返回所有
    /// - ELS/CLPA: 保持原有逻辑
    /// </summary>
    public static List<MemoryEntry> RetrieveMemories(MemoryQuery query, FourLayerMemoryComp memoryComp)
    {
        var results = new List<MemoryEntry>();

        // ⭐ v4.0: ABM 无容量限制，返回所有匹配的
        var abmCandidates = memoryComp.ActiveMemories
            .Where(m => MatchesQuery(m, query))
            .OrderByDescending(m => m.AbsTick);
        results.AddRange(abmCandidates);

        if (memoryComp.SituationalMemories.Count > 0)
        {
            var scmCandidates = memoryComp.SituationalMemories
                .Where(m => MatchesQuery(m, query))
                .OrderByDescending(m => CalculateRetrievalScore(null, query.keywords, m))
                .ThenBy(m => m.Id)
                .Take(5);
            results.AddRange(scmCandidates);
        }

        if (query.includeContext && results.Count < query.maxCount)
        {
            // ⭐ v3.3.2.29: ELS 候选 - 确定性排序（分数降序 + ID 升序）
            var elsCandidates = memoryComp.EventLogMemories
                .Where(m => MatchesQuery(m, query))
                .OrderByDescending(m => CalculateRetrievalScore(null, query.keywords, m))
                .ThenBy(m => m.Id)
                .Take(query.maxCount - results.Count);
            results.AddRange(elsCandidates);
        }

        if (query.layer == MemoryLayer.Archive)
        {
            // ⭐ v3.3.2.29: CLPA 候选 - 确定性排序（重要性降序 + ID 升序）
            var clpaCandidates = memoryComp.ArchiveMemories
                .Where(m => MatchesQuery(m, query))
                .OrderByDescending(m => m.Importance)
                .ThenBy(m => m.Id)
                .Take(3);
            results.AddRange(clpaCandidates);
        }

        return results.Take(query.maxCount).ToList();
    }

    private static bool MatchesQuery(MemoryEntry memory, MemoryQuery query)
    {
        if (query.type.HasValue && memory.Type != query.type.Value)
            return false;

        if (query.layer.HasValue && memory.Layer != query.layer.Value)
            return false;

        if (!string.IsNullOrEmpty(query.relatedPawn) && memory.relatedPawnName != query.relatedPawn)
            return false;

        if (query.tags.Any() && !query.tags.Any(t => memory.Tags.Contains(t)))
            return false;

        return true;
    }

    // 兼容旧API：GetRelevantMemories
    public static List<MemoryEntry> GetRelevantMemories(int count = 5, FourLayerMemoryComp memoryComp = null)
    {
        var query = new MemoryQuery
        {
            maxCount = count,
            includeContext = true
        };

        return RetrieveMemories(query, memoryComp);
    }

    /// <summary>
    /// 计算检索分数（用于相关性排序）
    /// </summary>
    public static float CalculateRetrievalScore(string context, List<string> contextKeywords, MemoryEntry memory)
    {
        float score = 0f;

        // 时间因子（越新越好）
        float timeFactor = (float)Math.Exp(-(float)(Find.TickManager.TicksAbs - memory.AbsTick) / GenDate.TicksPerDay);
        score += timeFactor * 0.3f;

        // 重要性因子
        score += memory.Importance * 0.3f;

        // 活跃度因子
        score += memory.Activity * 0.2f;

        // 相关性因子（关键词匹配）
        if (contextKeywords != null && contextKeywords.Count > 0)
        {
            int matchCount = 0;
            foreach (var kw in memory.keywords)
            {
                if (contextKeywords.Contains(kw)) matchCount++;
            }
            float relevance = (float)matchCount / Math.Max(memory.keywords.Count, contextKeywords.Count);
            score += relevance * 0.2f;
        }

        // 固定/编辑过的记忆优先级更高
        if (memory.IsPinned) score += 0.3f;
        if (memory.IsUserEdited) score += 0.2f;

        return score;
    }

}
