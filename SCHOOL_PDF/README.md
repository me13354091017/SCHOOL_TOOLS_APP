# SCHOOL_TOOLS

SCHOOL_TOOLS 是一款面向课堂讲授与教学资料批注的 Windows 应用，基于 WPF、PDFium 与 WinRT 墨迹能力构建，把 PDF 批注、PPT 放映批注、视频播放/截图批注与 Word 文档批注整合在同一工作流中。

## 功能

- PDF 阅读、墨迹批注、白板、打印、OCR 与文档转换导出
- PPT 放映、对象动画、幻灯片切换动画、内嵌视频、触摸翻页、全屏放映与逐页批注；PPT 批注保存到原文件同目录 `.uink` 侧车
- 视频播放、播放中实时批注、截图批注与 PNG 保存
- Word 文档（.docx / .doc）打开、批注与 `.uink` 侧车存储，可另存为 PDF
- `.uink` 墨迹文件读写（UInk 1.1 完整级 + Inkeys 附加级）
- 通用 / PDF / PPT / 视频 / Word 五类设置，各分类下分子栏目并支持覆盖通用设置；各文件类型可设为默认打开方式
- 已移除联动设置与测试功能设置，PPT 与视频均为正式功能

## 相关仓库

- 主仓库：[me13354091017/SCHOOL_TOOLS_APP](https://github.com/me13354091017/SCHOOL_TOOLS_APP)

## 运行

需要 Windows 10 19041 或更高版本，以及 .NET 10 SDK / Desktop Runtime。

```powershell
dotnet run --project SCHOOL_TOOLS.csproj
```

更多说明见 [仓库根目录 README](../README.md)。

## 来源与许可

本项目基于 [SCHOOL_TOOLS_PDF](https://github.com/me13354091017/SCHOOL_TOOLS_PDF) 拆分，保留上游 GPL-3.0 许可证及原始 `LICENSE` 文件。修改和再分发请遵循 GPL-3.0。
