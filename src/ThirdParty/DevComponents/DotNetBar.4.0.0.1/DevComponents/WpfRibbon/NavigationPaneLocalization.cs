#nullable disable
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class NavigationPaneLocalization
{
    [MirrorVerified("Release IL")]
    public NavigationPaneLocalization() { }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ShowMoreButtonsProperty = DependencyProperty.Register("ShowMoreButtons", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("Show _More Buttons"));

    [MirrorVerified("Release IL")]
    public string ShowMoreButtons { get => (string)base.GetValue(ShowMoreButtonsProperty); set => base.SetValue(ShowMoreButtonsProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ShowFewerButtonsProperty = DependencyProperty.Register("ShowFewerButtons", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("Show Fe_wer Buttons"));

    [MirrorVerified("Release IL")]
    public string ShowFewerButtons { get => (string)base.GetValue(ShowFewerButtonsProperty); set => base.SetValue(ShowFewerButtonsProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty NavigationPaneOptionsProperty = DependencyProperty.Register("NavigationPaneOptions", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("Na_vigation Pane Options"));

    [MirrorVerified("Release IL")]
    public string NavigationPaneOptions { get => (string)base.GetValue(NavigationPaneOptionsProperty); set => base.SetValue(NavigationPaneOptionsProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty AddRemoveButtonsProperty = DependencyProperty.Register("AddRemoveButtons", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("_Add or Remove Buttons..."));

    [MirrorVerified("Release IL")]
    public string AddRemoveButtons { get => (string)base.GetValue(AddRemoveButtonsProperty); set => base.SetValue(AddRemoveButtonsProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CollapsedPaneTextProperty = DependencyProperty.Register("CollapsedPaneText", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("Navigation Pane"));

    [MirrorVerified("Release IL")]
    public string CollapsedPaneText { get => (string)base.GetValue(CollapsedPaneTextProperty); set => base.SetValue(CollapsedPaneTextProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CustomizeDialogTitleProperty = DependencyProperty.Register("CustomizeDialogTitle", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("Navigation Pane Options"));

    [MirrorVerified("Release IL")]
    public string CustomizeDialogTitle { get => (string)base.GetValue(CustomizeDialogTitleProperty); set => base.SetValue(CustomizeDialogTitleProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CustomizeDialogLabelProperty = DependencyProperty.Register("CustomizeDialogLabel", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("Display buttons in this order:"));

    [MirrorVerified("Release IL")]
    public string CustomizeDialogLabel { get => (string)base.GetValue(CustomizeDialogLabelProperty); set => base.SetValue(CustomizeDialogLabelProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CustomizeDialogButtonMoveUpProperty = DependencyProperty.Register("CustomizeDialogButtonMoveUp", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("Move Up"));

    [MirrorVerified("Release IL")]
    public string CustomizeDialogButtonMoveUp { get => (string)base.GetValue(CustomizeDialogButtonMoveUpProperty); set => base.SetValue(CustomizeDialogButtonMoveUpProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CustomizeDialogButtonMoveDownProperty = DependencyProperty.Register("CustomizeDialogButtonMoveDown", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("Move Down"));

    [MirrorVerified("Release IL")]
    public string CustomizeDialogButtonMoveDown { get => (string)base.GetValue(CustomizeDialogButtonMoveDownProperty); set => base.SetValue(CustomizeDialogButtonMoveDownProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CustomizeDialogButtonResetProperty = DependencyProperty.Register("CustomizeDialogButtonReset", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("Reset"));

    [MirrorVerified("Release IL")]
    public string CustomizeDialogButtonReset { get => (string)base.GetValue(CustomizeDialogButtonResetProperty); set => base.SetValue(CustomizeDialogButtonResetProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CustomizeDialogButtonOkProperty = DependencyProperty.Register("CustomizeDialogButtonOk", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("OK"));

    [MirrorVerified("Release IL")]
    public string CustomizeDialogButtonOk { get => (string)base.GetValue(CustomizeDialogButtonOkProperty); set => base.SetValue(CustomizeDialogButtonOkProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CustomizeDialogButtonCancelProperty = DependencyProperty.Register("CustomizeDialogButtonCancel", typeof(string), typeof(NavigationPaneLocalization), new UIPropertyMetadata("Cancel"));

    [MirrorVerified("Release IL")]
    public string CustomizeDialogButtonCancel { get => (string)base.GetValue(CustomizeDialogButtonCancelProperty); set => base.SetValue(CustomizeDialogButtonCancelProperty, value); }
}
