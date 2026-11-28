#nullable disable
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.KeyTips;

internal partial class RibbonKeyTipRenderer
{
    [MirrorVerified("Release IL")]
    public RibbonKeyTipRenderer() { }

    public override void Render(DrawingContext dc, object elem, KeyTipRenderInfo info)
    {
        if (!(elem is Ribbon ribbon))
        {
            throw new InvalidOperationException("Renderer can render only objects of type Ribbon while elem type is " + elem.GetType());
        }
        double toolbarTop = 0.0;
        if (ribbon.QuickAccessToolbar != null)
        {
            Point location = new Point(0.0, ribbon.QuickAccessToolbar.RenderSize.Height - DefaultKeyTipSize.Height * 0.7);
            location = ribbon.QuickAccessToolbar.PointToScreen(location);
            location = info.Adorner.PointFromScreen(location);
            toolbarTop = Math.Round(location.Y) + 0.5;
            location.Y = toolbarTop;
            location.X = 0.0;
            if (ribbon.QuickAccessToolbar is ItemsControl)
            {
                foreach (object item in (IEnumerable)(ribbon.QuickAccessToolbar as ItemsControl).Items)
                {
                    UIElement element = item as UIElement;
                    RenderKeyTip(dc, info, element, location);
                    RecordActiveKeyTip(element, info);
                }
            }
            else if (ribbon.QuickAccessToolbar is Panel)
            {
                foreach (UIElement child in (ribbon.QuickAccessToolbar as Panel).Children)
                {
                    RenderKeyTip(dc, info, child, location);
                    RecordActiveKeyTip(child, info);
                }
            }
        }
        if (ribbon.ApplicationMenu != null && ribbon.ApplicationMenu != null)
        {
            string keyTipString = GetKeyTipString(ribbon.ApplicationMenu, info);
            if (keyTipString != "")
            {
                Point menuLocation = new Point((ribbon.ApplicationMenu.RenderSize.Width - DefaultKeyTipSize.Width) / 2.0, (ribbon.ApplicationMenu.RenderSize.Height - DefaultKeyTipSize.Height) / 2.0);
                menuLocation = ribbon.ApplicationMenu.PointToScreen(menuLocation);
                menuLocation = info.Adorner.PointFromScreen(menuLocation);
                menuLocation.X = Math.Round(menuLocation.X) + 0.5;
                menuLocation.Y = Math.Round(menuLocation.Y) + 0.5;
                if (toolbarTop > 0.0 && !ribbon.IsQuickAccessToolbarBelow)
                {
                    menuLocation.Y = toolbarTop;
                }
                KeyTipColors colors = GetColors(ribbon.ApplicationMenu, info);
                RenderKeyTip(dc, new Rect(menuLocation, DefaultKeyTipSize), colors, info.Typeface, info.FontSize, keyTipString);
                RecordActiveKeyTip(ribbon.ApplicationMenu, info);
            }
        }
        foreach (object ribbonItem in (IEnumerable)ribbon.Items)
        {
            UIElement itemElement = ribbonItem as UIElement;
            RenderKeyTip(dc, info, itemElement);
            RecordActiveKeyTip(itemElement, info);
        }
    }
}
