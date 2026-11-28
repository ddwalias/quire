using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Controls.Core.Whiteboard;
using Quire.Controls.ExcelComponent;
using Quire.Controls.Worksheet.Printing;
using Quire.Services;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public static partial class PrintTreeXpsDecorator
{
    private static IWhiteboardItemManager _whiteboardItemMgr;

    private static IWhiteboardItemManager ItemManager
    {
        get
        {
            if (_whiteboardItemMgr == null || !_whiteboardItemMgr.IsConnected)
            {
                return _whiteboardItemMgr = AppServiceRegistry.GetService<IWhiteboardItemManager>();
            }
            return _whiteboardItemMgr;
        }
    }

    public static bool CanEnrichPrintingTree { get; set; }

    public static void EnrichPrintingTree(IEnumerable<IPageSnapshot> pages, bool shouldEnrich)
    {
        if (!shouldEnrich || !CanEnrichPrintingTree)
        {
            return;
        }
        DebugTools.LogData("PrintTreeXpsDecorator.EnrichPrintingTree: Enter");
        foreach (IPageSnapshot page in pages)
        {
            EnrichPagePart(page.PageBody, "PageBody");
            EnrichPagePart(page.Header, "Header");
            EnrichPagePart(page.Footer, "Footer");
        }
    }

    private static void EnrichPagePart(IWhiteboardControl pagePart, string name)
    {
        DebugTools.LogData("PrintTreeXpsDecorator.EnrichPagePart(" + name + "): Enter");
        FrameworkElement frameworkElementPart = pagePart as FrameworkElement;
        if (DebugTools.AssertNotNull(frameworkElementPart, null).Passed)
        {
            frameworkElementPart.Name = name;
        }
        string regionPrefix = NameBuilderHelper.Combine(name, "Region");
        pagePart.WhiteboardItems.EachWithIndex((int index, IWhiteboardItem item) =>
        {
            RecursiveSetItemsName(item, index, frameworkElementPart, regionPrefix);
        });
        ProcessAddorners(frameworkElementPart);
    }

    private static void RecursiveSetItemsName(IWhiteboardItem childItem, int index, UIElement parent, string prefix)
    {
        string nestedPrefix = NameBuilderHelper.Combine(prefix, index);
        UIElement uiEClone = childItem as UIElement;
        Rect itemRectForPrint = GetItemRectForPrint(childItem, parent);
        OleObjectControl oleObjectControl = childItem as OleObjectControl;
        Guid guid = (oleObjectControl != null) ? oleObjectControl.View.ClassId : Guid.Empty;
        string name = (guid != Guid.Empty)
            ? NameBuilderHelper.Combine(nestedPrefix, childItem.GetType().Name, guid.ToString("N"), itemRectForPrint)
            : NameBuilderHelper.Combine(nestedPrefix, childItem.GetType().Name, itemRectForPrint);
        ItemManager.SetItemName(childItem, name);
        IEnumerable<IWhiteboardItem> items = null;
        if (childItem is IWhiteboardItemContainer)
        {
            items = (childItem as IWhiteboardItemContainer).WhiteboardItems;
        }
        else if (childItem is ICalculatableContainer && DebugTools.AssertNotNull(uiEClone, null).Passed)
        {
            items = WpfUtils.GetDescendantsOfType<IWhiteboardItem>(uiEClone);
        }
        if (items.IsNotEmpty())
        {
            items.EachWithIndex((int idx, IWhiteboardItem item) =>
            {
                RecursiveSetItemsName(item, idx, uiEClone, nestedPrefix);
            });
        }
    }

    private static Rect GetItemRectForPrint(IWhiteboardItem clone, UIElement parent)
    {
        Rect result = Rect.Empty;
        if (DebugTools.AssertNotNull(parent, null).Failed)
        {
            return result;
        }
        if (parent is IWhiteboardControl)
        {
            result = ItemManager.GetItemRect(clone);
        }
        else if (parent is ICalculatableContainer && clone is UIElement)
        {
            UIElement uIElement = (UIElement)clone;
            Point val = uIElement.TransformToAncestor(parent).Transform(new Point(0.0, 0.0));
            result = new Rect(val, uIElement.RenderSize);
        }
        return result;
    }

    private static void ProcessAddorners(FrameworkElement rootElement)
    {
        List<Adorner> list = WpfUtils.GetDescendantsOfType<AdornerDecorator>(rootElement, recurseAllLevels: true)
            .SelectMany((AdornerDecorator decorator) => WpfUtils.GetDescendantsOfType<Adorner>(decorator.AdornerLayer, recurseAllLevels: true))
            .ToList();
        if (list.IsNullOrEmpty())
        {
            return;
        }
        for (int i = 0; i < list.Count; i++)
        {
            Adorner adorner = list[i];
            string text = "";
            Rect rect = Rect.Empty;
            IWhiteboardItem whiteboardItem = adorner.AdornedElement.TryFindAncestorIncludingSelf<IWhiteboardItem>();
            if (DebugTools.AssertNotNull(whiteboardItem, null).Passed)
            {
                text = ItemManager.GetItemName(whiteboardItem);
                if (DebugTools.DevAssert(text.IsNotEmpty(), null).Passed)
                {
                    text = NameBuilderHelper.StripDimensionsFromName(text);
                }
                UIElement uIElement = whiteboardItem as UIElement;
                if (DebugTools.AssertNotNull(uIElement, null).Passed)
                {
                    GeneralTransform generalTransform = adorner.TransformToVisual(uIElement);
                    rect = new Rect(generalTransform.Transform(new Point(0.0, 0.0)), adorner.RenderSize);
                }
            }
            string name = NameBuilderHelper.Combine(text, "Adorner", i, rect);
            adorner.Name = name;
        }
    }
}
