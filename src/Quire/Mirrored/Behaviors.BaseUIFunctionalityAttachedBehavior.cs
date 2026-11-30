using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.DevComponents.WpfRibbon;
using Quire.FunctionalitiesLimitation;
using Quire.Services;

namespace Quire.Behaviors;

public partial class BaseUIFunctionalityAttachedBehavior
{
    public BaseUIFunctionalityAttachedBehavior()
    {
    }

    protected override void OnAttached()
    {
        base.OnAttached();
        AppServiceRegistry.GetService<IFrameworkElementFacade>().ExecuteOnLoad(AssociatedObject, OnLoaded);
    }

    protected virtual void OnLoaded()
    {
        // Mathcad tests the possible element types before entering its laid-out handlers.
        ButtonDropDown buttonDropDown;
        PrimeContextMenuItem primeContextMenuItem;
        FunctionLabel functionLabel;
        FrameworkElement frameworkElement = AssociatedObject;
        buttonDropDown = frameworkElement as ButtonDropDown;
        if (buttonDropDown != null) goto HandleButtonDropDown; // lint-ok: Mathcad IL branches into the laid-out handler block.

        primeContextMenuItem = frameworkElement as PrimeContextMenuItem;
        if (primeContextMenuItem != null) goto HandlePrimeContextMenuItem; // lint-ok: Mathcad IL branches into the laid-out handler block.

        functionLabel = frameworkElement as FunctionLabel;
        if (functionLabel != null) goto HandleFunctionLabel; // lint-ok: Mathcad IL branches into the laid-out handler block.

        if (!(frameworkElement is TreeView)) goto HandleUnhandledElement; // lint-ok: Mathcad IL branches into the laid-out handler block.
        goto Done; // lint-ok: Mathcad IL branches around the laid-out handler blocks.

    HandleButtonDropDown: // lint-ok: Mathcad IL handler block follows the ordered type dispatch.
        GetLockImages(buttonDropDown);
        _originalImageSource = GetImage(buttonDropDown.Image)?.Source;
        _originalImageSmallSource = GetImage(buttonDropDown.ImageSmall)?.Source;
        if (_originalImageSource == null && _originalImageSmallSource == null)
        {
            _originalHeaderImageSource = GetImage(buttonDropDown.Header)?.Source;
        }

        AddTrialAndFreemiumToolTip(buttonDropDown.ToolTip);
        return;

    HandlePrimeContextMenuItem: // lint-ok: Mathcad IL handler block follows the ordered type dispatch.
        GetLockImages(primeContextMenuItem);
        if (primeContextMenuItem.Icon is Image image)
        {
            _originalIconImageSource = image.Source;
            return;
        }

        goto Done; // lint-ok: Mathcad IL branches to the shared return block.

    HandleFunctionLabel: // lint-ok: Mathcad IL handler block follows the ordered type dispatch.
        AddTrialAndFreemiumToolTip(functionLabel.ToolTip);
        return;

    HandleUnhandledElement: // lint-ok: Mathcad IL handler block follows the ordered type dispatch.
        DebugTools.DevAssert(false, "Unhandled element type, should be added here.");

    Done: // lint-ok: Mathcad IL uses a shared return block.
        return;
    }

    private ImageSource _originalImageSource;

    private ImageSource _originalImageSmallSource;

    private ImageSource _originalHeaderImageSource;

    private ImageSource _originalIconImageSource;

    private Image _lockImage32X32;

    private Image _lockImage16X16;

    private static readonly int _stackPanelToolTipEnumCount = Enum.GetNames(typeof(StackPanelToolTipEnum)).Length;

    private static readonly DependencyPropertyKey _uiFunctionalityBehaviorKeyPropertyKey = DependencyProperty.RegisterAttachedReadOnly("UIFunctionalityBehaviorKey", typeof(EnumFunctionalityBehaviorKey), typeof(BaseUIFunctionalityAttachedBehavior), new FrameworkPropertyMetadata(EnumFunctionalityBehaviorKey.FullBehavior, FrameworkPropertyMetadataOptions.Inherits));

    public static readonly DependencyProperty UIFunctionalityBehaviorKeyProperty = _uiFunctionalityBehaviorKeyPropertyKey.DependencyProperty;

    protected static Image GetImage(object value)
    {
        switch (value)
        {
            case Image image:
                return image;
            case Panel panel:
                return panel.Children.OfType<Image>().FirstOrDefault();
            default:
                return null;
        }
    }

    private void GetLockImages(FrameworkElement uiElement)
    {
        _lockImage32X32 = uiElement.TryFindResource("Ribbon.Images.FreemiumLockImage32x32") as Image;
        _lockImage16X16 = uiElement.TryFindResource("Ribbon.Images.FreemiumLockImage16x16") as Image;
    }

    protected void UpdateUIElementImageForButtonDropDown(object buttonDropDownImage, object buttonDropDownImageSmall, object buttonDropDownHeaderImage, EnumFunctionalityBehaviorKey functionalityBehaviorKey)
    {
        if (ShouldReplaceWithLockImages(functionalityBehaviorKey))
        {
            ReplaceWithAppropiateLockImageIfOriginalImageExist(_originalImageSource, buttonDropDownImage);
            ReplaceWithAppropiateLockImageIfOriginalImageExist(_originalImageSmallSource, buttonDropDownImageSmall);
            ReplaceWithAppropiateLockImageForHeaderImageIfOriginalImageExist(_originalHeaderImageSource, buttonDropDownHeaderImage);
        }
        else
        {
            RestoreOriginalImagesIfExist(_originalImageSource, buttonDropDownImage);
            RestoreOriginalImagesIfExist(_originalImageSmallSource, buttonDropDownImageSmall);
            RestoreOriginalImagesIfExist(_originalHeaderImageSource, buttonDropDownHeaderImage);
        }
    }

    protected void UpdateUIElementImageForPrimeContextMenu(object primeContextMenuIconImage, EnumFunctionalityBehaviorKey functionalityBehaviorKey)
    {
        if (ShouldReplaceWithLockImages(functionalityBehaviorKey))
        {
            ReplaceWithAppropiateLockImageIfOriginalImageExist(_originalIconImageSource, primeContextMenuIconImage);
        }
        else
        {
            RestoreOriginalImagesIfExist(_originalIconImageSource, primeContextMenuIconImage);
        }
    }

    private bool ShouldReplaceWithLockImages(EnumFunctionalityBehaviorKey functionalityBehaviorKey)
    {
        bool result = false;
        switch (functionalityBehaviorKey)
        {
            case EnumFunctionalityBehaviorKey.FreemiumBehavior:
                if (_lockImage32X32 != null && _lockImage16X16 != null)
                {
                    result = true;
                }

                break;
            case EnumFunctionalityBehaviorKey.FullBehavior:
            case EnumFunctionalityBehaviorKey.TrialBehavior:
                result = false;
                break;
            default:
                DebugTools.DevAssert(false, "Argument functionalityBehaviorKey out of range.");
                break;
        }

        return result;
    }

    private void ReplaceWithAppropiateLockImageIfOriginalImageExist(ImageSource originalImageSource, object currentElementImage)
    {
        if (originalImageSource != null)
        {
            Image image = GetImage(currentElementImage);
            if (image != null)
            {
                if (image.Width == _lockImage32X32.Width)
                {
                    image.Source = _lockImage32X32.Source;
                }
                else if (image.Width == _lockImage16X16.Width)
                {
                    image.Source = _lockImage16X16.Source;
                }
                else
                {
                    DebugTools.DevAssert(false, "Could not match images width.");
                }
            }
            else
            {
                DebugTools.DevAssert(false, "Current Element Image not of Image type.");
            }
        }
    }

    private void ReplaceWithAppropiateLockImageForHeaderImageIfOriginalImageExist(ImageSource originalImageSource, object currentElementImage)
    {
        if (originalImageSource != null)
        {
            Image image = GetImage(currentElementImage);
            if (image != null)
            {
                if (image.Width == _lockImage32X32.Width || (image.Width == MathSymbolMenuItemConverter.OperatorImageWidth && image.Height == MathSymbolMenuItemConverter.OperatorImageHeight))
                {
                    image.Source = _lockImage32X32.Source;
                }
                else
                {
                    DebugTools.DevAssert(false, "Could not match image width and height.");
                }
            }
            else
            {
                DebugTools.DevAssert(false, "Current Element Image not of Image type.");
            }
        }
    }

    private static void RestoreOriginalImagesIfExist(ImageSource originalImageSource, object currentElementImage)
    {
        if (originalImageSource != null)
        {
            Image image = GetImage(currentElementImage);
            if (image != null)
            {
                image.Source = originalImageSource;
            }
            else
            {
                DebugTools.DevAssert(false, "Current Element Image not of Image type.");
            }
        }
    }

    private static void AddToolTipToStackPanel(StackPanel stackPanel, TextBlock toolTip)
    {
        if (toolTip != null)
        {
            stackPanel.Children.Add(toolTip);
        }
        else
        {
            stackPanel.Children.Add(new TextBlock());
        }
    }

    private void AddTrialAndFreemiumToolTip(object toolTipObject)
    {
        if (toolTipObject != null)
        {
            if (toolTipObject is ToolTip toolTip)
            {
                if (toolTip.Content is TextBlock originalToolTip)
                {
                    StackPanel toolTipStackPanel = new StackPanel();
                    toolTip.Content = toolTipStackPanel;
                    foreach (StackPanelToolTipEnum toolTipType in Enum.GetValues(typeof(StackPanelToolTipEnum)))
                    {
                        switch (toolTipType)
                        {
                            case StackPanelToolTipEnum.OriginalToolTip:
                                toolTipStackPanel.Children.Add(originalToolTip);
                                break;
                            case StackPanelToolTipEnum.TrialToolTip:
                                TextBlock trialToolTip = AssociatedObject.TryFindResource("Ribbon.ToolTips.TrialFunctionalityThatWillExpire") as TextBlock;
                                AddToolTipToStackPanel(toolTipStackPanel, trialToolTip);
                                break;
                            case StackPanelToolTipEnum.FreemiumToolTIp:
                                TextBlock freemiumToolTip = AssociatedObject.TryFindResource("Ribbon.ToolTips.PremiumFunctionalityOnly") as TextBlock;
                                AddToolTipToStackPanel(toolTipStackPanel, freemiumToolTip);
                                break;
                        }
                    }

                    // Mathcad leaves the tooltip loop to the method's shared return after the validation branches.
                    goto Done; // lint-ok: Mathcad IL branches to the shared return after tooltip validation.
                }

                DebugTools.DevAssert(false, "Button ToolTip is not of TextBlock type.");
            }
            else
            {
                DebugTools.DevAssert(false, "Element ToolTip is not of ToolTip type.");
            }
        }

    Done: // lint-ok: Mathcad IL uses a shared return block.
        return;
    }

    protected void UpdateUIToolTip(FrameworkElement element, EnumFunctionalityBehaviorKey functionalityBehaviorKey)
    {
        if (element.ToolTip != null && element.ToolTip is ToolTip toolTip)
        {
            try
            {
                StackPanel toolTipStackPanel = toolTip.Content as StackPanel;
                switch (functionalityBehaviorKey)
                {
                    case EnumFunctionalityBehaviorKey.FullBehavior:
                        SetStackPanelChildrenVisibility(toolTipStackPanel, Visibility.Visible, Visibility.Collapsed, Visibility.Collapsed);
                        break;
                    case EnumFunctionalityBehaviorKey.TrialBehavior:
                        SetStackPanelChildrenVisibility(toolTipStackPanel, Visibility.Visible, Visibility.Visible, Visibility.Collapsed);
                        break;
                    case EnumFunctionalityBehaviorKey.FreemiumBehavior:
                        SetStackPanelChildrenVisibility(toolTipStackPanel, Visibility.Collapsed, Visibility.Collapsed, Visibility.Visible);
                        break;
                    default:
                        DebugTools.DevAssert(false, "Argument functionalityBehaviorKey out of range.");
                        break;
                }
            }
            catch (Exception ex)
            {
                DebugTools.DevAssert(false, ex.Message);
            }
        }
    }

    private static void SetStackPanelChildrenVisibility(StackPanel toolTipStackPanel, Visibility visibilityOriginalToolTip, Visibility visibilityTrialToolTip, Visibility visibilityFreemiumToolTip)
    {
        if (toolTipStackPanel != null && toolTipStackPanel.Children.Count == _stackPanelToolTipEnumCount)
        {
            toolTipStackPanel.Children[0].Visibility = visibilityOriginalToolTip;
            toolTipStackPanel.Children[1].Visibility = visibilityTrialToolTip;
            toolTipStackPanel.Children[2].Visibility = visibilityFreemiumToolTip;
        }
        else
        {
            DebugTools.DevAssert(false, "Invalid or missing parameters for setting the tooltip StackPanel children visibility.");
        }
    }

    public static EnumFunctionalityBehaviorKey GetUIFunctionalityBehaviorKey(DependencyObject d)
    {
        return (EnumFunctionalityBehaviorKey)d.GetValue(UIFunctionalityBehaviorKeyProperty);
    }

    protected static void SetUIFunctionalityBehaviorKey(DependencyObject d, EnumFunctionalityBehaviorKey functionalityBehaviorKey)
    {
        d.SetValue(_uiFunctionalityBehaviorKeyPropertyKey, functionalityBehaviorKey);
    }
}
