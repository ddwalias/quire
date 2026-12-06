using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.Controls.Core.Whiteboard;

namespace Quire.Controls.Worksheet;

public partial class ZombieCreator
{
    private Rect? _itemBounds;

    private Size? _itemSize;

    private readonly IDictionary<IWhiteboardItemZombie, int> _zombiePageIndexMap = new Dictionary<IWhiteboardItemZombie, int>();

    private readonly WorksheetPageLayout _pageLayout;

    private static IWorksheetItemManager ItemManager => WorksheetViewModel.ItemManager;

    private int PageIndex { get; set; }

    private IWhiteboardItem Item { get; set; }

    private Rect ItemBounds
    {
        get
        {
            Rect? itemBounds = _itemBounds;
            if (!itemBounds.HasValue)
            {
                return (_itemBounds = ItemManager.GetDescendantBounds(Item)).Value;
            }
            return itemBounds.GetValueOrDefault();
        }
    }

    private Size ItemSize
    {
        get
        {
            Size? itemSize = _itemSize;
            if (!itemSize.HasValue)
            {
                return (_itemSize = ItemManager.GetRenderSize(Item)).Value;
            }
            return itemSize.GetValueOrDefault();
        }
    }

    private double PageBodyHeight => _pageLayout.PageBodyHeight;

    public ZombieCreator(IWhiteboardItem item, int pageIndex, WorksheetPageLayout pageLayout)
    {
        Item = item;
        PageIndex = pageIndex;
        _pageLayout = pageLayout;
    }

    public static double RoundLocation(double value)
    {
        return Math.Round(value, 5);
    }

    public static int CompareLocation(double value1, double value2)
    {
        double firstRoundedLocation = RoundLocation(value1);
        double secondRoundedLocation = RoundLocation(value2);
        if (firstRoundedLocation != secondRoundedLocation)
        {
            if (!(firstRoundedLocation > secondRoundedLocation))
            {
                return -1;
            }
            return 1;
        }
        return 0;
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad keeps the created-zombie count delta on the evaluation stack across the DevAssert call and branches; C# cannot emit that. Three measured shapes: the body as written first differs at #2 (Mathcad reuses one Rect local, slot 5, for every ItemBounds read; Roslyn allocates a fresh temporary); a single reused Rect local matches the locals up to the DevAssert bounds condition (#6, bgt.un.s 24 against 33: Mathcad evaluates the && chain as nested ifs that re-read ItemBounds per clause); the nested-if condition with int condition = 0 first differs at #3 (Quire stores the initial 0 that Mathcad never emits).")]
    public ICollection<IWhiteboardItemZombie> CreateZombies(out IWhiteboardItemZombie activeZombie)
    {
        CreateZombiesData data;
        ICustomSplitItem customSplitItem;
        int numZombiesAbove;
        ICollection<IWhiteboardItemZombie> zombies;
        double extraHeight;
        DebugTools.DevAssert(ItemBounds.Left <= 0.0 && ItemBounds.Right >= ItemSize.Width && ItemBounds.Top <= 0.0 && ItemBounds.Bottom >= ItemSize.Height, null);
        _zombiePageIndexMap.Clear();
        ItemManager.SetItemClipGeometry(Item, null);
        data = new CreateZombiesData
        {
            ItemBoundsTopLeft = GetItemBoundsTopLeftRelativeToItemPage(ItemBounds)
        };
        data.ItemClipLeft = ItemBounds.Left - (data.ItemBoundsLeft + _pageLayout.PageMargin.Left);
        data.ZombieClipLeft = ConvertXcoordFromItemToZombie(data.ItemClipLeft);
        data.ItemClipWidth = ItemBounds.Right - data.ItemClipLeft + _pageLayout.PageWidth;
        data.ZombieClipWidth = ConvertXcoordFromItemToZombie(ItemBounds.Right) - data.ZombieClipLeft + _pageLayout.PageWidth;
        data.ZombieXLocation = RoundLocation(data.ItemBoundsLeft);
        customSplitItem = Item as ICustomSplitItem;
        CreateZombiesAboveItemPage(data, customSplitItem);
        numZombiesAbove = _zombiePageIndexMap.Keys.Count;
        UpdateItemClipAndOffset(data, customSplitItem);
        activeZombie = CreateZombiesBelowItemPage(data, customSplitItem);
        zombies = _zombiePageIndexMap.Keys;
        int numZombiesBelow = zombies.Count - numZombiesAbove;
        DebugTools.DevAssert(numZombiesBelow + numZombiesAbove > 0 || (PageIndex == 0 && data.ItemBoundsTop < 0.0 && data.ItemBoundsTop + ItemBounds.Height <= PageBodyHeight), null);
        extraHeight = _pageLayout.PageHeight * 2.0;
        bool firstItemAboveWorksheet;
        if (numZombiesAbove != 0)
        {
            firstItemAboveWorksheet = GetZombiePageIndex(zombies.First()) == 0 && ItemManager.GetItemLocation(zombies.First()).Y < 0.0;
        }
        else
        {
            firstItemAboveWorksheet = PageIndex == 0 && data.ItemBoundsTop < 0.0;
        }
        if (!firstItemAboveWorksheet)
        {
            IWhiteboardItem firstItem = (numZombiesAbove <= 0) ? Item : zombies.First();
            Rect bounds = ItemManager.GetItemClipGeometry(firstItem).Bounds;
            ItemManager.SetItemClipGeometry(firstItem, new RectangleGeometry(new Rect(bounds.Left, bounds.Top - extraHeight, bounds.Width, bounds.Height + extraHeight)));
        }
        IWhiteboardItem lastItem = (numZombiesBelow <= 0) ? Item : zombies.Last();
        Rect lastBounds = ItemManager.GetItemClipGeometry(lastItem).Bounds;
        ItemManager.SetItemClipGeometry(lastItem, new RectangleGeometry(new Rect(lastBounds.Left, lastBounds.Top, lastBounds.Width, lastBounds.Height + extraHeight)));
        return _zombiePageIndexMap.Keys;
    }

    private void CreateZombiesAboveItemPage(CreateZombiesData data, ICustomSplitItem customSplitItem)
    {
        if (data.ItemBoundsTop >= 0.0)
        {
            return;
        }
        int firstZombiePageIndex = (int)((double)PageIndex - Math.Ceiling(-data.ItemBoundsTop / PageBodyHeight));
        int numZombies = PageIndex - firstZombiePageIndex;
        numZombies.Times((int zombieIndex) =>
        {
            int zombiePageIndex = firstZombiePageIndex + zombieIndex;
            if (zombiePageIndex < 0)
            {
                return;
            }
            double zombieTop = PageBodyHeight * (double)(numZombies - zombieIndex) + data.ItemBoundsTop + data.CollectiveClipOffset;
            Point zombieLocation = new Point(data.ZombieXLocation, zombieTop);
            IWhiteboardItemZombie item = CreateZombie(zombieLocation, zombiePageIndex);
            double clipBottom = ConvertYcoordFromZombieToItem(PageBodyHeight - zombieTop);
            if (CompareLocation(clipBottom, 0.0) <= 0)
            {
                clipBottom = 0.0;
            }
            double splitBottom;
            if (customSplitItem != null)
            {
                splitBottom = customSplitItem.GetValidSplitOffset(clipBottom, PageBodyHeight, ref data.LineNumberHint);
            }
            else
            {
                splitBottom = clipBottom;
            }
            data.CollectiveClipOffset += clipBottom - splitBottom;
            double clipTop = ((zombieTop > 0.0) ? 0.0 : (-zombieTop));
            double zombieSplitBottom = ConvertYcoordFromItemToZombie(splitBottom);
            ItemManager.SetItemClipGeometry(item, new RectangleGeometry(new Rect(data.ZombieClipLeft, clipTop, data.ZombieClipWidth, zombieSplitBottom - clipTop)));
        });
    }

    private void UpdateItemClipAndOffset(CreateZombiesData data, ICustomSplitItem customSplitItem)
    {
        DebugTools.DevAssert(CompareLocation(data.CollectiveClipOffset, 0.0) == 0, null);
        double itemTop = data.ItemBoundsTop + data.CollectiveClipOffset;
        double itemBottom = itemTop + ItemBounds.Height;
        double clipBottom = ConvertYcoordFromZombieToItem(Math.Min(itemBottom, PageBodyHeight) - itemTop);
        double splitBottom;
        if (customSplitItem != null)
        {
            splitBottom = customSplitItem.GetValidSplitOffset(clipBottom, PageBodyHeight, ref data.LineNumberHint);
        }
        else
        {
            splitBottom = clipBottom;
        }
        data.CollectiveClipOffset += clipBottom - splitBottom;
        double clipTop = ItemBounds.Top + ((itemTop > 0.0) ? 0.0 : -itemTop);
        ItemManager.SetItemClipGeometry(Item, new RectangleGeometry(new Rect(data.ItemClipLeft, clipTop, data.ItemClipWidth, splitBottom - clipTop)));
    }

    private IWhiteboardItemZombie CreateZombiesBelowItemPage(CreateZombiesData data, ICustomSplitItem customSplitItem)
    {
        if (!CanCreateZombieBelowItemPage(1))
        {
            return null;
        }
        IWhiteboardItemZombie activeZombie = null;
        double? activeItemTop = null;
        if (Item is IWhiteboardItemContainer { ActiveItem: not null } container)
        {
            activeItemTop = container.ContainerItemManager.TranslatePoint(container.ActiveItem, container, new Point()).Y;
        }
        for (int nZombie = 1; CanCreateZombieBelowItemPage(nZombie); nZombie++)
        {
            double zombieTop = GetZombieTop(nZombie);
            Point zombieLocation = new Point(data.ZombieXLocation, zombieTop);
            IWhiteboardItemZombie zombie = CreateZombie(zombieLocation, PageIndex + nZombie);
            double clipBottom = ConvertYcoordFromZombieToItem(Math.Min(GetZombieBottom(nZombie), PageBodyHeight) - zombieTop);
            double splitBottom = customSplitItem?.GetValidSplitOffset(clipBottom, PageBodyHeight, ref data.LineNumberHint) ?? clipBottom;
            double zombieSplitBottom = ConvertYcoordFromItemToZombie(splitBottom);
            double clipTop = ((zombieTop > 0.0) ? 0.0 : (-zombieTop));
            ItemManager.SetItemClipGeometry(zombie, new RectangleGeometry(new Rect(data.ZombieClipLeft, clipTop, data.ZombieClipWidth, zombieSplitBottom - clipTop)));
            data.CollectiveClipOffset += clipBottom - splitBottom;
            if (activeZombie == null && activeItemTop < zombieSplitBottom)
            {
                activeZombie = zombie;
            }
        }
        return activeZombie;

        double GetZombieTop(int nZombie)
        {
            return RoundLocation(data.ItemBoundsTop - PageBodyHeight * (double)nZombie) + data.CollectiveClipOffset;
        }

        double GetZombieBottom(int nZombie)
        {
            return GetZombieTop(nZombie) + ItemBounds.Height;
        }

        bool CanCreateZombieBelowItemPage(int nZombie)
        {
            return GetZombieBottom(nZombie) > 0.0;
        }
    }

    private Point GetItemBoundsTopLeftRelativeToItemPage(Rect itemBounds)
    {
        return GetItemBoundsTopLeftRelativeToItemPage(Item, itemBounds, PageBodyHeight, PageIndex);
    }

    public static Point GetItemBoundsTopLeftRelativeToItemPage(IWhiteboardItem item, Rect itemBounds, double pageHeight, int pageIndex)
    {
        Point itemWorksheetLocation = ItemManager.GetItemWorksheetLocation(item);
        double top = itemWorksheetLocation.Y - pageHeight * (double)pageIndex + item.VerticalAlignmentOffset + itemBounds.Top;
        return new Point(itemWorksheetLocation.X + itemBounds.Left, top);
    }

    public static void ConvertPageLocationAndClipBoundsFromZombieToItem(IWhiteboardItemZombie zombie, out Point itemPageLocation, out Rect? itemClipBounds)
    {
        ConvertPageLocationAndClipBoundsFromTo(zombie, fromItemToZombie: false, out itemPageLocation, out itemClipBounds);
    }

    public static void ConvertPageLocationAndClipBoundsFromItemToZombie(IWhiteboardItemZombie zombie, out Point zombiePageLocation, out Rect? zombieClipBounds)
    {
        ConvertPageLocationAndClipBoundsFromTo(zombie, fromItemToZombie: true, out zombiePageLocation, out zombieClipBounds);
    }

    public static Point ConvertPointFromZombieToItem(Point pt, IWhiteboardItemZombie zombie)
    {
        return ConvertPointFromTo(pt, zombie, fromItemToZombie: false);
    }

    public static Point ConvertPointFromItemToZombie(Point pt, IWhiteboardItemZombie zombie)
    {
        return ConvertPointFromTo(pt, zombie, fromItemToZombie: true);
    }

    public static double ConvertYcoordFromItemToZombie(double offset, IWhiteboardItemZombie zombie)
    {
        return ConvertYcoordFromTo(offset, zombie.ItemBounds, fromItemToZombie: true);
    }

    private double ConvertYcoordFromZombieToItem(double offset)
    {
        return ConvertYcoordFromTo(offset, ItemBounds, fromItemToZombie: false);
    }

    private double ConvertYcoordFromItemToZombie(double offset)
    {
        return ConvertYcoordFromTo(offset, ItemBounds, fromItemToZombie: true);
    }

    private double ConvertXcoordFromItemToZombie(double xCoord)
    {
        return ConvertXcoordFromTo(xCoord, ItemBounds, fromItemToZombie: true);
    }

    private static double ConvertYcoordFromTo(double offset, Rect itemBounds, bool fromItemToZombie)
    {
        if (!fromItemToZombie)
        {
            return offset + itemBounds.Top;
        }
        return offset - itemBounds.Top;
    }

    private static double ConvertXcoordFromTo(double offset, Rect itemBounds, bool fromItemToZombie)
    {
        if (!fromItemToZombie)
        {
            return offset + itemBounds.Left;
        }
        return offset - itemBounds.Left;
    }

    private static Point ConvertPointFromTo(Point pt, IWhiteboardItemZombie zombie, bool fromItemToZombie)
    {
        return new Point(ConvertXcoordFromTo(pt.X, zombie.ItemBounds, fromItemToZombie), ConvertYcoordFromTo(pt.Y, zombie.ItemBounds, fromItemToZombie));
    }

    private static void ConvertPageLocationAndClipBoundsFromTo(IWhiteboardItemZombie zombie, bool fromItemToZombie, out Point targetPageLocation, out Rect? targetClipBounds)
    {
        double verticalOffset;
        double itemVerticalOffset;
        Point itemLocation;
        Geometry itemClipGeometry;
        if (fromItemToZombie)
        {
            verticalOffset = zombie.ItemVerticalAlignmentOffset;
            itemVerticalOffset = zombie.VerticalAlignmentOffset;
            itemLocation = ItemManager.GetItemLocation(zombie.Item);
            itemClipGeometry = ItemManager.GetItemClipGeometry(zombie.Item);
        }
        else
        {
            verticalOffset = zombie.VerticalAlignmentOffset;
            itemVerticalOffset = zombie.ItemVerticalAlignmentOffset;
            itemLocation = ItemManager.GetItemLocation(zombie);
            itemClipGeometry = ItemManager.GetItemClipGeometry(zombie);
        }
        Point pageLocation = new Point(itemLocation.X, itemLocation.Y + verticalOffset);
        Point offset = ConvertPointFromTo(new Point(0.0, -itemVerticalOffset), zombie, !fromItemToZombie);
        targetPageLocation = pageLocation + (Vector)offset;
        if (itemClipGeometry != null)
        {
            Rect bounds = itemClipGeometry.Bounds;
            targetClipBounds = new Rect(ConvertPointFromTo(bounds.TopLeft, zombie, fromItemToZombie), bounds.Size);
        }
        else
        {
            targetClipBounds = null;
        }
    }

    private IWhiteboardItemZombie CreateZombie(Point zombieLocation, int zombiePageIndex)
    {
        IWhiteboardItemZombie whiteboardItemZombie = WorksheetViewModel.ControlCreator.CreateWhiteboardItemZombie(Item);
        whiteboardItemZombie.ItemBounds = ItemBounds;
        whiteboardItemZombie.ItemSize = ItemSize;
        whiteboardItemZombie.ItemVerticalAlignmentOffset = Item.VerticalAlignmentOffset;
        ItemManager.SetItemLocation(whiteboardItemZombie, zombieLocation);
        _zombiePageIndexMap.Add(whiteboardItemZombie, zombiePageIndex);
        return whiteboardItemZombie;
    }

    public int GetZombiePageIndex(IWhiteboardItemZombie zombie)
    {
        return _zombiePageIndexMap[zombie];
    }

    private partial class CreateZombiesData
    {
        public int LineNumberHint;

        public Point ItemBoundsTopLeft { get; set; }

        public double ItemBoundsTop => ItemBoundsTopLeft.Y;

        public double ItemBoundsLeft => ItemBoundsTopLeft.X;

        public double ItemClipLeft { get; set; }

        public double ZombieClipLeft { get; set; }

        public double ItemClipWidth { get; set; }

        public double ZombieClipWidth { get; set; }

        public double ZombieXLocation { get; set; }

        public double CollectiveClipOffset { get; set; }
    }
}
