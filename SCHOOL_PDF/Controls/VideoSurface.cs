using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SchoolPdf.Controls;

/// <summary>视频画面承载控件：直接以 DrawingImage + VideoDrawing 挂在 Image 上，
/// 由 WPF 合成器按视频帧率更新画面，不再在 OnRender 里逐帧重建绘制指令；
/// 仍与截图导出共用同一个 MediaPlayer，避免 MediaElement 的黑帧与布局问题。</summary>
public sealed class VideoSurface : Image
{
    private readonly VideoDrawing _videoDrawing = new();
    private MediaPlayer? _player;

    public VideoSurface()
    {
        Stretch = Stretch.Uniform;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        IsHitTestVisible = false;
        Source = new DrawingImage(_videoDrawing);
        // 视频帧用线性缩放即可，高画质缩放会让每帧多走一遍重采样，反而掉帧。
        RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.Linear);
    }

    public MediaPlayer? Player
    {
        get => _player;
        set
        {
            if (ReferenceEquals(_player, value))
                return;
            _player = value;
            _videoDrawing.Player = value;
            Refresh();
        }
    }

    /// <summary>同步视频绘制矩形为原始像素尺寸（Image 的 Uniform 负责等比适配容器）。
    /// 无有效视频尺寸时清空绘制内容，避免残留旧帧。</summary>
    public void Refresh()
    {
        var player = _player;
        Rect rect = player == null || player.NaturalVideoWidth <= 0 || player.NaturalVideoHeight <= 0
            ? Rect.Empty
            : new Rect(0, 0, player.NaturalVideoWidth, player.NaturalVideoHeight);
        if (_videoDrawing.Rect == rect)
            return;
        _videoDrawing.Rect = rect;
        // DrawingImage 的绘制边界变化后主动刷新一次布局，保证首帧打开/关闭视频时画面立即适配容器。
        InvalidateMeasure();
        InvalidateVisual();
    }

    /// <summary>播放中关闭 Scrubbing（暂停时逐帧刷新非常耗性能，会拖慢正常播放）；
    /// 暂停/拖动时再打开，让暂停画面和拖动定位仍能实时刷新。</summary>
    public static void SetScrubbing(MediaPlayer player, bool enabled)
    {
        try
        {
            if (player.ScrubbingEnabled != enabled)
                player.ScrubbingEnabled = enabled;
        }
        catch
        {
            // MediaPlayer 已关闭时忽略
        }
    }
}
