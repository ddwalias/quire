#nullable disable
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class ContextGroup
{
    [MirrorVerified("Release IL")]
    static ContextGroup()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ContextGroup), new FrameworkPropertyMetadata(typeof(ContextGroup)));
        StockColorProperty = DependencyProperty.Register("StockColor", typeof(eContextGroupColor), typeof(ContextGroup), new FrameworkPropertyMetadata(eContextGroupColor.Orange, FrameworkPropertyMetadataOptions.AffectsRender, OnStockColorChanged));
        IsSimpleContentPropertyKey = DependencyProperty.RegisterReadOnly("IsSimpleContent", typeof(bool), typeof(ContextGroup), new FrameworkPropertyMetadata(false));
        IsSimpleContentProperty = IsSimpleContentPropertyKey.DependencyProperty;
    }

    [MirrorVerified("Release IL")]
    private const string LabelContentName = "PART_LabelContent";

    [MirrorVerified("Release IL")]
    private ObservableCollection<RibbonTab> m_LinkedTabs;

    [MirrorVerified("Release IL")]
    private bool m_IsGlassEnabled;

    [MirrorVerified("Release IL")]
    public ContextGroup()
    {
        m_LinkedTabs = new ObservableCollection<RibbonTab>();
    }

    [MirrorVerified("Release IL")]
    private Label m_ContentLabel;

    [MirrorVerified("Release IL")]
    public override void OnApplyTemplate()
    {
        m_ContentLabel = base.GetTemplateChild(LabelContentName) as Label;
        UpdateLabelGlassEffect();
        base.OnApplyTemplate();
    }

    [MirrorVerified("Release IL")]
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Visibility TabsVisibility
    {
        get
        {
            foreach (RibbonTab linkedTab in m_LinkedTabs)
            {
                if (linkedTab.Visibility == Visibility.Visible)
                {
                    return Visibility.Visible;
                }
            }
            return Visibility.Collapsed;
        }
        set
        {
            foreach (RibbonTab linkedTab in m_LinkedTabs)
            {
                linkedTab.Visibility = value;
            }
        }
    }

    [MirrorVerified("Release IL")]
    internal bool IsOneTabVisible
    {
        get
        {
            foreach (RibbonTab linkedTab in m_LinkedTabs)
            {
                if (linkedTab.Visibility == Visibility.Visible)
                {
                    return true;
                }
            }
            return false;
        }
    }

    [MirrorVerified("Release IL")]
    internal bool IsGlassEnabled
    {
        get
        {
            return m_IsGlassEnabled;
        }
        set
        {
            if (m_IsGlassEnabled != value)
            {
                m_IsGlassEnabled = value;
                UpdateLabelGlassEffect();
            }
        }
    }

    [MirrorVerified("Release IL")]
    private static void OnStockColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((ContextGroup)d).OnStockColorChanged((eContextGroupColor)e.NewValue);

    [MirrorVerified("Release IL")]
    private void OnStockColorChanged(eContextGroupColor c) => ApplyNewStockColor(c);

    [MirrorVerified("Release IL")]
    private void ApplyNewStockColor(eContextGroupColor c)
    {
        string text = RibbonColors.ContextGroupClass + c;
        SetValue(Control.BackgroundProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + ContextGroupPartColorKeys.Background)).ProvideValue(null));
        SetValue(Control.BorderBrushProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + ContextGroupPartColorKeys.Border)).ProvideValue(null));
        UpdateStockForegroundColor();
    }

    [MirrorVerified("Release IL")]
    private void UpdateStockForegroundColor()
    {
        string text = RibbonColors.ContextGroupClass + StockColor;
        SetValue(Control.ForegroundProperty, new DynamicResourceExtension(new ComponentResourceKey(typeof(Ribbon), text + ContextGroupPartColorKeys.Foreground)).ProvideValue(null));
    }

    [MirrorVerified("Release IL")]
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        for (int i = LinkedTabs.Count - 1; i >= 0; i--)
        {
            RibbonTab ribbonTab = LinkedTabs[i];
            if (ribbonTab.Visibility == Visibility.Visible && !ribbonTab.IsSelected)
            {
                ribbonTab.IsSelected = true;
            }
        }
        base.OnMouseLeftButtonDown(e);
    }

    [MirrorVerified("Release IL")]
    protected override void OnContentChanged(object oldContent, object newContent)
    {
        if (newContent is string)
        {
            if (!IsSimpleContent)
            {
                IsSimpleContent = true;
            }
        }
        else if (IsSimpleContent)
        {
            IsSimpleContent = false;
        }
        base.OnContentChanged(oldContent, newContent);
    }

    [MirrorVerified("Release IL")]
    private void UpdateLabelGlassEffect()
    {
        if (m_ContentLabel == null)
        {
            return;
        }
        if (IsGlassEnabled)
        {
            OuterGlowBitmapEffect outerGlowBitmapEffect = new OuterGlowBitmapEffect();
            outerGlowBitmapEffect.GlowSize = 10.0;
            outerGlowBitmapEffect.GlowColor = Colors.White;
            outerGlowBitmapEffect.Opacity = 1.0;
            m_ContentLabel.BitmapEffect = outerGlowBitmapEffect;
            m_ContentLabel.SetResourceReference(Control.ForegroundProperty, new ComponentResourceKey(typeof(Ribbon), SystemColors.ActiveCaptionBrushKey));
        }
        else
        {
            m_ContentLabel.BitmapEffect = null;
            UpdateStockForegroundColor();
        }
    }

    [MirrorVerified("Release IL")]
    public ObservableCollection<RibbonTab> LinkedTabs => m_LinkedTabs;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty StockColorProperty;

    [MirrorVerified("Release IL")]
    public eContextGroupColor StockColor { get => (eContextGroupColor)base.GetValue(StockColorProperty); set => base.SetValue(StockColorProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsSimpleContentProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey IsSimpleContentPropertyKey;

    [MirrorVerified("Release IL")]
    public bool IsSimpleContent { get => (bool)base.GetValue(IsSimpleContentProperty); internal set => base.SetValue(IsSimpleContentPropertyKey, value); }

    [MirrorVerified("Release IL")]
    internal Label ContentLabel => m_ContentLabel;
}
