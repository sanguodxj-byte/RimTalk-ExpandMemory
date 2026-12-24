# LegacyInjection

集中现有角色记忆注入管线及历史实现。本次只调整代码归属，保持命名空间、模板变量名、配置键和既有筛选行为。

- 主干：MemoryVariableProvider → UnifiedMemoryInjector → ABMCollector / ELSCollector → DynamicMemoryInjection → MemoryFormatter。
- 场景分析：SceneAnalyzer。
- 旧版查询：LegacyMemoryRetrieval、MemoryQuery，从 FourLayerMemoryComp 和 MemoryEntry 中抽出；通过组件公开的记忆列表访问仓库。
- 预览：LegacyMemoryInjectionPreview 负责记忆选择与文本生成；原窗口继续处理交互和显示。
- 预设集成：RimTalkAPIIntegration 保持完整，变量注册、默认模板、预设检测和条目生命周期统一保留在 Source/API/RimTalkAPIIntegration.cs。
- 历史实现：AdvancedScoringSystem、SemanticScoringSystem、PromptCache、停用的 EmbeddingService，以及空的 InMemoryVectorStore 占位文件；迁移不启用这些功能。

外部边界：

- Source/Patches 下的补丁保留原路径和内容。
- FourLayerMemoryComp、MemoryEntry、轮次记忆及采集/维护模块继续负责记忆数据与生命周期。
- 共享工具保留原位置：Source/Memory/PromptNormalizer.cs 和 Source/CommonKnowledge/SuperKeywordEngine.cs；旧注入实现继续引用这些工具。
- 常识 Provider、常识库与现行 VectorService 保留原位置。
- 设置字段、序列化键、设置 UI 及 PromptCache 的存档持有者保留原位置。

注意：旧静态查询与评分入口现在位于 LegacyMemoryRetrieval，不再位于 FourLayerMemoryComp / MemoryEntry；MemoryQuery 的完整类型名保持不变。
