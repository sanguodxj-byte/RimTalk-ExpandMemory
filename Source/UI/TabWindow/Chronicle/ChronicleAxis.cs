using RimTalk.Memory.Utils;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimTalk.Memory.UI.TabWindow.Chronicle;

public class ChronicleAxis : UIElement
{
    // 轴标签与刻度线绘制相关
    private const float AxisWidth = 2f;
    private const float AxisLabelGap = 4.0f;
    private const float SmallTickWidth = 2f;
    private const float SmallTickHeight = 14f;
    private const float BigTickWidth = 3f;
    private const float BigTickHeight = 18f;
    private const float LabelWidth = MemoryTabWindow.DefaultWidgetWidth;

    // 刻度步长运算相关
    private const int MaxTickCount = 12;
    private const int MaxYearTickCount = 9;
    private const int MaxRangeForStep1 = 1 * (MaxTickCount + 1) * GenDate.TicksPerDay;
    private const int MaxRangeForStep3 = 3 * (MaxTickCount + 1) * GenDate.TicksPerDay;
    private const int MaxRangeForStep5 = 5 * (MaxTickCount + 1) * GenDate.TicksPerDay;
    private const int MaxRangeForStep15 = 15 * (MaxTickCount + 1) * GenDate.TicksPerDay;
    private const int MaxRangeForStep30 = 30 * (MaxTickCount + 1) * GenDate.TicksPerDay;

    // 分布光点相关
    private static readonly Texture2D _glowTexture = BuildGlowTexture(); // 径向衰减光点贴图
    private const float DotSpreadMinY = 2f;
    private const float DotMinSize = 6f;
    private const float DotMaxSize = 12f;
    private const float DotMaxAlpha = 0.75f;

    // 配色
    private static Color TickColor => new(0.38f, 0.42f, 0.45f);

    // 成员
    private readonly UIContext _context;
    private readonly MemoryTabWindow.Context _tabContext; // 快速访问
    private readonly MemoryChronicle.Context _chronicleContext; // 快速访问
    private (Rect Rect, int ChronicleStartTick, int ChronicleEndTick) _cacheKey = (Rect.zero, -1, -1);
    private readonly List<(float X, string Label)> _drawDayTick = new();
    private readonly List<(float X, string Label)> _drawQuadrumTick = new();
    private readonly List<(float X, string Label)> _drawYearTick = new();

    // 下属
    private readonly ChronicleCursor _cursor; // 时间轴光标

    public ChronicleAxis(UIContext context)
    {
        _context = context;
        _tabContext = _context.GetContext<MemoryTabWindow.Context>()
            ?? throw new ArgumentNullException(nameof(context));
        _chronicleContext = _context.GetContext<MemoryChronicle.Context>()
            ?? throw new ArgumentNullException(nameof(context));

        _cursor = new(_context);
    }

    public override void Pulse()
    {
        // 入口校验
        if (_chronicleContext.ChronicleStartTick < _chronicleContext.ChronicleEndTick) base.Pulse();

        _cursor.Pulse();
    }

    protected override void UpdateRects() => _cursor.UpdateRect(_rect);

    protected override void Update()
    {
        CacheCheck();
    }
    // 检查缓存是否需要更新，如果 rect 或 tick 范围发生变化，则重新计算刻度列表和绘制缓存。
    private void CacheCheck()
    {
        int chronicleStartTick = _chronicleContext.ChronicleStartTick;
        int chronicleEndTick = _chronicleContext.ChronicleEndTick;
        if ((_rect, chronicleStartTick, chronicleEndTick) == _cacheKey) return;

        // key 校验不通过，开始重建
        _drawQuadrumTick.Clear();
        _drawDayTick.Clear();
        _drawYearTick.Clear();

        float width = _rect.width;
        // 实际绘制会在局部坐标系下进行，所以从 0，0 开始计算
        float x = 0f;

        var tickList = CalculateTickList(chronicleStartTick, chronicleEndTick, out int tickStep);
        float span = chronicleEndTick - chronicleStartTick;
        float xStep = tickStep / span * width;

        bool isFirstTick = true;
        foreach (int tick in tickList)
        {
            if (isFirstTick)
            {
                x += (tick - chronicleStartTick) / span * width;
                isFirstTick = false;
            }
            else x += xStep;

            switch (tick)
            {
                case var _ when tick % GenDate.TicksPerYear == 0:
                    _drawYearTick.Add((x, $"{GenDate.Year(tick, 0L)}年"));
                    break;
                case var _ when tick % GenDate.TicksPerQuadrum == 0:
                    _drawQuadrumTick.Add((x, GenDate.Quadrum(tick, 0L).Label()));
                    break;
                default:
                    _drawDayTick.Add((x, $"第{GenDate.DayOfQuadrum(tick, 0L)}天"));
                    break;
            }
        }

        // 更新 key
        _cacheKey = (_rect, chronicleStartTick, chronicleEndTick);
    }

    protected override void Draw()
    {
        // 背景
        Widgets.DrawBoxSolid(_rect, new Color(0.095f, 0.105f, 0.115f, 0.96f));

        Color tickColor = TickColor;

        // 轴线和两端点
        float leftX = _rect.x;
        float topY = _rect.y;
        Widgets.DrawBoxSolid(new Rect(leftX, topY, _rect.width, AxisWidth), tickColor);

        float leftLineX = leftX + BigTickWidth * 0.5f;
        float rightLineX = _rect.xMax - BigTickWidth * 0.5f;
        float bottomY = _rect.yMax;
        WidgetsUtil.DrawGradientLine(new Vector2(leftLineX, topY), new Vector2(leftLineX, bottomY), tickColor, BigTickWidth);
        WidgetsUtil.DrawGradientLine(new Vector2(rightLineX, topY), new Vector2(rightLineX, bottomY), tickColor, BigTickWidth);

        // 使用 CropBlock 来裁剪绘制区域，避免刻度线和标签超出轴范围
        using (new CropBlock(_rect))
        {
            const float AxisY = 0f;
            const float LabelY = AxisY + AxisLabelGap;
            float labelHeight = _rect.height - LabelY;

            // 先绘制刻度线
            float tickWidth = SmallTickWidth;
            float tickHeight = SmallTickHeight;

            bool drawDayTick = _drawDayTick.Count > 0;
            if (drawDayTick)
            {
                foreach (var (x, _) in _drawDayTick)
                    WidgetsUtil.DrawGradientLine(new Vector2(x, AxisY), new Vector2(x, AxisY + tickHeight), tickColor, tickWidth);
                // 从第二级刻度开始加大尺寸
                tickWidth = BigTickWidth;
                tickHeight = BigTickHeight;
            }

            bool drawQuadrumTick = _drawQuadrumTick.Count > 0;
            if (drawQuadrumTick)
                foreach (var (x, _) in _drawQuadrumTick)
                    WidgetsUtil.DrawGradientLine(new Vector2(x, AxisY), new Vector2(x, AxisY + tickHeight), tickColor, tickWidth);

            bool drawYearTick = _drawYearTick.Count > 0;
            if (drawYearTick)
                foreach (var (x, _) in _drawYearTick)
                    WidgetsUtil.DrawGradientLine(new Vector2(x, AxisY), new Vector2(x, AxisY + tickHeight), tickColor, tickWidth);

            // 绘制记忆分布光点
            if (_tabContext?.TreatedTimelineMemories is { Count: > 0 } memories)
            {

                float width = _rect.width;

                int startTick = _chronicleContext.ChronicleStartTick;
                int endTick = _chronicleContext.ChronicleEndTick;
                float span = endTick - startTick;

                const float DotY = AxisY + AxisWidth + DotSpreadMinY; // 竖直分布起点
                const float Range = BigTickHeight - DotY; // 竖直分布范围

                foreach (var memory in memories)
                {
                    if (memory is not { Type: not MemoryType.Action }
                        || !(memory.AbsTick is var tick)
                        || tick < startTick || endTick < tick)
                        continue;

                    float x = (tick - startTick) / span * width;

                    // 光点尺寸取决于记忆重要性，颜色取决于记忆层级，透明度取决于记忆活跃度
                    float size = DotMinSize + (DotMaxSize - DotMinSize) * Math.Clamp(memory.Importance, 0f, 1f);
                    Color color = MemoryCard.GetMemoryColor(memory);
                    color.a = DotMaxAlpha * Math.Clamp(memory.Activity, 0f, 1f);

                    // 光点会在竖直方向上随机分布
                    // MemoryEntry.Id 是随机的、均匀分布于 1-long.MaxValue 的 long，故可以用于指定稳定的伪随机位置
                    float y = DotY + memory.Id / (float)long.MaxValue * (Range - size);

                    using (new TextBlock(color))
                        GUI.DrawTexture(new Rect(x - size * 0.5f, y, size, size), _glowTexture, ScaleMode.ScaleToFit, true);
                }
            }

            // 最后绘制标签，避免被光点遮挡
            var font = GameFont.Tiny;

            if (drawDayTick)
            {
                using (new TextBlock(font))
                    foreach (var (x, label) in _drawDayTick)
                        Widgets.Label(new Rect(x + AxisLabelGap, LabelY, LabelWidth, labelHeight), label);
                // 从第二级刻度开始加大尺寸
                font = GameFont.Small;
            }

            if (drawQuadrumTick)
                using (new TextBlock(font))
                    foreach (var (x, label) in _drawQuadrumTick)
                        Widgets.Label(new Rect(x + AxisLabelGap, LabelY, LabelWidth, labelHeight), label);

            if (drawYearTick)
                using (new TextBlock(font))
                    foreach (var (x, label) in _drawYearTick)
                        Widgets.Label(new Rect(x + AxisLabelGap, LabelY, LabelWidth, labelHeight), label);
        }

        // 滚轮缩放
        var current = Event.current;

        if (current.type is EventType.ScrollWheel && _rect.Contains(current.mousePosition))
        {
            // 拉取变量
            float delta = current.delta.y;
            int startTick = _chronicleContext.ChronicleStartTick;
            int endTick = _chronicleContext.ChronicleEndTick;
            float span = endTick - startTick;

            // 计算并分配 tick 变化量
            float change = span * MathF.Pow(MemoryTabWindow.ScrollZoomFactor, delta) - span;
            int startChange, endChange;

            // 游标在区间内时，会基于游标位置来缩放
            if (_chronicleContext.GetContext<MemoryTabWindow.Context>()?.CursorTick is { } cursorTick
                && startTick <= cursorTick && cursorTick <= endTick)
            {
                float cursorRatio = (cursorTick - startTick) / span;
                startChange = (int)(change * cursorRatio);
                endChange = (int)(change * (1 - cursorRatio));
            }
            // 否则居中缩放
            else
            {
                startChange = endChange = (int)change / 2;
            }

            // 注意当前可能导致在放大至上限（2 天）的瞬间，游标位置出现微小偏移。问题不大。
            _chronicleContext.ChronicleStartTick -= startChange;
            _chronicleContext.ChronicleEndTick += endChange;

            current.Use();
        }
    }

    // 径向衰减的圆形光点贴图：中心最亮，边缘平滑过渡到透明，形成虚边缘。
    private static Texture2D BuildGlowTexture()
    {
        const int TextureSize = 32;
        var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.ARGB32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        float center = (TextureSize - 1) * 0.5f; // center 表示索引，故需要先减 1
        var pixels = new Color[TextureSize * TextureSize];
        for (int y = 0; y < TextureSize; y++)
        {
            for (int x = 0; x < TextureSize; x++)
            {
                float dx = (x - center) / center;
                float dy = (y - center) / center;
                float distance = MathF.Sqrt(dx * dx + dy * dy);
                // 幂次衰减让光斑中心实、边缘虚
                float alpha = distance >= 1f ? 0f : MathF.Pow(1f - distance, 2f);
                pixels[y * TextureSize + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return texture;
    }

    // 计算刻度列表和步长，步长梯度为 {1，3，5，15，30} + {60，120，300}*10^k，即日、象、年、年 * nice tick。
    // 返回时会把刻度和 step 都换算成绝对 tick，便于后续绘制。
    // 因为是非常纯粹的逻辑运算，所以封装成一个静态方法。
    private static IEnumerable<int> CalculateTickList(int startAbsTick, int endAbsTick, out int step)
    {
        // 使用预计算的阈值和 nice step 计算步长
        int range = endAbsTick - startAbsTick;
        float dayStep = range switch
        {
            <= MaxRangeForStep1 => 1f,
            <= MaxRangeForStep3 => 3f,
            <= MaxRangeForStep5 => 5f,
            <= MaxRangeForStep15 => 15f,
            <= MaxRangeForStep30 => 30f,
            _ => MathUtil.CalculateNiceStep(range / (float)GenDate.TicksPerYear, MaxYearTickCount) * GenDate.DaysPerYear,
        };

        // float dayStep 和 GenerateTicksFromStep 返回的 float day 都是整数 float，可以大胆直接强转 int
        step = (int)dayStep * GenDate.TicksPerDay;
        return MathUtil.GenerateTicksFromStep(
            startAbsTick / (float)GenDate.TicksPerDay,
            endAbsTick / (float)GenDate.TicksPerDay,
            dayStep
            ).Select(day => (int)day * GenDate.TicksPerDay);
    }
}
