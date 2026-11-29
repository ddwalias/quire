#nullable disable
using System;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class DockLocalization
{
    [MirrorVerified("Release IL")]
    private readonly ResourceDictionary _stringResources = new ResourceDictionary();

    [MirrorVerified("Release IL")]
    public string OptionsMenuAutoHideText => (string)_stringResources["OptionsMenuAutoHideText"];

    [MirrorVerified("Release IL")]
    public string OptionsMenuHideText => (string)_stringResources["OptionsMenuHideText"];

    [MirrorVerified("Release IL")]
    public string OptionsMenuFloatingText => (string)_stringResources["OptionsMenuFloatingText"];

    [MirrorVerified("Release IL")]
    public string OptionsMenuTabbedDocumentText => (string)_stringResources["OptionsMenuTabbedDocumentText"];

    [MirrorVerified("Release IL")]
    public string OptionsMenuDockableText => (string)_stringResources["OptionsMenuDockableText"];

    [MirrorVerified("Release IL")]
    public string DockSelectorActiveToolWindowsText => (string)_stringResources["DockSelectorActiveToolsWindowText"];

    [MirrorVerified("Release IL")]
    public string DockSelectorActiveFilesText => (string)_stringResources["DockSelectorActiveFilesText"];

    [MirrorVerified("Release IL")]
    public DockLocalization()
    {
        _stringResources.Source = new Uri("/Quire.DevComponents.WpfDock;component/DockLocalization.xaml", UriKind.RelativeOrAbsolute);
    }
}
