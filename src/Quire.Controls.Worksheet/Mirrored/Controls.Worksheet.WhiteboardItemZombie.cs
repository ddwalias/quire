using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using Quire.Controls.Core;
using Quire.Controls.Core.Whiteboard;
using Quire.Core;
using Quire.Services;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public partial class WhiteboardItemZombie
{
    private readonly Rectangle _zombieRect;

    private ZombieAdorner _zombieAdorner;

    private static IWhiteboardItemManager _itemManager;

    private readonly IWhiteboardItem _item;

    private readonly FrameworkElement _itemElement;

    private SnappableZombieItemHelper _snappableHelper;

    public static IWhiteboardItemManager ItemManager
    {
        get
        {
            if (_itemManager == null || !_itemManager.IsConnected)
            {
                return _itemManager = AppServiceRegistry.GetService<IWhiteboardItemManager>();
            }
            return _itemManager;
        }
    }

    public IWhiteboardItem Item => _item;

    public WhiteboardItemZombie(IWhiteboardItem item)
    {
        _item = item;
        _itemElement = item as FrameworkElement;
        SnapsToPixelItem = _item as IMaybeHasPointThatSnapsToPixel;
        _zombieRect = new Rectangle();
        _snappableHelper = SnappableZombieItemHelper.Create(this, isPageDescendant: true);
        _snappableHelper.RenderTarget = _zombieRect;
        Content = _zombieRect;
        Loaded += (object sender, RoutedEventArgs args) =>
        {
            HandleZombieLoaded();
        };
        DependencyPropertyChangeManager.AddPropertyChangedHandler(UIElement.VisibilityProperty, this, HandleZombieVisibilityChanged);
    }

    private void HandleZombieVisibilityChanged(object sender, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
    {
        if (_zombieAdorner != null)
        {
            _zombieAdorner.Visibility = Visibility;
        }
    }

    public void ResetVisualBrush()
    {
        _zombieRect.Fill = null;
        if (_zombieAdorner != null)
        {
            _zombieAdorner.Visual = null;
        }
    }

    public void Hide()
    {
        Visibility = Visibility.Hidden;
    }

    public void Show()
    {
        Visibility = Visibility.Visible;
    }

    public Size ItemSize { get; set; }

    public Rect ItemBounds { get; set; }

    public double ItemVerticalAlignmentOffset { get; set; }

    private void HandleZombieLoaded()
    {
        if (_isDisposed)
        {
            return;
        }
        ItemManager.ExecuteOnLayoutUpdated(Item, () =>
        {
            if (!_isDisposed)
            {
                UpdateZombieRect();
            }
        });
    }

    private bool _isDisposed;

    public void UpdateZombieRect()
    {
        if (_isDisposed)
        {
            return;
        }
        _zombieRect.Height = ItemBounds.Height;
        _zombieRect.Width = ItemBounds.Width;
        _zombieRect.Fill = ImageUtils.CreateVisualBrush(_itemElement, ItemBounds);
        AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(_zombieRect);
        if (adornerLayer != null)
        {
            adornerLayer.GetAdorners(_zombieRect)?.Each(adornerLayer.Remove);
            Rect box;
            Rect bounds;
            if (Clip == null)
            {
                box = ItemBounds;
                bounds = new Rect(ItemBounds.Size);
            }
            else
            {
                bounds = Clip.Bounds;
                box = new Rect(ZombieCreator.ConvertPointFromZombieToItem(bounds.TopLeft, this), bounds.Size);
            }
            _zombieAdorner = new ZombieAdorner(_zombieRect, ImageUtils.CreateVisualBrush(AdornerLayer.GetAdornerLayer(_itemElement), box), bounds)
            {
                Visibility = Visibility
            };
            adornerLayer.Add(_zombieAdorner);
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public event Action<IWhiteboardItem> OnGotFocusEvent;

    public event Action<IWhiteboardItem, Direction> RequestRemove;

    public double VerticalAlignmentOffset => 0.0;

    public bool IsEmpty => throw new NotImplementedException();

    public void Activate(bool isActive)
    {
        throw new NotImplementedException();
    }

    public Vector? NavigateIntoItem(Direction direction)
    {
        throw new NotImplementedException();
    }

    public void SimulateMouseClick(Point location, int numberOfClicks)
    {
    }

    public ISnapToPixelHelper SnappingHelper => _snappableHelper;

    public GeneralTransform ItemToZombieTransform
    {
        get
        {
            Point val = ZombieCreator.ConvertPointFromZombieToItem(default, this);
            return new TranslateTransform(val.X, val.Y).Inverse;
        }
    }

    public IMaybeHasPointThatSnapsToPixel SnapsToPixelItem { get; private set; }

    public void Dispose()
    {
        DependencyPropertyChangeManager.RemovePropertyChangedHandler(UIElement.VisibilityProperty, this, HandleZombieVisibilityChanged);
        _snappableHelper = null;
        _isDisposed = true;
    }

    public string GetHelpContext()
    {
        DebugTools.FailAssertion("Zombie items shouldn't expose help context.");
        return null;
    }
}
