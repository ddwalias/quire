using System;
using System.Windows;
using Quire.Controls.Core;
using Quire.DevComponents.WpfRibbon;
using Quire.FunctionalitiesLimitation;
using Quire.Services;

namespace Quire.Behaviors;

public partial class UIFunctionalityWithoutCommandAttachedBehavior
{
    public static DependencyProperty FunctionalityKeyProperty = DependencyProperty.Register("FunctionalityKey", typeof(EnumFunctionalityKey), typeof(UIFunctionalityWithoutCommandAttachedBehavior), new FrameworkPropertyMetadata(EnumFunctionalityKey.GlobalCategory));

    private EnumFunctionalityBehaviorKey _uiElementBehaviorKey;

    public EnumFunctionalityKey FunctionalityKey
    {
        get => (EnumFunctionalityKey)GetValue(FunctionalityKeyProperty);
        set => SetValue(FunctionalityKeyProperty, value);
    }

    protected override void OnLoaded()
    {
        base.OnLoaded();
        if (AssociatedObject is ButtonDropDown)
        {
            ButtonDropDown buttonDropDown = AssociatedObject as ButtonDropDown;
            DebugTools.DevAssert(FunctionalityKey != EnumFunctionalityKey.GlobalCategory, "Functionality key was not set (or set as GlobalCategory) for UI element with no command.");
            _uiElementBehaviorKey = FunctionalityServiceWrapper.Instance.GetFunctionalityBehaviorKey(FunctionalityKey);
            SetUIFunctionalityBehaviorKey(AssociatedObject, _uiElementBehaviorKey);
            UpdateUIElementImageForButtonDropDown(buttonDropDown.Image, buttonDropDown.ImageSmall, buttonDropDown.Header, _uiElementBehaviorKey);
            UpdateUIToolTip(buttonDropDown, _uiElementBehaviorKey);
            FunctionalityServiceWrapper.Instance.FunctionalityServiceLicenseTypeChanged += OnFunctionalityServicePropertyChanged;
            if (buttonDropDown.Role == eButtonRole.DropDown)
            {
                buttonDropDown.PreviewOpenPopup += ButtonDropDownOnPreviewOpen;
                return;
            }
            DebugTools.DevAssert(!buttonDropDown.IsCheckable && buttonDropDown.OptionGroup.IsNullOrEmpty(), null);
            buttonDropDown.PreviewClick += ButtonDropDownOnPreviewOpen;
        }
    }

    private void OnFunctionalityServicePropertyChanged(object sender, EventArgs eventArgs)
    {
        EnumFunctionalityBehaviorKey functionalityBehaviorKey = FunctionalityServiceWrapper.Instance.GetFunctionalityBehaviorKey(FunctionalityKey);
        if (functionalityBehaviorKey != _uiElementBehaviorKey)
        {
            SetAndUpdateElementBehavior(functionalityBehaviorKey);
        }
    }

    private void SetAndUpdateElementBehavior(EnumFunctionalityBehaviorKey functionalityBehaviorKey)
    {
        _uiElementBehaviorKey = functionalityBehaviorKey;
        if (AssociatedObject is ButtonDropDown)
        {
            ButtonDropDown buttonDropDown = AssociatedObject as ButtonDropDown;
            SetUIFunctionalityBehaviorKey(buttonDropDown, _uiElementBehaviorKey);
            UpdateUIElementImageForButtonDropDown(buttonDropDown.Image, buttonDropDown.ImageSmall, buttonDropDown.Header, _uiElementBehaviorKey);
            UpdateUIToolTip(buttonDropDown, _uiElementBehaviorKey);
        }
    }

    private void ButtonDropDownOnPreviewOpen(object sender, RoutedEventArgs e)
    {
        if (_uiElementBehaviorKey == EnumFunctionalityBehaviorKey.FreemiumBehavior)
        {
            e.Handled = true;
            AppCommands.DisplayFreemiumAboutBox.Execute(new DisplayFreemiumAboutBoxCommandParameter(AssociatedObject, FunctionalityKey), null);
        }
    }
}
