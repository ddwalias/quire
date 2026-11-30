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

    protected override void OnLoaded()
    {
        base.OnLoaded();
        if (AssociatedObject.TryFindResource(FunctionBrowser.FunctionViewByCategory) is CollectionViewSource collectionViewSource)
        {
            Action<TreeViewItem> action = treeViewCategoryItem =>
            {
                EnumFunctionalityKey categoryFunctionalityKey = GetCategoryFunctionalityKeyForTreeViewItem(treeViewCategoryItem.Items);
                if (TryGetTreeViewCategoryItemName(treeViewCategoryItem, out string categoryName))
                {
                    _treeViewCategoryItemsNamesToFunctionalityKeysDictionary.Add(categoryName, categoryFunctionalityKey);
                    InitilizeTreeViewCategoryItemBehavior(treeViewCategoryItem, categoryFunctionalityKey);
                }
            };
            PerformActionForEachTreeViewCategoryItem(action);
            FunctionalityServiceWrapper.Instance.FunctionalityServiceLicenseTypeChanged += OnFunctionalityServicePropertyChanged;
            ((INotifyCollectionChanged)collectionViewSource.View).CollectionChanged += FunctionBrowserFunctionViewByCategoryViewRefreshed;
        }
        else
        {
            DebugTools.DevAssert(false, "Could not get the FunctionViewByCategory CollectionViewSource View.");
        }
    }

    private void FunctionBrowserFunctionViewByCategoryViewRefreshed(object sender, NotifyCollectionChangedEventArgs e)
    {
        Action<TreeViewItem> action = (TreeViewItem treeViewCategoryItem) =>
        {
            if (TryGetTreeViewCategoryFunctionalityKeyFromDictionary(treeViewCategoryItem, out var categoryFunctionalityKey))
            {
                InitilizeTreeViewCategoryItemBehavior(treeViewCategoryItem, categoryFunctionalityKey);
            }
        };
        PerformActionForEachTreeViewCategoryItem(action);
    }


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

    private static IList<EnumFunctionalityKey> GetItemCategoriesFunctionalityKeys(object functionItem)
    {
        IList<EnumFunctionalityKey> categoryFunctionalityKeys = new List<EnumFunctionalityKey>();
        if (functionItem is DictionaryEntry dictionaryEntry && dictionaryEntry.Value is VisualFunctionDescriptor)
        {
            dictionaryEntry = (DictionaryEntry)functionItem;
            VisualFunctionDescriptor visualFunctionDescriptor = dictionaryEntry.Value as VisualFunctionDescriptor;
            if (visualFunctionDescriptor.CategoryFunctionalityKey != EnumFunctionalityKey.GlobalCategory)
            {
                categoryFunctionalityKeys.Add(visualFunctionDescriptor.CategoryFunctionalityKey);
            }

            if (visualFunctionDescriptor.Category2FunctionalityKey != EnumFunctionalityKey.GlobalCategory)
            {
                categoryFunctionalityKeys.Add(visualFunctionDescriptor.Category2FunctionalityKey);
            }

            if (visualFunctionDescriptor.Category3FunctionalityKey != EnumFunctionalityKey.GlobalCategory)
            {
                categoryFunctionalityKeys.Add(visualFunctionDescriptor.Category3FunctionalityKey);
            }
        }
        else
        {
            DebugTools.DevAssert(false, "TreeViewItem (function inside category) is not valid.");
        }

        return categoryFunctionalityKeys;
    }

    private void OnFunctionalityServicePropertyChanged(object sender, EventArgs eventArgs)
    {
        UpdateElementBehavior();
        CollapseAllLockedCategories();
    }

    private void UpdateElementBehavior()
    {
        Action<TreeViewItem> action = (TreeViewItem treeViewCategoryItem) =>
        {
            if (TryGetTreeViewCategoryFunctionalityKeyFromDictionary(treeViewCategoryItem, out var categoryFunctionalityKey))
            {
                BaseUIFunctionalityAttachedBehavior.SetUIFunctionalityBehaviorKey((DependencyObject)treeViewCategoryItem, FunctionalityServiceWrapper.Instance.GetFunctionalityBehaviorKey(categoryFunctionalityKey));
            }
        };
        PerformActionForEachTreeViewCategoryItem(action);
    }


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

    private void CollapseAllLockedCategories()
    {
        Action<TreeViewItem> action = (TreeViewItem treeViewCategoryItem) =>
        {
            if (BaseUIFunctionalityAttachedBehavior.GetUIFunctionalityBehaviorKey((DependencyObject)treeViewCategoryItem) == EnumFunctionalityBehaviorKey.FreemiumBehavior)
            {
                treeViewCategoryItem.IsExpanded = false;
            }
        };
        PerformActionForEachTreeViewCategoryItem(action);
    }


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

    private void PerformActionForEachTreeViewCategoryItem(Action<TreeViewItem> action)
    {
        if (AssociatedObject is TreeView { ItemContainerGenerator: not null } treeView)
        {
            for (int index = 0; index < treeView.Items.Count; index++)
            {
                if (treeView.ItemContainerGenerator.ContainerFromIndex(index) is TreeViewItem treeViewItem)
                {
                    action(treeViewItem);
                }
                else
                {
                    DebugTools.DevAssert(false, "Could not get the TreeViewItem.");
                }
            }
        }
        else
        {
            DebugTools.DevAssert(false, "Not TreeView type or doesn't have item container (UI) generator.");
        }
    }

    public AllFunctionsBrowserTreeViewUIFunctionalityAttachedBehavior() { }
}
