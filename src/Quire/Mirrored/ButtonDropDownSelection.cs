using System;
using System.Windows;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class ButtonDropDownSelection
{
    public override void EndInit()
    {
        base.EndInit();
    }

    private void childButton_Checked(object sender, RoutedEventArgs e)
    {
        ButtonDropDown buttonDropDown = (ButtonDropDown)sender;
        if (buttonDropDown != null && buttonDropDown.IsChecked)
        {
            Header = buttonDropDown.Header;
        }
    }
}
