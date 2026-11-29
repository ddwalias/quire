using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Collections.Specialized;
using System.Windows.Data;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.Controls.Core.Whiteboard;
using Quire.Controls.Whiteboard;
using Quire.Core;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public partial class HeaderFooterZombieViewModel
{
    private VisualBrush _zombieBackground;

    private readonly IHeaderFooterControl _headerFooter;

    private readonly IDictionary<IWhiteboardItem, WhiteboardItemSizeChangedEventHandler> _itemResizeHandlerMap = new Dictionary<IWhiteboardItem, WhiteboardItemSizeChangedEventHandler>();

    private Visual _visual;

    public ObservableCollection<IWhiteboardItem> ZombieItems { get; private set; }

    public event Action zombieIsInitialized;

    public VisualBrush ZombieBackground
    {
        get
        {
            return _zombieBackground;
        }
        private set
        {
            _zombieBackground = value;
            OnPropertyChanged("ZombieBackground");
        }
    }

    private static IControlFactory ControlCreator => WorksheetViewModel.ControlCreator;

    private static IWhiteboardItemManager ItemManager => WhiteboardViewModel.WhiteboardItemMgr;

    public IMaybeHasPointThatSnapsToPixel SnapsToPixelItem => _headerFooter;

    private IPageNumberControl ZombiePageNumberControl
    {
        get
        {
            if (DebugTools.DevAssert(ZombieItems.Count == 1 && ZombieItems.First() is IPageNumberControl, "Theres should be one item in ZombieItems and it should be a PageNumberControl").Passed)
            {
                return ZombieItems.First() as IPageNumberControl;
            }
            return null;
        }
    }

    public TranslateTransform ItemToZombieTransform => new TranslateTransform(_headerFooter.Margin.Left, _headerFooter.Margin.Top);

    private bool InitZombieBackground()
    {
        Size bodySize = _headerFooter.BodySize;
        if (!double.IsNaN(bodySize.Width))
        {
            bodySize = _headerFooter.BodySize;
            if (!double.IsNaN(bodySize.Height))
            {
                ZombieBackground = GetVisualBrush(_headerFooter);
                zombieIsInitialized?.Invoke();
                return true;
            }
        }
        return false;
    }

    private void OnHeaderFooterBodySizeChanged(object sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == "BodySize" && InitZombieBackground())
        {
            _headerFooter.PropertyChanged -= OnHeaderFooterBodySizeChanged;
        }
    }

    public void ResetVisualBrush()
    {
        if (ZombieBackground != null)
        {
            _visual = ZombieBackground.Visual;
            ZombieBackground.Visual = null;
        }
    }

    public void RestoreVisualBrush()
    {
        if (ZombieBackground != null && _visual != null)
        {
            ZombieBackground.Visual = _visual;
        }
    }

    private void HookupHeaderFooterEvents()
    {
        _headerFooter.WhiteboardItems.RangeChanged += HandleHeaderFooterItemsChanged;
        _headerFooter.PageNumberControlMoved += HandlePageNumberControlMoved;
        _headerFooter.PageNumberControlActivated += HandlePageNumberControlActivated;
    }

    protected override void OnDispose()
    {
        _headerFooter.WhiteboardItems.RangeChanged -= HandleHeaderFooterItemsChanged;
        _headerFooter.PageNumberControlMoved -= HandlePageNumberControlMoved;
        _headerFooter.PageNumberControlActivated -= HandlePageNumberControlActivated;
        _headerFooter.WhiteboardItems.OfType<IPageNumberControl>().Each(RemovePageNumberControlFromZombies);
    }

    private void HandlePageNumberControlActivated(bool isActive)
    {
        if (ZombieItems.Count != 1 || !(ZombieItems.First() is IPageNumberControl))
        {
            return;
        }
        IWhiteboardItem zombiePageNumberControl = ZombiePageNumberControl;
        if (isActive)
        {
            ItemManager.ActivateItem(zombiePageNumberControl);
        }
        else
        {
            ItemManager.DeactivateItem(zombiePageNumberControl);
        }
    }

    private void HandlePageNumberControlResized(IWhiteboardItem pgNumControl, Size newSize)
    {
        if (pgNumControl is FrameworkElement frameworkElement && !double.IsNaN(frameworkElement.Width))
        {
            Size size = new Size(newSize.Width, double.NaN);
            ItemManager.SetSize(ZombiePageNumberControl, size);
        }
    }

    private void HandlePageNumberControlMoved(IPageNumberControl pgNumControl)
    {
        SetZombieLocationAccordingToOriginalControl(ZombiePageNumberControl, pgNumControl);
    }

    private void SetZombieLocationAccordingToOriginalControl(IPageNumberControl zombieControl, IPageNumberControl originalItem)
    {
        Point itemLocation = ItemManager.GetItemLocation(originalItem);
        itemLocation.Offset(_headerFooter.Margin.Left, _headerFooter.Margin.Top + originalItem.VerticalAlignmentOffset);
        ItemManager.SetItemLocation(zombieControl, itemLocation);
    }

    public HeaderFooterZombieViewModel(IHeaderFooterControl control)
    {
        _headerFooter = control;
        HookupHeaderFooterEvents();
        if (!InitZombieBackground())
        {
            _headerFooter.PropertyChanged += OnHeaderFooterBodySizeChanged;
        }
        ZombieItems = new ObservableCollection<IWhiteboardItem>();
        _headerFooter.WhiteboardItems.OfType<IPageNumberControl>().Each(AddPageNumberControl);
    }

    private void HandleHeaderFooterItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
        case NotifyCollectionChangedAction.Add:
            e.NewItems.OfType<IPageNumberControl>().Each(AddPageNumberControl);
            break;
        case NotifyCollectionChangedAction.Remove:
            e.OldItems.OfType<IPageNumberControl>().Each(RemovePageNumberControlFromZombies);
            break;
        default:
            DebugTools.FailAssertion("Unsupported action: {0}", e.Action);
            break;
        case NotifyCollectionChangedAction.Move:
            break;
        }
    }

    private void AddPageNumberControl(IPageNumberControl item)
    {
        IPageNumberControl pageNumberControl = ControlCreator.CreatePageNumberControl(item.TemplateFormat, item.CurrentTextFormat);
        pageNumberControl.CurrentTextFormat = item.CurrentTextFormat;
        pageNumberControl.IsUnregisterWithCommand = true;
        SetZombieLocationAccordingToOriginalControl(pageNumberControl, item);
        if (item is FrameworkElement frameworkElement && !double.IsNaN(frameworkElement.Width))
        {
            Size size = new Size(ItemManager.GetRenderSize(item).Width, double.NaN);
            ItemManager.SetSize(pageNumberControl, size);
        }
        WhiteboardItemSizeChangedEventHandler value = ItemManager.HookupSizeChanged((IWhiteboardItem)item, (Action<IWhiteboardItem, Size>)HandlePageNumberControlResized);
        _itemResizeHandlerMap.Add(item, value);
        item.PropertyChanged += HandlePageNumberControlPropertyChanged;
        DependencyObject dependencyObject = pageNumberControl as DependencyObject;
        if (dependencyObject != null)
        {
            BindingOperations.SetBinding(dependencyObject, WhiteboardDependencyProperties.IsRegionBorderVisibleProperty, new Binding
            {
                Source = item,
                Path = new PropertyPath(WhiteboardDependencyProperties.IsRegionBorderVisibleProperty),
                Mode = BindingMode.TwoWay
            });
        }
        ZombieItems.Add(pageNumberControl);
    }

    private void HandlePageNumberControlPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (sender is PageNumberControl pageNumberControl)
        {
            switch (e.PropertyName)
            {
            case "CurrentTextFormat":
            {
                IPageNumberControl zombiePageNumberControl = ZombiePageNumberControl;
                if (pageNumberControl.CurrentTextFormat != null)
                {
                    pageNumberControl.CurrentTextFormat.ApplyAllTextFormatValuesToControl(zombiePageNumberControl);
                }
                zombiePageNumberControl.CurrentTextFormat = pageNumberControl.CurrentTextFormat;
                break;
            }
            case "VerticalAlignmentOffset":
                SetZombieLocationAccordingToOriginalControl(ZombiePageNumberControl, pageNumberControl);
                break;
            case "TemplateFormat":
                if (ZombiePageNumberControl != null && pageNumberControl.TemplateFormat != null)
                {
                    ZombiePageNumberControl.TemplateFormat = pageNumberControl.TemplateFormat;
                }
                break;
            }
        }
    }

    private void RemovePageNumberControlFromZombies(IPageNumberControl item)
    {
        item.PropertyChanged -= HandlePageNumberControlPropertyChanged;
        ItemManager.UnhookSizeChanged(item, _itemResizeHandlerMap[item]);
        _itemResizeHandlerMap.Remove(item);
        ZombieItems.Clear();
    }

    private VisualBrush GetVisualBrush(IHeaderFooterControl headerFooter)
    {
        if (DebugTools.AssertNotNull(headerFooter.BodySize, null).Failed)
        {
            return null;
        }
        Size size = new Size(headerFooter.BodySize.Width + headerFooter.Margin.Left + headerFooter.Margin.Right, headerFooter.BodySize.Height + headerFooter.Margin.Top + headerFooter.Margin.Bottom);
        return ImageUtils.CreateVisualBrush(headerFooter.CommonContents as FrameworkElement, new Rect(ItemToZombieTransform.Inverse.Transform(new Point(0.0, 0.0)), size));
    }
}
