using System.Windows;
using System.Windows.Controls;
using SchoolPdf.Models;

namespace SchoolPdf.Controls;

/// <summary>某一界面（PDF / PPT / 视频 / Word）覆盖通用设置的卡片组：勾选「覆盖」后独立设置，取消则跟随通用设置。</summary>
public partial class ModeOverrideSettingsView : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty ModeProperty = DependencyProperty.Register(
        nameof(Mode), typeof(ModeOverrideSettings), typeof(ModeOverrideSettingsView), new PropertyMetadata(null));

    public static readonly DependencyProperty GeneralProperty = DependencyProperty.Register(
        nameof(General), typeof(AppSettings), typeof(ModeOverrideSettingsView), new PropertyMetadata(null));

    public static readonly DependencyProperty ShowAutoSaveProperty = DependencyProperty.Register(
        nameof(ShowAutoSave), typeof(bool), typeof(ModeOverrideSettingsView), new PropertyMetadata(true));

    public ModeOverrideSettingsView()
    {
        InitializeComponent();
    }

    public ModeOverrideSettings? Mode
    {
        get => (ModeOverrideSettings?)GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    public AppSettings? General
    {
        get => (AppSettings?)GetValue(GeneralProperty);
        set => SetValue(GeneralProperty, value);
    }

    public bool ShowAutoSave
    {
        get => (bool)GetValue(ShowAutoSaveProperty);
        set => SetValue(ShowAutoSaveProperty, value);
    }

    private void OverrideCheckBox_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is CheckBox { Tag: string property } && Mode is { } mode && General is { } general)
            mode.CopyFromGeneral(general, property);
    }
}
