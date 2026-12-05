using RimTalk.Memory.Compat;
using RimTalk.Memory.Debug;
using RimTalk.Memory.Maintenance;
using RimTalk.MemoryPatch;
using RimTalk.Memory.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Verse;
using RimWorld;

namespace RimTalk.Memory.UI.TabWindow.TabHeader;

internal sealed class MemoryTabHeader : UIElement
{
    // 尺寸常量
    private const float Gap = MemoryTabWindow.Gap;
    private const float PawnWidgetWidth = 250f;
    private const float DefaultWidgetWidth = MemoryTabWindow.DefaultWidgetWidth;
    private const float PawnSelectorWidth = 300f;
    private const float Margin = Window.StandardMargin;

    // 成员
    private readonly UIContext _context;
    private readonly MemoryTabWindow.Context _tabContext; // 快捷访问

    // 预计算的枚举值列表，供下拉菜单使用
    private static readonly List<MemoryLayer?> _allLayers = EnumUtil.AllEnumValues<MemoryLayer>()?
        .Select(layer => (MemoryLayer?)layer).Prepend(null).ToList() ?? new();
    private static readonly List<MemoryType?> _allTypes = EnumUtil.AllEnumValues<MemoryType>()?
        .Select(type => (MemoryType?)type).Prepend(null).ToList() ?? new();

    // 齿轮贴图
    private static readonly Texture2D _gearTex = ContentFinder<Texture2D>.Get("UI/Icons/Options/OptionsGeneral");

    public MemoryTabHeader(UIContext context)
    {
        _context = context;
        _tabContext = _context?.GetContext<MemoryTabWindow.Context>()
            ?? throw new ArgumentException(nameof(context));
    }

    protected override void Draw()
    {
        // 绘制背景，控制缩进，初始化 xy 游标
        Widgets.DrawMenuSection(_rect);
        Rect inRect = _rect.ContractedBy(6f);
        float height = inRect.height;
        float x = inRect.x;
        float y = inRect.y;

        // 绘制角色选择控件
        Rect pawnRect = new(x, y, PawnWidgetWidth, height);
        if (Widgets.ButtonText(pawnRect, _tabContext.MemoryComp?.parent?.LabelShort ?? "RimTalk.Memory.UI.TabWindow.Need_SelectPawn".Translate()))
        {
            Rect currentWindowRect = Find.WindowStack.currentlyDrawnWindow.windowRect;
            // 计算选择器的**绝对**矩形
            // 是的，我知道这里 margin 是硬编码直接取默认值，但我懒得折腾了，就这样吧
            float selectorY = pawnRect.y + currentWindowRect.y + Margin;
            Find.WindowStack.Add(new MemoryTabPawnSelector(new(
                pawnRect.xMax + currentWindowRect.x + Margin,
                selectorY,
                PawnSelectorWidth,
                Math.Max(currentWindowRect.yMax - selectorY, 0f) // 算下边缘的时候不需要 margin
                )));
        }
        x += PawnWidgetWidth + Gap;

        // 绘制层级过滤控件
        Rect layerRect = new(x, y, DefaultWidgetWidth, height);
        if (Widgets.ButtonText(layerRect, _tabContext.LayerFilter.Translate()))
            OpenLayerFilterMenu();
        x += DefaultWidgetWidth + Gap;

        TooltipHandler.TipRegion(layerRect, "RimTalk.Memory.UI.TabWindow.LayerFilter".Translate());

        // 绘制类型过滤控件
        Rect typeRect = new(x, y, DefaultWidgetWidth, height);
        if (Widgets.ButtonText(typeRect, _tabContext.TypeFilter.Translate()))
            OpenTypeFilterMenu();
        x += DefaultWidgetWidth + Gap;

        TooltipHandler.TipRegion(typeRect, "RimTalk.Memory.UI.TabWindow.TypeFilter".Translate());

        float xRight = inRect.xMax;

        // 绘制齿轮设置按钮（最右侧，一键打开模组设置窗口）
        float gearSize = height;
        Rect gearRect = new(xRight - gearSize, y, gearSize, gearSize);
        if (Widgets.ButtonImage(gearRect, _gearTex, Color.white, GenUI.MouseoverColor))
            Find.WindowStack.Add(new Dialog_ModSettings(LoadedModManager.GetMod<RimTalkMemoryPatchMod>()));
        TooltipHandler.TipRegion(gearRect, "RimTalk.Memory.UI.TabWindow.OpenSettingsTip".Translate());
        xRight -= gearSize + Gap;

        // 绘制全局自动总结开关按钮
        Rect autoSummarizeRect = new(xRight - DefaultWidgetWidth, y, DefaultWidgetWidth, height);
        var settings = RimTalkMemoryPatchMod.Settings;
        bool autoSummarizationEnabled = settings.EnableDailySummarization || settings.EnableAutoArchive;
        bool switchEnabled = autoSummarizationEnabled;
        Widgets.CheckboxLabeled(autoSummarizeRect, "RimTalk.Memory.UI.TabWindow.AutoSummarize".Translate(), ref switchEnabled);
        // 如果开关状态发生变化，则立即更新全局设置并持久化
        if (switchEnabled != autoSummarizationEnabled)
        {
            settings.EnableDailySummarization = switchEnabled;
            settings.EnableAutoArchive = switchEnabled;
            settings.Write(); // 立即持久化
        }
        TooltipHandler.TipRegion(autoSummarizeRect, "RimTalk.Memory.UI.TabWindow.AutoSummarizeTip".Translate());
        xRight -= DefaultWidgetWidth + Gap;

        // 绘制工具按钮
        if (Widgets.ButtonText(new(xRight - DefaultWidgetWidth, y, DefaultWidgetWidth, height), "RimTalk.Memory.UI.TabWindow.Tools".Translate()))
            OpenToolsMenu();
        xRight -= DefaultWidgetWidth + Gap;

        // 绘制个性化定制按钮
        Rect personalizeRect = new(xRight - DefaultWidgetWidth, y, DefaultWidgetWidth, height);
        var memoryComp = _tabContext.MemoryComp;
        if (Widgets.ButtonText(personalizeRect, "个性化", active: memoryComp is not null))
        {
            Rect currentWindowRect = Find.WindowStack.currentlyDrawnWindow.windowRect;

            // 计算个性化窗口的**绝对**矩形
            // 是的，我知道这里 margin 是硬编码直接取默认值，但我懒得折腾了，就这样吧
            Find.WindowStack.Add(new MemoryTabPersonalize(memoryComp, new(
                personalizeRect.x + currentWindowRect.x + Margin,
                personalizeRect.yMax + currentWindowRect.y + Margin,
                DefaultWidgetWidth,
                MemoryTabWindow.DefaultWidgetHeight * 3f + 2 * Margin // 三个子按钮
                )));
        }

        // 绘制记忆统计信息
        if (memoryComp is not null)
        {
            using (new TextBlock(GameFont.Tiny, TextAnchor.MiddleLeft))
                Widgets.Label(
                    new(x, y, Math.Max(0f, xRight - x), height),
                    $"ABM {memoryComp.ActiveMemories?.Count ?? 0} · SCM {memoryComp.SituationalMemories?.Count ?? 0} · " +
                    $"ELS {memoryComp.EventLogMemories?.Count ?? 0} · CLPA {memoryComp.ArchiveMemories?.Count ?? 0}"
                    );
        }
    }

    private void OpenLayerFilterMenu() =>
        Find.WindowStack.Add(new FloatMenu(_allLayers
            .Select(layer => new FloatMenuOption(layer.Translate(), () => _tabContext.LayerFilter = layer))
            .ToList()));

    private void OpenTypeFilterMenu() =>
        Find.WindowStack.Add(new FloatMenu(_allTypes
            .Select(type => new FloatMenuOption(type.Translate(), () => _tabContext.TypeFilter = type))
            .ToList()));

    private void OpenToolsMenu()
    {
        var windowStack = Find.WindowStack;
        var memoryComp = _tabContext.MemoryComp;
        windowStack.Add(new FloatMenu([
            new("RimTalk.Memory.UI.TabWindow.Knowledge".Translate(), () => windowStack.Add(new Dialog_CommonKnowledge())),
            new("RimTalk.Memory.UI.TabWindow.CreateMemory".Translate(), () => windowStack.Add(new MemoryCreateDialog(memoryComp))),
            new("RimTalk.Memory.UI.TabWindow.Preview".Translate(), () => windowStack.Add(new Dialog_InjectionPreview())),
            new("RimTalk.Memory.UI.TabWindow.SummaryPrompt".Translate(), () => windowStack.Add(new Dialog_PromptEditor())),
            new("RimTalk.Memory.UI.TabWindow.Export".Translate(), () => CustomScribe.Export(memoryComp)),
            new("RimTalk.Memory.UI.TabWindow.Import".Translate(), OpenImportMenu),
            new("RimTalk.Memory.UI.TabWindow.ImportLegacy".Translate(), OpenImportMenuLegacy),
            new("RimTalk.Memory.UI.TabWindow.SummarizeAll".Translate(), MemorySummarizer.SummarizeAll),
            new("RimTalk.Memory.UI.TabWindow.ArchiveAll".Translate(), MemorySummarizer.ArchiveAll),
            new("RimTalk.Memory.UI.TabWindow.OperationGuide".Translate(), () => windowStack.Add(new Dialog_MessageBox("RimTalk.Memory.UI.TabWindow.Guide".Translate())))
        ]));
    }

    private void OpenImportMenu()
    {
        var targetComp = _tabContext.MemoryComp;
        var windowStack = Find.WindowStack;
        windowStack.Add(new FloatMenu((CustomScribe.GetImportFiles() ?? [])
                .Select(path => new FloatMenuOption(Path.GetFileName(path), () => windowStack.Add(Dialog_MessageBox.CreateConfirmation(
                    "RimTalk.Memory.UI.TabWindow.ConfirmImport".Translate(),
                    () => CustomScribe.Import(path, targetComp)
                    ))))
                .Prepend(new FloatMenuOption("RimTalk.Memory.UI.TabWindow.OpenImportFolder".Translate(), CustomScribe.OpenExportFolder))
                .ToList()));
    }

    private void OpenImportMenuLegacy()
    {
        var targetComp = _tabContext.MemoryComp;
        var windowStack = Find.WindowStack;
        windowStack.Add(new FloatMenu((CustomScribeLegacy.GetImportFiles() ?? [])
                .Select(path => new FloatMenuOption(Path.GetFileName(path), () => windowStack.Add(Dialog_MessageBox.CreateConfirmation(
                    "RimTalk.Memory.UI.TabWindow.ConfirmImport".Translate(),
                    () => CustomScribeLegacy.Import(path, targetComp)
                    ))))
                .Prepend(new FloatMenuOption("RimTalk.Memory.UI.TabWindow.OpenImportFolder".Translate(), CustomScribe.OpenExportFolder))
                .ToList()));
    }
}
