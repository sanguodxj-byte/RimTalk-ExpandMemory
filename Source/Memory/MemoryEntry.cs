using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using RimTalk.MemoryPatch;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimTalk.Memory;

/// <summary>
/// 记忆条目
/// 本质是超长期储存单元，可能出现跨存档甚至跨版本的情况
/// 因此其字段应当尽可能由基本类型构成
/// </summary>
public class MemoryEntry : IExposable
{
    // 常量配置
    public const float DefaultImportance = 0.5f;

    // 基本信息
    public long Id = -1L;
    // 复制品的原始 Id（目前仅用于 summarizer）
    private long _originId = 0;
    public long OriginId
    {
        get => _originId == 0 ? Id : _originId;
        set => _originId = value;
    }
    public int AbsTick = -1;           // 记忆**产生**的时间点
    private int _startAbsTick;        // 开始时间戳，CLPA 独有
    public int StartAbsTick
    {
        get => Layer is MemoryLayer.Archive ? _startAbsTick : AbsTick;
        set
        {
            if (Layer is MemoryLayer.Archive)
                _startAbsTick = Math.Min(AbsTick, value);
        }
    }
    public string Content;              // 内容

    // 分类
    public MemoryType Type;             // 类型
    public MemoryLayer Layer;           // 层级，此字段计划在未来移除

    // 重要性和活跃度
    private float _importance = -1;       // 重要性 (0-1)
    /// <summary>
    /// 重要性，set 时自动收束到0-1
    /// </summary>
    public float Importance
    {
        get => _importance;
        set
        {
            _importance = Math.Clamp(value, 0f, 1f);
        }
    }
    private float _activity = -1;         // 活跃度 (随时间衰减)
    /// <summary>
    /// 活跃度，set 时自动收束到0-1
    /// </summary>
    public float Activity
    {
        get => _activity;
        set => _activity = Math.Clamp(value, 0f, 1f);
    }

    // 关联信息
    public string relatedPawnId;        // 相关小人ID
    public string relatedPawnName;      // 相关小人名字
    public string location;             // 地点
    public List<string> Tags = new();   // 标签（中文）
    public List<string> keywords = new();   // 关键词

    // 元数据
    public bool IsUserEdited = false;   // 是否被用户编辑过
    public bool IsPinned = false;       // 是否固定（不会被删除）
    public string Note;                // 用户备注

    /// <summary>
    /// 获取层级名称（中文）
    /// </summary>
    public string LayerName => Layer switch
    {
        MemoryLayer.Active => "超短期",
        MemoryLayer.Situational => "短期",
        MemoryLayer.EventLog => "中期",
        MemoryLayer.Archive => "长期",
        _ => "未知"
    };

    /// <summary>
    /// 获取类型名称（中文）
    /// </summary>
    public string TypeName => Type switch
    {
        MemoryType.Conversation => "对话",
        MemoryType.Action => "行动",
        MemoryType.Summarization => "总结",
        MemoryType.Event => "事件",
        MemoryType.Emotion => "情绪",
        MemoryType.Relationship => "关系",
        MemoryType.Internal => "内部",
        _ => "未知"
    };

    /// <summary>
    /// 是否应当被清理
    /// </summary>
    public bool ShouldBeCleaned => Activity < 0.025f && !IsPinned;

    /// <summary>
    /// 获取记忆年龄描述
    /// 如果层级为 Archive，则直接返回年月日期
    /// 根据年龄大小返回相对描述（如“刚刚”、“一天前”）或具体日期（如“5501年素象1日”）
    /// </summary>
    public string AgeString => Layer is MemoryLayer.Archive
        ?
        $"{GenDate.DateMonthYearStringAt(StartAbsTick, Vector2.zero)}" +
        $" - {GenDate.DateMonthYearStringAt(AbsTick, Vector2.zero)}"
        :
        (Find.TickManager?.TicksAbs - AbsTick) switch
        {
            null or < 0 => "异常时间",
            < GenDate.TicksPerHour => "刚刚",
            < GenDate.TicksPerHour * 6 => "几小时前",
            < GenDate.TicksPerDay => "一天内",
            < GenDate.TicksPerDay * 2 => "昨天",
            < GenDate.TicksPerDay * 3 => "前天",
            _ => GenDate.DateFullStringAt(AbsTick, Vector2.zero)
        };

    public MemoryEntry() { }

    public MemoryEntry(string content, MemoryType type, MemoryLayer layer, float importance = DefaultImportance, string relatedPawn = null)
    {
        Id = GenerateId();
        AbsTick = Find.TickManager?.TicksAbs ?? -1;
        Content = content;

        Type = type;
        Layer = layer;

        // 如果是 Archive 层，则 StartAbsTick 默认初始化为当前时间减去归档间隔
        if (Layer is MemoryLayer.Archive) StartAbsTick = AbsTick - GenDate.TicksPerDay * RimTalkMemoryPatchMod.Settings.ArchiveIntervalDays;

        Activity = 1f;
        Importance = importance;
        relatedPawnName = relatedPawn;
    }

#warning 等正式版迭代稳定后，将移除此处的向后兼容逻辑
    // 向后兼容临时字段
    private bool _startGameTickInitialized = true;
    private bool _absTickInitialized = true;

    // 存档读写
    // label 更应当用 PascalCase，但此处屎山已成
    public virtual void ExposeData()
    {
        Scribe_Values.Look(ref Id, "id", -1L);
        Scribe_Values.Look(ref _originId, "OriginId", 0L);
        Scribe_Values.Look(ref AbsTick, "timestamp", -1);
        Scribe_Values.Look(ref _startAbsTick, "StartGameTick");
        Scribe_Values.Look(ref Content, "content");

        Scribe_Values.Look(ref Type, "type");
        Scribe_Values.Look(ref Layer, "layer");
        Scribe_Values.Look(ref _importance, "importance", -1);
        Scribe_Values.Look(ref _activity, "activity", -1);

        Scribe_Values.Look(ref relatedPawnId, "relatedPawnId");
        Scribe_Values.Look(ref relatedPawnName, "relatedPawnName");
        Scribe_Values.Look(ref location, "location");
        Scribe_Collections.Look(ref Tags, "tags", LookMode.Value);
        Scribe_Collections.Look(ref keywords, "keywords", LookMode.Value);

        Scribe_Values.Look(ref IsUserEdited, "isUserEdited", false);
        Scribe_Values.Look(ref IsPinned, "isPinned", false);
        Scribe_Values.Look(ref Note, "notes");

        // 集合型字段应当在读档后进行防空处理
        Tags ??= new();
        keywords ??= new();

        // 向后兼容逻辑
        Scribe_Values.Look(ref _startGameTickInitialized, "StartGameTickInitialized", false);
        if (!_startGameTickInitialized)
        {
            if (Layer is MemoryLayer.Archive)
            {
                Scribe_Values.Look(ref _startAbsTick, "EndGameTick");
                (AbsTick, _startAbsTick) = (_startAbsTick, AbsTick);
            }
            _startGameTickInitialized = true;
        }
        Scribe_Values.Look(ref _absTickInitialized, "AbsTickInitialized", false);
        if (!_absTickInitialized)
        {
            AbsTick = GenDate.TickGameToAbs(AbsTick);
            StartAbsTick = GenDate.TickGameToAbs(StartAbsTick);
            _absTickInitialized = true;
        }
    }

    // 静态工具方法
    // 生成随机唯一 ID
    private static long GenerateId()
    {
        Span<byte> bytes = stackalloc byte[sizeof(long)];
        long id;
        do
        {
            RandomNumberGenerator.Fill(bytes);
            id = BitConverter.ToInt64(bytes) & long.MaxValue;
        }
        while (id == 0);

        return id;
    }

    /// <summary>
    /// 移除标签
    /// </summary>
    public void RemoveTag(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag)) return;

        Tags.Remove(tag);
    }

    /// <summary>
    /// 添加关键词
    /// </summary>
    public void AddKeyword(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword) || keywords.Contains(keyword)) return;

        keywords.Add(keyword);
    }

    /// <summary>
    /// 移除关键词
    /// </summary>
    public void RemoveKeyword(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return;

        keywords.Remove(keyword);
    }

    /// <summary>
    /// 衰减活跃度
    /// </summary>
    public void Decay(float rate)
    {
        if (IsPinned) return; // 固定的记忆不衰减

        Activity *= (1f - rate);
    }

    /// <summary>
    /// 计算检索分数（用于相关性排序）
    /// </summary>
    public float CalculateRetrievalScore(string context, List<string> contextKeywords)
    {
        float score = 0f;

        // 时间因子（越新越好）
        float timeFactor = (float)Math.Exp(-(float)(Find.TickManager.TicksAbs - AbsTick) / GenDate.TicksPerDay);
        score += timeFactor * 0.3f;

        // 重要性因子
        score += Importance * 0.3f;

        // 活跃度因子
        score += Activity * 0.2f;

        // 相关性因子（关键词匹配）
        if (contextKeywords != null && contextKeywords.Count > 0)
        {
            int matchCount = 0;
            foreach (var kw in keywords)
            {
                if (contextKeywords.Contains(kw)) matchCount++;
            }
            float relevance = (float)matchCount / Math.Max(keywords.Count, contextKeywords.Count);
            score += relevance * 0.2f;
        }

        // 固定/编辑过的记忆优先级更高
        if (IsPinned) score += 0.3f;
        if (IsUserEdited) score += 0.2f;

        return score;
    }

    // 私有化
    public virtual MemoryEntry Privatize() => this;
}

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
