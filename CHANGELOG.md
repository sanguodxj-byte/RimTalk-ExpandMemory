# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

因项目存在频繁变基，SHA 仅供参考。

## [1.18.0] - 2026-12-06

### Added
- 记忆主面板右上角新增快捷打开模组设置页面的入口。 (`ee6ca37`)
- 篇章时间轴上新增记忆分布光点：光点按记忆时间沿轴定位，尺寸随重要性、颜色随层级、透明度随活跃度变化；行动记忆不显示光点。 (`67298b7`, `516e535`)
- 主面板中尝试选中已选中的记忆卡片时，会转而取消其选中状态。 (`5be5810`)
- 为底部菜单栏"记忆"按钮添加图标。 (`2b1a5bc`)
- 自动归档间隔现在可以在设置中自定义（7-30 天）。 (`ad30e38`)

### Changed
- 行动记忆的"种植"、"割除"和"收获"合并为"种植/收获"，避免高频重复操作导致工作记忆无法正确聚合。 (`9e9e667`)
- 记忆时间戳由 GameTick 全量迁移为 AbsTick，旧存档加载时一次性迁移。 (`df9f75c`)

### Fixed
- 修复少数情况下 AI 请求 URL 中填写"localhost"无效的问题，现强制替换为"127.0.0.1"。 (`1fe5ef3`)
- 补全部分缺失的本地化文本。 (`fb51d48`)

## [1.17.0] - 2026-11-19

### Added
- 记忆主面板右上角新增自动总结一键开关。 (`d204c68`)

### Changed
- AI 请求失败时总是会打印详细日志，同时优化了请求失败提示文本。 (`de2037d`)
- AI 请求失败时不再播放提示音。 (`39903fa`)

### Fixed
- 修复手动创建 CLPA 时新建记忆不显示的问题。 (`2ca6c3d`)
- 修复记忆创建窗口"固定此记忆"按钮的位置偏移问题。 (`bd752e0`)

## [1.16.2] - 2026-11-06

### Added
- 新增 AI Provider `OpenCodeZen`：接入 OpenCode Zen 端点，与 `OpenCodeGo` 一致自动携带 `x-opencode-session` 额外请求头。
- RimTalk 本体新增的 `OpenRouter`/`Claude`/`Moonshot`/`OpenCodeZen`/`OpenCodeGo` Provider 支持直通使用，按原名映射，不再回退为 Custom。
- Api url 自动补全新增支持 base url + `v1/`

### Changed
- 修正 `OpenCodeGo` 端点与本体一致 (`https://opencode.ai/zen/go/v1/chat/completions`)。
- 记忆详情区回退至 IMGUI 实现，移除不可用的 UGUI/TMP 输入框、相关焦点补丁及内置字体资源。

## [1.16.1] - 2026-10-19

### Added
- 新增 AI Provider `OpenCodeGo`：接入 OpenCode 推理端点，请求时自动携带 `x-opencode-session` 额外请求头。 (`2d54129`)

### Changed
- 常识变量读取由反射调用 RimTalk 程序集改为直接调用 `ScribanParser.Render`。 (`72f1970`)
- Scriban 变量解析失败日志增强：记录出错的变量名与完整异常信息（含内层异常栈）。 (`d036ea7`)
- 构建部署改为需手动指定才会执行自动部署。 (`814c23a`)

### Fixed
- 常识过滤名单补全 `knowledge_` 前缀变量（如 `knowledge_grouped`），修复知识匹配来源自匹配导致无限递归的问题。 (`77b0792`)
- 修复选中 TMP 输入框时关闭记忆主面板，导致访问已销毁 Unity 对象的空引用异常。 (`7688840`)

## [1.16.0] - 2026-10-17

### Added
- 记忆详情支持编辑记忆时间：编辑态提供年/象/日/时数字输入（Quadrum 1-4、日 1-15、时 0-23）；CLPA 归档记忆额外提供起点象输入，保持区间语义。 (`34f8d2c`)
- 新增模组内置 TMP 字体资产（arial_msyh），为记忆详情的 TMP 输入框提供开箱即用的中文支持。 (`7238e16`)

### Changed
- 记忆详情区迁移至 UGUI 与 TMP 输入框：拆分容器与正文编辑组件，输入框聚焦时清除 IMGUI 文本焦点并屏蔽游戏快捷键，滚轮事件转交外层滚动列表。 (`3179954`)
- 时间字段语义重构：`MemoryEntry` 移除 `EndGameTick`、新增 `StartGameTick`（仅归档层有效，其余层回退 `GameTick`），统一 `GameTick` 为记忆产生时间，归档区间起点取最早条目 `StartGameTick`；旧存档读取时对归档条目单向一次性迁移（`StartGameTickInitialized` 标记）。 (`45b0f59`)
- 人生篇章卡片简化记忆时间显示。 (`e80d4d6`)
- 正式版迭代已稳定，随本版清理部分遗留的向后兼容代码。 (`ee73557`)

### Fixed
- 修复归档 CLPA 时区间起点误取条目 `GameTick` 而非起点时间的问题。 (`bc592d4`)
- 修复时间轴自然时间分隔标识因游戏 tick 换算口径不一致而错位的问题。 (`68469cc`)
- 修复无法编辑记忆备注（note）的问题。 (`a74142c`)
- 切换记忆层级/组件守卫时正确定位时间轴滚动位置。 (`41c07d4`)

## [1.15.1] - 2026-10-01

### Added
- 工具菜单新增"归档全部"，可一键对全体殖民者触发归档。 (`1ecadec`)

## [1.15.0] - 2026-09-12

### Added
- 记忆系统支持声连催化剂生物：类人 pawn 生成期注入、读档时为持有声连催化剂的非类人生物补注入并手动读档、运行时植入声连催化剂时即时注入组件；以 HarmonyPrepare 探测 VocalLinkImplant def 实现 RimTalk 本体软依赖。 (`b5a16f1`)
- 记忆子组件改为动态挂载，支持按 Pawn 个性化开关：JobCapturer/CombatCapturer/Summarizer 由构造期固定创建改为可空动态挂载，挂载状态随存档读写；旧档加载时为殖民者自动补挂全套子组件，新殖民者入队时自动激活。主标签头部新增“个性化”弹窗，可按当前 Pawn 开关工作记忆/战斗记忆/自动总结。 (`a7fa137`)

### Changed
- Harmony 改用规范的 `PatchAll` 方法。 (`341c7d6`)
- 将 `MemoryTabPawnSelector` 的侧边栏逻辑抽提为抽象基类 `SideWindow`。 (`d1b7392`)
- 捕获与总结路径移除 `IsColonist` 门控；`CombatMemoryCapturer` 补丁方法收敛为 private。 (`a7fa137`)

### Fixed
- 修复记忆主面板中同 tick 记忆排序不稳定的问题。 (`350c196`)

## [1.14.1] - 2026-09-08

### Added
- Player2 现支持网页端鉴权和使用，RimTalk 继承途径同步；可用 key 的主要来源目前为 RimTalk。 (`edf213f`)

### Fixed
- 修复一处可能导致 RimTalk 配置继承失败的问题。 (`5968e39`)

## [1.14.0] - 2026-09-07

### Added
- 记忆主标签完整重写为“记忆档案工作台”：左上篇章区（CLPA 横向人生导航，滚轮缩放/平移、游标拖拽联动时间轴、重叠篇章堆叠指示）、左下纵向时间轴（虚拟化列表，年/象时间分隔与长短期间隔虚线标注）、右侧记忆详情区（查看与无缝编辑）、底部选中动作栏（总结/归档/删除/清空）。
- 新增自制 UI 组件框架 `UIElement`/`UIContext`/`ScrollUIElement`：组件树脉动生命周期、级联作用域上下文与统一关闭清理。
- 新增头部工具栏：Pawn 搜索选择器、层级/类型过滤、ABM/SCM/ELS/CLPA 计数统计与工具菜单（常识库、新建记忆、注入预览、提示词编辑、导入导出、全局总结、操作指南）。
- 新增记忆组件级导入导出 `CustomScribe`：以整个 `FourLayerMemoryComp` 为单位导出/导入 XML，按修改时间排列选择。
- 新增 `MemoryInteractor` 作为 UI 交互层：固定（自动处理 ABM→SCM 迁移）、删除、新增统一入口。
- 新增工具集：`MathUtil`（nice 刻度步长）、`WidgetsUtil`（圆形按钮/渐变线/虚线）、`GUIBlock`/`CropBlock`（GUI 状态与裁剪作用域）、`TextUtil`/`EnumUtil`/`DictionaryExtensions`。
- 时间轴与详情区之间新增可拖拽分隔条，宽度经 `MemoryTabTimeLineWidth` 随存档持久化。
- Harmony 短路 `MainTabsRoot.HandleLowPriorityShortcuts` 左键分支：记忆标签打开时点击地图选人不再关闭标签，窗口自动切换记忆所有者。

### Changed
- `MemoryEntry` 字段规范化：`tags`→`Tags`、`Notes`→`Note`、`Activity` 属性化并收束至 [0,1]；序列化键不变，旧存档无缝兼容。
- 新建记忆不再自动附加类型标签；CLPA 记忆的 `AgeString` 显示起始-结束日期区间。
- `GenDateExtension` 更名 `GenDateUtil`；`Dialog_CommonKnowledge` 改为自行从 World 组件获取常识库。
- 中英语言文件同步新增工作台全部翻译，并清理旧 UI 相关无引用死键。

### Removed
- 删除旧记忆主标签 `MainTabWindow_Memory` 九个分部文件及 `Dialog_CreateMemory`、`Dialog_EditMemory`。

### Fixed
- 修复英文语言文件 `RimTalk.xml` 一处闭合标签不匹配（`RimTalk_UI_MemoriesArchivedCount`）导致整个文件解析失败的问题。

## [1.13.0] - 2026-09-06

### Added
- 归档记忆（CLPA）引入 `EndGameTick` 字段表示区间结束时间戳并参与存档序列化：归档时 `GameTick` 取最早条目、`EndGameTick` 取最晚条目，总结时仍取最晚条目；旧存档加载缺失 `EndGameTick` 的 CLPA 条目时按默认跨度 15 天回填。 (`5179365`)
- 新增 player2 AI provider 并将其设为默认：新增专用 `Player2Client`，该 provider 无需填写模型与 URL 即视为有效配置。 (`63b91b1`)

### Changed
- "跟随 RimTalk 配置"适配 RimTalk 的简单配置模式：RimTalk 启用简单配置时直接映射为单条 `ApiConfig`，provider 枚举转换统一收敛至 `Convert` 扩展方法。 (`63b91b1`)
- 修正注释：SCM 目前仍为活跃层级。 (`9c6c0bc`)

### Fixed
- 适配 RimTalk 的重载更新：`ExecuteDialogue` Patch 显式声明参数签名，避免 Harmony 误匹配重载方法。 (`41b96f2`)
- 工作记忆捕获提取目标名称时为原版 `label`/`LabelShort` 属性添加异常保护，修复偶发 NRE 的问题。 (`bd31f19`)

## [1.12.0] - 2026-10-13

### Added
- 支持 RimWorld 1.7：新增 net10.0 目标架构编译与程序集投放，新增 LoadFolders.xml 统一多版本加载路由。
- 新增 AI 提供商支持：扩展 OpenRouter、Claude、Moonshot 预设端点及必需请求头。
- 新增 Player2 网页授权接入：设置面板支持一键调起浏览器获取免费 Web API Key，支持授权状态感知与右键操作菜单，同步支持中英双语。
- 新增 RimTalk 配置动态联动 Patch：当 RimTalk 更改 API 配置时，自动同步重置记忆拓展的客户端调度池。

### Changed
- 移除 OpenAIClient 与 Player2Client 中的 max_tokens 参数设置，避免长文本生成与思考模型输出被截断。
- 升级部署脚本，支持检测 .NET 10 SDK 并自动化联合编译部署 1.6 与 1.7 双版本。
- 全面清理运行时高频日志输出，仅保留低频生命周期日志与异常警告，降低控制台噪音与性能开销。

### Fixed
- 为 LLM 服务返回值添加 XML 合法性校验：在 AI 回调前清洗非法 XML 字符，避免含非法字符的记忆文本在读写存档时引发崩溃。 (`78cad9e`)

## [1.11.0] - 2026-08-03

### Added
- 新增战斗记忆捕获管线 `CombatMemoryCapturer`：补充捕获征召"坚守/开火"模式下由系统自动触发、不创建攻击 Job 的自动攻击，仅在实际攻击成功后记录。 (`91c13d8`)
- 战斗记忆按攻击方式与会话自动聚合：连发同一目标不重复计数，多目标按命中数量汇总；以目标唯一 ID 区分同名个体，对地攻击单独记录。 (`91c13d8`)
- 新增 `EnableCombatMemory` 设置开关及 UI，补充 en/zh-Hans/ko/ru 翻译。 (`91c13d8`)
- 构建总结提示词时会在姓名后额外注入性别和年龄，辅助 AI 更准确地总结角色经历。 (`5f6bdae`)

### Changed
- 战斗/施法 Job 未成功时也进行捕获：攻击与能力施放等 Job 即使以中断等非成功条件结束也会被记录，修复目标死亡/移动导致战斗行为与传送类能力施放漏记的问题。 (`2c9f1f1`)
- 为近战/射击补充聚合描述（近身攻击/射击）。 (`2c9f1f1`)
- 设置字段 `enableActionMemory` 重命名为 `EnableActionMemory`，保留序列化键以兼容旧存档。 (`2c9f1f1`)

### Fixed
- 修复"跟随 RimTalk 配置"开启时模型抓取不正确的问题。 (`21f41ae`)
- 修复其他模组阻断响应生成时，未实际生成的回复仍被写入记忆的问题。 (`4979887`)
- 旧存档中 ELS/CLPA 记忆的 type 在加载时自动转为 `summarization`，避免类型不一致导致的问题。 (`4124d79`)

## [1.10.0] - 2026-07-27

### Added
- 记忆时间线新增总结状态标记：已总结条目以紫色边框标注，正在总结的条目以波动紫色边框标注。 (`462a9e6`)
- 重写 AI 调度层：新增 `AIService`（GameComponent）以 10 秒现实时间节流统一队列调度总结/归档请求，替代原本散落的独立调用。 (`885ca7a`)
- 新增多备选 API 配置与 fallback：设置中可填写多组 API 端点，单次请求失败自动切换至下一配置；可在设置中开关"跟随 RimTalk 配置"，跟随模式下深拷贝 RimTalk 的 CloudConfigs。 (`885ca7a`)
- 新增配置实时校验：缺 model 或 URL 非法时在设置界面统一红字提示。 (`885ca7a`)
- 新增 `EnableAILog` 设置项，便于排查 AI 请求问题。 (`885ca7a`)

### Changed
- 总结状态由共享字段改为 Pawn 私有持久化：原 `MemoryEntry.IsSummarized`/`IsSummarizing` 移除，改由 `FourLayerMemoryComp` 持有 `summarizedIds`（已总结记忆的 OriginId 集合），避免一名参与者总结后阻止其他参与者分别总结。旧存档首次加载会将历史 ABM/SCM/ELS 一次性标记为已总结，避免升级后重复处理。 (`5952b97`)
- 记忆条目 `Clone()` 重构为 `virtual Privatize()`：`MemoryEntry` 默认返回自身，`RoundMemory` 重写为创建扁平副本并写入 `OriginId` 追踪原始出处，便于总结器识别复制品来源。 (`8656a25`)
- 记忆 ID 由 Guid 字符串改为 `long`：使用加密随机数生成正 long ID，读档时兼容旧版 `mem-` 前缀十六进制 ID；确定性排序改为数值 ID 排序。 (`2808873`)
- 工作记忆捕获器仅捕获成功完成的工作，并改用 `GenTicks` 获取 Tick，避免幽灵记忆。 (`6dd1444`)
- 重组源码目录：常识相关文件迁移至 `Source/CommonKnowledge/`，向量数据库迁移至 `Source/VectorDB/`，新增 `Source/Maintenance/` 与 `Source/AI/` 收纳维护层与重写后的 AI 层。 (`9c8c583`, `885ca7a`)
- 规整 `JobMemoryCapturer` 代码风格与守卫条件顺序。 (`393f4f3`)

### Removed
- 删除旧 AI 管线：`IndependentAISummarizer`、`AIRequestManager`、Gemini/OpenAI 旧 DTO 与 `SiliconFlowEmbeddingService`。 (`885ca7a`)
- 移除 `independent*` 与 `enablePromptCaching` 等 Settings 字段，旧独立配置不迁移。 (`885ca7a`)
- 清理长期废弃代码：`AdaptiveThresholdManager`、`ContextCleaner`、`ConversationCache`、`PerformanceMonitor`、`ProactiveMemoryRecall`、`SmartInjectionManager`、`SimpleRimTalkIntegration`、`MemoryVectorSearch`、`BackCompatibilityFix`、`AIResponsePostProcessor`、`PendingConversation` 等。 (`9c8c583`)

### Fixed
- 修复一次总结多个周期记忆时未从更早周期开始的问题。 (`8435e61`)

## [1.9.0] - 2026-07-18

### Added
- 新增 ABM 寿命到期自动迁移机制：过期 ABM 记忆按设定时长自动迁入下层或移除，可在设置中配置寿命（默认 24 小时，设为 0 关闭）。 (`b13749b`)
- 工作记忆聚合改为只记录起始时间，不再在聚合时刷新 GameTick。 (`f3edb98`)

### Changed
- 抽取 `MemoryMaintainer` 作为记忆的机械维护器：衰减、清理、容量治理、固定/删除统一由各 Pawn 自身按哈希分散执行，替代原集中式调度。 (`96e0fbc`)
- 抽取 `MemorySummarizer` 统一并重构总结与归档调度：每日/手动/选中/周期归档由各 Pawn 自身触发，AI 回写失败时不修改源记忆、可下一轮重试；总结/归档后的源条目依靠寿命迁移自然消亡而非立即清空。 (`8a4457b`)
- 属性封装 `RimTalkSettings`，实例为空时在属性层即抛出错误。 (`d2d6e06`)
- 调整衰减默认值与滑条范围并规范化 Settings 字段命名：SCM 0.01→0.05、ELS 0.005→0.00384、CLPA 0.001→0.00128；清理斩杀线 0.01→0.025；归档间隔默认 7→15 天。 (`489b2a5`)
- 调整记忆时间描述逻辑：`AgeString` "一天前"改为"昨天"，移除"前几天/上周"分支；Archive 层级记忆直接显示年月日期。 (`d6cb4ad`)

### Fixed
- 修复手动固定轮次记忆时原对象也被误固定的问题。 (`d79fb85`)

## [1.8.0] - 2026-07-09

### Added
- 轮次记忆现默认启用，无需手动开启。 (`7a074b1`)

### Changed
- 工作记忆捕获架构彻底重构为双 Hook 快照式事件驱动：捕获时机从工作开始改为工作结束，记录"已执行的工作"而非"已下达的意图"；零时长工作静默跳过，不再产生幽灵记忆。 (`ae1d0a4`)
- 旧版对话逐条捕获管线重构：直接 Patch `TalkService.CreateInteraction` 替代运行时反射扫描，移除旧去重机制与整条废弃桥接管线。 (`0bfeb62`)
- 规范部分 Patch 文件名。 (`e705a5a`)
- 去除轮次记忆捕获管线中多余的文本处理，提升性能。 (`881c10d`)

## [1.7.0] - 2026-06-14

### Added
- 引入预设内容嗅探机制 (Content Heuristics Sniffing)：注入默认记忆提示词前自动扫描 RimTalk 激活预设，检测到自定义关键词时自动中止注入，实现零配置智能适配，避免 Token 浪费与 AI 幻觉。 (`774dd3d`)

### Changed
- 整理 Patches 文件结构。 (`13678f9`)
- 整理和清理 `FourLayerMemoryComp` 代码结构，不影响现有逻辑。 (`9c8e39a`)
- 优化记忆组件注入逻辑：使用 Harmony `ref ___comps` 直接注入，移除 `InitializeComps` 阶段的反射开销；引入全局单例共享属性，减少 GC 压力；移除 `HasVocalLink` 等死代码。 (`1e6d460`)
- 清理 `PawnMemoryComp` 废弃 API，合并 `CompProperties_PawnMemory` 至同一文件，全局调用链同步迁移至 `FourLayerMemoryComp` 原生方法。 (`5771039`)
- 封装 `Importance` 属性并增加 `Math.Clamp(0, 1)` 收束，默认值由 1f 调整为 0.5f，正确使用后备字段序列化。 (`46806f2`)

## [1.6.0] - 2026-05-16

### Added
- RoundMemory 捕获管线替换为流式捕获管线：每句话实时追加，新增 `AppendLine()` 方法和 `StreamingBuildRoundMemory<T>` 基于 `ConditionalWeakTable` 的 session 隔离。 (`8021cf9`)

### Fixed
- 修复 colonist 代发时玩家发言未被录入轮次记忆的问题。 (`cdda298`)

### Changed
- 更新 `项目管线.md` 文档。 (`1da7b7e`)

## [1.5.0] - 2026-05-12

### Changed
- 优化 `MemoryEntry` 基类数据结构：移除 `CalculateRetrievalScore` 中的 LINQ 操作改用零分配循环，数学运算迁移至 `System.Math`，使用 C# 8 Switch 表达式重构，消除魔法数字统一使用 `GenDate` 常量。 (`ad0562d`)
- 规范化公有字段为 PascalCase 命名，`timestamp` 重命名为 `GameTick` 明确语义，`ExposeData` 序列化键值保持原样以兼容旧存档。 (`7f48f11`)
- 合并 `Age`、`TimeAgoString`、`GameDateString` 为统一的 `AgeString` 属性，使用 C# 9 模式匹配简化时间判定，改用 RimWorld 原生 `GenDate` API。 (`6ae7a7d`)

### Fixed
- 修正用户编辑的记忆无法自然衰减的问题。 (`3acbd6f`)

## [1.4.0] - 2026-04-30

### Fixed
- 修复每日总结中轮次记忆总结不完全的问题：同一个 `RoundMemory` 对象被多个 pawn 总结时只能被第一个正确总结，新增 `CanBeSummarized` 虚属性实现状态隔离。 (`aa2f556`)

### Changed
- `MemoryTypes.cs` 改名为 `MemoryEntry.cs`，部分内容转移至 `MemoryCategory.cs`。 (`b9989b4`)

## [1.3.0] - 2026-04-06

### Changed
- 整理项目根目录：部署脚本归集至 `deploy` 文件夹，文档归集至 `doc` 文件夹，Defs 置于 1.6/1.5 目录以符合当前 RimWorld mod 开发规范。 (`1c70b73`)
- 整理 `.cproj` 项目文件，移除多余内容。 (`78ba4f9`)
- 为 RimChat 相关代码增加显式注解。 (`a090ffd`)
- 更新 CHANGELOG.md 文档。 (`b5f1f97`)

### Fixed
- 移除一处总会在存档加载时刷屏的日志输出。 (`7cd68db`)

### Added
- 添加用于 Visual Studio 开发的 `.props` 文件。 (`50f90ad`)

## [1.2.0] - 2026-03-26

### Added
- 新增泛型高性能环形缓冲区类：强制尺寸为二的幂，位运算寻址，O(1) 读写。 (`75c9497`)

### Changed
- 轮次记忆全局列表应用环形缓冲区：从 RemoveAt(0) 的 O(N) 算法升级为自动覆盖最旧记忆的 O(1) 算法，通过临时列表读写存档完全向后兼容，上限降低至合理的 256。 (`d91a7e7`)
- 规范 `RoundMemoryManager` 字段命名。 (`b211d8a`)
- 增强 `RoundMemoryManager` 健壮性：存档外访问 Instance 时通过 GC 销毁旧实例并返回 null。 (`5cf015a`)

## [1.1.0] - 2026-03-22

### Added
- 优化记忆编辑窗口：扩大窗口尺寸以改善轮次记忆（通常为多行）的查看和编辑体验，为记忆内容窗口增加滚动条。 (`cd27e51`)
- 新增对 RimChat 的轮次记忆捕获支持（软依赖），可捕获 RPG 对话和外交对话内容。 (`a1d1b47`)

### Fixed
- 修复总结记忆时偶现"非法字符"报错的问题，改为显式使用更宽容的转码方式。 (`b744771`)
- 修复对话过于频繁时和预览界面下轮次记忆去重缓存污染的问题：将基于 tick 的缓存重置改为基于 RimTalk 逻辑监听，通过 Patch 在构建 prompt 和渲染预览时重置缓存。 (`9180d7a`)

### Changed
- 记忆总结方法 `InjectMemoriesWithDetails` 可选层级参数拓展为两个，优化内部判断代码。 (`c748a40`)
- 轮次记忆去重逻辑转移至 `ABMCollector`。 (`f08c624`)
- 优化轮次记忆捕获管线架构：在 Patch 中将 RimTalk 相关数据处理为原版数据再传给 `RoundMemoryManager`，由 Manager 全权负责构建和插入，优化文本格式化和清洗性能。 (`ea84173`)
- 优化轮次记忆捕获/创建模块代码：进一步与 RimTalk 解耦，硬依赖集中至 Patch，核心逻辑内聚至核心类。 (`40fdf5f`)

## [1.0.0] - 2026-03-20

接手项目，基于前作代码开始后续维护与迭代。

[1.18.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.17.0...v1.18.0
[1.17.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.16.2...v1.17.0
[1.16.2]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.16.1...v1.16.2
[1.16.1]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.16.0...v1.16.1
[1.16.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.15.1...v1.16.0
[1.15.1]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.15.0...v1.15.1
[1.15.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.14.1...v1.15.0
[1.14.1]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.14.0...v1.14.1
[1.14.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.13.0...v1.14.0
[1.13.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.12.0...v1.13.0
[1.12.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.11.0...v1.12.0
[1.11.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.10.0...v1.11.0
[1.10.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.9.0...v1.10.0
[1.9.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.8.0...v1.9.0
[1.8.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.7.0...v1.8.0
[1.7.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.6.0...v1.7.0
[1.6.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.5.0...v1.6.0
[1.5.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.4.0...v1.5.0
[1.4.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.3.0...v1.4.0
[1.3.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.2.0...v1.3.0
[1.2.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.1.0...v1.2.0
[1.1.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/compare/v1.0.0...v1.1.0
[1.0.0]: https://github.com/mantuoluo911/RimTalk-ExpandMemory/releases/tag/v1.0.0
