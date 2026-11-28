#nullable disable
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class DockWindowInfo
{
    [MirrorVerified("Release IL")]
    public DockWindowInfo() { }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ImageProperty;

    [MirrorVerified("Release IL")]
    public object Image { get => base.GetValue(ImageProperty); set => base.SetValue(ImageProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty DescriptionProperty;

    [MirrorVerified("Release IL")]
    public string Description { get => (string)base.GetValue(DescriptionProperty); set => base.SetValue(DescriptionProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty HeaderProperty;

    [MirrorVerified("Release IL")]
    public object Header { get => base.GetValue(HeaderProperty); set => base.SetValue(HeaderProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty DockWindowProperty;

    [MirrorVerified("Release IL")]
    public DockWindow DockWindow { get => (DockWindow)base.GetValue(DockWindowProperty); set => base.SetValue(DockWindowProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsSelectedProperty;

    [MirrorVerified("Release IL")]
    public bool IsSelected { get => (bool)base.GetValue(IsSelectedProperty); set => base.SetValue(IsSelectedProperty, value); }

    [MirrorVerified("Release IL")]
    public static DockWindowInfo FromDockWindow(DockWindow dw)
    {
        DockWindowInfo info = new DockWindowInfo();
        if (dw.Image == null)
        {
            string text = "images/ToolWindowImage16.png";
            if (DockSite.GetIsDocument(dw))
            {
                text = "images/DocumentImage16.png";
            }

            BitmapImage source = new BitmapImage(new Uri("/Quire.DevComponents.WpfDock;component/" + text, UriKind.RelativeOrAbsolute));
            Image image = new Image();
            image.Source = source;
            image.Stretch = Stretch.None;
            info.Image = image;
        }
        else
        {
            info.Image = DockWindowGroup.XamlClone(dw.Image);
        }

        info.Header = DockWindowGroup.XamlClone(dw.Header);
        info.Description = dw.Description;
        info.DockWindow = dw;
        return info;
    }
}
