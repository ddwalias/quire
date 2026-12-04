#nullable disable
using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class ButtonDropDown
{
    [MirrorVerified("Release IL")]
    private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e) => UpdateEnabledState();

    [MirrorVerified("Release IL")]
    private void UpdateEnabledState()
    {
        UpdateImageEnabledState();
        UpdateBorderRenderState();
    }

    [MirrorVerified("Release IL")]
    private void Popup_Opened(object sender, EventArgs e) => UpdateKeyTipsState();

    [MirrorVerified("Release IL")]
    public static readonly RoutedEvent PopupClosedEvent;

    [MirrorVerified("Release IL")]
    private void InternalPopupClosed(object source, EventArgs e)
    {
        UpdateKeyTipsState();
        OnPopupClosed(new RoutedEventArgs(PopupClosedEvent, this));
    }

    [MirrorVerified("Release IL")]
    protected virtual void OnPopupClosed(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected virtual void OnPopupOpened(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        UpdateInactiveButtonPart();
    }

    [MirrorVerified("Release IL")]
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        RemoveButtonHighlight();
    }

    [MirrorVerified("Release IL")]
    public static readonly RoutedEvent ClickEvent;

    [MirrorVerified("Release IL")]
    protected virtual void OnClick() => base.RaiseEvent(new RoutedEventArgs(ClickEvent, this));

    [MirrorVerified("Release IL")]
    private static void OnPopupTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((ButtonDropDown)d).UpdatePopupTypeTemplate();

    [MirrorVerified("Release IL")]
    private static void OnExpandVisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((ButtonDropDown)d).UpdateExpandVisibility();

    [MirrorVerified("Release IL")]
    private static void OnInlineExpandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((ButtonDropDown)d).UpdateExpandVisibility();

    [MirrorVerified("Release IL")]
    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        UpdateExpandVisibility();
        base.OnItemsChanged(e);
    }

    [MirrorVerified("Release IL")]
    private void AccessTextSizeChanged(object sender, SizeChangedEventArgs e) => UpdateInlineExpandParent();

    [MirrorVerified("Release IL")]
    private static void OnIsHighlightedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((ButtonDropDown)d).OnIsHighlightedChanged();

    [MirrorVerified("Release IL")]
    private void OnIsHighlightedChanged() => UpdateBorderRenderState();

    [MirrorVerified("Release IL")]
    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        SetButtonHighlight();
    }

    [MirrorVerified("Release IL")]
    protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnLostKeyboardFocus(e);
        RemoveButtonHighlight();
    }

    [MirrorVerified("Release IL")]
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        UpdateBorderRenderState();
    }

    [MirrorVerified("Release IL")]
    private static void OnPopupPlacementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((ButtonDropDown)d).UpdateExpandTransform();

    [MirrorVerified("Release IL")]
    private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((ButtonDropDown)d).OnIsCheckedChanged(e);

    [MirrorVerified("Release IL")]
    protected virtual void OnChecked(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    protected virtual void OnUnchecked(RoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    private static void OnInputGestureTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) { }

    [MirrorVerified("Release IL")]
    protected override AutomationPeer OnCreateAutomationPeer() => new ButtonDropDownAutomationPeer(this);

    [MirrorVerified("Release IL")]
    protected virtual void ClearChildMouseHighlight() => ClearChildMouseHighlight(base.Items);

    [MirrorVerified("Release IL")]
    public virtual ButtonDropDown Copy(bool deepCopy) => CloningMachine.Clone(this, deepCopy);

    [MirrorVerified("Release IL")]
    private void CanExecuteChanged(object sender, EventArgs e) => UpdateCanExecute();

    [MirrorVerified("Release IL")]
    protected virtual bool RaiseLivePreview => Ribbon.GetLivePreviewEnabled(this);

    [MirrorVerified("Release IL")]
    private bool IsOnContextMenu => false;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsPressedProperty;

    [MirrorVerified("Release IL")]
    public bool IsPressed => (bool)base.GetValue(IsPressedProperty);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty RoleProperty;

    [MirrorVerified("Release IL")]
    public eButtonRole Role { get => (eButtonRole)base.GetValue(RoleProperty); set => base.SetValue(RoleProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PartVisibilityProperty;

    [MirrorVerified("Release IL")]
    public eButtonPartVisibility PartVisibility { get => (eButtonPartVisibility)base.GetValue(PartVisibilityProperty); set => base.SetValue(PartVisibilityProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PopupTypeProperty;

    [MirrorVerified("Release IL")]
    public eDropDownType PopupType { get => (eDropDownType)base.GetValue(PopupTypeProperty); set => base.SetValue(PopupTypeProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PopupPlacementProperty;

    [MirrorVerified("Release IL")]
    public ePopupPlacement PopupPlacement { get => (ePopupPlacement)base.GetValue(PopupPlacementProperty); set => base.SetValue(PopupPlacementProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty PopupPlacementTargetProperty;

    [MirrorVerified("Release IL")]
    public UIElement PopupPlacementTarget { get => (UIElement)base.GetValue(PopupPlacementTargetProperty); set => base.SetValue(PopupPlacementTargetProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsSimpleHeaderProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey IsSimpleHeaderPropertyKey;

    [MirrorVerified("Release IL")]
    public bool IsSimpleHeader { get => (bool)base.GetValue(IsSimpleHeaderProperty); internal set => base.SetValue(IsSimpleHeaderPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsExpandVisibleProperty;

    [MirrorVerified("Release IL")]
    public Visibility IsExpandVisible => (Visibility)base.GetValue(IsExpandVisibleProperty);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ExpandVisibilityProperty;

    [MirrorVerified("Release IL")]
    public eExpandVisibility ExpandVisibility { get => (eExpandVisibility)base.GetValue(ExpandVisibilityProperty); set => base.SetValue(ExpandVisibilityProperty, value); }

    [MirrorVerified("Release IL")]
    internal static readonly DependencyProperty IsSelectedProperty;

    [MirrorVerified("Release IL")]
    internal bool IsSelected { get => (bool)base.GetValue(IsSelectedProperty); set => base.SetValue(IsSelectedProperty, value); }

    [MirrorVerified("Release IL")]
    private static readonly DependencyProperty ContentExpandsProperty;

    [MirrorVerified("Release IL")]
    public bool ContentExpands { get => (bool)base.GetValue(ContentExpandsProperty); set => base.SetValue(ContentExpandsProperty, value); }

    [MirrorVerified("Release IL")]
    private Popup m_Popup;

    [MirrorVerified("Release IL")]
    public Popup Popup => m_Popup;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsPopupOpenProperty;

    [MirrorVerified("Release IL")]
    public bool IsPopupOpen { get => (bool)base.GetValue(IsPopupOpenProperty); set => base.SetValue(IsPopupOpenProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsCheckableProperty;

    [MirrorVerified("Release IL")]
    public bool IsCheckable { get => (bool)base.GetValue(IsCheckableProperty); set => base.SetValue(IsCheckableProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsCheckedProperty;

    [MirrorVerified("Release IL")]
    public bool IsChecked { get => (bool)base.GetValue(IsCheckedProperty); set => base.SetValue(IsCheckedProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ExpandPositionProperty;

    [MirrorVerified("Release IL")]
    public eExpandPosition ExpandPosition { get => (eExpandPosition)base.GetValue(ExpandPositionProperty); set => base.SetValue(ExpandPositionProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty WrapLabelProperty;

    [MirrorVerified("Release IL")]
    public bool WrapLabel { get => (bool)base.GetValue(WrapLabelProperty); set => base.SetValue(WrapLabelProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty InlineExpandProperty;

    [MirrorVerified("Release IL")]
    public bool InlineExpand { get => (bool)base.GetValue(InlineExpandProperty); set => base.SetValue(InlineExpandProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty FocusChangeKeepsPopupOpenProperty;

    [MirrorVerified("Release IL")]
    public bool FocusChangeKeepsPopupOpen { get => (bool)base.GetValue(FocusChangeKeepsPopupOpenProperty); set => base.SetValue(FocusChangeKeepsPopupOpenProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty RenderImageProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey RenderImagePropertyKey;

    [MirrorVerified("Release IL")]
    public object RenderImage { get => base.GetValue(RenderImageProperty); internal set => base.SetValue(RenderImagePropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ImageProperty;

    [MirrorVerified("Release IL")]
    public object Image { get => base.GetValue(ImageProperty); set => base.SetValue(ImageProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ImageSmallProperty;

    [MirrorVerified("Release IL")]
    public object ImageSmall { get => base.GetValue(ImageSmallProperty); set => base.SetValue(ImageSmallProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty UseSmallImageProperty;

    [MirrorVerified("Release IL")]
    public bool UseSmallImage { get => (bool)base.GetValue(UseSmallImageProperty); set => base.SetValue(UseSmallImageProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ImagePositionProperty;

    [MirrorVerified("Release IL")]
    public eButtonImagePosition ImagePosition { get => (eButtonImagePosition)base.GetValue(ImagePositionProperty); set => base.SetValue(ImagePositionProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsHighlightedProperty;

    [MirrorVerified("Release IL")]
    public bool IsHighlighted => (bool)base.GetValue(IsHighlightedProperty);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty StaysOpenOnClickProperty;

    [MirrorVerified("Release IL")]
    public bool StaysOpenOnClick { get => (bool)base.GetValue(StaysOpenOnClickProperty); set => base.SetValue(StaysOpenOnClickProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty IsPopupAnimationSuspendedProperty;

    [MirrorVerified("Release IL")]
    public bool IsPopupAnimationSuspended { get => (bool)base.GetValue(IsPopupAnimationSuspendedProperty); set => base.SetValue(IsPopupAnimationSuspendedProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty InputGestureTextProperty;

    [MirrorVerified("Release IL")]
    public string InputGestureText { get => (string)base.GetValue(InputGestureTextProperty); set => base.SetValue(InputGestureTextProperty, value); }

    [MirrorVerified("Release IL")]
    private ElementAutoSizeBag m_AutoSizeBag;

    [MirrorVerified("Release IL")]
    internal ElementAutoSizeBag AutoSizeBag { get => m_AutoSizeBag; set => m_AutoSizeBag = value; }

    [MirrorVerified("Release IL")]
    private FrameworkElement m_ButtonImage;

    [MirrorVerified("Release IL")]
    internal bool HasImage => m_ButtonImage != null;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ColorClassProperty;

    [MirrorVerified("Release IL")]
    public string ColorClass { get => (string)base.GetValue(ColorClassProperty); set => base.SetValue(ColorClassProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty OptionGroupProperty;

    [MirrorVerified("Release IL")]
    public string OptionGroup { get => (string)base.GetValue(OptionGroupProperty); set => base.SetValue(OptionGroupProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CornerRadiusProperty;

    [MirrorVerified("Release IL")]
    public CornerRadius CornerRadius { get => (CornerRadius)base.GetValue(CornerRadiusProperty); set => base.SetValue(CornerRadiusProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CommandProperty;

    [MirrorVerified("Release IL")]
    public ICommand Command { get => (ICommand)base.GetValue(CommandProperty); set => base.SetValue(CommandProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CommandParameterProperty;

    [MirrorVerified("Release IL")]
    public object CommandParameter { get => base.GetValue(CommandParameterProperty); set => base.SetValue(CommandParameterProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty CommandTargetProperty;

    [MirrorVerified("Release IL")]
    public IInputElement CommandTarget { get => (IInputElement)base.GetValue(CommandTargetProperty); set => base.SetValue(CommandTargetProperty, value); }

    [MirrorVerified("Release IL")]
    private bool IsDesignMode => DesignerProperties.GetIsInDesignMode(this);

    private static readonly DependencyPropertyKey IsPressedPropertyKey;

    private static readonly DependencyPropertyKey IsHighlightedPropertyKey;

    private static readonly DependencyPropertyKey IsExpandVisiblePropertyKey;

    public static readonly RoutedEvent PopupOpenedEvent;

    public static readonly RoutedEvent CheckedEvent;

    public static readonly RoutedEvent UncheckedEvent;

    public static readonly RoutedEvent PreviewClickEvent;

    internal static readonly RoutedEvent PreviewClickInternalEvent;

    private const string PopupTemplateName = "PART_Popup";

    private const string ButtonBorderName = "PART_ButtonDropDownBorder";

    private const string ButtonImageName = "PART_ButtonImage";

    private const string ButtonContentName = "PART_ButtonContent";

    private const string ButtonExpandName = "PART_ButtonExpand";

    private const string MenuItemStyleKey = "ButtonDropDownMenuItem";

    private const string ButtonDropDownStyleKey = "ButtonDropDown";

    private const string PartPopupContent = "PART_PopupContent";

    private const string PartExpandInlineName = "PART_ButtonExpandInline";

    private ButtonBorder m_ButtonBorder;

    private FrameworkElement m_ButtonContent;

    private FrameworkElement m_ButtonExpand;

    private FrameworkElement m_ButtonExpandInline;

    private Control m_PopupContentControl;

    private Rect m_ExpandBounds = Rect.Empty;

    private Rect m_CommandBounds = Rect.Empty;

    private Point m_MouseDownPosition = new Point(double.MaxValue, double.MaxValue);

    private DispatcherTimer m_DelayPopupOpenTimer;

    private DispatcherTimer m_DelayPopupCloseTimer;

    private DispatcherTimer m_LivePreviewOpenTimer;

    private bool m_RenderBorder = true;

    private static Size _FixedSmallImageSize;

    private AccessText m_AccessText;

    private bool _RaiseUndoPreview;

    public static readonly RoutedEvent PreviewOpenPopupEvent;

    private ButtonDropDown m_HighlightedChild;

    private bool m_ShowKeyTips;

    private KeyTipsAdorner m_KeyTipsAdorner;

    private Size m_ImageFixedSize;

    private EventHandler m_CanExecuteEventHandler;

    private bool m_CanExecute = true;

    private bool IsOnApplicationMenu
    {
        get
        {
            for (DependencyObject parent = Parent; parent != null; parent = LogicalTreeHelper.GetParent(parent))
            {
                if (parent is ApplicationMenu)
                {
                    return true;
                }
            }
            return false;
        }
    }

    private bool ShowLivePreviewImmediately
    {
        get
        {
            if (Parent is Gallery)
            {
                return ((Gallery)Parent).ImmediateLivePreview;
            }
            return true;
        }
    }

    private bool ShouldPreventOpenPopup
    {
        get
        {
            RoutedEventArgs e = new RoutedEventArgs(PreviewOpenPopupEvent);
            RaiseEvent(e);
            return e.Handled;
        }
    }

    protected virtual bool HasVisibleItems
    {
        get
        {
            if (Items.Count > 0 && ItemsSource != null)
            {
                return true;
            }
            if (Items.Count > 0)
            {
                foreach (object item in (IEnumerable)Items)
                {
                    if (item is UIElement && ((UIElement)item).Visibility != Visibility.Collapsed)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }

    private bool IsUsingInlineExpand
    {
        get
        {
            if (IsSimpleHeader && InlineExpand && m_ButtonExpandInline != null)
            {
                return ExpandPosition == eExpandPosition.Bottom;
            }
            return false;
        }
    }

    protected ButtonDropDown HighlightedChild
    {
        get
        {
            return m_HighlightedChild;
        }
        set
        {
            if (m_HighlightedChild != null)
            {
                m_HighlightedChild.IsSelected = false;
            }
            m_HighlightedChild = value;
            if (m_HighlightedChild != null)
            {
                m_HighlightedChild.IsSelected = true;
            }
        }
    }

    internal bool ShowKeyTips
    {
        get
        {
            return m_ShowKeyTips;
        }
        set
        {
            if (m_ShowKeyTips != value)
            {
                m_ShowKeyTips = value;
                if (m_ShowKeyTips)
                {
                    m_ShowKeyTips = false;
                    if (m_Popup != null)
                    {
                        UIElement elementForAdorning = GetElementForAdorning();
                        if (elementForAdorning != null)
                        {
                            m_KeyTipsAdorner = new KeyTipsAdorner(elementForAdorning);
                            AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(elementForAdorning);
                            if (adornerLayer != null)
                            {
                                adornerLayer.Add(m_KeyTipsAdorner);
                                m_KeyTipsAdorner.ContextObject = this;
                                m_ShowKeyTips = true;
                            }
                        }
                    }
                }
                else if (m_KeyTipsAdorner != null && m_Popup != null)
                {
                    UIElement elementForAdorning2 = GetElementForAdorning();
                    if (elementForAdorning2 != null)
                    {
                        AdornerLayer adornerLayer2 = AdornerLayer.GetAdornerLayer(elementForAdorning2);
                        if (adornerLayer2 != null)
                        {
                            adornerLayer2.Remove(m_KeyTipsAdorner);
                        }
                    }
                    m_KeyTipsAdorner.ContextObject = null;
                    m_KeyTipsAdorner = null;
                }
            }
        }
    }

    private bool IsInOptionGroup
    {
        get
        {
            string optionGroup = OptionGroup;
            if (optionGroup == null || optionGroup == "")
            {
                return false;
            }
            return true;
        }
    }

    internal bool RenderBorder
    {
        get
        {
            return m_RenderBorder;
        }
        set
        {
            m_RenderBorder = value;
            UpdateBorderBehavior();
        }
    }

    private Size ImageFixedSize
    {
        get
        {
            return m_ImageFixedSize;
        }
        set
        {
            m_ImageFixedSize = value;
            if (m_ButtonImage != null)
            {
                if (LayoutHelpers.IsEmpty(m_ImageFixedSize))
                {
                    m_ButtonImage.MaxWidth = double.PositiveInfinity;
                    m_ButtonImage.MaxHeight = double.PositiveInfinity;
                }
                else
                {
                    m_ButtonImage.MaxWidth = m_ImageFixedSize.Width;
                    m_ButtonImage.MaxHeight = m_ImageFixedSize.Height;
                }
            }
        }
    }

    protected override bool IsEnabledCore
    {
        get
        {
            if (base.IsEnabledCore)
            {
                return CanExecute;
            }
            return false;
        }
    }

    private bool CanExecute
    {
        get
        {
            return m_CanExecute;
        }
        set
        {
            if (m_CanExecute != value)
            {
                m_CanExecute = value;
                CoerceValue(UIElement.IsEnabledProperty);
            }
        }
    }

    [Category("Behavior")]
    public event RoutedEventHandler PreviewClick
    {
        add
        {
            AddHandler(PreviewClickEvent, value);
        }
        remove
        {
            RemoveHandler(PreviewClickEvent, value);
        }
    }

    [Category("Behavior")]
    public event RoutedEventHandler Click
    {
        add
        {
            AddHandler(ClickEvent, value);
        }
        remove
        {
            RemoveHandler(ClickEvent, value);
        }
    }

    [Category("Behavior")]
    public event RoutedEventHandler PopupOpened
    {
        add
        {
            AddHandler(PopupOpenedEvent, value);
        }
        remove
        {
            RemoveHandler(PopupOpenedEvent, value);
        }
    }

    [Category("Behavior")]
    public event RoutedEventHandler PopupClosed
    {
        add
        {
            AddHandler(PopupClosedEvent, value);
        }
        remove
        {
            RemoveHandler(PopupClosedEvent, value);
        }
    }

    [Category("Behavior")]
    public event RoutedEventHandler Checked
    {
        add
        {
            AddHandler(CheckedEvent, value);
        }
        remove
        {
            RemoveHandler(CheckedEvent, value);
        }
    }

    [Category("Behavior")]
    public event RoutedEventHandler Unchecked
    {
        add
        {
            AddHandler(UncheckedEvent, value);
        }
        remove
        {
            RemoveHandler(UncheckedEvent, value);
        }
    }

    public event RoutedEventHandler PreviewOpenPopup
    {
        add
        {
            AddHandler(PreviewOpenPopupEvent, value);
        }
        remove
        {
            RemoveHandler(PreviewOpenPopupEvent, value);
        }
    }

    static ButtonDropDown()
    {
        _FixedSmallImageSize = new Size(16.0, 16.0);
        PreviewOpenPopupEvent = EventManager.RegisterRoutedEvent("PreviewOpenPopup", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(ButtonDropDown));
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ButtonDropDown), new FrameworkPropertyMetadata(typeof(ButtonDropDown)));
        FrameworkElement.FocusVisualStyleProperty.OverrideMetadata(typeof(ButtonDropDown), new FrameworkPropertyMetadata(null));
        ClickEvent = EventManager.RegisterRoutedEvent("Click", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ButtonDropDown));
        PreviewClickInternalEvent = EventManager.RegisterRoutedEvent("PreviewClickInternal", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ButtonDropDown));
        PreviewClickEvent = EventManager.RegisterRoutedEvent("PreviewClick", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(ButtonDropDown));
        CheckedEvent = EventManager.RegisterRoutedEvent("Checked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ButtonDropDown));
        UncheckedEvent = EventManager.RegisterRoutedEvent("Unchecked", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ButtonDropDown));
        PopupOpenedEvent = EventManager.RegisterRoutedEvent("PopupOpened", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ButtonDropDown));
        PopupClosedEvent = EventManager.RegisterRoutedEvent("PopupClosed", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ButtonDropDown));
        EventManager.RegisterClassHandler(typeof(ButtonDropDown), BasePopupControl.IsSelectedChangedEvent, new RoutedPropertyChangedEventHandler<bool>(OnParentControlIsSelectedChanged));
        EventManager.RegisterClassHandler(typeof(ButtonDropDown), AccessKeyManager.AccessKeyPressedEvent, new AccessKeyPressedEventHandler(OnAccessKeyPressed));
        IsPopupOpenProperty = DependencyProperty.Register("IsPopupOpen", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsPopupOpenChanged, CoerceIsPopupOpen));
        RoleProperty = DependencyProperty.Register("Role", typeof(eButtonRole), typeof(ButtonDropDown), new FrameworkPropertyMetadata(eButtonRole.SplitButton, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender, OnRoleChanged));
        PartVisibilityProperty = DependencyProperty.Register("PartVisibility", typeof(eButtonPartVisibility), typeof(ButtonDropDown), new FrameworkPropertyMetadata(eButtonPartVisibility.ImageAndHeader, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsParentArrange));
        IsCheckableProperty = DependencyProperty.Register("IsCheckable", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false));
        IsPressedPropertyKey = DependencyProperty.RegisterReadOnly("IsPressed", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false));
        IsPressedProperty = IsPressedPropertyKey.DependencyProperty;
        PopupPlacementProperty = DependencyProperty.Register("PopupPlacement", typeof(ePopupPlacement), typeof(ButtonDropDown), new FrameworkPropertyMetadata(ePopupPlacement.Right, FrameworkPropertyMetadataOptions.AffectsRender, OnPopupPlacementChanged));
        PopupPlacementTargetProperty = DependencyProperty.Register("PopupPlacementTarget", typeof(UIElement), typeof(ButtonDropDown), new FrameworkPropertyMetadata(null));
        IsHighlightedPropertyKey = DependencyProperty.RegisterReadOnly("IsHighlighted", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false, OnIsHighlightedChanged));
        IsHighlightedProperty = IsHighlightedPropertyKey.DependencyProperty;
        IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal, OnIsCheckedChanged));
        StaysOpenOnClickProperty = DependencyProperty.Register("StaysOpenOnClick", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false));
        ImageProperty = DependencyProperty.Register("Image", typeof(object), typeof(ButtonDropDown), new FrameworkPropertyMetadata(null, OnImageChanged));
        ImageSmallProperty = DependencyProperty.Register("ImageSmall", typeof(object), typeof(ButtonDropDown), new FrameworkPropertyMetadata(null, OnImageChanged));
        UseSmallImageProperty = DependencyProperty.Register("UseSmallImage", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false, OnUseSmallImageChanged));
        RenderImagePropertyKey = DependencyProperty.RegisterReadOnly("RenderImage", typeof(object), typeof(ButtonDropDown), new FrameworkPropertyMetadata(null));
        RenderImageProperty = RenderImagePropertyKey.DependencyProperty;
        CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ButtonDropDown), new FrameworkPropertyMetadata(new CornerRadius(2.0), FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender));
        ImagePositionProperty = DependencyProperty.Register("ImagePosition", typeof(eButtonImagePosition), typeof(ButtonDropDown), new FrameworkPropertyMetadata(eButtonImagePosition.Left, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        ExpandPositionProperty = DependencyProperty.Register("ExpandPosition", typeof(eExpandPosition), typeof(ButtonDropDown), new FrameworkPropertyMetadata(eExpandPosition.Right, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnExpandPositionChanged));
        IsSelectedProperty = Selector.IsSelectedProperty.AddOwner(typeof(ButtonDropDown), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsSelectedChanged));
        IsPopupAnimationSuspendedProperty = DependencyProperty.Register("IsPopupAnimationSuspended", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false));
        ContentExpandsProperty = DependencyProperty.Register("ContentExpands", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
        IsExpandVisiblePropertyKey = DependencyProperty.RegisterReadOnly("IsExpandVisible", typeof(Visibility), typeof(ButtonDropDown), new FrameworkPropertyMetadata(Visibility.Collapsed));
        IsExpandVisibleProperty = IsExpandVisiblePropertyKey.DependencyProperty;
        ExpandVisibilityProperty = DependencyProperty.Register("ExpandVisibility", typeof(eExpandVisibility), typeof(ButtonDropDown), new FrameworkPropertyMetadata(eExpandVisibility.Auto, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnExpandVisibilityChanged));
        CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(ButtonDropDown), new FrameworkPropertyMetadata(null, OnCommandChanged));
        CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(ButtonDropDown), new FrameworkPropertyMetadata(null));
        CommandTargetProperty = DependencyProperty.Register("CommandTarget", typeof(IInputElement), typeof(ButtonDropDown), new FrameworkPropertyMetadata(null));
        PopupTypeProperty = DependencyProperty.Register("PopupType", typeof(eDropDownType), typeof(ButtonDropDown), new FrameworkPropertyMetadata(eDropDownType.Popup, OnPopupTypeChanged));
        InputGestureTextProperty = DependencyProperty.Register("InputGestureText", typeof(string), typeof(ButtonDropDown), new FrameworkPropertyMetadata(string.Empty, OnInputGestureTextChanged, CoerceInputGestureText));
        ColorClassProperty = DependencyProperty.Register("ColorClass", typeof(string), typeof(ButtonDropDown), new FrameworkPropertyMetadata(RibbonColors.ButtonClass, FrameworkPropertyMetadataOptions.AffectsRender));
        OptionGroupProperty = DependencyProperty.Register("OptionGroup", typeof(string), typeof(ButtonDropDown), new FrameworkPropertyMetadata((object)""));
        WrapLabelProperty = DependencyProperty.Register("WrapLabel", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));
        InlineExpandProperty = DependencyProperty.Register("InlineExpand", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender, OnInlineExpandChanged));
        FocusChangeKeepsPopupOpenProperty = DependencyProperty.Register("FocusChangeKeepsPopupOpen", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false));
        IsSimpleHeaderPropertyKey = DependencyProperty.RegisterReadOnly("IsSimpleHeader", typeof(bool), typeof(ButtonDropDown), new FrameworkPropertyMetadata(false));
        IsSimpleHeaderProperty = IsSimpleHeaderPropertyKey.DependencyProperty;
        KeyboardNavigation.DirectionalNavigationProperty.OverrideMetadata(typeof(ButtonDropDown), new FrameworkPropertyMetadata(KeyboardNavigationMode.Local));
        KeyboardNavigation.TabNavigationProperty.OverrideMetadata(typeof(ButtonDropDown), new FrameworkPropertyMetadata(KeyboardNavigationMode.Local));
        ToolTipService.IsEnabledProperty.OverrideMetadata(typeof(ButtonDropDown), new FrameworkPropertyMetadata(null, CoerceToolTipIsEnabled));
    }

    public ButtonDropDown()
    {
        IsEnabledChanged += OnIsEnabledChanged;
    }

    private static void OnImageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ButtonDropDown buttonDropDown = d as ButtonDropDown;
        if (d != null)
        {
            buttonDropDown.OnImageChanged();
        }
    }

    private void OnImageChanged()
    {
        if (UseSmallImage)
        {
            if (ImageSmall == null)
            {
                ImageFixedSize = _FixedSmallImageSize;
            }
        }
        else if (!LayoutHelpers.IsEmpty(ImageFixedSize))
        {
            ImageFixedSize = default;
        }
        UpdateRenderImage();
        UpdateImageEnabledState();
    }

    private void UpdateRenderImage()
    {
        if ((UseSmallImage || Role == eButtonRole.MenuItem) && ImageSmall != null)
        {
            RenderImage = ImageSmall;
        }
        else
        {
            RenderImage = Image;
        }
    }

    private static void OnUseSmallImageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ButtonDropDown buttonDropDown = d as ButtonDropDown;
        if (d != null)
        {
            buttonDropDown.OnImageChanged();
        }
    }

    private void UpdateImageEnabledState()
    {
        if (Image is FrameworkElement)
        {
            FrameworkElement frameworkElement = Image as FrameworkElement;
            if (IsEnabled)
            {
                if (frameworkElement.Opacity != 1.0)
                {
                    frameworkElement.Opacity = 1.0;
                }
            }
            else
            {
                frameworkElement.Opacity = 0.3;
            }
            frameworkElement = ImageSmall as FrameworkElement;
            if (frameworkElement != null)
            {
                if (IsEnabled)
                {
                    if (frameworkElement.Opacity != 1.0)
                    {
                        frameworkElement.Opacity = 1.0;
                    }
                }
                else
                {
                    frameworkElement.Opacity = 0.3;
                }
            }
        }
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (m_Popup != null)
        {
            m_Popup.Closed -= InternalPopupClosed;
            m_Popup.Opened -= Popup_Opened;
        }
        m_Popup = GetTemplateChild("PART_Popup") as Popup;
        m_ButtonBorder = GetTemplateChild("PART_ButtonDropDownBorder") as ButtonBorder;
        m_ButtonContent = GetTemplateChild("PART_ButtonContent") as FrameworkElement;
        m_ButtonImage = GetTemplateChild("PART_ButtonImage") as FrameworkElement;
        m_ButtonExpand = GetTemplateChild("PART_ButtonExpand") as FrameworkElement;
        m_ButtonExpandInline = GetTemplateChild("PART_ButtonExpandInline") as FrameworkElement;
        m_PopupContentControl = GetTemplateChild("PART_PopupContent") as Control;
        m_AccessText = GetTemplateChild("HeaderAccessText") as AccessText;
        if (m_Popup != null)
        {
            m_Popup.Closed += InternalPopupClosed;
            m_Popup.Opened += Popup_Opened;
            m_Popup.PlacementTarget = this;
        }
        if (m_ButtonImage != null && !LayoutHelpers.IsEmpty(m_ImageFixedSize))
        {
            ImageFixedSize = m_ImageFixedSize;
        }
        UpdateExpandTransform();
        UpdatePopupTypeTemplate();
        UpdateBorderBehavior();
        UpdateHeaderContentVisibility();
        UpdateBorderRenderState();
        UpdateExpandVisibility();
    }

    protected override void OnHeaderChanged(object oldHeader, object newHeader)
    {
        base.OnHeaderChanged(oldHeader, newHeader);
        if (newHeader is string)
        {
            if (!IsSimpleHeader)
            {
                IsSimpleHeader = true;
            }
        }
        else if (IsSimpleHeader)
        {
            IsSimpleHeader = false;
        }
        UpdateHeaderContentVisibility();
    }

    private void UpdateHeaderContentVisibility()
    {
        Visibility visibility = Visibility.Collapsed;
        if (Header != null && PartVisibility != eButtonPartVisibility.ImageOnly)
        {
            visibility = Visibility.Visible;
        }
        if (m_ButtonContent != null && m_ButtonContent.Visibility != visibility)
        {
            m_ButtonContent.Visibility = visibility;
        }
    }

    private void UpdateExpandTransform()
    {
        if (m_ButtonExpand != null)
        {
            ePopupPlacement popupPlacement = PopupPlacement;
            if (popupPlacement == ePopupPlacement.Right || popupPlacement == ePopupPlacement.Custom)
            {
                m_ButtonExpand.LayoutTransform = null;
                return;
            }
            double angle = 0.0;
            if (popupPlacement == ePopupPlacement.Bottom)
            {
                angle = 90.0;
            }
            else if (popupPlacement == ePopupPlacement.Left)
            {
                angle = 180.0;
            }
            else if (popupPlacement == ePopupPlacement.Top)
            {
                angle = -90.0;
            }
            m_ButtonExpand.LayoutTransform = new RotateTransform(angle);
        }
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (m_ButtonContent is TextBlock && IsSimpleHeader)
        {
            string text = (string)Header;
            if (WrapLabel && m_ButtonContent.Visibility == Visibility.Visible && (ImagePosition == eButtonImagePosition.Top || ImagePosition == eButtonImagePosition.Bottom) && text != null && text.IndexOf(' ') > 0)
            {
                TextBlock textBlock = m_ButtonContent as TextBlock;
                FormattedText formattedText = new FormattedText((string)Header, CultureInfo.CurrentCulture, textBlock.FlowDirection, new Typeface(textBlock.FontFamily, textBlock.FontStyle, textBlock.FontWeight, textBlock.FontStretch), textBlock.FontSize, textBlock.Foreground);
                formattedText.BuildGeometry(new Point(0.0, 0.0));
                double twoLineHeight = Math.Ceiling(formattedText.Height) * 2.0 + 2.0;
                double wrapWidth = Math.Ceiling(formattedText.MinWidth);
                double widthStep = Math.Max(2.0, Math.Ceiling(formattedText.Width * 0.1));
                int attempts = 0;
                do
                {
                    formattedText.MaxTextWidth = wrapWidth;
                    if (formattedText.Height > twoLineHeight)
                    {
                        wrapWidth += widthStep;
                    }
                    attempts++;
                }
                while (formattedText.Height > twoLineHeight && attempts < 11);
                wrapWidth = Math.Ceiling(formattedText.Width);
                double imageWidth = 0.0;
                if (m_ImageFixedSize.Width > 0.0)
                {
                    imageWidth = m_ImageFixedSize.Width;
                }
                else if (Image is Image)
                {
                    Image image = (Image)Image;
                    if (image.IsArrangeValid)
                    {
                        imageWidth = image.ActualWidth;
                    }
                }
                wrapWidth = Math.Max(wrapWidth, imageWidth + 6.0);
                if (m_ButtonExpandInline != null && m_ButtonExpandInline.Visibility == Visibility.Visible)
                {
                    Size desiredSize = m_ButtonExpandInline.DesiredSize;
                    if (desiredSize.Width == 0.0)
                    {
                        m_ButtonExpandInline.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                    }
                    double baseWidth = wrapWidth;
                    desiredSize = m_ButtonExpandInline.DesiredSize;
                    wrapWidth = baseWidth + (desiredSize.Width + 2.0);
                }
                if (wrapWidth % 2.0 != 0.0)
                {
                    wrapWidth++;
                }
                textBlock.Width = wrapWidth;
            }
            else if (!double.IsNaN(m_ButtonContent.Width))
            {
                m_ButtonContent.Width = double.NaN;
            }
        }
        return base.MeasureOverride(constraint);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Size result = base.ArrangeOverride(finalSize);
        m_CommandBounds = Rect.Empty;
        m_ExpandBounds = Rect.Empty;
        Rect val = Rect.Empty;
        FrameworkElement frameworkElement = null;
        if (Role == eButtonRole.SplitButton && m_ButtonExpand != null && (m_ButtonContent != null || m_ButtonImage != null) && (HasVisibleItems || ExpandVisibility == eExpandVisibility.Visible))
        {
            Rect imageBounds = Rect.Empty;
            if (m_ButtonImage != null)
            {
                val = LayoutInformation.GetLayoutSlot(m_ButtonImage);
                frameworkElement = m_ButtonImage.Parent as FrameworkElement;
                if (frameworkElement != null && !LayoutHelpers.IsZero(val.Width) && !LayoutHelpers.IsZero(val.Height))
                {
                    val.Location = frameworkElement.TranslatePoint(val.Location, m_ButtonBorder);
                    imageBounds = val;
                }
            }
            Rect contentBounds = Rect.Empty;
            if (m_ButtonContent != null)
            {
                val = LayoutInformation.GetLayoutSlot(m_ButtonContent);
                frameworkElement = m_ButtonContent.Parent as FrameworkElement;
                if (frameworkElement != null && !LayoutHelpers.IsZero(val.Width) && !LayoutHelpers.IsZero(val.Height))
                {
                    val.Location = frameworkElement.TranslatePoint(val.Location, m_ButtonBorder);
                    contentBounds = val;
                }
            }
            Rect expandBounds = Rect.Empty;
            val = LayoutInformation.GetLayoutSlot(m_ButtonExpand);
            frameworkElement = m_ButtonExpand.Parent as FrameworkElement;
            if (frameworkElement != null)
            {
                val.Location = frameworkElement.TranslatePoint(val.Location, m_ButtonBorder);
                expandBounds = val;
            }
            Rect innerContent = imageBounds;
            innerContent.Union(contentBounds);
            innerContent.Union(expandBounds);
            Size renderSize = m_ButtonBorder.RenderSize;
            if (ContentExpands && !imageBounds.IsEmpty && !contentBounds.IsEmpty)
            {
                Rect r = contentBounds;
                if (ImagePosition == eButtonImagePosition.Top)
                {
                    r.Y += 2.0;
                    r.Height -= 2.0;
                }
                r.Union(expandBounds);
                m_ExpandBounds = GetFullRectangle(r, innerContent, renderSize);
                m_CommandBounds = GetFullRectangle(imageBounds, innerContent, renderSize);
            }
            else
            {
                Rect r2 = imageBounds;
                r2.Union(contentBounds);
                m_ExpandBounds = GetFullRectangle(expandBounds, innerContent, renderSize);
                m_CommandBounds = GetFullRectangle(r2, innerContent, renderSize);
            }
            m_ButtonBorder.ExpandBounds = m_ExpandBounds;
        }
        return result;
    }

    private Rect GetFullRectangle(Rect r, Rect innerContent, Size totalSize)
    {
        if (LayoutHelpers.IsClose(innerContent.Right, r.Right))
        {
            r.Width += totalSize.Width - innerContent.Width - (LayoutHelpers.IsClose(innerContent.X, r.X) ? 0.0 : innerContent.X);
        }
        if (LayoutHelpers.IsClose(innerContent.Bottom, r.Bottom))
        {
            r.Height += totalSize.Height - innerContent.Height - (LayoutHelpers.IsClose(innerContent.Y, r.Y) ? 0.0 : innerContent.Y);
        }
        if (LayoutHelpers.IsClose(innerContent.X, r.X))
        {
            r.X -= innerContent.X;
            r.Width += innerContent.X;
        }
        if (LayoutHelpers.IsClose(innerContent.Y, r.Y))
        {
            r.Y -= innerContent.Y;
        }
        return r;
    }

    protected override void OnVisualParentChanged(DependencyObject oldParent)
    {
        if (GetParent() is ButtonDropDown)
        {
            PopupPlacement = ePopupPlacement.Right;
        }
        else
        {
            PopupPlacement = ePopupPlacement.Bottom;
        }
        base.OnVisualParentChanged(oldParent);
    }

    protected override DependencyObject GetContainerForItemOverride()
    {
        if (ItemsSource != null)
        {
            return base.GetContainerForItemOverride();
        }
        return new ButtonDropDown();
    }

    private static object CoerceToolTipIsEnabled(DependencyObject d, object value)
    {
        ButtonDropDown buttonDropDown = (ButtonDropDown)d;
        if (buttonDropDown.IsPopupOpen)
        {
            return false;
        }
        if (buttonDropDown.Parent is BasePopupControl { CurrentSelection: not null })
        {
            return false;
        }
        return value;
    }

    private void UpdateInactiveButtonPart()
    {
        if (IsEnabled && !IsPopupOpen && Role == eButtonRole.SplitButton && m_ButtonBorder != null && m_ButtonContent != null && m_ButtonImage != null && IsHighlighted)
        {
            if (IsPopupOpen)
            {
                m_ButtonBorder.MouseOverInactiveRect = m_CommandBounds;
                return;
            }
            Rect val = new Rect(RenderSize);
            Point position = Mouse.GetPosition(this);
            if (val.Contains(position))
            {
                if (!m_ExpandBounds.Contains(position))
                {
                    m_ButtonBorder.MouseOverInactiveRect = m_ExpandBounds;
                }
                else if (!m_CommandBounds.Contains(position))
                {
                    m_ButtonBorder.MouseOverInactiveRect = m_CommandBounds;
                }
                else
                {
                    m_ButtonBorder.MouseOverInactiveRect = Rect.Empty;
                }
            }
            else
            {
                m_ButtonBorder.MouseOverInactiveRect = Rect.Empty;
            }
        }
        else if (m_ButtonBorder != null)
        {
            m_ButtonBorder.MouseOverInactiveRect = Rect.Empty;
        }
    }

    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        StopTimer(ref m_DelayPopupCloseTimer);
        UpdateIsPressed();
        if (!RibbonWindow.SiziningWindowInProgress)
        {
            if (Parent is ButtonDropDown)
            {
                ((ButtonDropDown)Parent).ClearChildMouseHighlight();
            }
            SetValue(IsHighlightedPropertyKey, true);
        }
        if (Role == eButtonRole.MenuItem || IsOnApplicationMenu)
        {
            Rect val = new Rect(RenderSize);
            if (val.Contains(e.GetPosition(this)) && !IsPopupOpen)
            {
                OpenOnHoverTimer();
            }
        }
        if (!IsPopupOpen && Parent is BasePopupControl)
        {
            CoerceValue(ToolTipService.IsEnabledProperty);
        }
        if (!RibbonWindow.SiziningWindowInProgress && RaiseLivePreview && IsEnabled)
        {
            SetupLivePreview();
        }
    }

    private void SetupLivePreview()
    {
        if (ShowLivePreviewImmediately)
        {
            InvokeLivePreview();
            return;
        }
        if (m_LivePreviewOpenTimer == null)
        {
            m_LivePreviewOpenTimer = new DispatcherTimer((DispatcherPriority)9);
            m_LivePreviewOpenTimer.Tick += TimerInvokeLivePreview;
        }
        else
        {
            m_LivePreviewOpenTimer.Stop();
        }
        StartTimer(m_LivePreviewOpenTimer);
    }

    private void InvokeLivePreview()
    {
        _RaiseUndoPreview = true;
        if (Parent is Gallery)
        {
            ((Gallery)Parent).ImmediateLivePreview = true;
        }
        if (!Ribbon.IsLivePreviewActive && Parent is FrameworkElement)
        {
            Ribbon.SetIsLivePreviewActive(this, active: true);
            ((FrameworkElement)Parent).MouseLeave += ParentMouseLeave;
        }
        RaiseEvent(new RoutedEventArgs(Ribbon.LivePreviewEvent, this));
    }

    private void ParentMouseLeave(object sender, MouseEventArgs e)
    {
        if (Ribbon.IsLivePreviewActive)
        {
            ((FrameworkElement)sender).MouseLeave -= ParentMouseLeave;
            Ribbon.SetIsLivePreviewActive(this, active: false);
        }
    }

    private void TimerInvokeLivePreview(object sender, EventArgs e)
    {
        InvokeLivePreview();
        StopTimer(ref m_LivePreviewOpenTimer);
    }

    private void OpenOnHoverTimer()
    {
        if (m_DelayPopupOpenTimer == null)
        {
            m_DelayPopupOpenTimer = new DispatcherTimer((DispatcherPriority)9);
            m_DelayPopupOpenTimer.Tick += OnDelayPopupOpen;
        }
        else
        {
            m_DelayPopupOpenTimer.Stop();
        }
        StartTimer(m_DelayPopupOpenTimer);
    }

    private void CloseOnHoverTimer()
    {
        if (m_DelayPopupCloseTimer == null)
        {
            m_DelayPopupCloseTimer = new DispatcherTimer((DispatcherPriority)9);
            m_DelayPopupCloseTimer.Tick += OnDelayPopupClose;
        }
        else
        {
            m_DelayPopupCloseTimer.Stop();
        }
        StartTimer(m_DelayPopupCloseTimer);
    }

    private void OnDelayPopupOpen(object sender, EventArgs e)
    {
        if (HasVisibleItems)
        {
            OpenPopup();
        }
        else
        {
            IsSelected = true;
        }
        StopTimer(ref m_DelayPopupOpenTimer);
    }

    private void OnDelayPopupClose(object sender, EventArgs e)
    {
        IsPopupOpen = false;
        StopTimer(ref m_DelayPopupCloseTimer);
    }

    private void SetButtonHighlight()
    {
        StopTimer(ref m_DelayPopupCloseTimer);
        UpdateIsPressed();
        if (!RibbonWindow.SiziningWindowInProgress && !IsHighlighted)
        {
            if (Parent is ButtonDropDown)
            {
                ((ButtonDropDown)Parent).ClearChildMouseHighlight();
            }
            SetValue(IsHighlightedPropertyKey, true);
        }
        if (Role == eButtonRole.MenuItem || IsOnApplicationMenu)
        {
            new Rect(RenderSize);
            if (!IsPopupOpen)
            {
                OpenOnHoverTimer();
            }
        }
        if (!IsPopupOpen && Parent is BasePopupControl)
        {
            CoerceValue(ToolTipService.IsEnabledProperty);
        }
        if (!RibbonWindow.SiziningWindowInProgress && RaiseLivePreview && IsEnabled)
        {
            SetupLivePreview();
        }
    }

    private void RemoveButtonHighlight()
    {
        StopTimer(ref m_LivePreviewOpenTimer);
        StopTimer(ref m_DelayPopupOpenTimer);
        if (Role == eButtonRole.MenuItem && IsHighlighted && IsPopupOpen)
        {
            CloseOnHoverTimer();
        }
        SetValue(IsHighlightedPropertyKey, false);
        UpdateInactiveButtonPart();
        UpdateIsPressed();
        UpdateBorderRenderState();
        if (_RaiseUndoPreview)
        {
            RaiseEvent(new RoutedEventArgs(Ribbon.UndoLivePreviewEvent, this));
            _RaiseUndoPreview = false;
        }
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (!e.Handled)
        {
            m_MouseDownPosition = e.GetPosition(this);
            HandleMouseDown(e);
            UpdateIsPressed();
        }
        base.OnMouseLeftButtonDown(e);
        UpdateBorderRenderState();
    }

    private void StopTimer(ref DispatcherTimer timer)
    {
        if (timer != null)
        {
            timer.Stop();
            timer = null;
        }
    }

    private void StartTimer(DispatcherTimer timer)
    {
        timer.Interval = TimeSpan.FromMilliseconds((double)SystemParameters.MenuShowDelay);
        timer.Start();
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad tests the source with isinst UIElement before any DependencyObject conversion; the castclass DependencyObject at #5 differs and the as-cast and loop forms tried keep it")]
    private static void OnAccessKeyPressed(object sender, AccessKeyPressedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected override void OnAccessKey(AccessKeyEventArgs e)
    {
        base.OnAccessKey(e);
        if (!e.IsMultiple)
        {
            if (Role == eButtonRole.DropDown)
            {
                ClickHeader();
            }
            else
            {
                InternalOnClick(userInitiated: true);
            }
        }
    }

    [SecurityCritical]
    internal void InternalOnClick(bool userInitiated)
    {
        StopTimer(ref m_LivePreviewOpenTimer);
        _RaiseUndoPreview = false;
        Ribbon.SetIsLivePreviewActive(null, active: false);
        if (IsCheckable || IsInOptionGroup)
        {
            IsChecked = !IsChecked;
        }
        RaiseEvent(new RoutedEventArgs(PreviewClickInternalEvent, this));
        RoutedEventArgs e = new RoutedEventArgs(PreviewClickEvent, this);
        RaiseEvent(e);
        if (!e.Handled)
        {
            if (AutomationPeer.ListenerExists(AutomationEvents.InvokePatternOnInvoked))
            {
                AutomationPeer automationPeer = UIElementAutomationPeer.CreatePeerForElement(this);
                if (automationPeer != null)
                {
                    automationPeer.RaiseAutomationEvent(AutomationEvents.InvokePatternOnInvoked);
                }
            }
            ((DispatcherObject)this).Dispatcher.BeginInvoke(DispatcherPriority.Render, new DispatcherOperationCallback(InvokeClickAfterRender), userInitiated);
        }
    }

    private void FocusOrSelect()
    {
        if (!IsKeyboardFocusWithin)
        {
            Focus();
        }
        if (!IsSelected)
        {
            IsSelected = true;
        }
        if (IsSelected && !IsHighlighted)
        {
            SetValue(IsHighlightedPropertyKey, true);
        }
    }

    [SecurityCritical]
    private object InvokeClickAfterRender(object arg)
    {
        _ = (bool)arg;
        OnClick();
        ExecuteCommand(this);
        return null;
    }

    internal static void ExecuteCommand(ICommandSource commandSource)
    {
        ICommand command = commandSource.Command;
        if (command != null)
        {
            object commandParameter = commandSource.CommandParameter;
            IInputElement inputElement = commandSource.CommandTarget;
            if (inputElement == null && Keyboard.FocusedElement == null)
            {
                inputElement = commandSource as IInputElement;
            }
            if (command is RoutedCommand routedCommand && inputElement != null)
            {
                if (routedCommand.CanExecute(commandParameter, inputElement))
                {
                    routedCommand.Execute(commandParameter, inputElement);
                }
            }
            else if (command.CanExecute(commandParameter))
            {
                command.Execute(commandParameter);
            }
        }
    }

    protected virtual void HandleMouseDown(MouseButtonEventArgs e)
    {
        Rect val = new Rect(default(Point), RenderSize);
        if (IsEnabled && val.Contains(e.GetPosition(this)) && (e.ChangedButton == MouseButton.Left || (e.ChangedButton == MouseButton.Right && IsOnContextMenu)) && ((Role == eButtonRole.SplitButton && !m_ExpandBounds.IsEmpty && m_ExpandBounds.Contains(e.GetPosition(this))) || Role == eButtonRole.DropDown || (Role == eButtonRole.MenuItem && HasVisibleItems)))
        {
            ClickHeader();
        }
        e.Handled = true;
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        if (!e.Handled)
        {
            UpdateIsPressed();
        }
        if (IsEnabled)
        {
            Rect val = new Rect(RenderSize);
            Point position = e.GetPosition(this);
            if ((Role == eButtonRole.SplitButton && m_CommandBounds.Contains(m_MouseDownPosition) && m_CommandBounds.Contains(position)) || (Role == eButtonRole.SplitButton && m_CommandBounds.IsEmpty && val.Contains(m_MouseDownPosition) && val.Contains(position)) || (Role == eButtonRole.MenuItem && !HasVisibleItems))
            {
                InternalOnClick(userInitiated: true);
            }
            e.Handled = true;
        }
        base.OnMouseLeftButtonUp(e);
        UpdateBorderRenderState();
        m_MouseDownPosition = new Point(double.MaxValue, double.MaxValue);
    }

    private void UpdateIsPressed()
    {
        Rect val = new Rect(default(Point), RenderSize);
        if (Mouse.LeftButton == MouseButtonState.Pressed && IsMouseOver && val.Contains(Mouse.GetPosition(this)))
        {
            SetValue(IsPressedPropertyKey, true);
        }
        else
        {
            ClearValue(IsPressedPropertyKey);
        }
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad has one more instruction in the Rect and ternary block (br 79 vs 78 at #7); the expression-statement Rect form and the ternary forms tried do not produce it")]
    protected virtual eButtonRenderingState GetBorderRenderState() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void UpdateBorderRenderState()
    {
        if (m_ButtonBorder == null)
        {
            return;
        }
        eButtonRenderingState borderRenderState = GetBorderRenderState();
        SetButtonBorderState(borderRenderState);
    }

    protected void SetButtonBorderState(eButtonRenderingState state)
    {
        if (m_ButtonBorder.ButtonState != state)
        {
            m_ButtonBorder.ButtonState = state;
        }
    }

    internal void ClickHeader()
    {
        if (IsPopupOpen)
        {
            if (Role != eButtonRole.SplitButton || !IsOnApplicationMenu)
            {
                SetPopupMode(popupMode: false);
                if (!(GetParent() is IPopupParentControl))
                {
                    IsPopupOpen = false;
                }
            }
        }
        else
        {
            OpenPopup();
        }
    }

    protected virtual void SetPopupMode(bool popupMode)
    {
        if (!popupMode && Role == eButtonRole.SplitButton && IsOnApplicationMenu)
        {
            return;
        }
        IPopupParentControl popupParent = GetPopupParent();
        if (popupParent != null && popupParent.IsPopupMode != popupMode)
        {
            popupParent.IsPopupMode = popupMode;
        }
    }

    internal IPopupParentControl GetPopupParent()
    {
        if (Parent is IPopupParentControl)
        {
            return Parent as IPopupParentControl;
        }
        if (TemplatedParent is IPopupParentControl)
        {
            return TemplatedParent as IPopupParentControl;
        }
        ItemsControl itemsControl = ItemsControl.ItemsControlFromItemContainer(this);
        if (itemsControl is IPopupParentControl)
        {
            return itemsControl as IPopupParentControl;
        }
        for (DependencyObject parent = Parent; parent != null; parent = LogicalTreeHelper.GetParent(parent))
        {
            if (parent is IPopupParentControl)
            {
                return parent as IPopupParentControl;
            }
        }
        return null;
    }

    internal object GetParent()
    {
        if (Parent is ButtonDropDown || Parent is IPopupParentControl)
        {
            return Parent;
        }
        if (TemplatedParent is IPopupParentControl)
        {
            return TemplatedParent;
        }
        if (Parent != null)
        {
            return Parent;
        }
        return ItemsControl.ItemsControlFromItemContainer(this);
    }

    internal bool OpenPopup()
    {
        if (ShouldPreventOpenPopup)
        {
            return false;
        }
        if (!IsPopupOpen && (Role == eButtonRole.DropDown || HasVisibleItems))
        {
            IsPopupOpen = true;
            if (!IsKeyboardFocusWithin)
            {
                FocusOrSelect();
            }
            return true;
        }
        return false;
    }

    private void UpdatePopupTypeTemplate()
    {
        if (m_PopupContentControl == null)
        {
            return;
        }
        if (PopupType == eDropDownType.Popup)
        {
            m_PopupContentControl.Template = FindResource(new ComponentResourceKey(typeof(ButtonDropDown), "PopupTypePopupContent")) as ControlTemplate;
        }
        else
        {
            m_PopupContentControl.Template = FindResource(new ComponentResourceKey(typeof(ButtonDropDown), "PopupTypeMenuContent")) as ControlTemplate;
        }
    }

    private static void OnExpandPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ButtonDropDown buttonDropDown = (ButtonDropDown)d;
        if (buttonDropDown.IsSimpleHeader)
        {
            buttonDropDown.UpdateExpandVisibility();
        }
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad calls InlineUIContainer.set_Child through callvirt on a new object where Roslyn emits call (first difference at #15); no source form reproduces it")]
    private void UpdateInlineExpandParent() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad has one more instruction before the PropertyInfo test (brtrue 71 vs 70 at #13); the pattern-local and single-exit forms tried do not add it")]
    private void SetInlineExpandVisibility(Visibility v) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void UpdateExpandVisibility()
    {
        if (ExpandVisibility == eExpandVisibility.Auto)
        {
            if (IsUsingInlineExpand)
            {
                SetValue(IsExpandVisiblePropertyKey, Visibility.Collapsed);
                if (HasVisibleItems)
                {
                    SetInlineExpandVisibility(Visibility.Visible);
                }
                else
                {
                    SetInlineExpandVisibility(Visibility.Collapsed);
                }
                return;
            }
            SetInlineExpandVisibility(Visibility.Collapsed);
            if (HasVisibleItems)
            {
                if (IsExpandVisible != Visibility.Visible)
                {
                    SetValue(IsExpandVisiblePropertyKey, Visibility.Visible);
                }
            }
            else if (IsExpandVisible == Visibility.Visible)
            {
                SetValue(IsExpandVisiblePropertyKey, Visibility.Collapsed);
            }
        }
        else if (IsUsingInlineExpand)
        {
            SetValue(IsExpandVisiblePropertyKey, Visibility.Collapsed);
            if (ExpandVisibility == eExpandVisibility.Hidden)
            {
                m_ButtonExpandInline.Visibility = Visibility.Collapsed;
            }
            else if (ExpandVisibility == eExpandVisibility.Visible)
            {
                m_ButtonExpandInline.Visibility = Visibility.Visible;
            }
        }
        else
        {
            if (m_ButtonExpandInline != null)
            {
                m_ButtonExpandInline.Visibility = Visibility.Collapsed;
            }
            if (ExpandVisibility == eExpandVisibility.Visible && IsExpandVisible != Visibility.Visible)
            {
                SetValue(IsExpandVisiblePropertyKey, Visibility.Visible);
            }
            else if (ExpandVisibility == eExpandVisibility.Hidden && IsExpandVisible == Visibility.Visible)
            {
                SetValue(IsExpandVisiblePropertyKey, Visibility.Collapsed);
            }
        }
    }

    protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnIsKeyboardFocusWithinChanged(e);
        if (GetParent() is ButtonDropDown)
        {
            IsSelected = (bool)e.NewValue;
        }
        else if (GetParent() is IPopupParentControl && !(bool)e.NewValue && IsPopupOpen && !FocusChangeKeepsPopupOpen && FocusManager.GetFocusedElement(FocusManager.GetFocusScope(this)) == null && (!(Keyboard.FocusedElement is ContextMenu) || !(((ContextMenu)Keyboard.FocusedElement).Name == Ribbon.SysQatCustomizeContextMenu)))
        {
            IsPopupOpen = false;
        }
        UpdateBorderRenderState();
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad calls ShowKeyTipsForContext on the Ribbon receiver through callvirt after reading RibbonTab.ParentRibbon (call differs at #15); the null-conditional and guard forms tried differ")]
    private void UpdateKeyTipsState() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected virtual UIElement GetElementForAdorning()
    {
        foreach (object item in (IEnumerable)Items)
        {
            if (item is UIElement && ((UIElement)item).Visibility == Visibility.Visible)
            {
                return item as UIElement;
            }
        }
        return null;
    }

    private UIElement GetKeyTipsParent()
    {
        DependencyObject parent = Parent;
        do
        {
            if (parent is RibbonTab)
            {
                return parent as UIElement;
            }
            if (parent is Ribbon)
            {
                return parent as UIElement;
            }
            if (parent is ButtonDropDown)
            {
                return parent as UIElement;
            }
            if (parent != null)
            {
                parent = LogicalTreeHelper.GetParent(parent);
            }
        }
        while (parent != null);
        return null;
    }

    private static void OnIsPopupOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ButtonDropDown buttonDropDown = (ButtonDropDown)d;
        bool oldValue = (bool)e.OldValue;
        bool flag = (bool)e.NewValue;
        buttonDropDown.StopTimer(ref buttonDropDown.m_DelayPopupOpenTimer);
        buttonDropDown.StopTimer(ref buttonDropDown.m_DelayPopupCloseTimer);
        if (UIElementAutomationPeer.FromElement(buttonDropDown) is ButtonDropDownAutomationPeer buttonDropDownAutomationPeer)
        {
            buttonDropDownAutomationPeer.ResetChildrenCache();
            buttonDropDownAutomationPeer.RaiseExpandCollapseAutomationEvent(oldValue, flag);
        }
        if (flag)
        {
            CommandManager.InvalidateRequerySuggested();
            buttonDropDown.IsSelected = true;
            buttonDropDown.HighlightedChild = null;
            buttonDropDown.SetPopupMode(popupMode: true);
            buttonDropDown.UpdatePopupPlacement();
            buttonDropDown.OnPopupOpened(new RoutedEventArgs(PopupOpenedEvent, buttonDropDown));
        }
        else
        {
            if (buttonDropDown.HighlightedChild != null)
            {
                if (buttonDropDown.HighlightedChild.IsKeyboardFocusWithin)
                {
                    buttonDropDown.Focus();
                }
                if (buttonDropDown.HighlightedChild != null && buttonDropDown.HighlightedChild.IsPopupOpen)
                {
                    buttonDropDown.HighlightedChild.IsPopupOpen = false;
                }
            }
            else if (buttonDropDown.IsKeyboardFocusWithin && buttonDropDown.GetParent() is ButtonDropDown)
            {
                ((ButtonDropDown)buttonDropDown.GetParent()).Focus();
            }
            buttonDropDown.HighlightedChild = null;
            if (buttonDropDown.m_Popup == null)
            {
                buttonDropDown.OnPopupClosed(new RoutedEventArgs(PopupClosedEvent, buttonDropDown));
            }
            if (buttonDropDown.GetParent() is IPopupParentControl && !(buttonDropDown.Parent is ButtonEx))
            {
                buttonDropDown.SetPopupMode(popupMode: false);
            }
        }
        ((DependencyObject)buttonDropDown).CoerceValue(ToolTipService.IsEnabledProperty);
        buttonDropDown.UpdateBorderRenderState();
        buttonDropDown.UpdateInactiveButtonPart();
    }

    protected virtual void UpdatePopupPlacement()
    {
        if (Parent is ApplicationMenu && ((ApplicationMenu)Parent).Items.Contains(this))
        {
            ApplicationMenu applicationMenu = Parent as ApplicationMenu;
            if (applicationMenu.GetTemplateChild("MruBorder") is UIElement uIElement && applicationMenu.HasMruItems)
            {
                m_Popup.PlacementTarget = uIElement;
                m_Popup.Placement = PlacementMode.Relative;
                Popup popup = m_Popup;
                Size renderSize = uIElement.RenderSize;
                popup.Width = renderSize.Width + 2.0;
                Popup popup2 = m_Popup;
                renderSize = uIElement.RenderSize;
                popup2.Height = renderSize.Height + 3.0;
                m_Popup.HorizontalOffset = 1.0;
            }
        }
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Mathcad loads e.OriginalSource (ldarg.1) before it casts sender (castclass at #0 vs ldarg.1 at #1); the sender-first form tried still differs at #1, and the source-first form differs at #0")]
    private static void OnParentControlIsSelectedChanged(object sender, RoutedPropertyChangedEventArgs<bool> e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private static void OnIsSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ButtonDropDown buttonDropDown = (ButtonDropDown)d;
        ((DependencyObject)buttonDropDown).SetValue(IsHighlightedPropertyKey, e.NewValue);
        if ((bool)e.OldValue)
        {
            if (buttonDropDown.IsPopupOpen)
            {
                buttonDropDown.IsPopupOpen = false;
            }
            buttonDropDown.StopTimer(ref buttonDropDown.m_DelayPopupOpenTimer);
            buttonDropDown.StopTimer(ref buttonDropDown.m_DelayPopupCloseTimer);
        }
        buttonDropDown.RaiseEvent(new RoutedPropertyChangedEventArgs<bool>((bool)e.OldValue, (bool)e.NewValue, BasePopupControl.IsSelectedChangedEvent));
    }

    private static object CoerceIsPopupOpen(DependencyObject d, object value)
    {
        if ((bool)value)
        {
            ButtonDropDown buttonDropDown = (ButtonDropDown)d;
            if (!buttonDropDown.IsLoaded)
            {
                buttonDropDown.RegisterToOpenOnLoad();
                return false;
            }
        }
        return value;
    }

    private void RegisterToOpenOnLoad()
    {
        Loaded += OpenOnLoad;
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Its lambda is named <OpenOnLoad>b__330_0 where Mathcad has b__236_0, so the closure ordinal depends on lambdas in other ButtonDropDown members that are not yet in Mathcad order")]
    private void OpenOnLoad(object sender, RoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void OnIsCheckedChanged(DependencyPropertyChangedEventArgs e)
    {
        if ((bool)e.NewValue)
        {
            OnChecked(new RoutedEventArgs(CheckedEvent));
            UpdateOptionGroupState();
        }
        else
        {
            OnUnchecked(new RoutedEventArgs(UncheckedEvent));
        }
        UpdateBorderRenderState();
    }

    private void UpdateOptionGroupState()
    {
        if (!IsInOptionGroup)
        {
            return;
        }
        string optionGroup = OptionGroup;
        IEnumerable enumerable = null;
        if (Parent is ItemsControl)
        {
            enumerable = ((ItemsControl)Parent).Items;
        }
        else if (Parent is Panel)
        {
            enumerable = ((Panel)Parent).Children;
        }
        if (enumerable == null)
        {
            return;
        }
        foreach (object item in enumerable)
        {
            if (item is ButtonDropDown buttonDropDown && buttonDropDown != this && buttonDropDown.OptionGroup == optionGroup && buttonDropDown.IsChecked)
            {
                buttonDropDown.IsChecked = false;
            }
        }
    }

    private static void OnRoleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((ButtonDropDown)d).OnRoleChanged((eButtonRole)e.OldValue, (eButtonRole)e.NewValue);
    }

    private void OnRoleChanged(eButtonRole oldRole, eButtonRole newRole)
    {
        if (newRole == eButtonRole.MenuItem)
        {
            ComponentResourceKey resourceKey = new ComponentResourceKey(typeof(ButtonDropDown), "ButtonDropDownMenuItem");
            Style = (Style)FindResource(resourceKey);
        }
        else if (oldRole == eButtonRole.MenuItem)
        {
            Style = (Style)FindResource(typeof(ButtonDropDown));
        }
        UpdateBorderBehavior();
    }

    private void UpdateBorderBehavior()
    {
        if (Role == eButtonRole.MenuItem)
        {
            if (m_ButtonBorder != null)
            {
                m_ButtonBorder.Animation = false;
            }
        }
        else if (m_ButtonBorder != null)
        {
            m_ButtonBorder.Animation = true;
        }
        if (m_ButtonBorder != null)
        {
            m_ButtonBorder.RenderBorder = m_RenderBorder;
        }
    }

    private static object CoerceInputGestureText(DependencyObject d, object value)
    {
        ButtonDropDown buttonDropDown = (ButtonDropDown)d;
        RoutedCommand routedCommand = buttonDropDown.Command as RoutedCommand;
        if (string.IsNullOrEmpty((string)value) && buttonDropDown.InputGestureText == "" && routedCommand != null)
        {
            InputGestureCollection inputGestures = routedCommand.InputGestures;
            if (inputGestures == null || inputGestures.Count < 1)
            {
                return value;
            }
            for (int i = 0; i < inputGestures.Count; i++)
            {
                if (((IList)inputGestures)[i] is KeyGesture keyGesture)
                {
                    return keyGesture.GetDisplayStringForCulture(CultureInfo.CurrentCulture);
                }
            }
        }
        return value;
    }

    internal void OpenPopupWithKeyboard()
    {
        if (OpenPopup())
        {
            UIElement firstVisible = GetFirstVisible();
            if (firstVisible != null)
            {
                firstVisible.Focus();
            }
        }
    }

    private UIElement GetFirstVisible()
    {
        foreach (object item in (IEnumerable)Items)
        {
            if (item is UIElement && ((UIElement)item).Visibility == Visibility.Visible)
            {
                return item as UIElement;
            }
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("The original converts a bool-valued modifier test to FocusNavigationDirection through an int-width form that the C# source does not express directly; the bit-mask and enum-cast forms tried do not compile to the same shape")]
    protected override void OnKeyDown(KeyEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected virtual void ClearChildMouseHighlight(IEnumerable col)
    {
        foreach (object item in col)
        {
            if (item is ButtonDropDown { IsHighlighted: not false } buttonDropDown)
            {
                buttonDropDown.RemoveButtonHighlight();
            }
        }
    }

    protected override void OnTextInput(TextCompositionEventArgs e)
    {
        base.OnTextInput(e);
        if (!e.Handled && m_KeyTipsAdorner != null && m_KeyTipsAdorner.ProcessTextInput(e))
        {
            ShowKeyTips = false;
        }
    }

    private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((ButtonDropDown)d).OnCommandChanged((ICommand)e.OldValue, (ICommand)e.NewValue);
    }

    private void OnCommandChanged(ICommand oldCommand, ICommand newCommand)
    {
        if (oldCommand != null)
        {
            RemoveCommand(oldCommand);
        }
        if (newCommand != null)
        {
            AddCommand(newCommand);
        }
    }

    private void RemoveCommand(ICommand oldCommand)
    {
        if (oldCommand != null)
        {
            oldCommand.CanExecuteChanged -= m_CanExecuteEventHandler;
            m_CanExecuteEventHandler = null;
        }
        UpdateCanExecute();
    }

    private void AddCommand(ICommand newCommand)
    {
        if (newCommand != null)
        {
            m_CanExecuteEventHandler = CanExecuteChanged;
            newCommand.CanExecuteChanged += m_CanExecuteEventHandler;
        }
        UpdateCanExecute();
    }

    protected virtual void UpdateCanExecute()
    {
        if (Command != null)
        {
            ButtonDropDown buttonDropDown = ItemsControl.ItemsControlFromItemContainer(this) as ButtonDropDown;
            if (!IsDesignMode && (buttonDropDown == null || buttonDropDown.IsPopupOpen))
            {
                object commandParameter = CommandParameter;
                IInputElement inputElement = CommandTarget;
                if (!(Command is RoutedCommand routedCommand))
                {
                    CanExecute = Command.CanExecute(commandParameter);
                }
                else
                {
                    if (inputElement == null)
                    {
                        inputElement = this;
                    }
                    CanExecute = routedCommand.CanExecute(commandParameter, inputElement);
                }
            }
            else
            {
                CanExecute = true;
            }
            IButtonDropDownCommandExtender buttonDropDownCommandExtender = Command as IButtonDropDownCommandExtender;
            if (buttonDropDownCommandExtender == null && Command != null)
            {
                buttonDropDownCommandExtender = RibbonCommandManager.GetExender(Command);
            }
            if (buttonDropDownCommandExtender != null)
            {
                if (buttonDropDownCommandExtender.SyncHeader && buttonDropDownCommandExtender.Header != (string)Header)
                {
                    Header = buttonDropDownCommandExtender.Header;
                }
                if (buttonDropDownCommandExtender.SyncImageSource && buttonDropDownCommandExtender.ImageSource != null && (Image == null || !(Image is Image) || (Image is Image && ((Image)Image).Source != buttonDropDownCommandExtender.ImageSource)))
                {
                    if (IsDesignMode)
                    {
                        if (Image == null && (Header == null || ImagePosition != eButtonImagePosition.Left))
                        {
                            Image = GetDesignTimeImageRepresentation();
                        }
                    }
                    else
                    {
                        Image image = Image as Image;
                        if (image == null)
                        {
                            image = new Image();
                            image.Stretch = Stretch.None;
                        }
                        image.Source = buttonDropDownCommandExtender.ImageSource;
                        Image = image;
                    }
                }
                if (!IsDesignMode && buttonDropDownCommandExtender.SyncImageSmallSource && buttonDropDownCommandExtender.ImageSmallSource != null && (ImageSmall == null || !(ImageSmall is Image) || (ImageSmall is Image && ((Image)ImageSmall).Source != buttonDropDownCommandExtender.ImageSmallSource)))
                {
                    Image image2 = ImageSmall as Image;
                    if (image2 == null)
                    {
                        image2 = new Image();
                        image2.Width = _FixedSmallImageSize.Width;
                        image2.Height = _FixedSmallImageSize.Height;
                    }
                    image2.Source = buttonDropDownCommandExtender.ImageSmallSource;
                    ImageSmall = image2;
                }
            }
            else if (IsDesignMode && Image == null && (Header == null || ImagePosition != eButtonImagePosition.Left))
            {
                Image = GetDesignTimeImageRepresentation();
            }
            if (CommandParameter is IButtonCommandParameter)
            {
                IButtonCommandParameter buttonCommandParameter = CommandParameter as IButtonCommandParameter;
                if (buttonCommandParameter.ValueChanged)
                {
                    IsChecked = buttonCommandParameter.IsChecked;
                    buttonCommandParameter.ValueChanged = false;
                }
            }
        }
        else
        {
            CanExecute = true;
        }
    }

    private object GetDesignTimeImageRepresentation()
    {
        return new Rectangle
        {
            Fill = Brushes.CornflowerBlue,
            StrokeThickness = 1.0,
            Stroke = Brushes.RoyalBlue,
            Width = 16.0,
            Height = 16.0
        };
    }
}
