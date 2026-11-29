using System.Collections;
using Quire.DevComponents.WpfRibbon;
#nullable disable

using System.Windows;
using System.Windows.Data;

namespace Quire;

internal partial class StickyDropDownSelector
{
    public object StickyValue
    {
        get
        {
            return GetValue(StickyValueProperty);
        }
        set
        {
            SetValue(StickyValueProperty, value);
        }
    }

    protected override void UpdateHeaderFromChildItem(IDropDownSelectorItem item)
    {
    }

    protected override void SelectionChanged(object sender, RoutedEventArgs e)
    {
        if (sender is IDropDownSelectorItem dropDownSelectorItem)
        {
            CheckedValue = dropDownSelectorItem.Value;
            Binding binding = BindingOperations.GetBinding(this, CurrentValueProperty);
            if (binding != null && binding.Mode == BindingMode.TwoWay)
            {
                CurrentValue = CheckedValue;
            }

            StickyValue = dropDownSelectorItem.Value;
            base.UpdateHeaderFromChildItem(dropDownSelectorItem);
            UpdateChildrenToValue(CurrentValue);
        }
    }

    public StickyDropDownSelector() { }
    public static readonly DependencyProperty StickyValueProperty = DependencyProperty.Register("StickyValue", typeof(object), typeof(StickyDropDownSelector));

    public override void EndInit()
    {
        base.EndInit();
        Role = eButtonRole.SplitButton;
        foreach (DropDownSelectorItem item in (IEnumerable)Items)
        {
            if (StickyValue != null && StickyValue.Equals(item.Value))
            {
                base.UpdateHeaderFromChildItem(item);
                break;
            }
        }
    }

    protected override void OnClick()
    {
        if (Command == null)
        {
            foreach (IDropDownSelectorItem dropDownItem in DropDownItems)
            {
                if (DropDownSelector.MatchValueToItem(dropDownItem, StickyValue))
                {
                    SelectionChanged(dropDownItem, null);
                    break;
                }
            }
        }
    }

}
