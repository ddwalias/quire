#nullable disable
#pragma warning disable

using System.ComponentModel;

using System.Linq;
using Quire.DevComponents.WpfRibbon;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using Quire.Controls.Core;
using Quire.Controls;

namespace Quire;

public partial class FunctionBrowser
{
    public static Type _typeOfthis = typeof(FunctionBrowser);

    public static readonly string FunctionViewByCategory = "FunctionViewByCategory";

    public static readonly string FunctionViewByName = "FunctionViewByName";

    public static readonly string FunctionLabelName = "PART_FunctionLabel";

    public static readonly string HeaderName = "PART_Header";

    private DispatcherTimer _refreshTimer;

    public static readonly DependencyProperty DocumentActiveItemProperty = DependencyProperty.Register("DocumentActiveItem", typeof(IWhiteboardItem), _typeOfthis, new PropertyMetadata());

    public IWhiteboardItem DocumentActiveItem
    {
        get => (IWhiteboardItem)GetValue(DocumentActiveItemProperty);
        set => SetValue(DocumentActiveItemProperty, value);
    }

    public FunctionBrowser()
    {
        InitializeComponent();
        _refreshTimer = new DispatcherTimer();
        _refreshTimer.Stop();
        _refreshTimer.Tick += UpdateView;
        FunctionsTreeView.ItemContainerGenerator.StatusChanged += ItemContainerGeneratorOnStatusChanged;
        CommandBindings.Add(new CommandBinding(EditingCommands.EnterParagraphBreak, SearchCommandExecuted));
        CommandBindings.Add(new CommandBinding(EditingCommands.TabForward, ForwardTabNavigate, CanTabNavigate));
    }

    private void ItemContainerGeneratorOnStatusChanged(object sender, EventArgs e)
    {
        ItemContainerGenerator generator = sender as ItemContainerGenerator;
        if (generator == null || generator.Status != GeneratorStatus.ContainersGenerated)
        {
            return;
        }
        UpdateSelectedItemsOnCollectionChanged();
        Activate();
        FunctionsTreeView.ItemContainerGenerator.StatusChanged -= ItemContainerGeneratorOnStatusChanged;
    }

    private void UpdateSelectedItemsOnCollectionChanged()
    {
        if (FunctionsTreeView.SelectedItem == null && !FunctionsTreeView.Items.IsEmpty && FunctionsTreeView.ItemContainerGenerator.ContainerFromItem(FunctionsTreeView.Items[0]) is TreeViewItem treeViewItem)
        {
            treeViewItem.IsSelected = true;
        }
        if (FunctionsListView != null && FunctionsListView.SelectedItem == null && FunctionsListView.Items.Count > 0)
        {
            FunctionsListView.SelectedItem = FunctionsListView.Items[0];
        }
    }

    public void Activate()
    {
        IInputElement focusedElement = FocusManager.GetFocusedElement(this);
        if (focusedElement == null)
        {
            FocusManager.SetFocusedElement(this, matchingTextBox);
            matchingTextBox.Focus();
        }
        else
        {
            focusedElement.Focus();
        }
    }

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        if (!IsKeyboardFocusWithin)
        {
            Activate();
        }
    }

    private void CanTabNavigate(object sender, CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = GetActiveFocusedElement(out var _);
    }

    private void ForwardTabNavigate(object sender, ExecutedRoutedEventArgs e)
    {
        if (GetActiveFocusedElement(out var activeFocusedElement))
        {
            e.Handled = activeFocusedElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        }
    }

    private bool GetActiveFocusedElement(out UIElement activeFocusedElement)
    {
        activeFocusedElement = (IsKeyboardFocusWithin && FocusManager.GetFocusedElement(this) is UIElement uIElement) ? uIElement : null;
        return activeFocusedElement != null;
    }

    private void matchingTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        Console.WriteLine("Text Change: {0}", matchingTextBox.Text);
        _refreshTimer.Stop();
        _refreshTimer.Interval = new TimeSpan((matchingTextBox.Text.Length < 3) ? 20000000 : 5000000);
        Console.WriteLine("Timer int. : {0}", _refreshTimer.Interval);
        _refreshTimer.Start();
    }

    private void UpdateView(object o, EventArgs e)
    {
        Console.WriteLine("Update     : {0}", matchingTextBox.Text);
        _refreshTimer.Stop();
        UpdateView();
    }

    private void UpdateView()
    {
        ((CollectionViewSource)Resources[FunctionViewByCategory]).View.Refresh();
        ((CollectionViewSource)Resources[FunctionViewByName]).View.Refresh();
        UpdateSelectedItemsOnCollectionChanged();
    }

    private void FunctionFilter(object sender, FilterEventArgs e)
    {
        VisualFunctionDescriptor visualFunctionDescriptor = (VisualFunctionDescriptor)((DictionaryEntry)e.Item).Value;
        string text = visualFunctionDescriptor.DisplayName.ToLower();
        string searchText = matchingTextBox.Text.ToLower();
        string description = visualFunctionDescriptor.Description.ToLower();
        e.Accepted = text.Contains(searchText) || description.Contains(searchText) || ContainedInCategories(searchText, visualFunctionDescriptor.Categories);
    }

    private static bool ContainedInCategories(string match, IEnumerable<string> categories)
    {
        return categories.Any((string category) => category.ToLower().Contains(match));
    }

    private void SearchCommandExecuted(object sender, RoutedEventArgs e)
    {
        UpdateView();
        if (!matchingTextBox.IsKeyboardFocused)
        {
            matchingTextBox.Focus();
        }
    }

    private void RestoreFocusOnActiveDocument()
    {
        DocumentActiveItem?.Activate(isActive: true);
    }

    private void HandleItemCommandExecuted(object sender, RoutedEventArgs e)
    {
        RestoreFocusOnActiveDocument();
    }

    private void MoveFocusToLabel(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is Control control && (sender is ListViewItem || sender is TreeViewItem))
        {
            FunctionLabel notFocusedChildLabel = GetNotFocusedChildLabel(control);
            if (notFocusedChildLabel != null)
            {
                Dispatcher.CurrentDispatcher.BeginInvoke(new Action<FunctionLabel, Control>(DoMoveFocus), DispatcherPriority.Render, new object[2] { notFocusedChildLabel, control });
            }
        }
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad copies the parameter into a synthesized Control temp for the type-pattern switch; Roslyn switches on the parameter directly")]
    internal void DoMoveFocus(FunctionLabel label, Control parentItem) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad emits call (not callvirt) for IsFocused on a null-checked local; Roslyn emits callvirt")]
    private FunctionLabel GetNotFocusedChildLabel(Control item) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void TabControl_OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if ((int)e.Key == 6)
        {
            e.Handled = !(e.OriginalSource is FunctionLabel);
        }
    }

    internal TextBox matchingTextBox;

    internal TreeView FunctionsTreeView;

    internal ListView FunctionsListView;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/functionbrowser.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                ((CollectionViewSource)target).Filter += FunctionFilter;
                break;
            case 2:
                ((CollectionViewSource)target).Filter += FunctionFilter;
                break;
            case 5:
                matchingTextBox = (TextBox)target;
                matchingTextBox.TextChanged += matchingTextBox_TextChanged;
                break;
            case 6:
                ((ButtonEx)target).Click += SearchCommandExecuted;
                break;
            case 7:
                ((TabControl)target).PreviewKeyDown += TabControl_OnPreviewKeyDown;
                break;
            case 8:
                FunctionsTreeView = (TreeView)target;
                break;
            case 9:
                FunctionsListView = (ListView)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IStyleConnector.Connect(int connectionId, object target)
    {
        EventSetter eventSetter;
        switch (connectionId)
        {
            case 3:
                eventSetter = new EventSetter();
                eventSetter.Event = UIElement.GotKeyboardFocusEvent;
                eventSetter.Handler = new KeyboardFocusChangedEventHandler(MoveFocusToLabel);
                ((Style)target).Setters.Add(eventSetter);
                break;
            case 4:
                eventSetter = new EventSetter();
                eventSetter.Event = UIElement.GotKeyboardFocusEvent;
                eventSetter.Handler = new KeyboardFocusChangedEventHandler(MoveFocusToLabel);
                ((Style)target).Setters.Add(eventSetter);
                break;
        }
    }
}
