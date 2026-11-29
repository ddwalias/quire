namespace Quire;

public partial interface IDropDownSelectorItem
{
    object Value { get; }

    object Header { get; }

    bool IsChecked { get; set; }
}
