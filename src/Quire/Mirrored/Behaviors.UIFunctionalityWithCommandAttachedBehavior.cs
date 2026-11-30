using System;
using System.Collections;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interactivity;
using Quire.Controls.Core;
using Quire.DevComponents.WpfRibbon;
using Quire.FunctionalitiesLimitation;
using Quire.Wpf;

namespace Quire.Behaviors;

public partial class UIFunctionalityWithCommandAttachedBehavior
{
    public static readonly DependencyProperty CommandTargetProperty = DependencyProperty.Register("CommandTarget", typeof(IInputElement), typeof(UIFunctionalityWithCommandAttachedBehavior), new FrameworkPropertyMetadata(OnCommandTargetChanged));

    private ICommandSource AssociatedObjectAsCommandSource { get; set; }

    protected override void OnLoaded()
    {
        base.OnLoaded();
        AssociatedObjectAsCommandSource = AssociatedObject as ICommandSource;
        if (AssociatedObjectAsCommandSource != null)
        {
            if (AssociatedObjectAsCommandSource.Command is RoutedUICommand routedUICommand)
            {
                UIFunctionalityCommandWrapper uiCommandWrapper = null;
                RoutedUICommandWithFunctionalityParameterKey routedUICommandWithFunctionalityParameterKey = routedUICommand as RoutedUICommandWithFunctionalityParameterKey;
                switch (AssociatedObject)
                {
                    case ButtonDropDown buttonDropDown:
                        if (routedUICommandWithFunctionalityParameterKey != null && buttonDropDown.CommandParameter != null)
                        {
                            routedUICommandWithFunctionalityParameterKey.SetFunctionalityKeyAccordingParameter(buttonDropDown.CommandParameter);
                            foreach (object item in (IEnumerable)buttonDropDown.Items)
                            {
                                if (item is DropDownSelectorItem { Command: null } dropDownSelectorItem)
                                {
                                    BehaviorCollection behaviors = Interaction.GetBehaviors(dropDownSelectorItem);
                                    UIFunctionalityWithoutCommandAttachedBehavior behavior = new UIFunctionalityWithoutCommandAttachedBehavior
                                    {
                                        FunctionalityKey = routedUICommandWithFunctionalityParameterKey.GetFunctionalityKeyAccordingParameter(dropDownSelectorItem.Value)
                                    };
                                    behaviors.Add(behavior);
                                }
                            }
                        }
                        uiCommandWrapper = new UIFunctionalityCommandWrapper(routedUICommand, buttonDropDown);
                        buttonDropDown.Command = uiCommandWrapper;
                        UpdateUIElementImageForButtonDropDown(buttonDropDown.Image, buttonDropDown.ImageSmall, buttonDropDown.Header, uiCommandWrapper.CommandFunctionalityBehaviorKey);
                        UpdateUIToolTip(buttonDropDown, uiCommandWrapper.CommandFunctionalityBehaviorKey);
                        break;
                    case PrimeContextMenuItem primeContextMenuItem:
                        uiCommandWrapper = new UIFunctionalityCommandWrapper(routedUICommand, primeContextMenuItem);
                        primeContextMenuItem.Command = uiCommandWrapper;
                        if (ShouldReplaceToFreemiumIcon(routedUICommand))
                        {
                            UpdateUIElementImageForPrimeContextMenu(primeContextMenuItem.Icon, uiCommandWrapper.CommandFunctionalityBehaviorKey);
                        }
                        break;
                    case FunctionLabel functionLabel:
                        if (routedUICommandWithFunctionalityParameterKey != null && functionLabel.CommandParameter != null)
                        {
                            routedUICommandWithFunctionalityParameterKey.SetFunctionalityKeyAccordingParameter(functionLabel.CommandParameter);
                        }
                        uiCommandWrapper = new UIFunctionalityCommandWrapper(routedUICommand, functionLabel);
                        functionLabel.Command = uiCommandWrapper;
                        UpdateUIToolTip(functionLabel, uiCommandWrapper.CommandFunctionalityBehaviorKey);
                        break;
                    default:
                        DebugTools.FailAssertion(AssociatedObject?.GetType().Name);
                        break;
                }
                if (uiCommandWrapper != null)
                {
                    SetUIFunctionalityBehaviorKey(AssociatedObject, uiCommandWrapper.CommandFunctionalityBehaviorKey);
                    uiCommandWrapper.FunctionalityBehaviorChanged += (object sender, EventArgs e) =>
                    {
                        UpdateElementBehavior(AssociatedObject, uiCommandWrapper.CommandFunctionalityBehaviorKey);
                    };
                }
                else
                {
                    DebugTools.DevAssert(false, "The command wrapper have not been initialized.");
                }
                BindingOperations.SetBinding(this, CommandTargetProperty, new Binding
                {
                    Source = AssociatedObject,
                    Path = new PropertyPath("CommandTarget"),
                    Mode = BindingMode.OneWay
                });
            }
            else
            {
                DebugTools.DevAssert(false, "Command not RoutedUICommand type.");
            }
        }
        else
        {
            DebugTools.DevAssert(false, "Element of wrong type, cannot hold commands.");
        }
    }

    private bool ShouldReplaceToFreemiumIcon(RoutedUICommand command)
    {
        if (command.Name == "ChangeAlgorithm")
        {
            return false;
        }
        return true;
    }

    private void UpdateElementBehavior(FrameworkElement uiFrameworkElement, EnumFunctionalityBehaviorKey commandFunctionalityBehaviorKey)
    {
        SetUIFunctionalityBehaviorKey(uiFrameworkElement, commandFunctionalityBehaviorKey);
        if (uiFrameworkElement is ButtonDropDown)
        {
            UpdateUIElementImageForButtonDropDown(((ButtonDropDown)uiFrameworkElement).Image, ((ButtonDropDown)uiFrameworkElement).ImageSmall, ((ButtonDropDown)uiFrameworkElement).Header, commandFunctionalityBehaviorKey);
        }
        else if (uiFrameworkElement is PrimeContextMenuItem)
        {
            UpdateUIElementImageForPrimeContextMenu(((PrimeContextMenuItem)uiFrameworkElement).Icon, commandFunctionalityBehaviorKey);
        }
        UpdateUIToolTip(uiFrameworkElement, commandFunctionalityBehaviorKey);
    }

    public IInputElement CommandTarget
    {
        get => (IInputElement)GetValue(CommandTargetProperty);
        set => SetValue(CommandTargetProperty, value);
    }

    private static void OnCommandTargetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is UIFunctionalityWithCommandAttachedBehavior { AssociatedObjectAsCommandSource: not null } behavior && behavior.AssociatedObjectAsCommandSource.Command is UIFunctionalityCommandWrapper commandWrapper)
        {
            commandWrapper.CommandTarget = e.NewValue as IInputElement;
        }
    }
}
