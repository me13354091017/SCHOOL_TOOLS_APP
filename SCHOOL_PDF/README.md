# SCHOOL_TOOLS

SCHOOL_TOOLS 是一款面向课堂讲授与教学资料批注的 Windows 应用，基于 WPF、PDFium 与 WinRT 墨迹能力构建，把 PDF 批注、PPT 放映批注与视频播放/截图批注整合在同一工作流中。

## 功能

- PDF 阅读、墨迹批注、白板、打印、OCR 与文档转换导出
- PPT 放映、对象动画、内嵌视频、触摸翻页、全屏放映与逐页批注
- 视频播放、播放中实时批注、截图批注与 PNG 保存
- `.uink` 墨迹文件读写（UInk 1.1 完整级 + Inkeys 附加级）
- PDF / PPT / 视频三套相互独立的设置界面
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
