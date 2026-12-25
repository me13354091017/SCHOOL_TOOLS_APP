# SCHOOL_TOOLS

> 面向课堂的 Windows 教学批注工具：把 PDF 批注、PPT 放映批注、视频播放/截图批注与 Word 文档批注整合在同一个应用里。

![Platform](https://img.shields.io/badge/platform-Windows%2010%2B-0078D4)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![Version](https://img.shields.io/badge/version-v1.0.1--beta.1-2ea44f)
![License](https://img.shields.io/badge/license-GPL--3.0-blue)

SCHOOL_TOOLS 是基于 [SCHOOL_TOOLS_PDF](https://github.com/me13354091017/SCHOOL_TOOLS_PDF) 课堂应用拆分出的独立仓库，应用名称、安装器、数据目录与更新源统一为 `SCHOOL_TOOLS`；应用内更新检查、反馈与项目主页链接均指向新仓库 `SCHOOL_TOOLS_APP`。首个测试版为 `1.0.0-beta.1`，当前测试版为 `1.0.1-beta.1`。

- 应用内设置分为 **通用设置 / PDF 设置 / PPT 设置 / 视频设置 / Word 文档设置** 五个顶级分类，每个分类下再分子栏目；PDF / PPT / 视频 / Word 可通过「覆盖通用设置」单独覆盖光标、平滑、笔锋、墨迹纠正、荧光笔压力、毛笔样式、自动保存等通用项。
- 各文件类型在对应设置页提供「设为默认打开方式」：PDF（含 .uink）、PPT、视频、Word 文档。
- 不再包含 ClassIsland 联动设置与测试功能设置；PPT 放映与视频播放/截图批注转为正式功能，主界面和文件菜单默认显示入口。
- 应用图标为蓝色描边圆角长方形，中间是蓝色字母 `ST`。

## 功能一览

### PDF 与白板

- 打开本地 PDF，按原比例渲染，支持自由缩放、缩略图跳页与连续翻页
- 硬笔、软笔、荧光笔、激光笔，多指书写、手掌抑制、笔锋样式与完整撤销/重做
- 批注按页持久化并保存回原 PDF，支持另存为 PDF、Word（每页图片）与 `.uink`
- 窗口化板中板、右侧白板页预览、窗口缩放拖动与黑板全屏
- OCR 识别、可搜索 PDF、Word / Excel / PPT / HTML / Markdown / EPUB 导出
- 打印预览与打印设置（页码范围、份数、方向、彩色/黑白、200/300 DPI）
- UInk 1.1 完整级读写与 Inkeys 附加级兼容

### PPT 放映与批注（正式功能）

- 打开 `.pptx / .pptm / .ppsx / .ppsm` 逐页放映，支持对象动画、内嵌视频播放与幻灯片切换动画（淡入淡出、推移、擦除、覆盖、缩放等）
- 直接在幻灯片上使用画笔、橡皮、形状、选择等工具批注，每页批注独立保存到原 PPT 同目录同名 `.uink` 侧车（与 PDF 侧车方式一致，支持自动恢复与页码记忆）
- 触摸屏鼠标模式下支持单击左右区域或左右滑动翻页；非鼠标工具下禁用触摸翻页并可直接手指/触控笔书写
- 顶部全屏按钮 / `F5` 进入全屏放映，`Esc` 退出；上一页 / 下一页按钮固定在屏幕左下角 / 右下角，居中页码可点击打开 PPT 预览
- PPT 模式浮动批注栏固定在屏幕底部居中；全屏时在浮动栏显示“退出全屏”按钮（仅 PPT 模式）
- 独立「PPT 设置」：PPT 放映与批注、覆盖通用设置、默认打开方式三栏

### 视频播放与截图批注（正式功能）

- 打开本地视频播放，播放中可直接实时批注
- 点击截取按钮冻结当前画面并用浮动栏批注，支持多张截图切换与保存带批注 PNG
- 顶部保留播放/暂停、进度拖动、音量控制与截图/批注切换
- 独立「视频设置」：默认音量、打开视频后自动播放、打开视频后自动启用画笔、截图批注说明、覆盖通用设置、默认打开方式

### Word 文档阅读与批注

- 主页「打开 Word」或文件菜单选择 `.docx / .doc`；`.docx` 使用内置排版引擎无需 Office，`.doc` 需本机安装 Microsoft Word
- 与 PDF 阅读类似，批注、形状与页码保存在原 Word 文档旁的 `.uink` 侧车（如 `试卷.docx.uink`），不改写原 Word 文档
- 可另存为 PDF；独立「Word 文档设置」：Word 文档与批注、覆盖通用设置、默认打开方式

### 设置与外观

- 设置导航：通用设置（应用主题 / 墨迹书写 / 墨迹纠正 / 手掌擦除 / 画板书写 / 数据存储 / 应用更新 / 关于应用）、PDF 设置（PDF 阅读 / 覆盖通用设置 / 默认打开方式）、PPT 设置、视频设置、Word 文档设置
- 删除联动设置与测试功能页；各界面可覆盖通用设置
- 深浅主题、主题色自定义、浮动栏位置 / 缩放 / 边距 / 不透明度可调
- 旧版 SCHOOL_TOOLS_PDF 数据目录首次启动时自动迁移到 `%LOCALAPPDATA%\SCHOOL_TOOLS\Data`

## 安装

从 [Releases](https://github.com/me13354091017/SCHOOL_TOOLS_APP/releases) 下载 `SCHOOL_TOOLS_x64_setup.exe`。安装程序默认安装到 `%LOCALAPPDATA%\Programs\SCHOOL_TOOLS`，无需管理员权限。

## 开发与构建

需要 Windows 10 19041+ 与 .NET 10 SDK：

```powershell
dotnet build SCHOOL_PDF/SCHOOL_TOOLS.csproj -c Release
dotnet run --project SCHOOL_PDF/SCHOOL_TOOLS.csproj
```

安装包使用 Inno Setup 构建，脚本为 `SCHOOL_PDF/installer.iss`。测试版版本号为正式版 +0.0.1 并追加 `-beta.N` 后缀（正式 `1.0.0` → 测试 `1.0.1-beta.1`）；新应用首个测试版为 `1.0.0-beta.1`，本轮为 `1.0.1-beta.1`。

## 仓库结构

- [SCHOOL_PDF](SCHOOL_PDF/README.md)：应用源码（WPF / .NET 10）
- `tools/generate_app_icon.py`：应用图标生成脚本（蓝色圆角框 + ST）

## 来源与许可

本项目从 [SCHOOL_TOOLS_PDF](https://github.com/me13354091017/SCHOOL_TOOLS_PDF) 分支而来，上游派生自 [Eason-2012/InkCanvasForPDF](https://github.com/Eason-2012/InkCanvasForPDF)，保留其 GPL-3.0 许可证及原始 `LICENSE` 文件；修改和再分发请遵循 GPL-3.0。
