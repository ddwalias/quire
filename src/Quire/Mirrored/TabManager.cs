using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Quire.DevComponents.WpfDock;
using Quire.Controls.Core;
using Quire.Wpf;

namespace Quire;

public partial class TabManager
{
    private const string PartTabPanel = "PART_TabPanel";

    private StackPanel _mTabPanel;

    private const string PartTabScroll = "PART_TabScroll";

    private ScrollViewer _scrollViewer;

    private static readonly Type TypeOfThis;

    public static readonly DependencyProperty ManagedItemsOwnerControlProperty;

    static TabManager()
    {
        TypeOfThis = typeof(TabManager);
        ManagedItemsOwnerControlProperty = DependencyProperty.Register("ManagedItemsOwnerControl", typeof(ItemsControl), TypeOfThis, new PropertyMetadata(null, HandleItemsOwnersControlChanged));
        FocusableProperty.OverrideMetadata(typeof(TabManager), new FrameworkPropertyMetadata(false));
        DefaultStyleKeyProperty.OverrideMetadata(TypeOfThis, new FrameworkPropertyMetadata(TypeOfThis));
    }

    public TabManager()
    {
        IsSynchronizedWithCurrentItem = true;
        ItemsSource = new ObservableCollection<WindowTabTupleData>();
        AddHandler(TabManagerItem.TabManagerItemClickedEvent, new TabManagerItem.TabManagerItemClickedHandler(HandleTabManagerItemClicked));
    }

    public Selector ManagedItemsOwnerControl
    {
        get
        {
            return (Selector)GetValue(ManagedItemsOwnerControlProperty);
        }
        set
        {
            SetValue(ManagedItemsOwnerControlProperty, value);
        }
    }

    public void MoveCurrentTabToIndex(int targetId)
    {
        if (!IsIndexInCollectionRange(targetId) || CollectionView.CurrentItem is not WindowTabTupleData current)
        {
            DebugTools.FailAssertion();
            return;
        }

        ItemsCollection.Remove(current);
        ItemsCollection.Insert(targetId, current);
        UpdateItemsOrder();
        SelectedItem = current;
    }

    public int GetTabIndexForWindow(DockWindow wnd)
    {
        return ItemsCollection.IndexOf(GetDataTupleForWindow(wnd));
    }

    public IList<UIElement> ViewItems => ItemsCollection?.Select(tuple => tuple.Wnd).OfType<UIElement>().ToList();

    public int SelectedViewIndex
    {
        get
        {
            return SelectedIndex;
        }
        set
        {
            if (DebugTools.DevAssert(IsIndexInCollectionRange(value)).Failed)
            {
                return;
            }

            ManagedItemsOwnerControl.SelectedItem = ItemsCollection[value].Wnd;
        }
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _mTabPanel = GetTemplateChild(PartTabPanel) as StackPanel;
        _scrollViewer = GetTemplateChild(PartTabScroll) as ScrollViewer;
        DebugTools.DevAssert(_scrollViewer?.CanContentScroll == false);
    }

    protected override void OnSelectionChanged(SelectionChangedEventArgs e)
    {
        base.OnSelectionChanged(e);
        if (e.AddedItems.Count == 0)
        {
            return;
        }

        ContentPresenter selectedContainer = TabItemContainerAtIndex(SelectedIndex);
        if (DebugTools.AssertNotNull(selectedContainer).Failed)
        {
            return;
        }

        WpfUtils.ExecuteOnLayoutUpdated(selectedContainer, () =>
        {
            if (IsContainerOutOfView(selectedContainer, out Rect rect))
            {
                _scrollViewer.ScrollToHorizontalOffset(CoerceScrollingOffset(_scrollViewer.HorizontalOffset + rect.Left));
            }
        });
    }

    private void HandleTabManagerItemClicked(object sender, TabManagerItemClickedEventArgs e)
    {
        TabManagerItem sourceTabItem = e.SourceTabItem;
        ManagedItemsOwnerControl.SelectedItem = sourceTabItem.WrappedItem.Wnd;
        if (e.OriginalClickArgs.LeftButton == MouseButtonState.Pressed && ItemsCollection.Count > 1)
        {
            PerformTabDragMove(sourceTabItem);
        }
    }

    private static void HandleItemsOwnersControlChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TabManager tabManager)
        {
            return;
        }

        if (e.OldValue != null)
        {
            ((INotifyCollectionChanged)tabManager.ManagedItemsOwnerControl.Items).CollectionChanged -= tabManager.UpdateItems;
            tabManager.ManagedItemsOwnerControl.SelectionChanged -= tabManager.SynchronizeSelection;
        }

        if (e.NewValue != null)
        {
            ((INotifyCollectionChanged)tabManager.ManagedItemsOwnerControl.Items).CollectionChanged += tabManager.UpdateItems;
            tabManager.ManagedItemsOwnerControl.SelectionChanged += tabManager.SynchronizeSelection;
        }
    }

    private void SynchronizeSelection(object sender, SelectionChangedEventArgs e)
    {
        if (e.OriginalSource != ManagedItemsOwnerControl)
        {
            return;
        }

        e.AddedItems.Cast<DockWindow>().ToList().Select(GetDataTupleForWindow).Where(tuple => tuple != null).ToList()?.Each(tuple =>
        {
            SelectedItem = tuple;
        });
    }

    private WindowTabTupleData GetDataTupleForWindow(DockWindow wnd)
    {
        return ItemsCollection?.FirstOrDefault(tuple => tuple.Wnd == wnd);
    }

    private void UpdateItems(object sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                GenerateTabTupleDataListForWindows(e.NewItems, ItemsCollection.Count).Each(tuple =>
                {
                    ItemsCollection.Insert(ItemsCollection.Count, tuple);
                });
                break;
            case NotifyCollectionChangedAction.Remove:
                e.OldItems?.Cast<DockWindow>().Each(wnd =>
                {
                    ItemsCollection.Remove(GetDataTupleForWindow(wnd));
                });
                UpdateItemsOrder();
                break;
            case NotifyCollectionChangedAction.Reset:
                ItemsSource = GenerateTabTupleDataListForWindows(ManagedItemsOwnerControl.Items);
                break;
            default:
                DebugTools.FailAssertion();
                break;
        }
    }

    private static IList<WindowTabTupleData> GenerateTabTupleDataListForWindows(IList items, int startIndex = 0)
    {
        IList<WindowTabTupleData> list = new List<WindowTabTupleData>(items.Count);
        int order = startIndex;
        foreach (object item in items)
        {
            if (item is DockWindow wnd)
            {
                WindowTabTupleData tuple = new WindowTabTupleData(wnd, order++);
                list.Add(tuple);
                continue;
            }

            DebugTools.FailAssertion();
            list = null;
            break;
        }

        return list;
    }

    private void UpdateItemsOrder()
    {
        ItemsCollection?.EachWithIndex((idx, tuple) =>
        {
            tuple.Order = idx;
        });
    }

    private ObservableCollection<WindowTabTupleData> ItemsCollection => (ObservableCollection<WindowTabTupleData>)ItemsSource;

    private bool IsIndexInCollectionRange(int targetId)
    {
        return 0 <= targetId && targetId < ItemsCollection.Count;
    }

    private void SwitchAdjacentTabs(int sourceId, int targetId)
    {
        if (!IsIndexInCollectionRange(targetId) || !IsIndexInCollectionRange(sourceId) || Math.Abs(targetId - sourceId) != 1)
        {
            DebugTools.FailAssertion();
            return;
        }

        ItemsCollection.Move(sourceId, targetId);
        UpdateItemsOrder();
    }

    private CollectionView CollectionView => (CollectionView)CollectionViewSource.GetDefaultView(ItemsSource);

    private ContentPresenter TabItemContainerAtIndex(int index)
    {
        if (!IsIndexInCollectionRange(index))
        {
            return null;
        }

        return (ContentPresenter)ItemContainerGenerator.ContainerFromIndex(index);
    }

    private const int MouseMoveSensitivity = 5;

    private enum MoveDirection
    {
        Indeterminate = 0,
        Left = 1,
        Right = 2,
    }

    private void PerformTabDragMove(TabManagerItem originalTab)
    {
        if (DebugTools.DevAssert(originalTab != null && ItemsCollection.Count > 1).Failed)
        {
            return;
        }

        Point lastPointCache = Mouse.GetPosition(this);
        WindowTabTupleData lastPointOwnerContext = null;
        MoveDirection lastDirection = MoveDirection.Indeterminate;
        CommonDragger commonDragger = new CommonDragger(this, lastPointCache, true, DragMode.Move, originalTab);
        commonDragger.onDragProgress += endPoint =>
        {
            double delta = endPoint.X - lastPointCache.X;
            // The IL branches on `>` (bgt), so the guard is the negated comparison rather than `<=`.
            if (!(Math.Abs(delta) > MouseMoveSensitivity))
            {
                return;
            }

            MoveDirection direction = delta > 0.0 ? MoveDirection.Right : MoveDirection.Left;
            ContentPresenter selectedContainer = TabItemContainerAtIndex(SelectedIndex);
            double mouseX = Mouse.GetPosition(selectedContainer).X;
            int targetIndex = mouseX < 0.0 ? SelectedIndex - 1 : selectedContainer.ActualWidth < mouseX ? SelectedIndex + 1 : -1;
            if (IsIndexInCollectionRange(targetIndex) && (lastPointOwnerContext?.Wnd != ItemsCollection[targetIndex].Wnd || lastDirection != direction))
            {
                lastPointOwnerContext = ItemsCollection[targetIndex];
                ContentPresenter targetContainer = TabItemContainerAtIndex(targetIndex);
                SwitchAdjacentTabs(targetIndex, SelectedIndex);
                SelectedIndex = targetIndex;
                lastDirection = direction;
                if (_scrollViewer == null || targetContainer == null)
                {
                    return;
                }

                if (IsContainerOutOfView(targetContainer, out Rect rect))
                {
                    int margin = 50;
                    double offset = direction == MoveDirection.Right ? rect.Right - _scrollViewer.ViewportWidth + margin : rect.Left - margin;
                    _scrollViewer.ScrollToHorizontalOffset(CoerceScrollingOffset(_scrollViewer.HorizontalOffset + offset));
                }
            }

            lastPointCache = endPoint;
        };
    }

    private bool IsContainerOutOfView(ContentPresenter container, out Rect rect)
    {
        GeneralTransform transform = container.TransformToAncestor(_scrollViewer);
        rect = transform.TransformBounds(new Rect(container.RenderSize));
        return rect.Right.IsGreaterThanOrEqual(_scrollViewer.ViewportWidth, 1E-05) || rect.Left.IsLessThanOrEqual(0.0, 1E-05);
    }

    private double CoerceScrollingOffset(double absoluteOffset)
    {
        // The IL nests the guards: a negative offset reaches the final return of 0.
        if (!absoluteOffset.IsLessThan(0.0))
        {
            if (!absoluteOffset.IsGreaterThan(_scrollViewer.ScrollableWidth))
            {
                return absoluteOffset;
            }

            return _scrollViewer.ScrollableWidth;
        }

        return 0.0;
    }
}
