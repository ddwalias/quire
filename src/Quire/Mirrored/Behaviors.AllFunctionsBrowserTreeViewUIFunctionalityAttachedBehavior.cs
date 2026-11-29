#nullable disable
#pragma warning disable

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using Quire.Controls;
using Quire.FunctionalitiesLimitation;
using Quire.Services;

namespace Quire.Behaviors;

public partial class AllFunctionsBrowserTreeViewUIFunctionalityAttachedBehavior
{
    private readonly Dictionary<string, EnumFunctionalityKey> _treeViewCategoryItemsNamesToFunctionalityKeysDictionary = new Dictionary<string, EnumFunctionalityKey>();

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("base type Behavior<T>: AssociatedObject comes from Microsoft.Xaml.Behaviors, Mathcad uses System.Windows.Interactivity")]
    protected override void OnLoaded() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("closure ordinal is one higher than Mathcad (b__3_0 vs b__2_0); the extra ordinal source is not in this class")]
    private void FunctionBrowserFunctionViewByCategoryViewRefreshed(object sender, NotifyCollectionChangedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void InitilizeTreeViewCategoryItemBehavior(TreeViewItem treeViewCategoryItem, EnumFunctionalityKey categoryFunctionalityKey)
    {
        BaseUIFunctionalityAttachedBehavior.SetUIFunctionalityBehaviorKey((DependencyObject)treeViewCategoryItem, FunctionalityServiceWrapper.Instance.GetFunctionalityBehaviorKey(categoryFunctionalityKey));
        treeViewCategoryItem.Expanded += OnTreeViewItemExpanded;
    }

    private static EnumFunctionalityKey GetCategoryFunctionalityKeyForTreeViewItem(ItemCollection treeViewCategoryItems)
    {
        IEnumerable<EnumFunctionalityKey> enumerable = new List<EnumFunctionalityKey>();
        int intersectionCount = 0;
        if (DebugTools.DevAssert(treeViewCategoryItems.Count > 0, "No function elements inside category.").Passed)
        {
            ((List<EnumFunctionalityKey>)enumerable).AddRange(GetItemCategoriesFunctionalityKeys(treeViewCategoryItems[0]));
            intersectionCount = enumerable.Count();
            for (int index = 1; index < treeViewCategoryItems.Count; index++)
            {
                IList<EnumFunctionalityKey> itemCategoriesFunctionalityKeys = GetItemCategoriesFunctionalityKeys(treeViewCategoryItems[index]);
                enumerable = enumerable.Intersect(itemCategoriesFunctionalityKeys);
                intersectionCount = enumerable.Count();
                if (intersectionCount == 0 || intersectionCount == 1)
                {
                    break;
                }
            }
        }
        DebugTools.DevAssert(intersectionCount == 0 || intersectionCount == 1, "More than one functionality key was found for category.");
        if (enumerable.Count() != 0)
        {
            return enumerable.ElementAt(0);
        }
        return EnumFunctionalityKey.GlobalCategory;
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad reuses the pattern local for the second unbox (slot 1); Roslyn allocates a temp")]
    private static IList<EnumFunctionalityKey> GetItemCategoriesFunctionalityKeys(object functionItem) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void OnFunctionalityServicePropertyChanged(object sender, EventArgs eventArgs)
    {
        UpdateElementBehavior();
        CollapseAllLockedCategories();
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("closure ordinal is one higher than Mathcad (b__8_0 vs b__7_0)")]
    private void UpdateElementBehavior() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void OnTreeViewItemExpanded(object sender, RoutedEventArgs e)
    {
        if (sender is TreeViewItem treeViewItem && BaseUIFunctionalityAttachedBehavior.GetUIFunctionalityBehaviorKey((DependencyObject)treeViewItem) == EnumFunctionalityBehaviorKey.FreemiumBehavior)
        {
            Dispatcher.CurrentDispatcher.BeginInvoke((DispatcherPriority)8, (Delegate)new Action<TreeViewItem, bool>(SetIsExpandedValue), (object)treeViewItem, new object[1] { false });
            e.Handled = true;
            if (TryGetTreeViewCategoryFunctionalityKeyFromDictionary(treeViewItem, out var categoryFunctionalityKey))
            {
                DisplayFreemiumAboutBoxCommandParameter displayFreemiumAboutBoxCommandParameter = new DisplayFreemiumAboutBoxCommandParameter(treeViewItem, categoryFunctionalityKey);
                AppCommands.DisplayFreemiumAboutBox.Execute(displayFreemiumAboutBoxCommandParameter, null);
            }
        }
    }

    private static void SetIsExpandedValue(TreeViewItem treeViewItem, bool value)
    {
        treeViewItem.IsExpanded = value;
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("closure ordinal is one higher than Mathcad (b__11_0 vs b__10_0)")]
    private void CollapseAllLockedCategories() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private static bool TryGetTreeViewCategoryItemName(TreeViewItem treeViewCategoryItem, out string categoryName)
    {
        categoryName = null;
        if (treeViewCategoryItem.Header is CollectionViewGroup collectionViewGroup)
        {
            categoryName = collectionViewGroup.Name as string;
        }
        if (string.IsNullOrEmpty(categoryName))
        {
            DebugTools.DevAssert(false, "Couldn't get string name of the tree view category item.");
            return false;
        }
        return true;
    }

    private bool TryGetTreeViewCategoryFunctionalityKeyFromDictionary(TreeViewItem treeViewCategoryItem, out EnumFunctionalityKey categoryFunctionalityKey)
    {
        categoryFunctionalityKey = EnumFunctionalityKey.GlobalCategory;
        if (TryGetTreeViewCategoryItemName(treeViewCategoryItem, out var categoryName))
        {
            if (_treeViewCategoryItemsNamesToFunctionalityKeysDictionary.ContainsKey(categoryName))
            {
                categoryFunctionalityKey = _treeViewCategoryItemsNamesToFunctionalityKeysDictionary[categoryName];
            }
            else
            {
                DebugTools.DevAssert(false, "Could not find item name in the tree view category dictionary.");
                return false;
            }
        }

        return true;
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("base type Behavior<T>: AssociatedObject comes from Microsoft.Xaml.Behaviors, Mathcad uses System.Windows.Interactivity")]
    private void PerformActionForEachTreeViewCategoryItem(Action<TreeViewItem> action) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

}
