#nullable disable
using System;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class RibbonLocalization
{
    private readonly ResourceDictionary _stringResources = new ResourceDictionary();

    [MirrorVerified("Release IL")]
    public RibbonLocalization()
    {
        _stringResources.Source = new Uri("/Quire.DevComponents.WpfRibbon;component/RibbonLocalization.xaml", UriKind.RelativeOrAbsolute);
    }

    [MirrorVerified("Release IL")]
    public string QatDialogCaption => (string)_stringResources["QatDialogCaption"];

    [MirrorVerified("Release IL")]
    public string QatDialogPlacementCheckbox => (string)_stringResources["QatDialogPlacementCheckbox"];

    [MirrorVerified("Release IL")]
    public string QatDialogCategoriesLabel => (string)_stringResources["QatDialogCategoriesLabel"];

    [MirrorVerified("Release IL")]
    public string QatDialogRemoveButton => (string)_stringResources["QatDialogRemoveButton"];

    [MirrorVerified("Release IL")]
    public string QatDialogAddButton => (string)_stringResources["QatDialogAddButton"];

    [MirrorVerified("Release IL")]
    public string QatDialogOkButton => (string)_stringResources["QatDialogOkButton"];

    [MirrorVerified("Release IL")]
    public string QatDialogCancelButton => (string)_stringResources["QatDialogCancelButton"];

    [MirrorVerified("Release IL")]
    public string QatRemoveItemText => (string)_stringResources["QatRemoveItemText"];

    [MirrorVerified("Release IL")]
    public string QatAddItemText => (string)_stringResources["QatAddItemText"];

    [MirrorVerified("Release IL")]
    public string QatCustomizeText => (string)_stringResources["QatCustomizeText"];

    [MirrorVerified("Release IL")]
    public string QatCustomizeMenuLabel => (string)_stringResources["QatCustomizeMenuLabel"];

    [MirrorVerified("Release IL")]
    public string QatPlaceBelowRibbonText => (string)_stringResources["QatPlaceBelowRibbonText"];

    [MirrorVerified("Release IL")]
    public string QatPlaceAboveRibbonText => (string)_stringResources["QatPlaceAboveRibbonText"];

    [MirrorVerified("Release IL")]
    public string MinimizeRibbonText => (string)_stringResources["MinimizeRibbonText"];

    [MirrorVerified("Release IL")]
    public string MaximizeRibbonText => (string)_stringResources["MaximizeRibbonText"];

    [MirrorVerified("Release IL")]
    public string QatMoreCommandsText => (string)_stringResources["QatMoreCommandsText"];
}
