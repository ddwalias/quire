#nullable disable
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Controls.Primitives;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

public partial class DockWindowSelector
{
    [MirrorVerified("Release IL")]
    protected override void OnSelectionChanged(SelectionChangedEventArgs e)
    {
        base.OnSelectionChanged(e);
        UpdateAllSelectedContent();
        CommandManager.InvalidateRequerySuggested();
    }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ToolWindowsProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey ToolWindowsPropertyKey;

    [MirrorVerified("Release IL")]
    public ObservableCollection<DockWindowInfo> ToolWindows { get => (ObservableCollection<DockWindowInfo>)base.GetValue(ToolWindowsProperty); internal set => base.SetValue(ToolWindowsPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SelectedImageProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SelectedImagePropertyKey;

    [MirrorVerified("Release IL")]
    public object SelectedImage { get => base.GetValue(SelectedImageProperty); internal set => base.SetValue(SelectedImagePropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SelectedHeaderProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SelectedHeaderPropertyKey;

    [MirrorVerified("Release IL")]
    public object SelectedHeader { get => base.GetValue(SelectedHeaderProperty); internal set => base.SetValue(SelectedHeaderPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SelectedDescriptionProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SelectedDescriptionPropertyKey;

    [MirrorVerified("Release IL")]
    public string SelectedDescription { get => (string)base.GetValue(SelectedDescriptionProperty); internal set => base.SetValue(SelectedDescriptionPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty SelectedDockWindowProperty;

    [MirrorVerified("Release IL")]
    private static readonly DependencyPropertyKey SelectedDockWindowPropertyKey;

    [MirrorVerified("Release IL")]
    public DockWindow SelectedDockWindow { get => (DockWindow)base.GetValue(SelectedDockWindowProperty); internal set => base.SetValue(SelectedDockWindowPropertyKey, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ActiveFilesLabelProperty;

    [MirrorVerified("Release IL")]
    public string ActiveFilesLabel { get => (string)base.GetValue(ActiveFilesLabelProperty); set => base.SetValue(ActiveFilesLabelProperty, value); }

    [MirrorVerified("Release IL")]
    public static readonly DependencyProperty ActiveToolWindowsLabelProperty;

    [MirrorVerified("Release IL")]
    public string ActiveToolWindowsLabel { get => (string)base.GetValue(ActiveToolWindowsLabelProperty); set => base.SetValue(ActiveToolWindowsLabelProperty, value); }

    private DockWindowInfo m_SelectedToolWindow;

    internal DockWindowInfo SelectedToolWindow
    {
        get
        {
            return m_SelectedToolWindow;
        }
        set
        {
            if (m_SelectedToolWindow == value)
            {
                return;
            }
            if (m_SelectedToolWindow != null)
            {
                m_SelectedToolWindow.IsSelected = false;
            }
            m_SelectedToolWindow = value;
            if (m_SelectedToolWindow != null)
            {
                m_SelectedToolWindow.IsSelected = true;
                SelectedIndex = -1;
            }
        }
    }

    static DockWindowSelector()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DockWindowSelector), new FrameworkPropertyMetadata(typeof(DockWindowSelector)));
        ActiveToolWindowsLabelProperty = DependencyProperty.Register("ActiveToolWindowsLabel", typeof(string), typeof(DockWindowSelector), new FrameworkPropertyMetadata((object)""));
        ActiveFilesLabelProperty = DependencyProperty.Register("ActiveFilesLabel", typeof(string), typeof(DockWindowSelector), new FrameworkPropertyMetadata((object)""));
        ToolWindowsPropertyKey = DependencyProperty.RegisterReadOnly("ToolWindows", typeof(ObservableCollection<DockWindowInfo>), typeof(DockWindowSelector), new FrameworkPropertyMetadata(null));
        ToolWindowsProperty = ToolWindowsPropertyKey.DependencyProperty;
        SelectedDescriptionPropertyKey = DependencyProperty.RegisterReadOnly("SelectedDescription", typeof(string), typeof(DockWindowSelector), new FrameworkPropertyMetadata((object)""));
        SelectedDescriptionProperty = SelectedDescriptionPropertyKey.DependencyProperty;
        SelectedHeaderPropertyKey = DependencyProperty.RegisterReadOnly("SelectedHeader", typeof(object), typeof(DockWindowSelector), new FrameworkPropertyMetadata(null));
        SelectedHeaderProperty = SelectedHeaderPropertyKey.DependencyProperty;
        SelectedImagePropertyKey = DependencyProperty.RegisterReadOnly("SelectedImage", typeof(object), typeof(DockWindowSelector), new FrameworkPropertyMetadata(null));
        SelectedImageProperty = SelectedImagePropertyKey.DependencyProperty;
        SelectedDockWindowPropertyKey = DependencyProperty.RegisterReadOnly("SelectedDockWindow", typeof(DockWindow), typeof(DockWindowSelector), new FrameworkPropertyMetadata(null));
        SelectedDockWindowProperty = SelectedDockWindowPropertyKey.DependencyProperty;
    }

    public DockWindowSelector()
    {
        ToolWindows = new ObservableCollection<DockWindowInfo>();
        ToolWindows.CollectionChanged += ToolWindows_CollectionChanged;
    }

    private void ToolWindows_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (DockWindowInfo newItem in e.NewItems)
            {
                AddLogicalChild(newItem);
            }
        }
        if (e.OldItems != null)
        {
            foreach (DockWindowInfo newItem2 in e.NewItems)
            {
                RemoveLogicalChild(newItem2);
            }
        }
    }

    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        PropertyInfo property = (this).GetType().GetProperty("CanSelectMultiple", BindingFlags.Instance | BindingFlags.NonPublic);
        if (property != null)
        {
            property.SetValue(this, false, null);
        }
        ItemContainerGenerator.StatusChanged += OnGeneratorStatusChanged;
    }

    private void OnGeneratorStatusChanged(object sender, EventArgs e)
    {
        if (ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
        {
            if (HasItems && SelectedIndex < 0)
            {
                SelectedIndex = 0;
            }
            UpdateAllSelectedContent();
        }
    }

    private void UpdateAllSelectedContent()
    {
        if (SelectedIndex < 0)
        {
            SelectedDescription = "";
            SelectedDockWindow = null;
            SelectedHeader = null;
            SelectedImage = null;
            return;
        }
        DockWindowInfo dockWindowInfo = SelectedItem as DockWindowInfo;
        SelectedDescription = dockWindowInfo.Description;
        SelectedDockWindow = dockWindowInfo.DockWindow;
        SelectedHeader = dockWindowInfo.Header;
        SelectedImage = dockWindowInfo.Image;
        if (SelectedToolWindow != null)
        {
            SelectedToolWindow = null;
        }
    }

    internal void NavigateBack()
    {
        if (Items.Count > 0)
        {
            if (SelectedIndex > 0)
            {
                SelectedIndex--;
            }
            else
            {
                SelectedIndex = Items.Count - 1;
            }
        }
        else if (ToolWindows.Count > 0)
        {
            int num = 0;
            if (SelectedToolWindow == null)
            {
                num = ToolWindows.Count - 1;
            }
            else
            {
                num = ToolWindows.IndexOf(SelectedToolWindow);
                if (num == 0)
                {
                    num = ToolWindows.Count - 1;
                }
                else
                {
                    num--;
                }
            }
            SelectedToolWindow = ToolWindows[num];
        }
    }

    internal void NavigateForward()
    {
        if (Items.Count > 0)
        {
            if (SelectedIndex < Items.Count - 1)
            {
                SelectedIndex++;
            }
            else
            {
                SelectedIndex = 0;
            }
        }
        else if (ToolWindows.Count > 0)
        {
            int num = 0;
            if (SelectedToolWindow == null)
            {
                num = 0;
            }
            else
            {
                num = ToolWindows.IndexOf(SelectedToolWindow);
                if (num == ToolWindows.Count - 1)
                {
                    num = 0;
                }
                else
                {
                    num++;
                }
            }
            SelectedToolWindow = ToolWindows[num];
        }
    }
}
