#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Quire.DevComponents.WpfDock.Primitives;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class SplitPanel
{
    [MirrorVerified("Release IL")]
    protected override Size MeasureOverride(Size availableSize) => MeasureArrange(availableSize, false);

    [MirrorVerified("Release IL")]
    private int GetSplitterHeight() => 4;

    [MirrorVerified("Release IL")]
    private double GetSplitterWidth() => 4.0;

    [MirrorVerified("Release IL")]
    protected override Size ArrangeOverride(Size finalSize) => MeasureArrange(finalSize, true);

    [MirrorVerified("Release IL")]
    protected virtual SplitPanelChildrenCollection CreateUIElementCollection() => new SplitPanelChildrenCollection(this);

    [MirrorVerified("Release IL")]
    public DockSite GetDockSite() => DockSite.GetDockSite(this);

    [MirrorVerified("Release IL")]
    protected virtual bool IsDocument => DockSite.GetIsDocument(this);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty OrientationProperty;

    [MirrorVerified("Release IL")]
    public Orientation Orientation { get => (Orientation)base.GetValue(OrientationProperty); set => base.SetValue(OrientationProperty, value); }

    [MirrorVerified("Release IL")]
    private Dictionary<UIElement, DockSplitter> m_Splitters = new Dictionary<UIElement, DockSplitter>();

    [MirrorVerified("Release IL")]
    private List<DockSplitter> m_SplittersIndexed = new List<DockSplitter>();

    [MirrorVerified("Release IL")]
    private string m_Id = "";

    [MirrorVerified("Release IL")]
    public List<DockSplitter> Splitters => m_SplittersIndexed;

    [MirrorVerified("Release IL")]
    protected override int VisualChildrenCount => Children.Count + m_Splitters.Count;

    [MirrorVerified("Release IL")]
    public SplitPanelChildrenCollection Children => InternalChildren;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty BackgroundProperty;

    [MirrorVerified("Release IL")]
    public Brush Background { get => (Brush)base.GetValue(BackgroundProperty); set => base.SetValue(BackgroundProperty, value); }

    [MirrorVerified("Release IL")]
    public string Id => m_Id;

    [MirrorVerified("Release IL")]
    public event EventHandler SplittersUpdating;

    [MirrorVerified("Release IL")]
    public event EventHandler SplittersRecreated;

    public static readonly DependencyProperty RelativeSizeProperty;

    internal const double MinDockWindowSize = 20.0;

    private SplitPanelChildrenCollection m_Children;

    protected internal SplitPanelChildrenCollection InternalChildren
    {
        get
        {
            if (m_Children == null)
            {
                m_Children = CreateUIElementCollection();
                m_Children.CollectionChanged += ChildrenChanged;
            }
            return m_Children;
        }
    }

    private bool CanResizeSplitPanel
    {
        get
        {
            if (!(Parent is SplitPanel) && !IsDocument)
            {
                return !(Parent is FloatingWindow);
            }
            return false;
        }
    }

    [Bindable(false)]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public int VisibleItemsCount
    {
        get
        {
            int num = 0;
            foreach (UIElement child in Children)
            {
                if (child.Visibility == Visibility.Visible && !(child is DockSplitter))
                {
                    num++;
                }
            }
            return num;
        }
    }

    protected override IEnumerator LogicalChildren
    {
        get
        {
            if (m_SplittersIndexed.Count > 0)
            {
                List<UIElement> list = new List<UIElement>(m_Children);
                foreach (UIElement item in m_SplittersIndexed)
                {
                    list.Add(item);
                }
                return list.GetEnumerator();
            }
            return m_Children.GetEnumerator();
        }
    }

    static SplitPanel()
    {
        RelativeSizeProperty = DependencyProperty.RegisterAttached("RelativeSize", typeof(Size), typeof(SplitPanel), new PropertyMetadata(new Size(100.0, 100.0), RelativeSizeChanged));
        OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(SplitPanel), new FrameworkPropertyMetadata(Orientation.Vertical, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        BackgroundProperty = DependencyProperty.Register("Background", typeof(Brush), typeof(SplitPanel), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        EventManager.RegisterClassHandler(typeof(SplitPanel), DockSite.DockChangedEvent, new RoutedEventHandler(OnDockChanged));
    }

    public SplitPanel()
    {
        m_Id = Guid.NewGuid().ToString();
    }

    private double GetTotalRelativeSize()
    {
        SplitPanelChildrenCollection internalChildren = InternalChildren;
        Size val = default;
        foreach (UIElement item in internalChildren)
        {
            if (item.Visibility == Visibility.Visible)
            {
                Size relativeSize = GetRelativeSize(item);
                val.Width += relativeSize.Width;
                val.Height += relativeSize.Height;
            }
        }
        if (Orientation == Orientation.Horizontal)
        {
            return val.Width;
        }
        return val.Height;
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad leaves the InternalChildren call result on the evaluation stack across the method body; no source form reproduces it")]
    private Size MeasureArrange(Size finalSize, bool isArrange) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [AttachedPropertyBrowsableForChildren]
    public static Size GetRelativeSize(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        return (Size)((DependencyObject)element).GetValue(RelativeSizeProperty);
    }

    public static void SetRelativeSize(UIElement element, Size d)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        ((DependencyObject)element).SetValue(RelativeSizeProperty, d);
    }

    private static void RelativeSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is UIElement uIElement)
        {
            uIElement.InvalidateMeasure();
            if (VisualTreeHelper.GetParent(uIElement) is FrameworkElement frameworkElement)
            {
                frameworkElement.InvalidateMeasure();
            }
        }
    }

    private static void OnDockChanged(object sender, RoutedEventArgs e)
    {
        if (e.Source is SplitPanel splitPanel)
        {
            splitPanel.RecreateSplitters();
        }
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        if (e.Property == DockSite.IsDocumentProperty)
        {
            RecreateSplitters();
        }
        base.OnPropertyChanged(e);
    }

    private void RecreateSplitters()
    {
        foreach (DockSplitter item in m_SplittersIndexed)
        {
            RemoveVisualChild(item);
            RemoveLogicalChild(item);
            item.LeftControl = null;
            item.RightControl = null;
        }
        m_Splitters.Clear();
        m_SplittersIndexed.Clear();
        if (Children.Count == 0 || (Children.Count == 1 && IsDocument))
        {
            return;
        }
        Dock dock = DockSite.GetDock(this);
        DockSplitter dockSplitter = null;
        if (CanResizeSplitPanel)
        {
            dockSplitter = new DockSplitter();
            dockSplitter.Focusable = false;
            dockSplitter.LeftControl = this;
            if (dock == Dock.Left || dock == Dock.Right)
            {
                dockSplitter.Orientation = Orientation.Vertical;
            }
            else
            {
                dockSplitter.Orientation = Orientation.Horizontal;
            }
            m_Splitters.Add(this, dockSplitter);
            m_SplittersIndexed.Add(dockSplitter);
            dockSplitter = null;
        }
        Orientation orientation = ((Orientation == Orientation.Horizontal) ? Orientation.Vertical : Orientation.Horizontal);
        UIElement uIElement = null;
        foreach (UIElement child in Children)
        {
            if (child.Visibility == Visibility.Visible)
            {
                if (uIElement == null)
                {
                    uIElement = child;
                    continue;
                }
                dockSplitter = new DockSplitter();
                dockSplitter.Focusable = false;
                dockSplitter.LeftControl = uIElement;
                dockSplitter.RightControl = child;
                dockSplitter.Orientation = orientation;
                m_Splitters.Add(uIElement, dockSplitter);
                m_SplittersIndexed.Add(dockSplitter);
                uIElement = child;
            }
        }
        foreach (DockSplitter splitter in m_SplittersIndexed)
        {
            AddVisualChild(splitter);
            AddLogicalChild(splitter);
        }
        OnSplittersRecreated(new EventArgs());
    }

    protected virtual void OnSplittersUpdating(EventArgs e)
    {
        EventHandler splittersUpdating = SplittersUpdating;
        if (splittersUpdating != null)
        {
            splittersUpdating(this, e);
        }
    }

    protected virtual void OnSplittersRecreated(EventArgs e)
    {
        EventHandler splittersRecreated = SplittersRecreated;
        if (splittersRecreated != null)
        {
            splittersRecreated(this, e);
        }
    }

    protected override Visual GetVisualChild(int index)
    {
        if (index >= Children.Count)
        {
            return m_SplittersIndexed[index - Children.Count];
        }
        return Children[index];
    }

    internal void OnChildrenClear()
    {
        foreach (UIElement child in Children)
        {
            RemoveLogicalChild(child);
            RemoveVisualChild(child);
        }
    }

    private void ChildrenChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        bool isDocument = DockSite.GetIsDocument(this);
        if (e.Action != NotifyCollectionChangedAction.Move)
        {
            if (e.OldItems != null)
            {
                foreach (UIElement oldItem in e.OldItems)
                {
                    RemoveLogicalChild(oldItem);
                    RemoveVisualChild(oldItem);
                    if (isDocument)
                    {
                        DockSite.SetIsDocument(oldItem, doc: false);
                    }
                }
            }
            if (e.NewItems != null)
            {
                foreach (UIElement newItem in e.NewItems)
                {
                    AddLogicalChild(newItem);
                    AddVisualChild(newItem);
                    DockSite.SetIsDocument(newItem, isDocument);
                }
            }
        }
        RecreateSplitters();
        UpdateIsDocument();
        InvalidateMeasure();
    }

    private void UpdateIsDocument()
    {
        DockSite dockSite = GetDockSite();
        if (dockSite != null)
        {
            bool isDocument = DockSite.GetIsDocument(this);
            foreach (UIElement child in Children)
            {
                DockSite.SetIsDocument(child, isDocument);
                if (child is DockWindowGroup dockWindowGroup)
                {
                    dockSite.UpdateIsDocument(dockWindowGroup);
                }
            }
        }
    }

    protected override void OnRender(DrawingContext dc)
    {
        Brush background = Background;
        if (background != null)
        {
            dc.DrawRectangle(background, null, new Rect(0.0, 0.0, RenderSize.Width, RenderSize.Height));
        }
    }

    public UIElement GetDockedElementAt(Point p)
    {
        foreach (UIElement internalChild in InternalChildren)
        {
            if (internalChild.Visibility != Visibility.Visible)
            {
                continue;
            }
            Rect layoutSlot = LayoutInformation.GetLayoutSlot(internalChild as FrameworkElement);
            if (layoutSlot.Contains(p))
            {
                if (internalChild is SplitPanel)
                {
                    Point p2 = internalChild.PointFromScreen(PointToScreen(p));
                    UIElement dockedElementAt = ((SplitPanel)internalChild).GetDockedElementAt(p2);
                    if (dockedElementAt != null)
                    {
                        return dockedElementAt;
                    }
                }
                else
                {
                    return internalChild;
                }
            }
        }
        return null;
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public void UpdateAutoVisibility()
    {
        if (VisibleItemsCount == 0)
        {
            if (Visibility == Visibility.Visible)
            {
                Visibility = Visibility.Collapsed;
            }
            if (Parent is SplitPanel)
            {
                ((SplitPanel)Parent).UpdateAutoVisibility();
            }
        }
        else if (Visibility == Visibility.Collapsed)
        {
            Visibility = Visibility.Visible;
            if (Parent is SplitPanel)
            {
                ((SplitPanel)Parent).UpdateAutoVisibility();
            }
        }
        RecreateSplitters();
    }
}
