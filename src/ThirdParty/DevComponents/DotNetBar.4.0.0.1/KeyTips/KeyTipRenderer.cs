#nullable disable
using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Globalization;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon.KeyTips;

internal partial class KeyTipRenderer
{
    [MirrorVerified("Release IL")]
    protected KeyTipRenderer() { }

    protected static Size DefaultKeyTipSize = new Size(15.0, 17.0);

    protected virtual bool HasKeyTip(UIElement e)
    {
        if (e == null)
        {
            return false;
        }
        string keyTip = Ribbon.GetKeyTip(e);
        if (keyTip != null && keyTip.Length > 0)
        {
            return true;
        }
        return false;
    }

    protected virtual void RecordActiveKeyTip(UIElement e, KeyTipRenderInfo info)
    {
        if (e.IsEnabled)
        {
            info.ActiveKeyTipsElements.Add(e);
        }
    }

    protected virtual string GetKeyTipString(UIElement elem, KeyTipRenderInfo info)
    {
        string text = Ribbon.GetKeyTip(elem);
        if (text != "" && info.KeyTipsStack != null && !text.StartsWith(info.KeyTipsStack))
        {
            text = "";
        }
        return text;
    }

    protected virtual void RenderKeyTip(DrawingContext dc, KeyTipRenderInfo info, UIElement e, Point loc)
    {
        if (e == null || e.Visibility != Visibility.Visible || !e.IsVisible)
        {
            return;
        }
        string keyTipString = GetKeyTipString(e, info);
        if (keyTipString == "")
        {
            return;
        }
        LayoutInformation.GetLayoutSlot(e as FrameworkElement);
        Point location = new Point((e.RenderSize.Width - DefaultKeyTipSize.Width) / 2.0, e.RenderSize.Height - ((e is ButtonDropDown) ? (DefaultKeyTipSize.Height / 2.0) : (DefaultKeyTipSize.Height / 3.0)));
        location = e.PointToScreen(location);
        location = info.Adorner.PointFromScreen(location);
        location.X = Math.Round(location.X) + 0.5;
        location.Y = Math.Round(location.Y) + 0.5;
        if (!LayoutHelpers.IsEmpty(loc))
        {
            if (!LayoutHelpers.IsZero(loc.X))
            {
                location.X = loc.X;
            }
            if (!LayoutHelpers.IsZero(loc.Y))
            {
                location.Y = loc.Y;
            }
        }
        KeyTipColors colors = GetColors(e, info);
        RenderKeyTip(dc, new Rect(location, DefaultKeyTipSize), colors, info.Typeface, info.FontSize, keyTipString);
    }

    protected virtual void RenderKeyTip(DrawingContext dc, KeyTipRenderInfo info, UIElement e)
    {
        RenderKeyTip(dc, info, e, default);
    }

    protected virtual void RenderKeyTip(DrawingContext dc, Rect r, KeyTipColors c, Typeface tf, double fontSize, string keyTip)
    {
        FormattedText formattedText = new FormattedText(keyTip, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, tf, fontSize, c.Foreground);
        if (formattedText.Width > r.Width)
        {
            r.Width = formattedText.Width + 4.0;
        }
        dc.DrawRoundedRectangle(c.Background, c.Border, r, 2.0, 2.0);
        Point origin = new Point(r.X + (r.Width - formattedText.Width) / 2.0, r.Y + (r.Height - formattedText.Height) / 2.0);
        dc.DrawText(formattedText, origin);
    }

    protected virtual KeyTipColors GetColors(UIElement elem, KeyTipRenderInfo info)
    {
        if (elem.IsEnabled)
        {
            return info.EnabledColors;
        }
        return info.DisabledColors;
    }

    public abstract void Render(DrawingContext dc, object elem, KeyTipRenderInfo info);
}
