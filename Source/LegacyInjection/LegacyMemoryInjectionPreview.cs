using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimTalk.MemoryPatch;
using Verse;

namespace RimTalk.Memory.Debug
{
    /// <summary>
    /// 旧记忆注入预览的选择与文本生成，窗口仅负责展示。
    /// </summary>
    internal static class LegacyMemoryInjectionPreview
    {
        public static void Build(Pawn selectedPawn, string matchText, out string previewText, out int memoryCount)
        {
            previewText = "";
            memoryCount = 0;

            if (selectedPawn == null)
                return;

            var memoryComp = selectedPawn.TryGetComp<FourLayerMemoryComp>();
            if (memoryComp == null)
            {
                previewText = "RimTalk_Preview_NoMemoryComp".Translate();
                return;
            }

            var settings = RimTalkMemoryPatchMod.Settings;
            if (settings == null)
                return;

            try
            {
                var sb = new StringBuilder();

                // 使用动态注入获取记忆
                if (settings.useDynamicInjection)
                {
                    List<DynamicMemoryInjection.MemoryScore> memoryScores;
                    string memoryInjection = DynamicMemoryInjection.InjectMemoriesWithDetails(
                        memoryComp,
                        matchText,
                        settings.maxInjectedMemories,
                        out memoryScores
                    );

                    if (memoryScores != null && memoryScores.Count > 0)
                    {
                        memoryCount = memoryScores.Count;

                        sb.AppendLine("RimTalk_Preview_SelectedMemories".Translate(memoryScores.Count));
                        sb.AppendLine();

                        for (int i = 0; i < memoryScores.Count; i++)
                        {
                            var score = memoryScores[i];
                            var memory = score.Memory;

                            string layerTag = GetLayerTag(memory.Layer);

                            sb.AppendLine($"[{i + 1}] {layerTag} {GetTypeTag(memory.Type)}");
                            sb.AppendLine($"    " + "RimTalk_Preview_ScoreDetail".Translate(score.TotalScore.ToString("F3")));
                            sb.AppendLine($"    {memory.Content}");
                            sb.AppendLine();
                        }
                    }
                    else
                    {
                        sb.AppendLine("RimTalk_Preview_NoMemoriesAboveThreshold".Translate());
                    }
                }
                else
                {
                    // 静态注入模式
                    sb.AppendLine("RimTalk_Preview_StaticMode".Translate());
                    sb.AppendLine();

                    int count = 0;
                    foreach (var memory in memoryComp.EventLogMemories.Take(5))
                    {
                        count++;
                        sb.AppendLine($"[ELS-{count}] {memory.Content}");
                    }
                    foreach (var memory in memoryComp.ArchiveMemories.Take(5))
                    {
                        count++;
                        sb.AppendLine($"[CLPA-{count}] {memory.Content}");
                    }

                    memoryCount = count;
                }

                previewText = sb.ToString();
            }
            catch (Exception ex)
            {
                previewText = "RimTalk_Preview_Error".Translate(ex.Message);
            }
        }

        private static string GetLayerTag(MemoryLayer layer)
        {
            switch (layer)
            {
                case MemoryLayer.Active: return "[ABM]";
                case MemoryLayer.Situational: return "[SCM]";
                case MemoryLayer.EventLog: return "[ELS]";
                case MemoryLayer.Archive: return "[CLPA]";
                default: return "[???]";
            }
        }

        private static string GetTypeTag(MemoryType type)
        {
            switch (type)
            {
                case MemoryType.Conversation: return "💬";
                case MemoryType.Action: return "⚡";
                default: return "📝";
            }
        }

    }
}
