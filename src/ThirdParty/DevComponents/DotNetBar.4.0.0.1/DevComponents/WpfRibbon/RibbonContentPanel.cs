#nullable disable
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class RibbonContentPanel
{
    [MirrorVerified("Release IL")]
    static RibbonContentPanel()
    {
        ContentPartProperty = DependencyProperty.RegisterAttached("ContentPart", typeof(eRibbonContentPart), typeof(RibbonContentPanel), new FrameworkPropertyMetadata(eRibbonContentPart.None, OnContentPartChanged), IsPartValid);
        WindowBorderThicknessProperty = Ribbon.WindowBorderThicknessProperty.AddOwner(typeof(RibbonContentPanel), new FrameworkPropertyMetadata(new Thickness(3.0, 0.0, 3.0, 0.0), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender, OnWindowBorderThicknessChanged));
        IsGlassEnabledProperty = DependencyProperty.Register("IsGlassEnabled", typeof(bool), typeof(RibbonContentPanel), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, IsGlassEnabledChanged));
        IsVisibleAutoChangedProperty = DependencyProperty.RegisterAttached("IsVisibleAutoChanged", typeof(bool), typeof(RibbonContentPanel), new PropertyMetadata(false));
    }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ContentPartProperty;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsVisibleAutoChangedProperty;

    [MirrorVerified("Release IL")]
    private int QatTabSpacing = 1;

    [MirrorVerified("Release IL")]
    private const int MinSystemItemsSize = 120;

    [MirrorVerified("Release IL")]
    public RibbonContentPanel() { }

    [MirrorVerified("Release IL")]
    protected override void OnInitialized(EventArgs e)
    {
        CreateBackgroundChrome();
        base.OnInitialized(e);
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad calls InternalChildren first and keeps the collection on the evaluation stack while the Size locals are initialized and GetIsMinimumSized is called; C# evaluates the foreach operand after those statements, so the first difference is at #0")]
    protected override Size MeasureOverride(Size availableSize) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [MirrorVerified("Release IL")]
    private bool GetIsMinimumSized()
    {
        if (TemplatedParent is Ribbon)
        {
            return ((Ribbon)TemplatedParent).IsBelowMinimumSize;
        }
        return false;
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad calls InternalChildren and keeps the collection on the evaluation stack across the three null-initialized locals before GetEnumerator; C# initializes the locals before the foreach operand, so the sequence differs")]
    protected override Size ArrangeOverride(Size finalSize) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [MirrorVerified("Release IL")]
    [AttachedPropertyBrowsableForChildren]
    public static eRibbonContentPart GetContentPart(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (eRibbonContentPart)element.GetValue(ContentPartProperty);
    }

    [MirrorVerified("Release IL")]
    public static void SetContentPart(UIElement element, eRibbonContentPart part)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        element.SetValue(ContentPartProperty, part);
    }

    [MirrorVerified("Release IL")]
    private static void OnContentPartChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is UIElement reference && VisualTreeHelper.GetParent(reference) is RibbonContentPanel ribbonContentPanel)
        {
            ribbonContentPanel.InvalidateMeasure();
        }
    }

    [MirrorVerified("Release IL")]
    private static bool IsPartValid(object o)
    {
        eRibbonContentPart eRibbonContentPart2 = (eRibbonContentPart)o;
        if (eRibbonContentPart2 != eRibbonContentPart.ApplicationMenu && eRibbonContentPart2 != eRibbonContentPart.QuickAccessToolbar && eRibbonContentPart2 != eRibbonContentPart.Tabs && eRibbonContentPart2 != eRibbonContentPart.None)
        {
            return false;
        }
        return true;
    }

    [MirrorVerified("Release IL")]
    private void CreateBackgroundChrome()
    {
        if (m_BackChrome != null)
        {
            return;
        }
        m_BackChrome = new RibbonBackgroundChrome();
        m_BackChrome.WindowBorderThickness = WindowBorderThickness;
        m_BackChrome.IsGlassEnabled = IsGlassEnabled;
        Children.Add(m_BackChrome);
        Panel.SetZIndex(m_BackChrome, -1);
    }

    [MirrorVerified("Release IL")]
    private static void OnWindowBorderThicknessChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((RibbonContentPanel)d).OnWindowBorderThicknessChanged((Thickness)e.NewValue);
    }

    [MirrorVerified("Release IL")]
    private void OnWindowBorderThicknessChanged(Thickness t)
    {
        if (m_BackChrome != null)
        {
            m_BackChrome.WindowBorderThickness = t;
        }
    }

    [MirrorVerified("Release IL")]
    private static void IsGlassEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((RibbonContentPanel)d).OnIsGlassEnabledChanged((bool)e.NewValue);
    }

    [MirrorVerified("Release IL")]
    private void OnIsGlassEnabledChanged(bool newValue)
    {
        if (m_BackChrome != null)
        {
            m_BackChrome.IsGlassEnabled = newValue;
        }
        foreach (UIElement internalChild in InternalChildren)
        {
            if (internalChild is ContentPresenter && ((ContentPresenter)internalChild).Content is Qat)
            {
                (((ContentPresenter)internalChild).Content as Qat).IsGlassEnabled = newValue;
                break;
            }
        }
    }

    [MirrorVerified("Release IL")]
    internal static bool GetIsVisibleAutoChanged(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        return (bool)element.GetValue(IsVisibleAutoChangedProperty);
    }

    [MirrorVerified("Release IL")]
    internal static void SetIsVisibleAutoChanged(UIElement element, bool value)
    {
        if (element == null)
        {
            throw new ArgumentNullException("elem");
        }
        element.SetValue(IsVisibleAutoChangedProperty, value);
    }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty WindowBorderThicknessProperty;

    [MirrorVerified("Release IL")]
    public Thickness WindowBorderThickness { get => (Thickness)base.GetValue(WindowBorderThicknessProperty); set => base.SetValue(WindowBorderThicknessProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsGlassEnabledProperty;

    [MirrorVerified("Release IL")]
    public bool IsGlassEnabled { get => (bool)base.GetValue(IsGlassEnabledProperty); set => base.SetValue(IsGlassEnabledProperty, value); }

    [MirrorVerified("Release IL")]
    private RibbonBackgroundChrome m_BackChrome;

    [MirrorVerified("Release IL")]
    internal RibbonBackgroundChrome BackgroundChrome => m_BackChrome;
}
