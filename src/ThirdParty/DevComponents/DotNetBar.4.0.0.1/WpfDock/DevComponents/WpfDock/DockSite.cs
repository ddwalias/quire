#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using Quire.DevComponents.WpfDock.Primitives;
using Quire.DevComponents.WpfDock.themes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class DockSite
{
    [MirrorVerified("Release IL")]
    protected override Size MeasureOverride(Size constraint) => MeasureArrange(constraint, false);

    [MirrorVerified("Release IL")]
    private UIElementCollection m_Children;

    [MirrorVerified("Release IL")]
    internal void AddSplitPanel(SplitPanel p) => m_Children.Add(p);

    [MirrorVerified("Release IL")]
    internal void RemoveSplitPanel(SplitPanel p) => m_Children.Remove(p);

    [MirrorVerified("Release IL")]
    protected override Visual GetVisualChild(int index) => m_Children[index];

    [MirrorVerified("Release IL")]
    protected virtual void OnBeforeDockingStarts(DockRoutedEventArgs e) => base.RaiseEvent(e);

    [MirrorVerified("Release IL")]
    private UIElement GetDockHint(eDockHintSide dh) => new DockHint(dh);

    [MirrorVerified("Release IL")]
    private void DockWindowSelectorLostMouseCapture(object sender, MouseEventArgs e) => ReleaseDockSelectorAdorner(false);

    [MirrorVerified("Release IL")]
    private void SaveCurrentDockInfo(DockWindowGroup source) => SaveCurrentDockInfo(source, source, false);

    [MirrorVerified("Release IL")]
    protected virtual void OnAfterDocked(DockRoutedEventArgs dockRoutedEventArgs) => base.RaiseEvent(dockRoutedEventArgs);

    [MirrorVerified("Release IL")]
    protected virtual void OnBeforeDocked(BeforeDockedRoutedEventArgs dockEndsArgs) => base.RaiseEvent(dockEndsArgs);

    [MirrorVerified("Release IL")]
    private void SelectDifferentTab(DockWindowGroup dg) => dg.SelectDifferentTab();

    [MirrorVerified("Release IL")]
    public bool FloatWindow(DockWindow dw) => FloatWindow(dw, eEventActionSource.Code, true);

    [MirrorVerified("Release IL")]
    public bool FloatWindow(DockWindowGroup dg) => FloatWindow(dg, Rect.Empty, eEventActionSource.Code, true);

    [MirrorVerified("Release IL")]
    private List<FloatingWindow> m_FloatingWindows;

    [MirrorVerified("Release IL")]
    internal void FloatingWindowClosed(FloatingWindow floatingWindow) => m_FloatingWindows.Remove(floatingWindow);

    [MirrorVerified("Release IL")]
    public SplitPanel CreateSplitPanel(DockWindowGroup group) => CreateSplitPanel(group, GetDockSize(group));

    [MirrorVerified("Release IL")]
    private SplitPanel CreateSplitPanel(SplitPanel group) => CreateSplitPanel(group, double.NaN);

    [MirrorVerified("Release IL")]
    public void RestoreLastDockPosition(DockWindowGroup dg) => RestoreLastDockPosition(dg, false);

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindowGroup group, eDockSide dockSide, bool fullSize) => DockWindow(group, dockSide, fullSize, eEventActionSource.Code, true);

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindow dw, eDockSide dockSide) => DockWindow(dw, dockSide, eEventActionSource.Code, true);

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindow dw, eDockSide dockSide, eEventActionSource actionSource, bool raiseEvents) => DockWindow(dw, dockSide, false, actionSource, raiseEvents);

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindow dw, DockWindowGroup referenceGroup, eDockSide dockSide) => DockWindow(dw, referenceGroup, dockSide, eEventActionSource.Code, true);

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindowGroup group, eDockSide dockSide) => DockWindow(group, dockSide, eEventActionSource.Code, true);

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindowGroup group, eDockSide dockSide, eEventActionSource actionSource, bool raiseEvents) => DockWindow(group, dockSide, false, actionSource, raiseEvents);

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindowGroup group, DockWindowGroup referenceGroup, eDockSide dockSide) => DockWindow(group, referenceGroup, dockSide, eEventActionSource.Code, true);

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindowGroup group, DockWindowGroup referenceGroup, eDockSide dockSide, eEventActionSource actionSource, bool raiseEvents) => DockWindowInternal(group, referenceGroup, dockSide, actionSource, raiseEvents);

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindowGroup group, SplitPanel sp, eDockSide dockSide) => DockWindow(group, sp, dockSide, eEventActionSource.Code, true);

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindowGroup group, SplitPanel sp, eDockSide dockSide, eEventActionSource actionSource, bool raiseEvents) => DockWindowInternal(group, sp, dockSide, actionSource, raiseEvents);

    [MirrorVerified("Release IL")]
    public void UpdateIsDocument(DockWindowGroup group) => UpdateIsDocument(group, IsDockedAsDocument(group));

    [MirrorVerified("Release IL")]
    public void Detach(DockWindowGroup group) => Detach(group, true);

    [MirrorVerified("Release IL")]
    internal void SetAutoHide(DockWindow dw, bool autoHide, eEventActionSource actionSource) => SetAutoHide(dw, autoHide, actionSource, true);

    [MirrorVerified("Release IL")]
    public List<FloatingWindow> GetFloatingWindows() => m_FloatingWindows;

    [MirrorVerified("Release IL")]
    private void GetDockWindows(List<DockWindow> list, IDockWindowGroup parent) => list.AddRange(parent.WindowItems);

    [MirrorVerified("Release IL")]
    internal void OpenAutoHidePopup(DockWindow dw) => OpenAutoHidePopup(dw, false);

    [MirrorVerified("Release IL")]
    private static void DockWindowActivated(object sender, RoutedEventArgs e) => ((DockSite)sender).OnDockWindowActivated(e.OriginalSource as DockWindow);

    [MirrorVerified("Release IL")]
    private void OnDockWindowActivated(DockWindow dockWindow) => ActiveDockWindow = dockWindow;

    [MirrorVerified("Release IL")]
    private static void DockWindowDeactivated(object sender, RoutedEventArgs e) => ((DockSite)sender).OnDockWindowDeactivated(e.OriginalSource as DockWindow);

    [MirrorVerified("Release IL")]
    private ColorFactory GetColorFactory(Color baseColor) => new ColorBlendFactory(baseColor);

    [MirrorVerified("Release IL")]
    private static void OnLicenseKeyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((DockSite)d).OnLicenseKeyChanged();

    [MirrorVerified("Release IL")]
    private void OnLicenseKeyChanged() => WinApi.ValidateLicenseKey(LicenseKey);

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty DockHintOverlayProperty;

    [MirrorVerified("Release IL")]
    public bool DockHintOverlay { get => (bool)base.GetValue(DockHintOverlayProperty); set => base.SetValue(DockHintOverlayProperty, value); }

    [MirrorVerified("Release IL")]
    private bool _IgnoreLoadLayoutElementNotFoundErrors;

    [MirrorVerified("Release IL")]
    public bool IgnoreLoadLayoutElementNotFoundErrors { get => _IgnoreLoadLayoutElementNotFoundErrors; set => _IgnoreLoadLayoutElementNotFoundErrors = value; }

    [MirrorVerified("Release IL")]
    private DockLocalization m_SystemText;

    [MirrorVerified("Release IL")]
    public DockLocalization SystemText => m_SystemText;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SplitPanelsProperty;

    [MirrorVerified("Release IL")]
    public SplitPanelCollection SplitPanels => (SplitPanelCollection)base.GetValue(SplitPanelsProperty);

    [MirrorVerified("Release IL")]
    protected override int VisualChildrenCount => m_Children.Count;

    [MirrorVerified("Release IL")]
    private Rect m_DocumentRect;

    [MirrorVerified("Release IL")]
    public Rect DocumentRect => m_DocumentRect;

    [MirrorVerified("Release IL")]
    private bool m_IsDockingInProgress;

    [MirrorVerified("Release IL")]
    public bool IsDockingInProgress => m_IsDockingInProgress;

    [MirrorVerified("Release IL")]
    private bool IsDesignMode => DesignerProperties.GetIsInDesignMode(this);

    [MirrorVerified("Release IL")]
    public string Layout { get => GetDockSiteLayoutSerializer().SaveLayout(this); set => GetDockSiteLayoutSerializer().LoadLayout(this, value); }

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey ActiveDockWindowPropertyKey;

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ActiveDockWindowProperty;

    [MirrorVerified("Release IL")]
    public DockWindow ActiveDockWindow { get => (DockWindow)base.GetValue(ActiveDockWindowProperty); internal set => base.SetValue(ActiveDockWindowPropertyKey, value); }

    [MirrorVerified("Release IL")]
    protected override global::System.Collections.IEnumerator LogicalChildren => m_Children.GetEnumerator();

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty LicenseKeyProperty;

    [MirrorVerified("Release IL")]
    public string LicenseKey { get => (string)base.GetValue(LicenseKeyProperty); set => base.SetValue(LicenseKeyProperty, value); }

    [MirrorVerified("Release IL")]
    private double DpiMultiplier
    {
        get
        {
            double multiplier = 1.0;
            Point resolution = LayoutHelpers.GetResolution(this);
            if (resolution.Y != 96.0)
            {
                multiplier += (resolution.Y - 96.0) / 96.0;
            }

            return multiplier;
        }
    }

    [MirrorVerified("Release IL")]
    private bool AnimationEnabled
    {
        get
        {
            if (SystemParameters.PowerLineStatus == PowerLineStatus.Online && SystemParameters.ClientAreaAnimation && RenderCapability.Tier > 0 && !IsDesignMode)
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
    internal IDockOperations DockOperations
    {
        get
        {
            return _DockOperations;
        }
        set
        {
            if (_DockOperations != value)
            {
                _DockOperations = value;
            }
        }
    }
    [MirrorVerified("Release IL")]
    private static void OnDockHintOverlayChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
    {
        if (o is DockSite dockSite)
        {
            dockSite.OnDockHintOverlayChanged((bool)e.OldValue, (bool)e.NewValue);
        }
    }

    [MirrorVerified("Release IL")]
    protected virtual void OnDockHintOverlayChanged(bool oldValue, bool newValue)
    {
        if (!newValue)
        {
            if (_DockHintWindow != null)
            {
                _DockHintWindow.Close();
                _DockHintWindow = null;
            }
        }
        else
        {
            DockHintWindow dockHintWindow = new DockHintWindow();
            _DockHintWindow = dockHintWindow;
        }
    }

    [MirrorVerified("Release IL")]
    private void DockSiteUnloaded(object sender, RoutedEventArgs e)
    {
        if (_DockHintWindow != null)
        {
            _DockHintWindow.Close();
            _DockHintWindow = null;
        }
        if (m_DragWindow != null)
        {
            m_DragWindow.Close();
            m_DragWindow.KeyDown -= DragWindowKeyDown;
            m_DragWindow = null;
        }
    }

    [MirrorVerified("Release IL")]
    [AttachedPropertyBrowsableForChildren]
    public static Dock GetDock(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        return (Dock)((DependencyObject)element).GetValue(DockProperty);
    }

    [MirrorVerified("Release IL")]
    public static void SetDock(UIElement element, Dock d)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        ((DependencyObject)element).SetValue(DockProperty, (object)d);
    }

    [MirrorVerified("Release IL")]
    private static void OnDockChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SplitPanel splitPanel)
        {
            Dock dock = (Dock)e.NewValue;
            splitPanel.Orientation = ((dock == Dock.Left || dock == Dock.Right) ? Orientation.Vertical : Orientation.Horizontal);
        }
        if (d is UIElement uIElement)
        {
            uIElement.RaiseEvent(new RoutedEventArgs(DockChangedEvent));
        }
    }

    [MirrorVerified("Release IL")]
    [AttachedPropertyBrowsableForChildren]
    public static double GetDockSize(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        return (double)((DependencyObject)element).GetValue(DockSizeProperty);
    }

    [MirrorVerified("Release IL")]
    public static void SetDockSize(UIElement element, double d)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        ((DependencyObject)element).SetValue(DockSizeProperty, (object)d);
    }

    [MirrorVerified("Release IL")]
    private static void DockSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        UIElement uIElement = (UIElement)d;
        if (uIElement != null)
        {
            uIElement.InvalidateMeasure();
            if (VisualTreeHelper.GetParent(uIElement) is UIElement parentElement)
            {
                parentElement.InvalidateMeasure();
            }
        }
    }

    [MirrorVerified("Release IL")]
    public static bool GetIsDocument(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        return (bool)((DependencyObject)element).GetValue(IsDocumentProperty);
    }

    [MirrorVerified("Release IL")]
    public static void SetIsDocument(UIElement element, bool doc)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        ((DependencyObject)element).SetValue(IsDocumentProperty, (object)doc);
    }

    [MirrorVerified("Release IL")]
    private static void OnDocumentPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is UIElement uIElement)
        {
            uIElement.RaiseEvent(new RoutedEventArgs(IsDocumentChangedEvent));
        }
    }

    [MirrorVerified("Release IL")]
    public static bool GetSaveLayout(UIElement element)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        return (bool)((DependencyObject)element).GetValue(SaveLayoutProperty);
    }

    [MirrorVerified("Release IL")]
    public static void SetSaveLayout(UIElement element, bool saveLayout)
    {
        if (element == null)
        {
            throw new ArgumentNullException("element");
        }
        ((DependencyObject)element).SetValue(SaveLayoutProperty, (object)saveLayout);
    }

    [MirrorVerified("Release IL")]
    private void CreateNewDockHintAdorner(AdornerLayer adornerLayer, UIElement adornedElement, DockWindowGroup dockWindowGroup)
    {
        if (m_DockHintAdorner != null)
        {
            RemoveAdorner(m_DockHintAdorner);
            m_DockHintAdorner = null;
        }
        m_DockHintAdorner = new DockSiteAdorner((_DockHintWindow == null) ? adornedElement : _DockHintWindow.GetElementToAdorn());
        m_DockHintAdorner.RealAdornedElement = adornedElement;
        if (dockWindowGroup.CanDockBottom)
        {
            m_DockHintAdorner.DockHintBottom = GetDockHint(eDockHintSide.Bottom);
        }
        if (dockWindowGroup.CanDockTop)
        {
            m_DockHintAdorner.DockHintTop = GetDockHint(eDockHintSide.Top);
        }
        if (dockWindowGroup.CanDockLeft)
        {
            m_DockHintAdorner.DockHintLeft = GetDockHint(eDockHintSide.Left);
        }
        if (dockWindowGroup.CanDockRight)
        {
            m_DockHintAdorner.DockHintRight = GetDockHint(eDockHintSide.Right);
        }
        if (dockWindowGroup.CanDockAsDocument)
        {
            m_DockHintAdorner.DockHintAllSides = GetDockHint(eDockHintSide.AllSidesAndCenter);
        }
        else
        {
            m_DockHintAdorner.DockHintAllSides = GetDockHint(eDockHintSide.AllSides);
        }
        adornerLayer.Add(m_DockHintAdorner);
    }

    [MirrorVerified("Release IL")]
    private AdornerLayer GetDockHintAdornerLayer()
    {
        AdornerLayer adornerLayer = null;
        if (DockHintOverlay)
        {
            if (_DockHintWindow == null)
            {
                DockHintWindow dockHintWindow = new DockHintWindow();
                _DockHintWindow = dockHintWindow;
            }
            Point val = PointToScreen(new Point(0.0, 0.0));
            _DockHintWindow.Left = val.X;
            _DockHintWindow.Top = val.Y;
            _DockHintWindow.Width = ActualWidth;
            _DockHintWindow.Height = ActualHeight;
            if (!_DockHintWindow.IsVisible)
            {
                _DockHintWindow.Show();
            }
            adornerLayer = _DockHintWindow.GetAdornerLayer();
        }
        else
        {
            adornerLayer = AdornerLayer.GetAdornerLayer(this);
        }

        return adornerLayer;
    }

    [MirrorVerified("Release IL")]
    private void DragWindowKeyDown(object sender, KeyEventArgs e)
    {
        if ((int)e.Key == 13)
        {
            CancelWindowDocking();
        }
    }

    [MirrorVerified("Release IL")]
    private bool IsDockableAsDocumentOnly(DockWindowGroup group)
    {
        if (group.CanDockAsDocument && !group.CanDockLeft && !group.CanDockRight && !group.CanDockTop)
        {
            return !group.CanDockBottom;
        }
        return false;
    }

    [MirrorVerified("Release IL")]
    internal FloatingWindow GetFloatingWindow(UIElement elem)
    {
        if (elem == null)
        {
            return null;
        }
        while (elem != null)
        {
            if (elem is FloatingWindow)
            {
                return elem as FloatingWindow;
            }
            elem = LogicalTreeHelper.GetParent(elem) as UIElement;
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    public bool GetIsDocumentElement(UIElement elem)
    {
        if (GetIsDocument(elem))
        {
            return true;
        }
        UIElement uIElement = elem;
        do
        {
            uIElement = LogicalTreeHelper.GetParent(uIElement) as UIElement;
            if (uIElement != null && GetIsDocument(uIElement))
            {
                return true;
            }
        }
        while (uIElement != null && !(uIElement is DockSite));
        return false;
    }

    [MirrorVerified("Release IL")]
    private UIElement GetDockedElementAt(Point mp, bool enumDocuments, bool enumFloating, bool enumDocumentsOnly)
    {
        if (!enumDocumentsOnly)
        {
            foreach (SplitPanel childPanel in SplitPanels)
            {
                Rect layoutSlot = LayoutInformation.GetLayoutSlot(childPanel);
                if (layoutSlot.Contains(mp))
                {
                    Point p = childPanel.PointFromScreen(PointToScreen(mp));
                    return childPanel.GetDockedElementAt(p);
                }
            }
        }
        if (enumDocuments && Content is SplitPanel)
        {
            SplitPanel splitPanel = Content as SplitPanel;
            Rect nextSlot = LayoutInformation.GetLayoutSlot(splitPanel);
            if (nextSlot.Contains(mp))
            {
                Point panelPoint = splitPanel.PointFromScreen(PointToScreen(mp));
                return splitPanel.GetDockedElementAt(panelPoint);
            }
        }
        if (enumFloating)
        {
            Point val = PointToScreen(mp);
            foreach (FloatingWindow floatingWindow in m_FloatingWindows)
            {
                Rect slotRect = new Rect(floatingWindow.Left, floatingWindow.Top, floatingWindow.Width, floatingWindow.Height);
                if (slotRect.Contains(val))
                {
                    if (floatingWindow.Content is DockWindowGroup)
                    {
                        return floatingWindow.Content as DockWindowGroup;
                    }
                    if (floatingWindow.Content is SplitPanel)
                    {
                        SplitPanel obj = floatingWindow.Content as SplitPanel;
                        Point childPoint = obj.PointFromScreen(val);
                        return obj.GetDockedElementAt(childPoint);
                    }
                }
            }
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    public void ReleaseDockSelectorAdorner(bool applySelection)
    {
        if (m_DockSelectorAdorner == null)
        {
            return;
        }
        DockWindowSelector dockWindowSelector = m_DockSelectorAdorner.DockWindowSelector;
        dockWindowSelector.LostMouseCapture -= DockWindowSelectorLostMouseCapture;
        if (applySelection)
        {
            DockWindow dockWindow = null;
            if (dockWindowSelector.SelectedItem != null)
            {
                dockWindow = ((DockWindowInfo)dockWindowSelector.SelectedItem).DockWindow;
            }
            else if (dockWindowSelector.SelectedToolWindow != null)
            {
                dockWindow = dockWindowSelector.SelectedToolWindow.DockWindow;
            }
            if (dockWindow != null)
            {
                if (dockWindow.IsAutoHide)
                {
                    dockWindow.AutoHideOpen = true;
                }
                dockWindow.IsSelected = true;
                dockWindow.FocusContent();
            }
        }
        AdornerLayer.GetAdornerLayer(this).Remove(m_DockSelectorAdorner);
        m_DockSelectorAdorner = null;
    }

    [MirrorVerified("Release IL")]
    private void DockSelectorNavigate(bool back)
    {
        if (m_DockSelectorAdorner == null)
        {
            CreateDockSelectorAdorner();
            m_DockSelectorAdorner.DockWindowSelector.NavigateForward();
        }
        else if (back)
        {
            m_DockSelectorAdorner.DockWindowSelector.NavigateBack();
        }
        else
        {
            m_DockSelectorAdorner.DockWindowSelector.NavigateForward();
        }
    }

    [MirrorVerified("Release IL")]
    private void CreateDockSelectorAdorner()
    {
        DockSelectorAdorner dockSelectorAdorner = new DockSelectorAdorner(this);
        dockSelectorAdorner.DockWindowSelector.ActiveFilesLabel = SystemText.DockSelectorActiveFilesText;
        dockSelectorAdorner.DockWindowSelector.ActiveToolWindowsLabel = SystemText.DockSelectorActiveToolWindowsText;
        foreach (DockWindow dockWindow in GetDockWindows())
        {
            if (dockWindow.Visibility != Visibility.Visible)
            {
                continue;
            }
            if (GetIsDocument(dockWindow))
            {
                DockWindowInfo dockWindowInfo = DockWindowInfo.FromDockWindow(dockWindow);
                dockSelectorAdorner.DockWindowSelector.Items.Add(dockWindowInfo);
                if (dockWindow.IsKeyboardFocusWithin)
                {
                    dockSelectorAdorner.DockWindowSelector.SelectedItem = dockWindowInfo;
                }
            }
            else
            {
                dockSelectorAdorner.DockWindowSelector.ToolWindows.Add(DockWindowInfo.FromDockWindow(dockWindow));
            }
        }
        AdornerLayer.GetAdornerLayer(this).Add(dockSelectorAdorner);
        m_DockSelectorAdorner = dockSelectorAdorner;
        dockSelectorAdorner.DockWindowSelector.LostMouseCapture += DockWindowSelectorLostMouseCapture;
        Mouse.Capture(dockSelectorAdorner.DockWindowSelector, CaptureMode.SubTree);
        dockSelectorAdorner.UpdateLayout();
    }

    [MirrorVerified("Release IL")]
    public void CancelWindowDocking()
    {
        if (m_IsDockingInProgress)
        {
            EndDockWindowDrag(cancel: true);
            ReleaseMouseCapture();
        }
    }

    [MirrorVerified("Release IL")]
    private void SaveCurrentDockInfo(DockWindow dw)
    {
        DockWindowGroup dockWindowGroup = dw.Parent as DockWindowGroup;
        dw.LastDockWindowGroupId = "";
        if (dockWindowGroup != null)
        {
            dw.LastDockWindowGroupId = dockWindowGroup.Id;
            dw.LastDockedSize = SplitPanel.GetRelativeSize(dockWindowGroup);
            SplitPanel splitPanel = dockWindowGroup.Parent as SplitPanel;
            while (splitPanel != null)
            {
                if (splitPanel.Parent is DockSite)
                {
                    break;
                }

                splitPanel = splitPanel.Parent as SplitPanel;
            }
            if (splitPanel != null)
            {
                dw.LastDock = GetDock(splitPanel);
            }
            else
            {
                dw.LastDock = Dock.Right;
            }
        }
    }

    [MirrorVerified("Release IL")]
    private string GetPreviousReferenceId(int index, SplitPanel parent)
    {
        if (index == 0)
        {
            return "";
        }
        return GetReferenceId(index, parent, -1);
    }

    [MirrorVerified("Release IL")]
    private string GetNextReferenceId(int index, SplitPanel parent)
    {
        if (index == parent.Children.Count - 1)
        {
            return "";
        }
        return GetReferenceId(index, parent, 1);
    }

    [MirrorVerified("Release IL")]
    private string GetReferenceId(int index, SplitPanel parent, int direction)
    {
        int num = 0;
        if (direction > 0)
        {
            num = parent.Children.Count - 1;
        }
        do
        {
            index += direction;
            UIElement uIElement = parent.Children[index];
            if (uIElement.Visibility == Visibility.Visible)
            {
                if (uIElement is SplitPanel)
                {
                    return ((SplitPanel)uIElement).Id;
                }
                if (uIElement is DockWindowGroup)
                {
                    return ((DockWindowGroup)uIElement).Id;
                }
            }
        }
        while (index != num);
        return "";
    }

    [MirrorVerified("Release IL")]
    private void EndDockWindowDrag(bool cancel)
    {
        try
        {
            if (_DockHintWindow == null)
            {
                DoubleAnimation doubleAnimation = new DoubleAnimation(0.0, new Duration(TimeSpan.FromMilliseconds(300L)));
                doubleAnimation.Completed += m_DockHintAdorner.AnimationCompleteCleanup;
                DockSiteAdorner dockHintAdorner = m_DockHintAdorner;
                m_DockHintAdorner = null;
                dockHintAdorner.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
            }
            else
            {
                RemoveAdorner(m_DockHintAdorner);
                m_DockHintAdorner = null;
                _DockHintWindow.Hide();
            }
            m_DragWindow.Hide();
            DockPositionInfo dockPositionInfo = m_CurrentDockPosition;
            if (dockPositionInfo != null && (dockPositionInfo.PositionInfo & eDockInfo.Float) == eDockInfo.Float && !m_DragDockWindowGroup.CanFloat)
            {
                dockPositionInfo = null;
            }
            if (!cancel && dockPositionInfo != null)
            {
                eDockSide dockSide = eDockSide.Left;
                if (CanConvertDockInfoToDockSide(dockPositionInfo.PositionInfo))
                {
                    dockSide = GetDockSideFromDockHint(dockPositionInfo.PositionInfo);
                }
                BeforeDockedRoutedEventArgs e = new BeforeDockedRoutedEventArgs(BeforeDockedEvent, this, m_DragSelectedTabOnly ? m_DragDockWindowGroup.SelectedItem : m_DragDockWindowGroup, eEventActionSource.Mouse, (dockPositionInfo.PositionInfo & eDockInfo.Float) == eDockInfo.Float, dockSide, dockPositionInfo.MouseOverGroup);
                OnBeforeDocked(e);
                cancel = e.Cancel;
            }
            else if (dockPositionInfo == null)
            {
                cancel = true;
            }
            if (!cancel && _DockOperations != null)
            {
                _DockOperations.BeginDockOperation((dockPositionInfo.PositionInfo & eDockInfo.Float) == eDockInfo.Float);
            }
            if (!cancel && m_DragSelectedTabOnly)
            {
                if (_DockOperations != null)
                {
                    m_DragDockWindowGroup = _DockOperations.TearOffSelectedDockWindow(m_DragDockWindowGroup);
                }
                else
                {
                    DockWindowGroup dockWindowGroup = new DockWindowGroup();
                    object selectedItem = m_DragDockWindowGroup.SelectedItem;
                    SelectDifferentTab(m_DragDockWindowGroup);
                    SaveCurrentDockInfo(m_DragDockWindowGroup, dockWindowGroup, saveAsTab: true);
                    m_DragDockWindowGroup.Items.Remove(selectedItem);
                    dockWindowGroup.Items.Add(selectedItem);
                    m_DragDockWindowGroup = dockWindowGroup;
                }
            }
            if (!cancel && dockPositionInfo != null)
            {
                if (dockPositionInfo.MouseOverGroup == null || dockPositionInfo.MouseOverGroup == m_DragDockWindowGroup)
                {
                    if ((dockPositionInfo.PositionInfo & eDockInfo.Float) == eDockInfo.Float)
                    {
                        if (_DockOperations != null)
                        {
                            _DockOperations.FloatWindow(m_DragDockWindowGroup, dockPositionInfo.DockRect);
                        }
                        else
                        {
                            FloatWindow(m_DragDockWindowGroup, dockPositionInfo.DockRect, eEventActionSource.Mouse, raiseDockEvents: false);
                        }
                    }
                    else if (_DockOperations != null)
                    {
                        _DockOperations.DockWindow(m_DragDockWindowGroup, GetDockSideFromDockHint(dockPositionInfo.PositionInfo), (dockPositionInfo.PositionInfo & eDockInfo.Outer) == eDockInfo.Outer);
                    }
                    else
                    {
                        DockWindow(m_DragDockWindowGroup, GetDockSideFromDockHint(dockPositionInfo.PositionInfo), (dockPositionInfo.PositionInfo & eDockInfo.Outer) == eDockInfo.Outer, eEventActionSource.Mouse, raiseEvents: false);
                    }
                }
                else if (_DockOperations != null)
                {
                    _DockOperations.DockWindow(m_DragDockWindowGroup, dockPositionInfo.MouseOverGroup, GetDockSideFromDockHint(dockPositionInfo.PositionInfo));
                }
                else
                {
                    DockWindow(m_DragDockWindowGroup, dockPositionInfo.MouseOverGroup, GetDockSideFromDockHint(dockPositionInfo.PositionInfo), eEventActionSource.Mouse, raiseEvents: false);
                }
                if (_DockOperations != null)
                {
                    _DockOperations.EndDockOperation();
                }
            }
            else if (m_DragDockWindowGroup.IsFloating)
            {
                GetFloatingWindow(m_DragDockWindowGroup).Show();
            }
            OnAfterDocked(new DockRoutedEventArgs(AfterDockedEvent, this, m_DragDockWindowGroup, eEventActionSource.Mouse));
            m_CurrentDockPosition = null;
        }
        finally
        {
            m_IsDockingInProgress = false;
            m_DragDockWindowGroup = null;
        }
    }

    [MirrorVerified("Release IL")]
    public bool FloatWindow(DockWindow dw, eEventActionSource eventSource, bool raiseDockEvents)
    {
        DockWindowGroup dockWindowGroup = dw.Parent as DockWindowGroup;
        if (dockWindowGroup != null && dockWindowGroup.VisibleItemsCount == 1)
        {
            return FloatWindow(dw.Parent as DockWindowGroup, Rect.Empty, eventSource, raiseDockEvents);
        }
        if (raiseDockEvents)
        {
            BeforeDockedRoutedEventArgs e = new BeforeDockedRoutedEventArgs(BeforeDockedEvent, this, dw, eventSource, isFloating: true, eDockSide.Left, null);
            OnBeforeDocked(e);
            if (e.Cancel)
            {
                return false;
            }
        }
        if (dockWindowGroup != null)
        {
            if (dockWindowGroup.SelectedItem == dw)
            {
                SelectDifferentTab(dockWindowGroup);
            }
            dockWindowGroup.Items.Remove(dw);
        }
        DockWindowGroup otherGroup = new DockWindowGroup();
        if (dockWindowGroup != null)
        {
            SaveCurrentDockInfo(dockWindowGroup, otherGroup, saveAsTab: true);
        }
        otherGroup.Items.Add(dw);
        otherGroup.SelectedItem = dw;
        FloatWindow(otherGroup, Rect.Empty, eventSource, raiseDockEvents: false);
        if (raiseDockEvents)
        {
            DockRoutedEventArgs dockRoutedEventArgs = new DockRoutedEventArgs(AfterDockedEvent, this, dw, eventSource);
            OnAfterDocked(dockRoutedEventArgs);
        }
        return true;
    }

    [MirrorVerified("Release IL")]
    public bool FloatWindow(DockWindowGroup dg, Rect floatingRect, eEventActionSource eventSource, bool raiseDockEvents)
    {
        if ((!dg.CanFloat && !dg.IsFloating) || IsDesignMode)
        {
            return false;
        }
        if (raiseDockEvents)
        {
            BeforeDockedRoutedEventArgs e = new BeforeDockedRoutedEventArgs(BeforeDockedEvent, this, dg, eventSource, isFloating: true, eDockSide.Left, null);
            OnBeforeDocked(e);
            if (e.Cancel)
            {
                return false;
            }
        }
        FloatingWindow floatingWindow = null;
        if (!dg.IsFloating)
        {
            if (dg.Parent != null)
            {
                SaveCurrentDockInfo(dg);
            }
            Detach(dg);
            floatingWindow = new FloatingWindow();
            m_FloatingWindows.Add(floatingWindow);
            Window window = Window.GetWindow(this);
            if (window != null)
            {
                floatingWindow.Owner = window;
            }
            floatingWindow.DockSite = this;
            floatingWindow.Content = dg;
            floatingWindow.CanClose = dg.CanClose;
            Binding binding = new Binding("SelectedContentHeader");
            binding.Source = dg;
            BindingOperations.SetBinding(floatingWindow, Window.TitleProperty, binding);
            dg.IsFloating = true;
        }
        else
        {
            floatingWindow = GetFloatingWindow(dg);
        }
        if (floatingRect.IsEmpty)
        {
            floatingRect = dg.FloatingRect;
        }
        floatingWindow.Width = floatingRect.Width;
        floatingWindow.Height = floatingRect.Height;
        floatingWindow.Left = floatingRect.Left;
        floatingWindow.Top = floatingRect.Top;
        floatingWindow.Show();
        if (raiseDockEvents)
        {
            DockRoutedEventArgs dockRoutedEventArgs = new DockRoutedEventArgs(AfterDockedEvent, this, dg, eventSource);
            OnAfterDocked(dockRoutedEventArgs);
        }
        return true;
    }

    [MirrorVerified("Release IL")]
    private bool CanConvertDockInfoToDockSide(eDockInfo di)
    {
        if ((di & eDockInfo.Bottom) != 0)
        {
            return true;
        }
        if ((di & eDockInfo.Left) != 0)
        {
            return true;
        }
        if ((di & eDockInfo.Right) != 0)
        {
            return true;
        }
        if ((di & eDockInfo.Tab) != 0)
        {
            return true;
        }
        if ((di & eDockInfo.Top) != 0)
        {
            return true;
        }
        return false;
    }

    [MirrorVerified("Release IL")]
    private eDockSide GetDockSideFromDockHint(eDockInfo di)
    {
        if ((di & eDockInfo.Bottom) != 0)
        {
            return eDockSide.Bottom;
        }
        if ((di & eDockInfo.Left) != 0)
        {
            return eDockSide.Left;
        }
        if ((di & eDockInfo.Right) != 0)
        {
            return eDockSide.Right;
        }
        if ((di & eDockInfo.Tab) != 0)
        {
            return eDockSide.Tab;
        }
        if ((di & eDockInfo.Top) != 0)
        {
            return eDockSide.Top;
        }
        throw new InvalidCastException("Cannot convert eDockInfo di to eDockSide since it contains invalid value.");
    }

    [MirrorVerified("Release IL")]
    private void RemoveAdorner(DockSiteAdorner da)
    {
        if (da != null)
        {
            AdornerLayer adornerLayer = null;
            if (_DockHintWindow != null)
            {
                adornerLayer = _DockHintWindow.GetAdornerLayer();
            }
            else if (da.Parent is AdornerLayer)
            {
                adornerLayer = da.Parent as AdornerLayer;
            }
            else
            {
                adornerLayer = AdornerLayer.GetAdornerLayer(this);
            }
            adornerLayer.Remove(da);
        }
    }

    [MirrorVerified("Release IL")]
    public SplitPanel CreateSplitPanel(DockWindowGroup group, double size)
    {
        SplitPanel splitPanel = new SplitPanel();
        splitPanel.Children.Add(group);
        if (!double.IsNaN(size))
        {
            SetDockSize(splitPanel, size);
        }
        return splitPanel;
    }

    [MirrorVerified("Release IL")]
    private SplitPanel CreateSplitPanel(SplitPanel sp, double size)
    {
        SplitPanel splitPanel = new SplitPanel();
        splitPanel.Children.Add(sp);
        if (!double.IsNaN(size))
        {
            SetDockSize(splitPanel, size);
        }
        return splitPanel;
    }

    [MirrorVerified("Release IL")]
    public void RestoreLastDockPosition(DockWindowGroup dg, bool focusSelectedDockWindow)
    {
        bool flag = false;
        if (dg.IsFloating)
        {
            FloatingWindow floatingWindow = GetFloatingWindow(dg);
            if (floatingWindow != null && floatingWindow.IsActive)
            {
                ActivateParentWindow();
            }
        }
        if (dg.LastDockReferenceId == "")
        {
            flag = DockWindow(dg, dg.LastDockSide, dg.LastDockIsFullSizeDock);
        }
        else
        {
            UIElement dockElementFromId = GetDockElementFromId(dg.LastDockReferenceId);
            if (dockElementFromId == null)
            {
                flag = DockWindow(dg, dg.LastDockSide);
            }
            else
            {
                if (dockElementFromId is DockWindowGroup)
                {
                    flag = DockWindow(dg, dockElementFromId as DockWindowGroup, dg.LastDockReference);
                }
                else if (dockElementFromId is SplitPanel)
                {
                    flag = DockWindow(dg, dockElementFromId as SplitPanel, dg.LastDockReference);
                }
                if ((flag & focusSelectedDockWindow) && dockElementFromId is DockWindowGroup)
                {
                    if (((DockWindowGroup)dockElementFromId).SelectedDockWindow != null)
                    {
                        ((DockWindowGroup)dockElementFromId).SelectedDockWindow.Focus();
                    }
                    focusSelectedDockWindow = false;
                }
            }
        }
        if ((focusSelectedDockWindow & flag) && dg.SelectedDockWindow != null)
        {
            dg.SelectedDockWindow.FocusContent();
        }
    }

    [MirrorVerified("Release IL")]
    private void ActivateParentWindow()
    {
        Window window = Window.GetWindow(this);
        if (window != null && !window.IsActive)
        {
            window.Activate();
        }
    }

    [MirrorVerified("Release IL")]
    private void RestoreLastDockPosition(DockWindow dw)
    {
        DockWindowGroup referenceGroup = GetDockElementFromId(dw.LastDockWindowGroupId) as DockWindowGroup;
        if (referenceGroup == null)
        {
            DockWindowGroup parentGroup = dw.ParentGroup;
            referenceGroup = new DockWindowGroup();
            Detach(dw);
            referenceGroup.Items.Add(dw);
            if (!DockWindow(referenceGroup, GetDockSideFromDock(dw.LastDock)))
            {
                Detach(dw);
                parentGroup.Items.Add(dw);
            }
            else
            {
                RemoveEmptyElements(parentGroup);
            }
        }
        else
        {
            DockWindowGroup previousGroup = dw.ParentGroup;
            DockWindowGroup newGroup = new DockWindowGroup();
            Detach(dw);
            newGroup.Items.Add(dw);
            if (!DockWindow(newGroup, referenceGroup, eDockSide.Tab))
            {
                Detach(dw);
                previousGroup.Items.Add(dw);
            }
            else
            {
                RemoveEmptyElements(previousGroup);
            }
        }
    }

    [MirrorVerified("Release IL")]
    private void RemoveEmptyElements(DockWindowGroup referenceGroup)
    {
        if (referenceGroup.Items.Count > 0)
        {
            return;
        }

        Detach(referenceGroup);
    }

    [MirrorVerified("Release IL")]
    private UIElement GetDockElementFromId(string id)
    {
        if (id == "")
        {
            return null;
        }
        SplitPanel splitPanel = Content as SplitPanel;
        SplitPanel[] array = new SplitPanel[SplitPanels.Count + ((splitPanel != null) ? 1 : 0)];
        SplitPanels.CopyTo(array, 0);
        if (splitPanel != null)
        {
            array[array.Length - 1] = splitPanel;
        }
        SplitPanel[] panelsArray = array;
        foreach (SplitPanel childPanel in panelsArray)
        {
            if (childPanel.Id == id)
            {
                return childPanel;
            }
            UIElement dockElementFromId = GetDockElementFromId(childPanel, id);
            if (dockElementFromId != null)
            {
                return dockElementFromId;
            }
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    private UIElement GetDockElementFromId(SplitPanel panel, string id)
    {
        foreach (UIElement child in panel.Children)
        {
            if (child is DockWindowGroup dockWindowGroup && dockWindowGroup.Id == id)
            {
                return dockWindowGroup;
            }
            if (child is SplitPanel splitPanel)
            {
                if (splitPanel.Id == id)
                {
                    return splitPanel;
                }
                UIElement dockElementFromId = GetDockElementFromId(splitPanel, id);
                if (dockElementFromId != null)
                {
                    return dockElementFromId;
                }
            }
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindowGroup group, eDockSide dockSide, bool fullSize, eEventActionSource actionSource, bool raiseEvents)
    {
        BeforeDockedRoutedEventArgs e = new BeforeDockedRoutedEventArgs(BeforeDockedEvent, this, group, actionSource, isFloating: false, dockSide, null);
        if (dockSide == eDockSide.Tab)
        {
            if (!group.CanDockAsDocument)
            {
                return false;
            }
            OnBeforeDocked(e);
            if (e.Cancel)
            {
                return false;
            }
            Detach(group);
            DockWindowGroup dockWindowGroup = FindTargetDockDocumentGroup();
            if (dockWindowGroup != null)
            {
                object[] array = new object[group.Items.Count];
                group.Items.CopyTo(array, 0);
                object[] panelsArray = array;
                foreach (object obj in panelsArray)
                {
                    group.Items.Remove(obj);
                    dockWindowGroup.Items.Add(obj);
                }
            }
            else
            {
                Content = CreateSplitPanel(group);
            }
            UpdateIsDocument();
            OnAfterDocked(new DockRoutedEventArgs(AfterDockedEvent, this, group, actionSource));
            return true;
        }
        Dock dockFromDockSide = GetDockFromDockSide(dockSide);
        if ((dockFromDockSide == Dock.Left && !group.CanDockLeft) || (dockFromDockSide == Dock.Bottom && !group.CanDockBottom) || (dockFromDockSide == Dock.Right && !group.CanDockRight) || (dockFromDockSide == Dock.Top && !group.CanDockTop))
        {
            return false;
        }
        OnBeforeDocked(e);
        if (e.Cancel)
        {
            return false;
        }
        SplitPanel splitPanel = null;
        if (group.Parent is SplitPanel && ((SplitPanel)group.Parent).Children.Count == 1)
        {
            splitPanel = group.Parent as SplitPanel;
            Detach(splitPanel);
        }
        else
        {
            Detach(group);
            splitPanel = CreateSplitPanel(group);
        }
        group.IsFloating = false;
        if (fullSize)
        {
            SplitPanels.Insert(0, splitPanel);
        }
        else
        {
            SplitPanels.Add(splitPanel);
        }
        SetDock(splitPanel, dockFromDockSide);
        group.InvalidateMeasure();
        if (AnimationEnabled)
        {
            DoubleAnimation animation = new DoubleAnimation(0.0, 1.0, new Duration(TimeSpan.FromMilliseconds(350L)), FillBehavior.Stop);
            group.BeginAnimation(UIElement.OpacityProperty, animation);
        }
        OnAfterDocked(new DockRoutedEventArgs(AfterDockedEvent, this, group, actionSource));
        return true;
    }

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindow dw, DockWindowGroup referenceGroup, eDockSide dockSide, eEventActionSource actionSource, bool raiseEvents)
    {
        DockWindowGroup parentGroup = dw.ParentGroup;
        DockWindowGroup dockWindowGroup = new DockWindowGroup();
        int insertIndex = -1;
        if (parentGroup != null)
        {
            insertIndex = parentGroup.Items.IndexOf(dockWindowGroup);
        }
        Detach(dw);
        dockWindowGroup.Items.Add(dw);
        if (!DockWindowInternal(dockWindowGroup, referenceGroup, dockSide, actionSource, raiseEvents))
        {
            Detach(dw);
            if (parentGroup != null)
            {
                parentGroup.Items.Insert(insertIndex, dw);
            }

            return false;
        }
        return true;
    }

    [MirrorVerified("Release IL")]
    public bool DockWindow(DockWindow dw, eDockSide dockSide, bool fullSize, eEventActionSource actionSource, bool raiseEvents)
    {
        DockWindowGroup parentGroup = dw.ParentGroup;
        DockWindowGroup dockWindowGroup = new DockWindowGroup();
        int insertIndex = -1;
        if (parentGroup != null)
        {
            insertIndex = parentGroup.Items.IndexOf(dockWindowGroup);
        }
        Detach(dw);
        dockWindowGroup.Items.Add(dw);
        if (!DockWindow(dockWindowGroup, dockSide, fullSize, actionSource, raiseEvents))
        {
            Detach(dw);
            if (parentGroup != null)
            {
                parentGroup.Items.Insert(insertIndex, dw);
            }

            return false;
        }
        return true;
    }

    [MirrorVerified("Release IL")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void UpdateIsDocument()
    {
        if (Content is SplitPanel sp)
        {
            UpdateIsDocument(sp, isDocument: true);
        }
    }

    [MirrorVerified("Release IL")]
    internal void UpdateIsDocument(SplitPanel sp, bool isDocument)
    {
        SetIsDocument(sp, isDocument);
        foreach (UIElement child in sp.Children)
        {
            SetIsDocument(child, isDocument);
            if (child is DockWindowGroup)
            {
                UpdateIsDocument(child as DockWindowGroup, isDocument);
            }
            else if (child is SplitPanel)
            {
                UpdateIsDocument(child as SplitPanel, isDocument);
            }
        }
    }

    [MirrorVerified("Release IL")]
    private void UpdateIsDocument(DockWindowGroup group, bool isDocument)
    {
        SetIsDocument(group, isDocument);
        foreach (object item in (IEnumerable)group.Items)
        {
            UIElement element = item as UIElement;
            if (item != null)
            {
                SetIsDocument(element, isDocument);
            }
        }
    }

    [MirrorVerified("Release IL")]
    private bool IsDockedAsDocument(DockWindowGroup group)
    {
        if (group == null)
        {
            return false;
        }
        for (SplitPanel splitPanel = group.Parent as SplitPanel; splitPanel != null; splitPanel = splitPanel.Parent as SplitPanel)
        {
            if (Content == splitPanel)
            {
                return true;
            }
        }
        return false;
    }

    [MirrorVerified("Release IL")]
    private void Detach(DockWindowGroup group, bool pruneRedundantPanels)
    {
        if (group.Parent == null)
        {
            return;
        }
        if (group.Parent is SplitPanel)
        {
            SplitPanel splitPanel = group.Parent as SplitPanel;
            splitPanel.Children.Remove(group);
            if (splitPanel.Children.Count == 0)
            {
                Detach(splitPanel);
            }
            else if (splitPanel.VisibleItemsCount == 0)
            {
                splitPanel.UpdateAutoVisibility();
            }
            else if (pruneRedundantPanels && splitPanel.Parent is SplitPanel && (((SplitPanel)splitPanel.Parent).Orientation == splitPanel.Orientation || splitPanel.Children.Count == 1))
            {
                SplitPanel childPanel = splitPanel.Parent as SplitPanel;
                int num = childPanel.Children.IndexOf(splitPanel);
                UIElement[] array = new UIElement[splitPanel.Children.Count];
                splitPanel.Children.CopyTo(array, 0);
                splitPanel.Children.Clear();
                for (int i = 0; i < array.Length; i++)
                {
                    childPanel.Children.Insert(num + i, array[i]);
                }
                Detach(splitPanel);
            }
        }
        else if (group.Parent is FloatingWindow)
        {
            FloatingWindow floatingWindow = group.Parent as FloatingWindow;
            group.FloatingRect = new Rect(floatingWindow.Left, floatingWindow.Top, floatingWindow.Width, floatingWindow.Height);
            floatingWindow.Content = null;
            floatingWindow.Close();
            group.IsFloating = false;
        }
        else if (group.Parent is DockSite)
        {
            ((DockSite)group.Parent).Content = null;
        }
        UpdateIsDocument(group);
    }

    [MirrorVerified("Release IL")]
    public void Detach(SplitPanel sp)
    {
        if (sp.Parent == null)
        {
            return;
        }
        if (sp.Parent is SplitPanel)
        {
            SplitPanel splitPanel = sp.Parent as SplitPanel;
            splitPanel.Children.Remove(sp);
            if (splitPanel.Children.Count == 0)
            {
                Detach(splitPanel);
            }
        }
        else if (sp.Parent is DockSite)
        {
            DockSite dockSite = sp.Parent as DockSite;
            if (dockSite.Content == sp)
            {
                dockSite.Content = null;
            }
            else
            {
                dockSite.SplitPanels.Remove(sp);
            }
        }
        else if (sp.Parent is FloatingWindow)
        {
            FloatingWindow obj = sp.Parent as FloatingWindow;
            obj.Content = null;
            obj.Close();
        }
    }

    [MirrorVerified("Release IL")]
    public void Detach(DockWindow dw)
    {
        DockWindowGroup dockWindowGroup = dw.Parent as DockWindowGroup;
        if (dockWindowGroup == null)
        {
            return;
        }

        if (dockWindowGroup.SelectedItem == dw)
        {
            SelectDifferentTab(dockWindowGroup);
        }

        dockWindowGroup.Items.Remove(dw);
        SetIsDocument(dw, doc: false);
    }

    [MirrorVerified("Release IL")]
    private static eDockSide GetDockSideFromDock(Dock dock)
    {
        if (dock == Dock.Bottom)
        {
            return eDockSide.Bottom;
        }

        if (dock == Dock.Left)
        {
            return eDockSide.Left;
        }

        if (dock == Dock.Right)
        {
            return eDockSide.Right;
        }

        return eDockSide.Top;
    }

    [MirrorVerified("Release IL")]
    private static Dock GetDockFromDockSide(eDockSide dockSide)
    {
        if (dockSide == eDockSide.Bottom)
        {
            return Dock.Bottom;
        }

        if (dockSide == eDockSide.Left)
        {
            return Dock.Left;
        }

        if (dockSide == eDockSide.Right)
        {
            return Dock.Right;
        }

        if (dockSide == eDockSide.Top)
        {
            return Dock.Top;
        }

        throw new InvalidCastException("Cannot convert dockSide to Dock. DockSide has an invalid value");
    }

    [MirrorVerified("Release IL")]
    private AutoHidePanel GetAutoHidePanel(Dock d)
    {
        if (d == Dock.Top)
        {
            if (m_TopAutoHidePanel == null)
            {
                m_TopAutoHidePanel = CreateAutoHidePanel(d);
            }

            return m_TopAutoHidePanel;
        }

        if (d == Dock.Bottom)
        {
            if (m_BottomAutoHidePanel == null)
            {
                m_BottomAutoHidePanel = CreateAutoHidePanel(d);
            }

            return m_BottomAutoHidePanel;
        }

        if (d == Dock.Left)
        {
            if (m_LeftAutoHidePanel == null)
            {
                m_LeftAutoHidePanel = CreateAutoHidePanel(d);
            }

            return m_LeftAutoHidePanel;
        }

        if (d == Dock.Right)
        {
            if (m_RightAutoHidePanel == null)
            {
                m_RightAutoHidePanel = CreateAutoHidePanel(d);
            }

            return m_RightAutoHidePanel;
        }

        return null;
    }

    [MirrorVerified("Release IL")]
    private AutoHidePanel CreateAutoHidePanel(Dock d)
    {
        AutoHidePanel autoHidePanel = new AutoHidePanel();
        SetDock(autoHidePanel, d);
        if (d == Dock.Left || d == Dock.Right)
        {
            autoHidePanel.TabOrientation = Orientation.Vertical;
        }
        else
        {
            autoHidePanel.TabOrientation = Orientation.Horizontal;
        }
        m_Children.Add(autoHidePanel);
        InvalidateMeasure();
        return autoHidePanel;
    }

    [MirrorVerified("Release IL")]
    private Dock GetDockFromDockWindow(DockWindow dw)
    {
        if (dw.IsFloating)
        {
            return GetDockFromDockSide(((DockWindowGroup)dw.Parent).LastDockSide);
        }
        for (FrameworkElement frameworkElement = dw; frameworkElement != null; frameworkElement = frameworkElement.Parent as FrameworkElement)
        {
            if (frameworkElement.Parent is DockSite)
            {
                return GetDock(frameworkElement);
            }
        }
        return Dock.Left;
    }

    [MirrorVerified("Release IL")]
    private Dock GetDockFromDockWindowGroup(DockWindowGroup dw)
    {
        for (FrameworkElement frameworkElement = dw; frameworkElement != null; frameworkElement = frameworkElement.Parent as FrameworkElement)
        {
            if (frameworkElement.Parent is DockSite)
            {
                return GetDock(frameworkElement);
            }
        }
        return Dock.Left;
    }

    [MirrorVerified("Release IL")]
    private void ExecuteToggleAutoHide(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.Source is DockWindow)
        {
            DockWindow obj = e.Source as DockWindow;
            obj.IsAutoHide = !obj.IsAutoHide;
        }
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteToggleAutoHide(object sender, CanExecuteRoutedEventArgs e)
    {
        if (e.Source is DockWindow dockWindow)
        {
            e.CanExecute = !dockWindow.IsFloating && (!GetIsDocumentElement(dockWindow) || dockWindow.IsAutoHide);
        }
        else
        {
            e.CanExecute = false;
        }
        e.Handled = true;
        e.ContinueRouting = false;
    }

    [MirrorVerified("Release IL")]
    private void ExecuteOpenAutoHide(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.Source is DockWindow)
        {
            DockWindow dockWindow = e.Source as DockWindow;
            if (!dockWindow.AutoHideOpen)
            {
                dockWindow.AutoHideOpen = true;
            }
        }
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteOpenAutoHide(object sender, CanExecuteRoutedEventArgs e)
    {
        if (e.Source is DockWindow dockWindow)
        {
            e.CanExecute = !dockWindow.IsFloating && (!GetIsDocumentElement(dockWindow) || dockWindow.IsAutoHide) && !dockWindow.AutoHideOpen;
        }
        else
        {
            e.CanExecute = false;
        }
        e.Handled = true;
        e.ContinueRouting = false;
    }

    [MirrorVerified("Release IL")]
    private void ExecuteCloseAutoHide(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.Source is DockWindow)
        {
            DockWindow dockWindow = e.Source as DockWindow;
            if (dockWindow.AutoHideOpen)
            {
                dockWindow.AutoHideOpen = false;
            }
        }
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteCloseAutoHide(object sender, CanExecuteRoutedEventArgs e)
    {
        if (e.Source is DockWindow dockWindow)
        {
            e.CanExecute = !dockWindow.IsFloating && (!GetIsDocumentElement(dockWindow) || dockWindow.IsAutoHide) && dockWindow.AutoHideOpen;
        }
        else
        {
            e.CanExecute = false;
        }
        e.Handled = true;
        e.ContinueRouting = false;
    }

    [MirrorVerified("Release IL")]
    private void ExecuteCloseWindow(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.Source is DockWindow)
        {
            DockWindow dockWindow = e.Source as DockWindow;
            if (dockWindow.CanClose)
            {
                dockWindow.Close();
            }
        }
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteCloseWindow(object sender, CanExecuteRoutedEventArgs e)
    {
        if (e.Source is DockWindow dockWindow)
        {
            e.CanExecute = dockWindow.CanClose;
        }
        else
        {
            e.CanExecute = false;
        }
        e.Handled = true;
        e.ContinueRouting = false;
    }

    [MirrorVerified("Release IL")]
    private void ExecuteReDockWindow(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.Source is DockWindow)
        {
            DockWindow dockWindow = e.Source as DockWindow;
            if (!dockWindow.IsAutoHide && dockWindow.IsFloating)
            {
                DockWindowGroup parentGroup = dockWindow.ParentGroup;
                if (parentGroup != null)
                {
                    RestoreLastDockPosition(parentGroup);
                }
            }
            else if (!dockWindow.IsAutoHide && GetIsDocument(dockWindow))
            {
                RestoreLastDockPosition(dockWindow);
            }
        }
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteReDockWindow(object sender, CanExecuteRoutedEventArgs e)
    {
        if (e.Source is DockWindow dockWindow)
        {
            if (GetIsDocument(dockWindow))
            {
                e.CanExecute = dockWindow.CanDockLeft && dockWindow.CanDockRight && dockWindow.CanDockTop && dockWindow.CanDockBottom;
            }
            else
            {
                e.CanExecute = !dockWindow.IsAutoHide;
            }
        }
        else
        {
            e.CanExecute = false;
        }
        e.Handled = true;
        e.ContinueRouting = false;
    }

    [MirrorVerified("Release IL")]
    private void ExecuteFloatWindow(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.Source is DockWindow)
        {
            DockWindow dockWindow = e.Source as DockWindow;
            if (!dockWindow.IsAutoHide && !dockWindow.IsFloating && dockWindow.CanFloat)
            {
                FloatWindow(dockWindow);
            }
        }
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteFloatWindow(object sender, CanExecuteRoutedEventArgs e)
    {
        if (e.Source is DockWindow dockWindow)
        {
            e.CanExecute = !dockWindow.IsAutoHide && !dockWindow.IsFloating && dockWindow.CanFloat;
        }
        else
        {
            e.CanExecute = false;
        }
        e.Handled = true;
        e.ContinueRouting = false;
    }

    [MirrorVerified("Release IL")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public DockWindowGroup FindTargetDockDocumentGroup()
    {
        if (Content is SplitPanel && ((SplitPanel)Content).VisibleItemsCount > 0)
        {
            SplitPanel sp = Content as SplitPanel;
            return FindTargetDockDocumentGroup(sp);
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    private DockWindowGroup FindTargetDockDocumentGroup(SplitPanel sp)
    {
        foreach (UIElement child in sp.Children)
        {
            if (child is DockWindowGroup && child.Visibility == Visibility.Visible)
            {
                return child as DockWindowGroup;
            }
            if (child is SplitPanel)
            {
                DockWindowGroup dockWindowGroup = FindTargetDockDocumentGroup((SplitPanel)child);
                if (dockWindowGroup != null)
                {
                    return dockWindowGroup;
                }
            }
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteDockAsDocumentWindow(object sender, CanExecuteRoutedEventArgs e)
    {
        if (e.Source is DockWindow dockWindow)
        {
            e.CanExecute = !dockWindow.IsAutoHide && dockWindow.CanDockAsDocument;
        }
        else
        {
            e.CanExecute = false;
        }
        e.Handled = true;
        e.ContinueRouting = false;
    }

    [MirrorVerified("Release IL")]
    private void ExecuteSelectWindow(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.Source is DockWindow)
        {
            DockWindow dockWindow = e.Source as DockWindow;
            if (!dockWindow.IsSelected)
            {
                dockWindow.IsSelected = true;
            }
        }
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    private void CanExecuteSelectWindow(object sender, CanExecuteRoutedEventArgs e)
    {
        if (e.Source is DockWindow)
        {
            e.CanExecute = true;
        }
        else
        {
            e.CanExecute = false;
        }
        e.Handled = true;
        e.ContinueRouting = false;
    }

    [MirrorVerified("Release IL")]
    public List<DockWindow> GetDocuments()
    {
        List<DockWindow> list = new List<DockWindow>();
        if (Content is SplitPanel)
        {
            GetDockWindows(list, Content as SplitPanel);
        }
        return list;
    }

    [MirrorVerified("Release IL")]
    public List<DockWindow> GetDockWindows()
    {
        List<DockWindow> list = new List<DockWindow>();
        foreach (SplitPanel splitPanel in SplitPanels)
        {
            GetDockWindows(list, splitPanel);
        }
        if (Content is SplitPanel)
        {
            GetDockWindows(list, Content as SplitPanel);
        }
        if (m_TopAutoHidePanel != null)
        {
            GetDockWindows(list, m_TopAutoHidePanel);
        }
        if (m_BottomAutoHidePanel != null)
        {
            GetDockWindows(list, m_BottomAutoHidePanel);
        }
        if (m_LeftAutoHidePanel != null)
        {
            GetDockWindows(list, m_LeftAutoHidePanel);
        }
        if (m_RightAutoHidePanel != null)
        {
            GetDockWindows(list, m_RightAutoHidePanel);
        }
        foreach (FloatingWindow floatingWindow in m_FloatingWindows)
        {
            if (!(floatingWindow.Content is DockWindowGroup dockWindowGroup))
            {
                continue;
            }
            foreach (object currentItem in (IEnumerable)dockWindowGroup.Items)
            {
                if (currentItem is DockWindow item)
                {
                    list.Add(item);
                }
            }
        }
        return list;
    }

    [MirrorVerified("Release IL")]
    private void GetDockWindows(List<DockWindow> list, AutoHidePanel parent)
    {
        foreach (object item in (IEnumerable)parent.Items)
        {
            if (item is DockWindow)
            {
                list.Add((DockWindow)item);
            }
        }
    }

    [MirrorVerified("Release IL")]
    private void GetDockWindows(List<DockWindow> list, SplitPanel parent)
    {
        foreach (UIElement child in parent.Children)
        {
            if (child is DockWindow)
            {
                list.Add(child as DockWindow);
            }
            else if (child is SplitPanel)
            {
                GetDockWindows(list, child as SplitPanel);
            }
            else if (child is DockWindowGroup)
            {
                GetDockWindows(list, (DockWindowGroup)child);
            }
        }
    }

    [MirrorVerified("Release IL")]
    private AutoHideAdorner GetAutoHideAdorner()
    {
        if (m_AutoHideAdorner == null)
        {
            m_AutoHideAdorner = new AutoHideAdorner(this);
            AdornerLayer.GetAdornerLayer(this).Add(m_AutoHideAdorner);
        }
        return m_AutoHideAdorner;
    }

    [MirrorVerified("Release IL")]
    internal void CloseAutoHidePopup(DockWindow dw, bool animate)
    {
        AutoHidePopup autoHidePopup = null;
        foreach (UIElement child in m_AutoHideAdorner.Children)
        {
            if (child is AutoHidePopup hidePopup && hidePopup.DockWindow == dw)
            {
                autoHidePopup = hidePopup;
                break;
            }
        }
        SplitPanel splitPanel = autoHidePopup.Children[0] as SplitPanel;
        dw.LastAutoHideSize = new Size(splitPanel.ActualWidth, splitPanel.ActualHeight);
        autoHidePopup.DockWindow = null;
        AutoHidePanel autoHidePanel = dw.Parent as AutoHidePanel;
        Dock dock = GetDock(autoHidePanel);
        if (animate)
        {
            DoubleAnimation doubleAnimation = new DoubleAnimation();
            doubleAnimation.Duration = TimeSpan.FromMilliseconds(250L);
            doubleAnimation.Completed += autoHidePopup.AutoHideCloseAnimationCompleted;
            if (dock == Dock.Bottom)
            {
                doubleAnimation.To = ActualHeight - autoHidePanel.ActualHeight;
                autoHidePopup.BeginAnimation(AutoHideAdorner.TopProperty, doubleAnimation);
            }
            else if (dock == Dock.Right)
            {
                doubleAnimation.To = ActualWidth - autoHidePanel.ActualHeight;
                autoHidePopup.BeginAnimation(AutoHideAdorner.LeftProperty, doubleAnimation);
            }
            else if (dock == Dock.Left)
            {
                doubleAnimation.To = autoHidePanel.ActualHeight;
                autoHidePopup.BeginAnimation(AutoHideAdorner.RightProperty, doubleAnimation);
            }
            else if (dock == Dock.Top)
            {
                doubleAnimation.To = autoHidePanel.ActualHeight;
                autoHidePopup.BeginAnimation(AutoHideAdorner.BottomProperty, doubleAnimation);
            }
            doubleAnimation = new DoubleAnimation(0.0, TimeSpan.FromMilliseconds(250L));
            autoHidePopup.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
        }
        else
        {
            autoHidePopup.CleanupPopup();
        }
    }

    [MirrorVerified("Release IL")]
    internal static DockSite GetDockSite(DependencyObject dpo)
    {
        DependencyObject val = dpo;
        while (val != null)
        {
            val = VisualTreeHelper.GetParent(val);
            if (val is DockSite)
            {
                return val as DockSite;
            }
            if (val is FloatingWindow)
            {
                return ((FloatingWindow)val).DockSite;
            }
        }
        return null;
    }

    [MirrorVerified("Release IL")]
    private IDockSiteLayoutSerializer GetDockSiteLayoutSerializer()
    {
        if (m_LayoutSerializer == null)
        {
            m_LayoutSerializer = new DockSiteLayoutSerializer();
        }
        return m_LayoutSerializer;
    }

    [MirrorVerified("Release IL")]
    private void OnDockWindowDeactivated(DockWindow dockWindow)
    {
        if (ActiveDockWindow == dockWindow)
        {
            ActiveDockWindow = null;
        }
    }

    [MirrorVerified("Release IL")]
    public void ChangeColorScheme(eDockVisualStyle colorTable)
    {
        if (Application.Current == null)
        {
            return;
        }

        ResourceDictionary scheme = GetColorTable(colorTable);
        MergeDictionary(scheme);
    }

    [MirrorVerified("Release IL")]
    private void MergeDictionary(ResourceDictionary rd)
    {
        ResourceDictionary resourceDictionary = null;
        if (Application.Current == null)
        {
            resourceDictionary = Resources;
        }
        else
        {
            resourceDictionary = Application.Current.Resources;
        }

        foreach (ResourceDictionary mergedDictionary in resourceDictionary.MergedDictionaries)
        {
            if (mergedDictionary is Office2007BlackSkin || mergedDictionary is Office2007BlueSkin || mergedDictionary is Office2007SilverSkin)
            {
                resourceDictionary.MergedDictionaries.Remove(mergedDictionary);
                break;
            }
        }
        resourceDictionary.MergedDictionaries.Add(rd);
    }

    [MirrorVerified("Release IL")]
    public void ChangeColorScheme(eDockVisualStyle baseColorTable, Color baseColor)
    {
        if (Application.Current == null)
        {
            return;
        }

        ResourceDictionary rd = CreateColorScheme(baseColorTable, baseColor);
        MergeDictionary(rd);
    }

    [MirrorVerified("Release IL")]
    public ResourceDictionary CreateColorScheme(eDockVisualStyle baseColorTable, Color baseColor)
    {
        ResourceDictionary colorTable = GetColorTable(baseColorTable);
        return CreateColorScheme(colorTable, baseColor);
    }

    [MirrorVerified("Release IL")]
    private ResourceDictionary GetColorTable(eDockVisualStyle colorTable)
    {
        ResourceDictionary resourceDictionary = null;
        if (colorTable == eDockVisualStyle.Office2007Black)
        {
            resourceDictionary = new Office2007BlackSkin();
        }
        else if (colorTable == eDockVisualStyle.Office2007Blue)
        {
            resourceDictionary = new Office2007BlueSkin();
        }
        else if (colorTable == eDockVisualStyle.Office2007Silver)
        {
            resourceDictionary = new Office2007SilverSkin();
        }
        else
        {
            throw new InvalidEnumArgumentException("Color table not not recognized");
        }

        return resourceDictionary;
    }

    [MirrorVerified("Release IL")]
    private ResourceDictionary CreateColorScheme(ResourceDictionary rd, Color baseColor)
    {
        ColorFactory colorFactory = GetColorFactory(baseColor);
        foreach (object key in rd.Keys)
        {
            object obj = null;
            if (key is ComponentResourceKey && (key as ComponentResourceKey).ResourceId.ToString().StartsWith(DockColors.DockButtonClass))
            {
                continue;
            }
            obj = rd[key];
            if (obj is SolidColorBrush)
            {
                SolidColorBrush solidColorBrush = obj as SolidColorBrush;
                solidColorBrush.Color = colorFactory.GetColor(solidColorBrush.Color);
            }
            else if (obj is LinearGradientBrush)
            {
                foreach (GradientStop gradientStop in (obj as LinearGradientBrush).GradientStops)
                {
                    gradientStop.Color = colorFactory.GetColor(gradientStop.Color);
                }
            }
            else
            {
                if (!(obj is RadialGradientBrush))
                {
                    continue;
                }
                foreach (GradientStop secondStop in (obj as RadialGradientBrush).GradientStops)
                {
                    secondStop.Color = colorFactory.GetColor(secondStop.Color);
                }
            }
        }
        return rd;
    }

    [MirrorVerified("Release IL")]
    private Size MeasureArrange(Size arrangeBounds, bool isArrange)
    {
        Rect val = new Rect(arrangeBounds);
        Size desiredSize;
        if (m_TopAutoHidePanel != null)
        {
            if (isArrange)
            {
                AutoHidePanel topAutoHidePanel = m_TopAutoHidePanel;
                double x = val.X;
                double y = val.Y;
                double width = val.Width;
                desiredSize = m_TopAutoHidePanel.DesiredSize;
                topAutoHidePanel.Arrange(new Rect(x, y, width, desiredSize.Height));
            }
            else
            {
                m_TopAutoHidePanel.Measure(val.Size);
            }
            double height = val.Height;
            desiredSize = m_TopAutoHidePanel.DesiredSize;
            val.Height = height - desiredSize.Height;
            double y2 = val.Y;
            desiredSize = m_TopAutoHidePanel.DesiredSize;
            val.Y = y2 + desiredSize.Height;
        }
        if (m_BottomAutoHidePanel != null)
        {
            if (isArrange)
            {
                AutoHidePanel bottomAutoHidePanel = m_BottomAutoHidePanel;
                double x2 = val.X;
                double bottom = val.Bottom;
                desiredSize = m_BottomAutoHidePanel.DesiredSize;
                double num = bottom - desiredSize.Height;
                double width2 = val.Width;
                desiredSize = m_BottomAutoHidePanel.DesiredSize;
                bottomAutoHidePanel.Arrange(new Rect(x2, num, width2, desiredSize.Height));
            }
            else
            {
                m_BottomAutoHidePanel.Measure(val.Size);
            }
            double height2 = val.Height;
            desiredSize = m_BottomAutoHidePanel.DesiredSize;
            val.Height = height2 - desiredSize.Height;
        }
        if (m_LeftAutoHidePanel != null)
        {
            if (isArrange)
            {
                AutoHidePanel leftAutoHidePanel = m_LeftAutoHidePanel;
                double x3 = val.X;
                double y3 = val.Y;
                desiredSize = m_LeftAutoHidePanel.DesiredSize;
                leftAutoHidePanel.Arrange(new Rect(x3, y3, desiredSize.Width, val.Height));
            }
            else
            {
                m_LeftAutoHidePanel.Measure(val.Size);
            }
            double x4 = val.X;
            desiredSize = m_LeftAutoHidePanel.DesiredSize;
            val.X = x4 + desiredSize.Width;
            double width3 = val.Width;
            desiredSize = m_LeftAutoHidePanel.DesiredSize;
            val.Width = width3 - desiredSize.Width;
        }
        if (m_RightAutoHidePanel != null)
        {
            if (isArrange)
            {
                AutoHidePanel rightAutoHidePanel = m_RightAutoHidePanel;
                double right = val.Right;
                desiredSize = m_RightAutoHidePanel.DesiredSize;
                double num2 = right - desiredSize.Width;
                double y4 = val.Y;
                desiredSize = m_RightAutoHidePanel.DesiredSize;
                rightAutoHidePanel.Arrange(new Rect(num2, y4, desiredSize.Width, val.Height));
            }
            else
            {
                m_RightAutoHidePanel.Measure(val.Size);
            }
            double width4 = val.Width;
            desiredSize = m_RightAutoHidePanel.DesiredSize;
            val.Width = width4 - desiredSize.Width;
        }
        foreach (SplitPanel splitPanel in SplitPanels)
        {
            if (splitPanel.Visibility == Visibility.Collapsed)
            {
                continue;
            }
            Dock dock = GetDock(splitPanel);
            Rect finalRect = Rect.Empty;
            Size desiredSize2 = splitPanel.DesiredSize;
            if (!isArrange)
            {
                if (dock == Dock.Left || dock == Dock.Right)
                {
                    desiredSize2.Width = GetDockSize(splitPanel);
                    desiredSize2.Height = val.Height;
                    if (desiredSize2.Width > val.Width && val.Width > 0.0)
                    {
                        desiredSize2.Width = val.Width;
                    }
                }
                else
                {
                    desiredSize2.Height = GetDockSize(splitPanel);
                    desiredSize2.Width = val.Width;
                    if (desiredSize2.Height > val.Height && val.Height > 0.0)
                    {
                        desiredSize2.Height = val.Height;
                    }
                }
            }
            switch (dock)
            {
            case Dock.Left:
                finalRect = new Rect(val.X, val.Y, desiredSize2.Width, val.Height);
                val.Width = Math.Max(0.0, val.Width - desiredSize2.Width);
                val.X += desiredSize2.Width;
                break;
            case Dock.Right:
                finalRect = new Rect(val.Right - desiredSize2.Width, val.Y, desiredSize2.Width, val.Height);
                val.Width = Math.Max(0.0, val.Width - desiredSize2.Width);
                break;
            case Dock.Top:
                finalRect = new Rect(val.X, val.Y, val.Width, desiredSize2.Height);
                val.Height = Math.Max(0.0, val.Height - desiredSize2.Height);
                val.Y += desiredSize2.Height;
                break;
            case Dock.Bottom:
                finalRect = new Rect(val.X, val.Bottom - desiredSize2.Height, val.Width, desiredSize2.Height);
                val.Height = Math.Max(0.0, val.Height - desiredSize2.Height);
                break;
            }
            if (isArrange)
            {
                splitPanel.Arrange(finalRect);
            }
            else
            {
                splitPanel.Measure(finalRect.Size);
            }
        }
        m_DocumentRect = val;
        if (HasContent && Content is UIElement)
        {
            if (isArrange)
            {
                ((UIElement)Content).Arrange(val);
            }
            else
            {
                ((UIElement)Content).Measure(val.Size);
            }
        }
        if (!isArrange)
        {
            LayoutHelpers.NormalizeMeasureBounds(ref arrangeBounds);
        }
        return arrangeBounds;
    }

    [MirrorVerified("Release IL")]
    internal bool StartDockWindowDrag(DockWindowGroup dockWindowGroup, bool dragSelectedTabOnly, eEventActionSource actionSource)
    {
        if (m_IsDockingInProgress || (!dockWindowGroup.CanDockAsDocument && !dockWindowGroup.CanDockBottom && !dockWindowGroup.CanDockLeft && !dockWindowGroup.CanDockRight && !dockWindowGroup.CanDockTop) || dockWindowGroup == null)
        {
            return false;
        }
        DockRoutedEventArgs e = new DockRoutedEventArgs(BeforeDockingStartsEvent, this, dragSelectedTabOnly ? ((object)dockWindowGroup.SelectedDockWindow) : ((object)dockWindowGroup), actionSource);
        OnBeforeDockingStarts(e);
        if (e.Cancel)
        {
            return false;
        }
        m_IsDockingInProgress = true;
        ActivateParentWindow();
        if (!CaptureMouse())
        {
            m_IsDockingInProgress = false;
            return false;
        }
        Rect val = new Rect(0.0, 0.0, 150.0, 200.0);
        if (dockWindowGroup.IsFloating && !dragSelectedTabOnly)
        {
            FloatingWindow floatingWindow = GetFloatingWindow(dockWindowGroup);
            val = new Rect(floatingWindow.Left, floatingWindow.Top, floatingWindow.Width, floatingWindow.Height);
            floatingWindow.Hide();
        }
        else if (dockWindowGroup.SelectedItem is DockWindow)
        {
            Rect floatingRect = ((DockWindow)dockWindowGroup.SelectedItem).FloatingRect;
            if (floatingRect.Width > 0.0 && floatingRect.Height > 0.0)
            {
                val = floatingRect;
            }
        }
        else
        {
            Size renderSize = dockWindowGroup.RenderSize;
            if (renderSize.Width > 0.0)
            {
                renderSize = dockWindowGroup.RenderSize;
                if (renderSize.Height > 0.0)
                {
                    val.Size = dockWindowGroup.RenderSize;
                }
            }
        }
        AdornerLayer dockHintAdornerLayer = GetDockHintAdornerLayer();
        CreateNewDockHintAdorner(dockHintAdornerLayer, this, dockWindowGroup);
        int num;
        if (AnimationEnabled)
        {
            num = ((!DockHintOverlay) ? 1 : 0);
            if (num != 0)
            {
                m_DockHintAdorner.Opacity = 0.0;
            }
        }
        else
        {
            num = 0;
        }
        if (num != 0)
        {
            DoubleAnimation animation = new DoubleAnimation(1.0, new Duration(TimeSpan.FromMilliseconds(200L)));
            m_DockHintAdorner.BeginAnimation(UIElement.OpacityProperty, animation);
        }
        if (m_DragWindow == null)
        {
            m_DragWindow = new DragWindow();
            m_DragWindow.KeyDown += DragWindowKeyDown;
        }
        m_DragWindow.FloatingSize = val.Size;
        m_DragWindow.Width = val.Width;
        m_DragWindow.Height = val.Height;
        Point val2 = default;
        bool flag = false;
        if (dockWindowGroup.IsFloating)
        {
            FloatingWindow floatingWindow2 = GetFloatingWindow(dockWindowGroup);
            val2 = Mouse.GetPosition(floatingWindow2);
            if (val2.X > floatingWindow2.Width - 8.0)
            {
                val2.X = Math.Round(floatingWindow2.Width / 2.0);
            }
            if (dragSelectedTabOnly)
            {
                val2.Y = -8.0;
                val2.X = Math.Round(floatingWindow2.Width / 2.0);
            }
            flag = true;
        }
        else
        {
            val2 = Mouse.GetPosition(dockWindowGroup);
            if (val2.X > m_DragWindow.FloatingSize.Width)
            {
                val2.X = Math.Round(m_DragWindow.FloatingSize.Width / 2.0);
            }
            if (dragSelectedTabOnly)
            {
                val2.Y = 8.0;
            }
        }
        Point val3 = dockWindowGroup.PointToScreen(val2);
        if (flag)
        {
            val3.Offset(0.0 - val2.X, val2.Y);
            m_DragWindow.DisplayOffset = new Point(val2.X, 0.0 - val2.Y);
        }
        else
        {
            val3.Offset(0.0 - val2.X, 0.0 - val2.Y);
            m_DragWindow.DisplayOffset = val2;
        }
        m_DragWindow.Left = val3.X;
        m_DragWindow.Top = val3.Y;
        m_DragWindow.Show();
        m_DragDockWindowGroup = dockWindowGroup;
        m_DragSelectedTabOnly = dragSelectedTabOnly;
        return true;
    }

    [MirrorVerified("Release IL")]
    private void UpdateMouseOverDockHint(Point mp)
    {
        DockWindowGroup dragDockWindowGroup = m_DragDockWindowGroup;
        UIElement dockedElementAt = GetDockedElementAt(mp, GetIsDocument(dragDockWindowGroup) || IsDockableAsDocumentOnly(dragDockWindowGroup), enumFloating: false, IsDockableAsDocumentOnly(dragDockWindowGroup));
        bool flag = false;
        if (dockedElementAt != null)
        {
            flag = GetIsDocumentElement(dockedElementAt);
        }
        FloatingWindow floatingWindow = null;
        if (dockedElementAt is DockWindowGroup && ((DockWindowGroup)dockedElementAt).IsFloating && dockedElementAt != m_DragDockWindowGroup)
        {
            AdornerLayer dockHintAdornerLayer = GetDockHintAdornerLayer();
            if ((object)m_DockHintAdorner.Parent != dockHintAdornerLayer)
            {
                CreateNewDockHintAdorner(dockHintAdornerLayer, dockedElementAt, dragDockWindowGroup);
                if (m_DockHintAdorner.DockHintBottom != null)
                {
                    m_DockHintAdorner.DockHintBottom.Visibility = Visibility.Collapsed;
                }
                if (m_DockHintAdorner.DockHintTop != null)
                {
                    m_DockHintAdorner.DockHintTop.Visibility = Visibility.Collapsed;
                }
                if (m_DockHintAdorner.DockHintLeft != null)
                {
                    m_DockHintAdorner.DockHintLeft.Visibility = Visibility.Collapsed;
                }
                if (m_DockHintAdorner.DockHintRight != null)
                {
                    m_DockHintAdorner.DockHintRight.Visibility = Visibility.Collapsed;
                }
            }
            floatingWindow = GetFloatingWindow(dockedElementAt);
        }
        else if ((object)m_DockHintAdorner.Parent != GetDockHintAdornerLayer())
        {
            CreateNewDockHintAdorner(GetDockHintAdornerLayer(), this, dragDockWindowGroup);
        }
        if (dockedElementAt != null && (dockedElementAt != m_DragDockWindowGroup || (m_DragSelectedTabOnly && m_DragDockWindowGroup.Items.Count > 1)) && (!flag || (flag && dragDockWindowGroup.CanDockAsDocument)))
        {
            Point val = PointFromScreen(dockedElementAt.PointToScreen(new Point(0.0, 0.0)));
            if (floatingWindow != null)
            {
                val = floatingWindow.PointFromScreen(dockedElementAt.PointToScreen(new Point(0.0, 0.0)));
            }
            if (_DockHintWindow != null)
            {
                val = _DockHintWindow.PointFromScreen(dockedElementAt.PointToScreen(new Point(0.0, 0.0)));
            }
            Rect allSidesRect = new Rect(val, dockedElementAt.RenderSize);
            m_DockHintAdorner.AllSidesRect = allSidesRect;
            UIElement uIElement = null;
            if (dockedElementAt is DockWindowGroup && (dockedElementAt != m_DragDockWindowGroup || !m_DragSelectedTabOnly))
            {
                uIElement = GetDockHint(eDockHintSide.AllSidesAndCenter);
            }
            else
            {
                uIElement = GetDockHint(eDockHintSide.AllSides);
            }
            if (m_DockHintAdorner.DockHintAllSides != uIElement)
            {
                m_DockHintAdorner.DockHintAllSides = uIElement;
                m_DockHintAdorner.UpdateLayout();
            }
        }
        else
        {
            Rect val2 = m_DockHintAdorner.AllSidesRect;
            if (val2.Width > 0.0)
            {
                if (dragDockWindowGroup.CanDockAsDocument)
                {
                    m_DockHintAdorner.DockHintAllSides = GetDockHint(eDockHintSide.AllSidesAndCenter);
                }
                else
                {
                    m_DockHintAdorner.DockHintAllSides = GetDockHint(eDockHintSide.AllSides);
                }
                m_DockHintAdorner.AllSidesRect = val2 = default;
            }
        }
        m_DockMouseOverElement = dockedElementAt;
    }

    [MirrorVerified("Release IL")]
    private void SaveCurrentDockInfo(DockWindowGroup source, DockWindowGroup target, bool saveAsTab)
    {
        SplitPanel splitPanel = source.Parent as SplitPanel;
        target.LastDockReferenceId = "";
        if (saveAsTab)
        {
            target.LastDockReferenceId = source.Id;
            if (splitPanel != null)
            {
                target.LastDockSide = GetDockSideFromDock(GetDock(splitPanel));
            }
            else
            {
                target.LastDockSide = source.LastDockSide;
            }

            target.LastDockReference = eDockSide.Tab;
            return;
        }

        if (splitPanel != null)
        {
            if ((splitPanel.Parent is DockSite && splitPanel.Children.Count == 1) || splitPanel.Children.Count == 1)
            {
                if (GetIsDocument(source))
                {
                    target.LastDockSide = eDockSide.Tab;
                    return;
                }

                target.LastDockSide = GetDockSideFromDock(GetDock(splitPanel));
                target.LastDockIsFullSizeDock = splitPanel.ActualWidth == ActualWidth || splitPanel.ActualHeight == ActualHeight;
                SetDockSize(target, GetDockSize(splitPanel));
                return;
            }

            int index = splitPanel.Children.IndexOf(source);
            string referenceId = GetPreviousReferenceId(index, splitPanel);
            if (referenceId != "")
            {
                target.LastDockReference = ((splitPanel.Orientation == Orientation.Horizontal) ? eDockSide.Right : eDockSide.Bottom);
                target.LastDockReferenceId = referenceId;
                return;
            }

            referenceId = GetNextReferenceId(index, splitPanel);
            if (referenceId != "")
            {
                target.LastDockReferenceId = referenceId;
                target.LastDockReference = ((splitPanel.Orientation == Orientation.Horizontal) ? eDockSide.Left : eDockSide.Top);
            }
        }
    }

    [MirrorVerified("Release IL")]
    private DockPositionInfo GetDockPosition(Point mousePos)
    {
        double num = 0.0;
        DockWindowGroup dragDockWindowGroup = m_DragDockWindowGroup;
        if (dragDockWindowGroup.Parent is SplitPanel)
        {
            num = GetDockSize(dragDockWindowGroup.Parent as UIElement);
        }
        else
        {
            num = GetDockSize(dragDockWindowGroup);
        }
        if (m_DockHintAdorner.DockHintAllSides != null)
        {
            Rect layoutSlot = LayoutInformation.GetLayoutSlot(m_DockHintAdorner.DockHintAllSides as FrameworkElement);
            if (layoutSlot.Contains(mousePos) && m_DockHintAdorner.DockHintAllSides is DockHint dockHint)
            {
                Point p = dockHint.PointFromScreen(PointToScreen(mousePos));
                if (m_DockMouseOverElement is DockWindowGroup && ((DockWindowGroup)m_DockMouseOverElement).IsFloating)
                {
                    FloatingWindow floatingWindow = GetFloatingWindow(m_DockMouseOverElement);
                    if (floatingWindow != null)
                    {
                        p = dockHint.PointFromScreen(floatingWindow.PointToScreen(mousePos));
                    }
                }
                eDockHintHitTest eDockHintHitTest2 = dockHint.HitTest(p);
                if (eDockHintHitTest2 != eDockHintHitTest.None)
                {
                    DockPositionInfo dockPositionInfo = new DockPositionInfo();
                    dockPositionInfo.MouseOverGroup = m_DockMouseOverElement as DockWindowGroup;
                    Rect allSidesRect = m_DockHintAdorner.AllSidesRect;
                    bool flag = m_DockMouseOverElement != null;
                    if (eDockHintHitTest2 == eDockHintHitTest.Bottom && (dragDockWindowGroup.CanDockBottom || dockPositionInfo.MouseOverGroup != null))
                    {
                        dockPositionInfo.PositionInfo = eDockInfo.Bottom;
                        if (flag)
                        {
                            dockPositionInfo.DockRect = new Rect(allSidesRect.X, allSidesRect.Bottom - allSidesRect.Height / 2.0, allSidesRect.Width, allSidesRect.Height / 2.0);
                        }
                        else
                        {
                            dockPositionInfo.DockRect = new Rect(m_DocumentRect.X, m_DocumentRect.Bottom - num, m_DocumentRect.Width, num);
                        }
                    }
                    else if (eDockHintHitTest2 == eDockHintHitTest.Left && (dragDockWindowGroup.CanDockLeft || dockPositionInfo.MouseOverGroup != null))
                    {
                        if (flag)
                        {
                            dockPositionInfo.DockRect = new Rect(allSidesRect.X, allSidesRect.Y, allSidesRect.Width / 2.0, allSidesRect.Height);
                        }
                        else
                        {
                            dockPositionInfo.DockRect = new Rect(m_DocumentRect.X, m_DocumentRect.Y, num, m_DocumentRect.Height);
                        }
                        dockPositionInfo.PositionInfo = eDockInfo.Left;
                    }
                    else if (eDockHintHitTest2 == eDockHintHitTest.Right && (dragDockWindowGroup.CanDockRight || dockPositionInfo.MouseOverGroup != null))
                    {
                        dockPositionInfo.PositionInfo = eDockInfo.Right;
                        if (flag)
                        {
                            dockPositionInfo.DockRect = new Rect(allSidesRect.Right - allSidesRect.Width / 2.0, allSidesRect.Y, allSidesRect.Width / 2.0, allSidesRect.Height);
                        }
                        else
                        {
                            dockPositionInfo.DockRect = new Rect(m_DocumentRect.Right - num, m_DocumentRect.Y, num, m_DocumentRect.Height);
                        }
                    }
                    else if (eDockHintHitTest2 == eDockHintHitTest.Top && (dragDockWindowGroup.CanDockTop || dockPositionInfo.MouseOverGroup != null))
                    {
                        dockPositionInfo.PositionInfo = eDockInfo.Top;
                        if (flag)
                        {
                            dockPositionInfo.DockRect = new Rect(allSidesRect.X, allSidesRect.Y, allSidesRect.Width, allSidesRect.Height / 2.0);
                        }
                        else
                        {
                            dockPositionInfo.DockRect = new Rect(m_DocumentRect.X, m_DocumentRect.Y, m_DocumentRect.Width, num);
                        }
                    }
                    else if (eDockHintHitTest2 == eDockHintHitTest.Tab)
                    {
                        if (m_DockMouseOverElement != null)
                        {
                            dockPositionInfo.DockRect = allSidesRect;
                        }
                        else
                        {
                            dockPositionInfo.DockRect = m_DocumentRect;
                        }
                        dockPositionInfo.PositionInfo = eDockInfo.Tab;
                    }
                    return dockPositionInfo;
                }
            }
        }
        if (m_DockHintAdorner.DockHintBottom != null)
        {
            Rect layoutSlot = LayoutInformation.GetLayoutSlot(m_DockHintAdorner.DockHintBottom as FrameworkElement);
            if (layoutSlot.Contains(mousePos))
            {
                return new DockPositionInfo
                {
                    PositionInfo = (eDockInfo.Outer | eDockInfo.Bottom),
                    SplitPanel = null,
                    DockRect = new Rect(0.0, RenderSize.Height - num, RenderSize.Width, num)
                };
            }
        }
        if (m_DockHintAdorner.DockHintRight != null)
        {
            Rect layoutSlot = LayoutInformation.GetLayoutSlot(m_DockHintAdorner.DockHintRight as FrameworkElement);
            if (layoutSlot.Contains(mousePos))
            {
                return new DockPositionInfo
                {
                    PositionInfo = (eDockInfo.Outer | eDockInfo.Right),
                    SplitPanel = null,
                    DockRect = new Rect(RenderSize.Width - num, 0.0, num, RenderSize.Height)
                };
            }
        }
        if (m_DockHintAdorner.DockHintLeft != null)
        {
            Rect layoutSlot = LayoutInformation.GetLayoutSlot(m_DockHintAdorner.DockHintLeft as FrameworkElement);
            if (layoutSlot.Contains(mousePos))
            {
                return new DockPositionInfo
                {
                    PositionInfo = (eDockInfo.Outer | eDockInfo.Left),
                    SplitPanel = null,
                    DockRect = new Rect(0.0, 0.0, num, RenderSize.Height)
                };
            }
        }
        if (m_DockHintAdorner.DockHintTop != null)
        {
            Rect layoutSlot = LayoutInformation.GetLayoutSlot(m_DockHintAdorner.DockHintTop as FrameworkElement);
            if (layoutSlot.Contains(mousePos))
            {
                return new DockPositionInfo
                {
                    PositionInfo = (eDockInfo.Outer | eDockInfo.Top),
                    SplitPanel = null,
                    DockRect = new Rect(0.0, 0.0, RenderSize.Width, num)
                };
            }
        }
        return new DockPositionInfo();
    }

    [MirrorVerified("Release IL")]
    private bool DockWindowInternal(DockWindowGroup group, UIElement referenceElem, eDockSide dockSide, eEventActionSource actionSource, bool raiseEvents)
    {
        SplitPanel splitPanel = null;
        if (referenceElem is FrameworkElement)
        {
            splitPanel = ((FrameworkElement)referenceElem).Parent as SplitPanel;
        }
        if (splitPanel == null)
        {
            throw new NullReferenceException("The referenceElem.Parent is not SplitPanel. The referenceElem must be already docked to be used as reference");
        }
        if (raiseEvents)
        {
            BeforeDockedRoutedEventArgs e = new BeforeDockedRoutedEventArgs(BeforeDockedEvent, this, group, actionSource, isFloating: false, dockSide, referenceElem as DockWindowGroup);
            OnBeforeDocked(e);
            if (e.Cancel)
            {
                return false;
            }
        }
        int num = -1;
        Detach(group);
        if (!(((FrameworkElement)referenceElem).Parent is SplitPanel splitPanel2))
        {
            throw new NullReferenceException("The referenceElem.Parent SplitPanel parent lost due to cleanup");
        }
        group.IsFloating = false;
        if (dockSide == eDockSide.Tab)
        {
            if (!(referenceElem is DockWindowGroup))
            {
                throw new InvalidOperationException("referenceElem is not DockWindowGroup type. Only DockWindowGroup type can be reference for Tab docking");
            }
            DockWindowGroup dockWindowGroup = referenceElem as DockWindowGroup;
            object[] array = new UIElement[group.Items.Count];
            object[] array2 = array;
            group.Items.CopyTo(array2, 0);
            group.Items.Clear();
            array = array2;
            foreach (object newItem in array)
            {
                dockWindowGroup.Items.Add(newItem);
            }
            UpdateIsDocument(group);
            UpdateIsDocument(dockWindowGroup);
            OnAfterDocked(new DockRoutedEventArgs(AfterDockedEvent, this, group, actionSource));
            return true;
        }
        if ((splitPanel2.Orientation == Orientation.Horizontal && (dockSide == eDockSide.Left || dockSide == eDockSide.Right)) || (splitPanel2.Orientation == Orientation.Vertical && (dockSide == eDockSide.Top || dockSide == eDockSide.Bottom)))
        {
            num = splitPanel2.Children.IndexOf(referenceElem);
            if (dockSide == eDockSide.Right || dockSide == eDockSide.Bottom)
            {
                num++;
            }
            splitPanel2.Children.Insert(num, group);
            UpdateIsDocument(group);
            if (AnimationEnabled)
            {
                DoubleAnimation animation = new DoubleAnimation(0.0, 1.0, new Duration(TimeSpan.FromMilliseconds(350L)), FillBehavior.Stop);
                group.BeginAnimation(UIElement.OpacityProperty, animation);
            }
            OnAfterDocked(new DockRoutedEventArgs(AfterDockedEvent, this, group, actionSource));
            return true;
        }
        if (splitPanel2.Children.Count == 1)
        {
            if (splitPanel2.Orientation == Orientation.Vertical)
            {
                splitPanel2.Orientation = Orientation.Horizontal;
            }
            else
            {
                splitPanel2.Orientation = Orientation.Vertical;
            }
            num = splitPanel2.Children.IndexOf(referenceElem);
            if (dockSide == eDockSide.Bottom || dockSide == eDockSide.Right)
            {
                num++;
            }
            splitPanel2.Children.Insert(num, group);
        }
        else
        {
            int index = splitPanel2.Children.IndexOf(referenceElem);
            SplitPanel splitPanel3 = null;
            if (referenceElem is DockWindowGroup)
            {
                Detach(referenceElem as DockWindowGroup, pruneRedundantPanels: false);
                splitPanel3 = CreateSplitPanel(referenceElem as DockWindowGroup);
            }
            else if (referenceElem is SplitPanel)
            {
                Detach(referenceElem as SplitPanel);
                splitPanel3 = CreateSplitPanel(referenceElem as SplitPanel);
            }
            if (splitPanel2.Orientation == Orientation.Vertical)
            {
                splitPanel3.Orientation = Orientation.Horizontal;
            }
            else
            {
                splitPanel3.Orientation = Orientation.Vertical;
            }
            num = splitPanel3.Children.IndexOf(referenceElem);
            if (dockSide == eDockSide.Bottom || dockSide == eDockSide.Right)
            {
                num++;
            }
            splitPanel3.Children.Insert(num, group);
            splitPanel2.Children.Insert(index, splitPanel3);
        }
        UpdateIsDocument(group);
        if (GetIsDocument(group))
        {
            UpdateIsDocument();
        }
        if (AnimationEnabled)
        {
            DoubleAnimation animation2 = new DoubleAnimation(0.0, 1.0, new Duration(TimeSpan.FromMilliseconds(350L)), FillBehavior.Stop);
            group.BeginAnimation(UIElement.OpacityProperty, animation2);
        }
        OnAfterDocked(new DockRoutedEventArgs(AfterDockedEvent, this, group, actionSource));
        return true;
    }

    [MirrorVerified("Release IL")]
    internal void SetAutoHide(DockWindow dw, bool autoHide, eEventActionSource actionSource, bool enableAnimation)
    {
        Dock dockFromDockWindow = GetDockFromDockWindow(dw);
        AutoHidePanel autoHidePanel = GetAutoHidePanel(dockFromDockWindow);
        bool flag = AnimationEnabled & enableAnimation;
        if (autoHide)
        {
            SetDock(dw, dockFromDockWindow);
            DockWindowGroup dockWindowGroup = dw.Parent as DockWindowGroup;
            dw.LastDock = dockFromDockWindow;
            Rect val = default;
            SnapshotImage snapshotImage = null;
            if (((dockWindowGroup != null) & flag) && (dockWindowGroup.InnerContent != null || dockWindowGroup.SelectedContent is UIElement))
            {
                val = LayoutHelpers.GetBounds(dockWindowGroup, this);
                snapshotImage = new SnapshotImage();
                if (dockWindowGroup.InnerContent != null)
                {
                    snapshotImage.TakeSnapshot(dockWindowGroup.InnerContent);
                }
                else
                {
                    snapshotImage.TakeSnapshot(dockWindowGroup.SelectedContent as UIElement);
                }
            }
            if (dockWindowGroup != null)
            {
                dw.LastDockWindowGroupId = dockWindowGroup.Id;
                dw.LastDockedSize = dockWindowGroup.RenderSize;
                if (dockWindowGroup.SelectedItem == dw)
                {
                    SelectDifferentTab(dockWindowGroup);
                }
                dockWindowGroup.Items.Remove(dw);
                if (dockWindowGroup.Items.Count == 0)
                {
                    SaveCurrentDockInfo(dockWindowGroup);
                    Detach(dockWindowGroup);
                    dw.LastDockWindowGroup = dockWindowGroup;
                }
                else if (dockWindowGroup.VisibleItemsCount == 0)
                {
                    dockWindowGroup.UpdateVisibility();
                }
            }
            int num = autoHidePanel.Items.Count;
            bool doc = num != 0;
            for (int i = 0; i < autoHidePanel.Items.Count; i++)
            {
                if (autoHidePanel.Items[i] is DockWindow dockWindow && dockWindow.LastDockWindowGroupId == dw.LastDockWindowGroupId)
                {
                    num = i;
                    doc = false;
                    break;
                }
            }
            AutoHidePanel.SetIsBeginGroup(dw, doc);
            autoHidePanel.Items.Insert(num, dw);
            if (flag && snapshotImage != null)
            {
                UpdateLayout();
                new VisualBrush(dw.Content as Visual);
                GetAutoHideAdorner().Children.Add(snapshotImage);
                AutoHideAdorner.SetLeft(snapshotImage, val.Left);
                AutoHideAdorner.SetTop(snapshotImage, val.Top);
                AutoHideAdorner.SetRight(snapshotImage, val.Right);
                AutoHideAdorner.SetBottom(snapshotImage, val.Bottom);
                Rect bounds = LayoutHelpers.GetBounds(dw, this);
                double accelerationRatio = 0.3;
                double value = 300.0;
                Storyboard storyboard = new Storyboard();
                storyboard.AccelerationRatio = accelerationRatio;
                DoubleAnimation doubleAnimation = null;
                if (!LayoutHelpers.IsClose(bounds.Top, val.Top))
                {
                    doubleAnimation = new DoubleAnimation(bounds.Top, new Duration(TimeSpan.FromMilliseconds(value)));
                    Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(AutoHideAdorner.TopProperty));
                    storyboard.Children.Add(doubleAnimation);
                }
                if (!LayoutHelpers.IsClose(bounds.Bottom, val.Bottom))
                {
                    doubleAnimation = new DoubleAnimation(bounds.Bottom, new Duration(TimeSpan.FromMilliseconds(value)));
                    Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(AutoHideAdorner.BottomProperty));
                    storyboard.Children.Add(doubleAnimation);
                }
                if (!LayoutHelpers.IsClose(bounds.Left, val.Left))
                {
                    doubleAnimation = new DoubleAnimation(bounds.Left, new Duration(TimeSpan.FromMilliseconds(value)));
                    Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(AutoHideAdorner.LeftProperty));
                    storyboard.Children.Add(doubleAnimation);
                }
                if (!LayoutHelpers.IsClose(bounds.Right, val.Right))
                {
                    doubleAnimation = new DoubleAnimation(bounds.Left, new Duration(TimeSpan.FromMilliseconds(value)));
                    Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(AutoHideAdorner.RightProperty));
                    storyboard.Children.Add(doubleAnimation);
                }
                doubleAnimation = new DoubleAnimation(0.0, new Duration(TimeSpan.FromMilliseconds(value)));
                Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(UIElement.OpacityProperty));
                storyboard.Children.Add(doubleAnimation);
                storyboard.Completed += snapshotImage.RemoveOnAnimationCompleted;
                storyboard.Begin(snapshotImage);
            }
            return;
        }
        if (dw.AutoHideOpen)
        {
            dw.AutoHideOpen = false;
        }
        autoHidePanel.Items.Remove(dw);
        dw.LastAutoHideSize = default;
        if (dw.LastDockWindowGroup == null && GetDockElementFromId(dw.LastDockWindowGroupId) == null)
        {
            foreach (object item in (IEnumerable)autoHidePanel.Items)
            {
                if (item is DockWindow dockWindow2 && dockWindow2.LastDockWindowGroupId == dw.LastDockWindowGroupId && dockWindow2.LastDockWindowGroup != null)
                {
                    dw.LastDockWindowGroup = dockWindow2.LastDockWindowGroup;
                    dockWindow2.LastDockWindowGroup = null;
                    break;
                }
            }
        }
        if (dw.LastDockWindowGroup != null)
        {
            DockWindowGroup lastDockWindowGroup = dw.LastDockWindowGroup;
            lastDockWindowGroup.Items.Add(dw);
            lastDockWindowGroup.UpdateVisibility();
            lastDockWindowGroup.SelectedItem = dw;
            RestoreLastDockPosition(lastDockWindowGroup);
        }
        else
        {
            DockWindowGroup dockWindowGroup2 = GetDockElementFromId(dw.LastDockWindowGroupId) as DockWindowGroup;
            if (dockWindowGroup2 != null && GetDockFromDockWindowGroup(dockWindowGroup2) == dockFromDockWindow)
            {
                dockWindowGroup2.Items.Add(dw);
            }
            else
            {
                dockWindowGroup2 = new DockWindowGroup();
                dockWindowGroup2.Items.Add(dw);
                DockWindow(dockWindowGroup2, GetDockSideFromDock(dockFromDockWindow), fullSize: false, actionSource, raiseEvents: true);
            }
            dockWindowGroup2.SelectedItem = dw;
            dockWindowGroup2.UpdateVisibility();
        }
        dw.LastDockWindowGroup = null;
        dw.LastDockWindowGroupId = "";
    }

    [MirrorVerified("Release IL")]
    private void ExecuteDockAsDocumentWindow(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.Source is DockWindow)
        {
            DockWindow dockWindow = e.Source as DockWindow;
            if (!dockWindow.IsAutoHide && dockWindow.CanDockAsDocument && !GetIsDocument(dockWindow))
            {
                SaveCurrentDockInfo(dockWindow);
                DockWindowGroup dockWindowGroup = null;
                DockWindowGroup dockWindowGroup2 = null;
                int insertIndex = -1;
                if (dockWindow.ParentGroup.Items.Count == 1)
                {
                    dockWindowGroup = dockWindow.ParentGroup;
                }
                else
                {
                    dockWindowGroup2 = dockWindow.ParentGroup;
                    if (dockWindowGroup2 != null)
                    {
                        insertIndex = dockWindowGroup2.Items.IndexOf(dockWindow);
                    }
                    dockWindowGroup = new DockWindowGroup();
                    Detach(dockWindow);
                    dockWindowGroup.Items.Add(dockWindow);
                }
                DockWindowGroup dockWindowGroup3 = FindTargetDockDocumentGroup();
                bool flag = false;
                if (dockWindowGroup3 != null)
                {
                    flag = DockWindow(dockWindowGroup, dockWindowGroup3, eDockSide.Tab);
                }
                else
                {
                    flag = DockWindow(dockWindowGroup, eDockSide.Tab);
                }
                if (!flag && dockWindowGroup2 != null)
                {
                    Detach(dockWindow);
                    dockWindowGroup2.Items.Insert(insertIndex, dockWindow);
                }
            }
        }
        e.Handled = true;
    }

    [MirrorVerified("Release IL")]
    internal void OpenAutoHidePopup(DockWindow dw, bool disableAnimation)
    {
        AutoHidePopup autoHidePopup = new AutoHidePopup();
        autoHidePopup.DockWindow = dw;
        autoHidePopup.Opacity = 0.0;
        SplitPanel splitPanel = new SplitPanel();
        DockWindowGroup dockWindowGroup = new DockWindowGroup();
        dockWindowGroup.AutoHideGroup = true;
        Dock dockFromDockWindow = GetDockFromDockWindow(dw);
        AutoHidePanel autoHidePanel = GetAutoHidePanel(dockFromDockWindow);
        dockWindowGroup.TabVisibility = Visibility.Collapsed;
        dockWindowGroup.SelectedContent = dw.Content;
        dockWindowGroup.SelectedContentHeader = dockWindowGroup.GetHeaderCopy(dw.Header);
        dockWindowGroup.SelectedDockWindow = dw;
        dockWindowGroup.CanAutoHide = dw.CanAutoHide;
        dockWindowGroup.CanClose = dw.CanClose;
        dockWindowGroup.IsAutoHide = true;
        splitPanel.Children.Add(dockWindowGroup);
        SetDock(splitPanel, dockFromDockWindow);
        autoHidePopup.Children.Add(splitPanel);
        Canvas.SetLeft(splitPanel, 0.0);
        Canvas.SetTop(splitPanel, 0.0);
        GetAutoHideAdorner().Children.Add(autoHidePopup);
        bool flag = AnimationEnabled && !disableAnimation;
        DoubleAnimation doubleAnimation = null;
        if (flag)
        {
            doubleAnimation = new DoubleAnimation();
            doubleAnimation.Duration = TimeSpan.FromMilliseconds(200L);
            doubleAnimation.DecelerationRatio = 0.2;
        }
        AutoHidePanel autoHidePanel2 = GetAutoHidePanel(dockFromDockWindow);
        Size val;
        if (dockFromDockWindow == Dock.Bottom)
        {
            autoHidePopup.Width = ActualWidth;
            Binding binding2 = new Binding("ActualWidth");
            binding2.Source = this;
            BindingOperations.SetBinding(autoHidePopup, FrameworkElement.WidthProperty, binding2);
            BindingOperations.SetBinding(splitPanel, FrameworkElement.WidthProperty, binding2);
            val = dw.LastAutoHideSize;
            double height2;
            if (!(val.Height > 0.0))
            {
                val = dw.LastDockedSize;
                height2 = val.Height;
            }
            else
            {
                val = dw.LastAutoHideSize;
                height2 = val.Height;
            }
            splitPanel.Height = height2;
            AutoHideAdorner.SetBottom(autoHidePopup, ActualHeight - autoHidePanel2.ActualHeight);
            double num2 = ActualHeight - autoHidePanel2.ActualHeight - splitPanel.Height;
            if (flag)
            {
                AutoHideAdorner.SetTop(autoHidePopup, ActualHeight - autoHidePanel2.ActualHeight);
                doubleAnimation.To = num2;
                autoHidePopup.BeginAnimation(AutoHideAdorner.TopProperty, doubleAnimation);
            }
            else
            {
                AutoHideAdorner.SetTop(autoHidePopup, num2);
            }
        }
        else if (dockFromDockWindow == Dock.Right)
        {
            autoHidePopup.Height = autoHidePanel.ActualWidth;
            splitPanel.Height = autoHidePanel.ActualWidth;
            Binding binding4 = new Binding("ActualWidth");
            binding4.Source = autoHidePanel;
            BindingOperations.SetBinding(autoHidePopup, FrameworkElement.HeightProperty, binding4);
            BindingOperations.SetBinding(splitPanel, FrameworkElement.HeightProperty, binding4);
            val = dw.LastAutoHideSize;
            double width2;
            if (!(val.Width > 0.0))
            {
                val = dw.LastDockedSize;
                width2 = val.Width;
            }
            else
            {
                val = dw.LastAutoHideSize;
                width2 = val.Width;
            }
            splitPanel.Width = width2;
            AutoHideAdorner.SetRight(autoHidePopup, ActualWidth - autoHidePanel2.ActualHeight);
            double num4 = ActualWidth - autoHidePanel2.ActualHeight - splitPanel.Width;
            if (flag)
            {
                AutoHideAdorner.SetLeft(autoHidePopup, ActualWidth - autoHidePanel2.ActualHeight);
                doubleAnimation.To = num4;
                autoHidePopup.BeginAnimation(AutoHideAdorner.LeftProperty, doubleAnimation);
            }
            else
            {
                AutoHideAdorner.SetLeft(autoHidePopup, num4);
            }
        }
        else if (dockFromDockWindow == Dock.Left)
        {
            Rect layoutSlot = LayoutInformation.GetLayoutSlot(autoHidePanel);
            AutoHideAdorner.SetTop(autoHidePopup, layoutSlot.Y);
            autoHidePopup.Height = autoHidePanel.ActualWidth;
            splitPanel.Height = autoHidePanel.ActualWidth;
            Binding binding3 = new Binding("ActualWidth");
            binding3.Source = autoHidePanel;
            BindingOperations.SetBinding(autoHidePopup, FrameworkElement.HeightProperty, binding3);
            BindingOperations.SetBinding(splitPanel, FrameworkElement.HeightProperty, binding3);
            val = dw.LastAutoHideSize;
            double width;
            if (!(val.Width > 0.0))
            {
                val = dw.LastDockedSize;
                width = val.Width;
            }
            else
            {
                val = dw.LastAutoHideSize;
                width = val.Width;
            }
            splitPanel.Width = width;
            AutoHideAdorner.SetLeft(autoHidePopup, autoHidePanel2.ActualHeight);
            double num3 = autoHidePanel2.ActualHeight + splitPanel.Width;
            if (flag)
            {
                AutoHideAdorner.SetRight(autoHidePopup, autoHidePanel2.ActualHeight);
                doubleAnimation.To = num3;
                autoHidePopup.BeginAnimation(AutoHideAdorner.RightProperty, doubleAnimation);
            }
            else
            {
                AutoHideAdorner.SetRight(autoHidePopup, num3);
            }
        }
        else if (dockFromDockWindow == Dock.Top)
        {
            autoHidePopup.Width = ActualWidth;
            splitPanel.Width = ActualWidth;
            Binding binding = new Binding("ActualWidth");
            binding.Source = this;
            BindingOperations.SetBinding(autoHidePopup, FrameworkElement.WidthProperty, binding);
            BindingOperations.SetBinding(splitPanel, FrameworkElement.WidthProperty, binding);
            val = dw.LastAutoHideSize;
            double height;
            if (!(val.Height > 0.0))
            {
                val = dw.LastDockedSize;
                height = val.Height;
            }
            else
            {
                val = dw.LastAutoHideSize;
                height = val.Height;
            }
            splitPanel.Height = height;
            AutoHideAdorner.SetTop(autoHidePopup, autoHidePanel2.ActualHeight);
            double num = autoHidePanel2.ActualHeight + splitPanel.Height;
            if (flag)
            {
                AutoHideAdorner.SetBottom(autoHidePopup, autoHidePanel2.ActualHeight);
                doubleAnimation.To = num;
                autoHidePopup.BeginAnimation(AutoHideAdorner.BottomProperty, doubleAnimation);
            }
            else
            {
                AutoHideAdorner.SetBottom(autoHidePopup, num);
            }
        }
        if (flag)
        {
            doubleAnimation = new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(120L));
            autoHidePopup.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
        }
        else
        {
            autoHidePopup.Opacity = 1.0;
        }
        bool flag2 = false;
        if (dw.Content is IInputElement)
        {
            flag2 = ((IInputElement)dw.Content).Focus();
        }
        if (!flag2)
        {
            flag2 = autoHidePopup.Focus();
        }
    }
}
