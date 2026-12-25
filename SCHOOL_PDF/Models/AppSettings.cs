using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace SchoolPdf.Models;

/// <summary>应用设置（JSON 属性名对齐 Ink-Canvas-Artistry Settings.cs，序列化到用户数据目录 Settings.json）。</summary>
public class AppSettings
{
    /// <summary>是否显示画笔光标（仅批注 Ink 模式强制钢笔光标；抄 ICA isShowCursor）。</summary>
    [JsonPropertyName("isShowCursor")]
    public bool IsShowCursor { get; set; } = false;

    /// <summary>墨迹平滑：通过贝塞尔曲线美化墨迹（FitToCurve）。</summary>
    [JsonPropertyName("isFitToCurve")]
    public bool IsFitToCurve { get; set; } = true;

    /// <summary>墨迹纠正（InkToShape，抄 ICA Settings.InkToShape）；全局开关，PDF 墨迹栏与画板墨迹面板共享。默认关闭（抬笔纠正）。</summary>
    [JsonPropertyName("isInkToShapeEnabled")]
    public bool IsInkToShapeEnabled { get; set; } = false;

    /// <summary>多指书写：true=允许多指同时在 PDF 上书写（停用第 2 指停墨抑制）；false=第 2 指停墨让位双指手势。
    /// 不入 Settings.json，随 view_state 按 PDF 存墨迹库。</summary>
    [JsonIgnore]
    public bool IsMultiFingerInkEnabled { get; set; } = false;

    /// <summary>墨迹识别相似度门槛（0~100，直接作为百分比门槛；值越大纠正越严格，默认 75）。</summary>
    [JsonPropertyName("inkToShapeSensitivity")]
    public int InkToShapeSensitivity { get; set; } = 75;

    /// <summary>停顿强制识别：书写中停顿超过设定时间即强制墨迹纠正；独立于 isInkToShapeEnabled。默认开启（停顿纠正）。</summary>
    [JsonPropertyName("isPauseInkToShapeEnabled")]
    public bool IsPauseInkToShapeEnabled { get; set; } = true;

    /// <summary>停顿强制识别相似度门槛（0~100，直接作为百分比门槛；默认 50）。</summary>
    [JsonPropertyName("pauseInkToShapeSensitivity")]
    public int PauseInkToShapeSensitivity { get; set; } = 50;

    /// <summary>停顿触发强制识别时间（ms，50~5000，默认 1000）。</summary>
    [JsonPropertyName("pauseInkToShapeDelayMs")]
    public int PauseInkToShapeDelayMs { get; set; } = 1000;

    /// <summary>停顿容错值（px，0~100）：停顿期间位移 ≤ 该值不重置计时；默认 5。</summary>
    [JsonPropertyName("pauseInkToShapeTolerancePx")]
    public int PauseInkToShapeTolerancePx { get; set; } = 5;

    /// <summary>墨迹类型记忆：0=硬笔（关压感），1=软笔（开压感），2=荧光笔（上次启用的页签）。
    /// 不入 Settings.json，随 view_state 按 PDF 存墨迹库。</summary>
    [JsonIgnore]
    public int InkType { get; set; } = 0;

    /// <summary>画笔共用记忆色索引（硬笔/软笔共用，0~8 画笔色；默认 1=红）。不入 Settings.json，随 view_state 按 PDF 存墨迹库。</summary>
    [JsonIgnore]
    public int PenColor { get; set; } = 1;

    /// <summary>画笔共用记忆粗细（硬笔/软笔共用，1~30，默认 5）。不入 Settings.json，随 view_state 按 PDF 存墨迹库。</summary>
    [JsonIgnore]
    public double PenWidth { get; set; } = 5;

    /// <summary>荧光笔记忆色索引：101~106（默认 103=黄）。不入 Settings.json，随 view_state 按 PDF 存墨迹库。</summary>
    [JsonIgnore]
    public int HighlighterColor { get; set; } = 103;

    /// <summary>荧光笔记忆粗细（1~30，默认 5）。不入 Settings.json，随 view_state 按 PDF 存墨迹库。</summary>
    [JsonIgnore]
    public double HighlighterWidth { get; set; } = 5;

    /// <summary>橡皮粗细滑块值（1~30，实际擦除直径 = 15 + 3.5 × 值 → 18.5~120）。不入 Settings.json，随 view_state 按 PDF 存墨迹库。</summary>
    [JsonIgnore]
    public int EraserSizeSetting { get; set; } = 10;

    /// <summary>橡皮模式记忆：false=面积擦，true=墨迹擦（PDF 橡皮菜单与画板橡皮菜单共享）。不入 Settings.json，随 view_state 按 PDF 存墨迹库。</summary>
    [JsonIgnore]
    public bool EraserModeByStrokeSetting { get; set; } = false;

    /// <summary>笔速橡皮（仿 Inkeys）：擦除直径随移动速度变化（慢小快大），默认关。</summary>
    [JsonPropertyName("speedEraserEnabled")]
    public bool SpeedEraserEnabled { get; set; }

    /// <summary>清空墨迹后自动切换模式（PDF 橡皮菜单滑动清空）：0=保持在橡皮，1=切换到鼠标，2=切换到墨迹，3=切换到选择。默认 2=墨迹。</summary>
    [JsonPropertyName("clearInkAutoSwitchMode")]
    public int ClearInkAutoSwitchMode { get; set; } = 2;

    /// <summary>画板橡皮菜单滑动清空后自动切换模式，取值同上；默认 2=墨迹（与画板清屏前先回画笔的既有行为一致）。与 PDF 侧不互通。</summary>
    [JsonPropertyName("boardClearInkAutoSwitchMode")]
    public int BoardClearInkAutoSwitchMode { get; set; } = 2;

    /// <summary>手掌擦除：书写模式下大面积接触（手掌）触发面积擦（仅 EraseByPoint，尺寸=触点宽×k）。PDF 与画板共享。默认启用。</summary>
    [JsonPropertyName("isPalmEraseEnabled")]
    public bool IsPalmEraseEnabled { get; set; } = true;

    /// <summary>笔尖模式：手掌擦除开启时生效——改用笔尖档接触面积阈值（关=手指档）。手掌擦除关闭时 UI 禁用。</summary>
    [JsonPropertyName("isNibModeEnabled")]
    public bool IsNibModeEnabled { get; set; } = false;

    /// <summary>笔尖模式接触面积阈值（ICA nibModeBoundsWidth 默认 10）。</summary>
    [JsonPropertyName("nibModeBoundsWidth")]
    public int NibModeBoundsWidth { get; set; } = 10;

    /// <summary>手指档接触面积阈值（ICA fingerModeBoundsWidth 默认 30）。</summary>
    [JsonPropertyName("fingerModeBoundsWidth")]
    public int FingerModeBoundsWidth { get; set; } = 30;

    /// <summary>是否显示浮动工具栏文字注释（抄 ICA isEnableDisPlayFloatBarText）。</summary>
    [JsonPropertyName("isEnableDisPlayFloatBarText")]
    public bool IsEnableDisPlayFloatBarText { get; set; }

    /// <summary>0.1.27 一次性迁移标记（历史字段，保留兼容）。</summary>
    [JsonPropertyName("floatBarTextMigrated")]
    public bool FloatBarTextMigrated { get; set; }

    /// <summary>0.1.28 一次性还原标记：按演示稿把浮动栏还原成无文字的纯图标栏（只做一次）。</summary>
    [JsonPropertyName("floatBarTextRestored")]
    public bool FloatBarTextRestored { get; set; }

    /// <summary>批注笔锋：0=点集笔锋，1=速率笔锋，2=关闭笔锋，3=时间笔锋（新装机默认时间笔锋；下拉框第一位的显示映射见 SettingsView.PenStyleMap）。</summary>
    [JsonPropertyName("inkStyle")]
    public int InkStyle { get; set; } = 3;

    /// <summary>时间笔锋墨迹点长满时间（ms，10~1000）：数字越大笔锋越明显；仅时间笔锋模式生效。</summary>
    [JsonPropertyName("timePenGrowMs")]
    public int TimePenGrowMs { get; set; } = 50;

    /// <summary>荧光笔启用压力感应：开启后荧光笔笔画粗细跟随压力大小动态变化（默认关闭 = 等粗）。</summary>
    [JsonPropertyName("highlighterPressureEnabled")]
    public bool HighlighterPressureEnabled { get; set; } = false;

    /// <summary>启用中国传统毛笔墨迹样式：开启后硬笔/软笔墨迹点变为斜向椭圆形（类似传统毛笔起笔收笔）；默认开启。</summary>
    [JsonPropertyName("brushInkStyleEnabled")]
    public bool BrushInkStyleEnabled { get; set; } = true;

    /// <summary>荧光笔启用荧光笔墨迹样式：开启后荧光笔墨迹点变为长方形（类似真实荧光笔）；默认开启。</summary>
    [JsonPropertyName("highlighterInkStyleEnabled")]
    public bool HighlighterInkStyleEnabled { get; set; } = true;

    /// <summary>批注画笔粗细（1~30）。</summary>
    [JsonPropertyName("inkWidth")]
    public double InkWidth { get; set; } = 3;

    /// <summary>批注颜色索引：0~8 画笔色，101~106 荧光笔色（默认 1=红）。</summary>
    [JsonPropertyName("inkColor")]
    public int InkColor { get; set; } = 1;

    /// <summary>自定义画笔色（调色盘自定义格，形如 "#RRGGBB"；索引 11 使用）。</summary>
    [JsonPropertyName("penCustomColor")]
    public string PenCustomColor { get; set; } = "#7C3AED";

    /// <summary>荧光笔不透明度（20~240，对应 alpha；荧光笔页签专属记忆）。不入 Settings.json，随 view_state 按 PDF 存墨迹库。</summary>
    [JsonIgnore]
    public int InkAlpha { get; set; } = 120;

    /// <summary>调色盘主题：true=亮系，false=暗系（默认暗系）。不入 Settings.json，随 view_state 按 PDF 存墨迹库。</summary>
    [JsonIgnore]
    public bool UseLightThemeColor { get; set; } = false;

    /// <summary>颜色主题：0=浅色，1=深色，2=跟随系统（抄 ICA Settings.Appearance.Theme；默认跟随系统）。</summary>
    [JsonPropertyName("theme")]
    public int Theme { get; set; } = 2;

    /// <summary>保留双曲线渐近线（PDF 与画板通用）：0=是（保留）、1=否（画完即移除）、2=每次询问。</summary>
    [JsonPropertyName("hyperbolaAsymptoteOption")]
    public int HyperbolaAsymptoteOption { get; set; } = 2;   // 默认每次询问（对齐画板旧默认 Ask）

    /// <summary>应用强调色（hex，如 #005FB0；作用于 iNKORE 控件选中态/开关/滑块）。</summary>
    [JsonPropertyName("accentColor")]
    public string AccentColor { get; set; } = "#005FB0";

    /// <summary>PDF 墨迹栏缩放（0.4~2.0，设置页滑杆 40%~200%，应用到 ViewboxFloatingBarScaleTransform）。</summary>
    [JsonPropertyName("viewboxFloatingBarScale")]
    public double FloatingBarScale { get; set; } = 1.0;

    /// <summary>PDF 墨迹栏底部边距（px，默认 16 与原 XAML 硬编码一致）。</summary>
    [JsonPropertyName("viewboxFloatingBarBottomMargin")]
    public double FloatingBarBottomMargin { get; set; } = 16;

    /// <summary>PDF 墨迹栏右侧边距（px，默认 16 与原 XAML 硬编码一致）。</summary>
    [JsonPropertyName("viewboxFloatingBarRightMargin")]
    public double FloatingBarRightMargin { get; set; } = 16;

    /// <summary>PDF 墨迹栏外形：0=STP（默认），1=ICCCE（胶囊圆角、随主题色统一调色、始终水平居中）。</summary>
    [JsonPropertyName("floatingBarStyle")]
    public int FloatingBarStyle { get; set; } = 0;

    /// <summary>PDF 墨迹栏显示背景色（抄 ICA isColorfulViewboxFloatingBar，渐变画刷）。</summary>
    [JsonPropertyName("isColorfulViewboxFloatingBar")]
    public bool IsColorfulViewboxFloatingBar { get; set; } = false;

    /// <summary>PDF 墨迹栏背景透明度（0~1，默认 0.75 与原视觉一致；仅非彩色模式生效）。</summary>
    [JsonPropertyName("viewboxFloatingBarOpacity")]
    public double FloatingBarOpacity { get; set; } = 1.0;

    /// <summary>黑板墨迹栏透明度（0~1，默认 0.75 与原视觉一致，作用于三条 BoardBar 整体）。</summary>
    [JsonPropertyName("viewboxBlackboardOpacity")]
    public double BlackboardBarOpacity { get; set; } = 0.75;

    /// <summary>黑板墨迹栏缩放（0.5~1.5，应用到画板三组 ViewboxBlackboard*ScaleTransform）。</summary>
    [JsonPropertyName("viewboxBlackboardScale")]
    public double BlackboardBarScale { get; set; } = 1.0;

    /// <summary>黑板墨迹栏底部边距（px，默认 5）。</summary>
    [JsonPropertyName("viewboxBlackboardBottomMargin")]
    public double BlackboardBarBottomMargin { get; set; } = 5;

    // ══ 默认选项（PDF 阅读页面；打开文档无该文档记忆时套用）══

    /// <summary>默认笔模式：0=硬笔，1=软笔，2=荧光笔（默认 0=硬笔）。</summary>
    [JsonPropertyName("defaultPdfPenMode")]
    public int DefaultPdfPenMode { get; set; } = 0;

    /// <summary>默认笔粗细（硬笔/软笔，1~30，默认 5）。</summary>
    [JsonPropertyName("defaultPdfPenWidth")]
    public double DefaultPdfPenWidth { get; set; } = 5;

    /// <summary>默认荧光笔粗细（1~30，默认 5）。</summary>
    [JsonPropertyName("defaultPdfHighlighterWidth")]
    public double DefaultPdfHighlighterWidth { get; set; } = 5;

    /// <summary>默认荧光笔不透明度（20~240，对应 alpha；默认 120）。</summary>
    [JsonPropertyName("defaultPdfHighlighterAlpha")]
    public int DefaultPdfHighlighterAlpha { get; set; } = 120;

    /// <summary>默认画笔颜色索引（0~8，除黑白外按调色盘主题取色；默认 1=红）。</summary>
    [JsonPropertyName("defaultPdfPenColor")]
    public int DefaultPdfPenColor { get; set; } = 1;

    /// <summary>默认调色盘主题：true=亮系（下拉框「浅色」档），false=暗系（「深色」档）；默认暗系。</summary>
    [JsonPropertyName("defaultPdfColorLightTheme")]
    public bool DefaultPdfColorLightTheme { get; set; } = false;

    /// <summary>默认荧光笔颜色索引（101~106，默认 103=黄）。</summary>
    [JsonPropertyName("defaultPdfHighlighterColor")]
    public int DefaultPdfHighlighterColor { get; set; } = 103;

    /// <summary>默认多指书写（默认关闭）。</summary>
    [JsonPropertyName("defaultPdfMultiFinger")]
    public bool DefaultPdfMultiFinger { get; set; } = false;

    /// <summary>默认固定图形菜单（图形菜单置顶，默认关闭）。</summary>
    [JsonPropertyName("defaultPdfShapePinned")]
    public bool DefaultPdfShapePinned { get; set; } = false;

    /// <summary>默认展开缩略图（默认关闭）。</summary>
    [JsonPropertyName("defaultPdfThumbnailOpen")]
    public bool DefaultPdfThumbnailOpen { get; set; } = false;

    /// <summary>PDF 默认橡皮模式：0=面积擦，1=墨迹擦（默认 0=面积擦）。与画板橡皮默认值完全独立。</summary>
    [JsonPropertyName("defaultPdfEraserMode")]
    public int DefaultPdfEraserMode { get; set; } = 0;

    /// <summary>PDF 默认橡皮粗细滑块值（1~30，实际直径 = 15 + 3.5 × 值；默认 10）。与画板橡皮默认值完全独立。</summary>
    [JsonPropertyName("defaultPdfEraserSize")]
    public int DefaultPdfEraserSize { get; set; } = 10;

    /// <summary>PDF 橡皮大小档位（照 ICC-CE：0 很小 ~ 4 很大；默认 2 中）。</summary>
    [JsonPropertyName("defaultPdfEraserPreset")]
    public int DefaultPdfEraserPreset { get; set; } = 2;

    /// <summary>PDF 橡皮形状（照 ICC-CE：0 圆形，1 黑板擦；默认黑板擦）。</summary>
    [JsonPropertyName("defaultPdfEraserShape")]
    public int DefaultPdfEraserShape { get; set; } = 1;

    /// <summary>激光笔实心直径（DIP，默认 5 = Inkeys 基准）。</summary>
    [JsonPropertyName("defaultPdfLaserWidth")]
    public double DefaultPdfLaserWidth { get; set; } = 5;

    /// <summary>激光笔颜色索引（0 黑 / 1 白 / 2 红 / 3 黄 / 4 绿 / 5 蓝 / 6 粉 / 7 青 / 8 橙）。</summary>
    [JsonPropertyName("defaultPdfLaserColor")]
    public int DefaultPdfLaserColor { get; set; } = 2;

    // ══ 数据存储 ══

    /// <summary>自动保存墨迹书写数据（侧车存储到 Data\Ink，不修改原 PDF）。关闭=完全停用（不读不写）。</summary>
    [JsonPropertyName("isAutoSaveInk")]
    public bool IsAutoSaveInk { get; set; } = true;

    /// <summary>启动时自动删除超过指定天数的墨迹书写数据。</summary>
    [JsonPropertyName("isAutoCleanInk")]
    public bool IsAutoCleanInk { get; set; } = false;

    /// <summary>自动删除墨迹书写数据的保留天数（1~3650，默认 30）。</summary>
    [JsonPropertyName("autoCleanInkDays")]
    public int AutoCleanInkDays { get; set; } = 30;

    /// <summary>DDB 误迹自动查杀：每笔提交后自动移除极小误触墨点（删除走擦除历史，可撤销）。
    /// 关闭后仅保留墨迹栏“更多”里的手动查杀按钮。</summary>
    [JsonPropertyName("isAutoDdbClean")]
    public bool IsAutoDdbClean { get; set; } = true;

    // ══ PPT 设置（独立于 PDF / 视频）══

    /// <summary>PPT 放映时显示底部翻页栏（上一页 / 页码 / 下一页）。</summary>
    [JsonPropertyName("pptShowBottomNavBar")]
    public bool PptShowBottomNavBar { get; set; } = true;

    /// <summary>打开 PPT 后若当前未选择工具，自动切换到画笔，便于直接批注。</summary>
    [JsonPropertyName("pptAutoPen")]
    public bool PptAutoPen { get; set; } = true;

    // ══ 视频设置（独立于 PDF / PPT）══

    /// <summary>打开视频后自动开始播放。</summary>
    [JsonPropertyName("videoAutoPlay")]
    public bool VideoAutoPlay { get; set; } = true;

    /// <summary>视频默认音量（0~100，默认 80）。</summary>
    [JsonPropertyName("videoDefaultVolume")]
    public int VideoDefaultVolume { get; set; } = 80;

    /// <summary>打开视频后若当前未选择工具，自动切换到画笔，便于播放中直接批注。</summary>
    [JsonPropertyName("videoAutoPen")]
    public bool VideoAutoPen { get; set; } = true;

    // ══ 应用更新 ══

    /// <summary>启用自动检查更新：启动时自动检查并下载更新，退出应用时自动安装更新。</summary>
    [JsonPropertyName("isAutoCheckUpdate")]
    public bool IsAutoCheckUpdate { get; set; } = true;

    /// <summary>更新通道：0=稳定通道（仅正式 Release），1=测试通道（含 Pre-release）。</summary>
    [JsonPropertyName("updateChannel")]
    public int UpdateChannel { get; set; } = 0;

    /// <summary>更新代理 URL 前缀（拼在 GitHub 请求地址前），默认 gh-proxy.org，留空为裸连 GitHub。</summary>
    [JsonPropertyName("updateProxy")]
    public string UpdateProxy { get; set; } = "https://gh-proxy.org/";

    /// <summary>上次检查更新时间（展示用，yyyy/M/d HH:mm:ss）。</summary>
    [JsonPropertyName("lastUpdateCheckTime")]
    public string LastUpdateCheckTime { get; set; } = "";

    /// <summary>已下载待安装的更新版本（空=无待安装更新；版本 ≤ 当前版本时启动自清理）。</summary>
    [JsonPropertyName("downloadedUpdateVersion")]
    public string DownloadedUpdateVersion { get; set; } = "";

    /// <summary>已展示过更新日志弹窗的版本（空=从未展示；与当前版本不同且存在对应 Release 时首启弹窗）。</summary>
    [JsonPropertyName("shownChangelogVersion")]
    public string ShownChangelogVersion { get; set; } = "";

    // ══ 墨迹导出清晰度 ══

    /// <summary>保存批注时墨迹栅格图的最大放大倍率（1~4，默认 4）：越大越清晰，内存与 PDF 体积同步增长；
    /// 实际生效值还要受单页像素上限（约 4096×4096）裁剪，超大页面达不到设定倍率。</summary>
    [JsonPropertyName("inkExportQualityScale")]
    public double InkExportQualityScale { get; set; } = 4.0;

    // ══ 画板（原 exe 根目录独立 Settings.json 的 ICA 遗留节）══

    /// <summary>画板设置（2026-11 并入主设置；与 PDF 侧字段互不共享——笔色/粗细等各自独立记忆）。</summary>
    [JsonPropertyName("board")]
    public SchoolPdf.Board.Settings Board { get; set; } = new();

    // ══ 各界面覆盖通用设置 ══

    /// <summary>PDF 阅读/批注界面的专属覆盖（未勾选覆盖的项目跟随通用设置）。</summary>
    [JsonPropertyName("pdfOverride")]
    public ModeOverrideSettings PdfOverride { get; set; } = new();

    /// <summary>PPT 放映/批注界面的专属覆盖。</summary>
    [JsonPropertyName("pptOverride")]
    public ModeOverrideSettings PptOverride { get; set; } = new();

    /// <summary>视频播放/批注界面的专属覆盖。</summary>
    [JsonPropertyName("videoOverride")]
    public ModeOverrideSettings VideoOverride { get; set; } = new();

    /// <summary>Word 文档阅读/批注界面的专属覆盖。</summary>
    [JsonPropertyName("wordOverride")]
    public ModeOverrideSettings WordOverride { get; set; } = new();

    /// <summary>按界面键（pdf/ppt/video/word）取覆盖配置；无对应界面时返回 null（走通用设置）。</summary>
    public ModeOverrideSettings? GetOverride(string? mode) => mode switch
    {
        "pdf" => PdfOverride,
        "ppt" => PptOverride,
        "video" => VideoOverride,
        "word" => WordOverride,
        _ => null
    };

    public bool EffectiveShowCursor(string? mode) => GetOverride(mode) is { OverrideShowCursor: true } o ? o.ShowCursor : IsShowCursor;
    public bool EffectiveFitToCurve(string? mode) => GetOverride(mode) is { OverrideFitToCurve: true } o ? o.FitToCurve : IsFitToCurve;
    public int EffectiveInkStyle(string? mode) => GetOverride(mode) is { OverrideInkStyle: true } o ? Math.Clamp(o.InkStyle, 0, 3) : Math.Clamp(InkStyle, 0, 3);
    public bool EffectiveInkToShapeEnabled(string? mode) => GetOverride(mode) is { OverrideInkToShapeEnabled: true } o ? o.InkToShapeEnabled : IsInkToShapeEnabled;
    public bool EffectivePauseInkToShapeEnabled(string? mode) => GetOverride(mode) is { OverridePauseInkToShapeEnabled: true } o ? o.PauseInkToShapeEnabled : IsPauseInkToShapeEnabled;
    public bool EffectiveHighlighterPressureEnabled(string? mode) => GetOverride(mode) is { OverrideHighlighterPressureEnabled: true } o ? o.HighlighterPressureEnabled : HighlighterPressureEnabled;
    public bool EffectiveBrushInkStyleEnabled(string? mode) => GetOverride(mode) is { OverrideBrushInkStyleEnabled: true } o ? o.BrushInkStyleEnabled : BrushInkStyleEnabled;
    public bool EffectiveHighlighterInkStyleEnabled(string? mode) => GetOverride(mode) is { OverrideHighlighterInkStyleEnabled: true } o ? o.HighlighterInkStyleEnabled : HighlighterInkStyleEnabled;
    public bool EffectiveAutoDdbClean(string? mode) => GetOverride(mode) is { OverrideAutoDdbClean: true } o ? o.AutoDdbClean : IsAutoDdbClean;
    public bool EffectiveAutoSaveInk(string? mode) => GetOverride(mode) is { OverrideAutoSaveInk: true } o ? o.AutoSaveInk : IsAutoSaveInk;
}

/// <summary>单个界面（PDF / PPT / 视频 / Word）对通用墨迹设置的覆盖项。
/// 每个设置都有独立的「是否覆盖」布尔：只有勾选覆盖时才采用这里保存的值，否则实时跟随通用设置。</summary>
public sealed class ModeOverrideSettings : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        return true;
    }

    private bool _overrideAutoSaveInk;
    private bool _autoSaveInk = true;
    public bool OverrideAutoSaveInk { get => _overrideAutoSaveInk; set => SetField(ref _overrideAutoSaveInk, value); }
    public bool AutoSaveInk { get => _autoSaveInk; set => SetField(ref _autoSaveInk, value); }

    private bool _overrideShowCursor;
    private bool _showCursor;
    public bool OverrideShowCursor { get => _overrideShowCursor; set => SetField(ref _overrideShowCursor, value); }
    public bool ShowCursor { get => _showCursor; set => SetField(ref _showCursor, value); }

    private bool _overrideFitToCurve;
    private bool _fitToCurve = true;
    public bool OverrideFitToCurve { get => _overrideFitToCurve; set => SetField(ref _overrideFitToCurve, value); }
    public bool FitToCurve { get => _fitToCurve; set => SetField(ref _fitToCurve, value); }

    private bool _overrideInkStyle;
    private int _inkStyle = 3;
    public bool OverrideInkStyle { get => _overrideInkStyle; set => SetField(ref _overrideInkStyle, value); }
    public int InkStyle
    {
        get => _inkStyle;
        set { if (SetField(ref _inkStyle, Math.Clamp(value, 0, 3))) PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InkStyleIndex))); }
    }
    /// <summary>笔锋下拉索引（0=时间笔锋(3)、1=点集笔锋(0)、2=速率笔锋(1)、3=关闭笔锋(2)），与通用设置下拉一致。</summary>
    [JsonIgnore]
    public int InkStyleIndex
    {
        get => _inkStyle switch { 3 => 0, 0 => 1, 1 => 2, 2 => 3, _ => 0 };
        set => InkStyle = value switch { 0 => 3, 1 => 0, 2 => 1, 3 => 2, _ => 3 };
    }

    private bool _overrideInkToShapeEnabled;
    private bool _inkToShapeEnabled;
    public bool OverrideInkToShapeEnabled { get => _overrideInkToShapeEnabled; set => SetField(ref _overrideInkToShapeEnabled, value); }
    public bool InkToShapeEnabled { get => _inkToShapeEnabled; set => SetField(ref _inkToShapeEnabled, value); }

    private bool _overridePauseInkToShapeEnabled;
    private bool _pauseInkToShapeEnabled = true;
    public bool OverridePauseInkToShapeEnabled { get => _overridePauseInkToShapeEnabled; set => SetField(ref _overridePauseInkToShapeEnabled, value); }
    public bool PauseInkToShapeEnabled { get => _pauseInkToShapeEnabled; set => SetField(ref _pauseInkToShapeEnabled, value); }

    private bool _overrideHighlighterPressureEnabled;
    private bool _highlighterPressureEnabled;
    public bool OverrideHighlighterPressureEnabled { get => _overrideHighlighterPressureEnabled; set => SetField(ref _overrideHighlighterPressureEnabled, value); }
    public bool HighlighterPressureEnabled { get => _highlighterPressureEnabled; set => SetField(ref _highlighterPressureEnabled, value); }

    private bool _overrideBrushInkStyleEnabled;
    private bool _brushInkStyleEnabled = true;
    public bool OverrideBrushInkStyleEnabled { get => _overrideBrushInkStyleEnabled; set => SetField(ref _overrideBrushInkStyleEnabled, value); }
    public bool BrushInkStyleEnabled { get => _brushInkStyleEnabled; set => SetField(ref _brushInkStyleEnabled, value); }

    private bool _overrideHighlighterInkStyleEnabled;
    private bool _highlighterInkStyleEnabled = true;
    public bool OverrideHighlighterInkStyleEnabled { get => _overrideHighlighterInkStyleEnabled; set => SetField(ref _overrideHighlighterInkStyleEnabled, value); }
    public bool HighlighterInkStyleEnabled { get => _highlighterInkStyleEnabled; set => SetField(ref _highlighterInkStyleEnabled, value); }

    private bool _overrideAutoDdbClean;
    private bool _autoDdbClean = true;
    public bool OverrideAutoDdbClean { get => _overrideAutoDdbClean; set => SetField(ref _overrideAutoDdbClean, value); }
    public bool AutoDdbClean { get => _autoDdbClean; set => SetField(ref _autoDdbClean, value); }

    /// <summary>勾选「覆盖」时把当前通用设置的值拷进本覆盖项，避免首次启用时行为跳变。</summary>
    public void CopyFromGeneral(AppSettings general, string property)
    {
        switch (property)
        {
            case nameof(AutoSaveInk): AutoSaveInk = general.IsAutoSaveInk; break;
            case nameof(ShowCursor): ShowCursor = general.IsShowCursor; break;
            case nameof(FitToCurve): FitToCurve = general.IsFitToCurve; break;
            case nameof(InkStyle): InkStyle = general.InkStyle; break;
            case nameof(InkToShapeEnabled): InkToShapeEnabled = general.IsInkToShapeEnabled; break;
            case nameof(PauseInkToShapeEnabled): PauseInkToShapeEnabled = general.IsPauseInkToShapeEnabled; break;
            case nameof(HighlighterPressureEnabled): HighlighterPressureEnabled = general.HighlighterPressureEnabled; break;
            case nameof(BrushInkStyleEnabled): BrushInkStyleEnabled = general.BrushInkStyleEnabled; break;
            case nameof(HighlighterInkStyleEnabled): HighlighterInkStyleEnabled = general.HighlighterInkStyleEnabled; break;
            case nameof(AutoDdbClean): AutoDdbClean = general.IsAutoDdbClean; break;
        }
    }
}
