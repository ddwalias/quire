#nullable disable
using System.ComponentModel;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Quire.DevComponents.WpfDock.Primitives;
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

    static DockWindowInfo()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DockWindowInfo), new FrameworkPropertyMetadata(typeof(DockWindowInfo)));
        IsSelectedProperty = Selector.IsSelectedProperty.AddOwner(typeof(DockWindowInfo), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsParentMeasure | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal));
        ImageProperty = DependencyProperty.Register("Image", typeof(object), typeof(DockWindowInfo), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure));
        HeaderProperty = DependencyProperty.Register("Header", typeof(object), typeof(DockWindowInfo), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure));
        DescriptionProperty = DependencyProperty.Register("Description", typeof(string), typeof(DockWindowInfo), new FrameworkPropertyMetadata((object)""));
        DockWindowProperty = DependencyProperty.Register("DockWindow", typeof(DockWindow), typeof(DockWindowInfo), new FrameworkPropertyMetadata(null));
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        if (Parent is DockWindowSelector dockWindowSelector)
        {
            if (DockSite.GetIsDocument(DockWindow))
            {
                IsSelected = true;
            }
            else
            {
                dockWindowSelector.SelectedToolWindow = this;
            }
            DockSelectorAdorner adorner = dockWindowSelector.Parent as DockSelectorAdorner;
            if (adorner != null && adorner.AdornedElement is DockSite dockSite)
            {
                dockSite.ReleaseDockSelectorAdorner(applySelection: true);
            }
        }
        base.OnMouseLeftButtonUp(e);
    }
}
