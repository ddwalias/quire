#nullable disable
using System;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class GalleryScrollViewer
{
    [MirrorVerified("Release IL")]
    private void LineDown() => Animate(VerticalOffset - GetSingleLineOffset());

    [MirrorVerified("Release IL")]
    private void LineUp() => Animate(Math.Min(0.0, VerticalOffset + GetSingleLineOffset()));


    [MirrorVerified("Release IL")]
    private bool m_Animation = true;

    [MirrorVerified("Release IL")]
    internal bool Animation { get => m_Animation; set => m_Animation = value; }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty VerticalOffsetProperty;

    [MirrorVerified("Release IL")]
    public double VerticalOffset { get => (double)base.GetValue(VerticalOffsetProperty); set => base.SetValue(VerticalOffsetProperty, value); }

    public static readonly RoutedCommand LineDownCommand;

    public static readonly RoutedCommand LineUpCommand;

    private const double DefaultAnimationDuration = 190.0;

    private bool CanScrollUp
    {
        get
        {
            if (VerticalOffset != 0.0)
            {
                return true;
            }
            return false;
        }
    }

    private bool CanScrollDown
    {
        get
        {
            if (InternalChildren.Count > 0 && (InternalChildren[0] as WrapPanel).ActualHeight + VerticalOffset - (ActualHeight + 2.0) <= 0.0)
            {
                return false;
            }
            return true;
        }
    }

    private bool AnimationEnabled
    {
        get
        {
            if (SystemParameters.PowerLineStatus == PowerLineStatus.Online && SystemParameters.ClientAreaAnimation && RenderCapability.Tier > 0)
            {
                if (IsEnabled)
                {
                    return m_Animation;
                }
                return false;
            }
            return false;
        }
    }

    [MirrorVerified("Release IL")]
    public GalleryScrollViewer() { }

    static GalleryScrollViewer()
    {
        UIElement.FocusableProperty.OverrideMetadata(typeof(GalleryScrollViewer), new FrameworkPropertyMetadata(false));
        VerticalOffsetProperty = DependencyProperty.Register("VerticalOffset", typeof(double), typeof(GalleryScrollViewer), new FrameworkPropertyMetadata(0.0, OnVerticalOffsetChanged));
        LineDownCommand = new RoutedCommand("LineDown", typeof(GalleryScrollViewer));
        LineUpCommand = new RoutedCommand("LineUp", typeof(GalleryScrollViewer));
        CommandManager.RegisterClassCommandBinding(typeof(GalleryScrollViewer), new CommandBinding(LineUpCommand, OnScrollCommand, OnQueryScrollCommand));
        CommandManager.RegisterClassInputBinding(typeof(GalleryScrollViewer), new InputBinding(LineUpCommand, new KeyGesture((Key)24)));
        CommandManager.RegisterClassCommandBinding(typeof(GalleryScrollViewer), new CommandBinding(LineDownCommand, OnScrollCommand, OnQueryScrollCommand));
        CommandManager.RegisterClassInputBinding(typeof(GalleryScrollViewer), new InputBinding(LineDownCommand, new KeyGesture((Key)26)));
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (VerticalOffset != 0.0)
        {
            if (HasAnimatedProperties)
            {
                BeginAnimation(VerticalOffsetProperty, null);
            }
            VerticalOffset = 0.0;
        }
        CommandManager.InvalidateRequerySuggested();
        Gallery gallery = TemplatedParent as Gallery;
        Size availableSize = new Size(gallery != null ? gallery.SuggestedContainerWidth : 200.0, double.PositiveInfinity);
        if (!double.IsInfinity(constraint.Width) && !double.IsNaN(constraint.Width))
        {
            availableSize.Width = constraint.Width;
        }
        Size val = default;
        foreach (UIElement internalChild in InternalChildren)
        {
            if (internalChild != null)
            {
                internalChild.Measure(availableSize);
                val = internalChild.DesiredSize;
            }
        }
        if (!double.IsNaN(Width))
        {
            return default;
        }
        return new Size(val.Width, 0.0);
    }

    private static void OnQueryScrollCommand(object target, CanExecuteRoutedEventArgs args)
    {
        GalleryScrollViewer galleryScrollViewer = (GalleryScrollViewer)target;
        if (args.Command == LineUpCommand)
        {
            args.CanExecute = galleryScrollViewer.CanScrollUp;
        }
        else if (args.Command == LineDownCommand)
        {
            args.CanExecute = galleryScrollViewer.CanScrollDown;
        }
    }

    private static void OnScrollCommand(object target, ExecutedRoutedEventArgs args)
    {
        GalleryScrollViewer galleryScrollViewer = (GalleryScrollViewer)target;
        if (args.Command == LineUpCommand)
        {
            galleryScrollViewer.LineUp();
        }
        else if (args.Command == LineDownCommand)
        {
            galleryScrollViewer.LineDown();
        }
    }

    private double GetSingleLineOffset()
    {
        double result = 38.0;
        if (InternalChildren.Count == 0 || !(InternalChildren[0] is Panel))
        {
            return result;
        }
        Panel panel = InternalChildren[0] as Panel;
        double verticalOffset;
        Rect layoutSlot = LayoutInformation.GetLayoutSlot(panel.Children[0] as FrameworkElement);
        result = layoutSlot.Height;
        verticalOffset = VerticalOffset;
        for (int i = 0; i < panel.Children.Count; i++)
        {
            Rect layoutSlot2 = LayoutInformation.GetLayoutSlot(panel.Children[i] as FrameworkElement);
            if (layoutSlot2.Y + verticalOffset >= 0.0)
            {
                result = layoutSlot2.Height;
                break;
            }
        }
        return result;
    }

    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        if (e.NewFocus != null && e.NewFocus is UIElement && InternalChildren.Count > 0 && InternalChildren[0] is Panel)
        {
            UIElement uIElement = e.NewFocus as UIElement;
            if ((InternalChildren[0] as Panel).Children.Contains(uIElement))
            {
                BringIntoView(uIElement);
            }
        }
        base.OnGotKeyboardFocus(e);
    }

    private void BringIntoView(UIElement elem)
    {
        if (elem == null || !(elem is FrameworkElement))
        {
            return;
        }
        Animate(-LayoutInformation.GetLayoutSlot(elem as FrameworkElement).Top);
    }

    public void BringIntoView(double Top)
    {
        Animate(-Top);
    }

    private void Animate(double newVerticalOffset)
    {
        if (AnimationEnabled)
        {
            double num = 190.0;
            double num2 = Math.Abs(VerticalOffset - newVerticalOffset);
            if (num2 < 60.0)
            {
                num *= num2 / 60.0;
            }
            num = Math.Max(num, 100.0);
            if (num >= 50.0)
            {
                TimeSpan timeSpan = TimeSpan.FromMilliseconds(Math.Round(num));
                DoubleAnimation animation = new DoubleAnimation(newVerticalOffset, new Duration(timeSpan));
                BeginAnimation(VerticalOffsetProperty, animation, HandoffBehavior.Compose);
            }
            else
            {
                VerticalOffset = newVerticalOffset;
            }
        }
        else
        {
            VerticalOffset = newVerticalOffset;
        }
    }

    private static void OnVerticalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((GalleryScrollViewer)d).SetVerticalOffset((double)e.NewValue);
    }

    private void SetVerticalOffset(double value)
    {
        foreach (UIElement internalChild in InternalChildren)
        {
            Canvas.SetTop(internalChild, value);
        }
        CommandManager.InvalidateRequerySuggested();
    }
}
