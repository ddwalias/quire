using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Quire.FunctionalitiesLimitation;

namespace Quire.Behaviors;

public partial class BaseUIFunctionalityAttachedBehavior
{
    public BaseUIFunctionalityAttachedBehavior()
    {
    }

    [global::Quire.Mirror.MirrorBlocked("base type Behavior<T>: AssociatedObject comes from Microsoft.Xaml.Behaviors, Mathcad uses System.Windows.Interactivity")]
    protected override void OnAttached() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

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

    [global::Quire.Mirror.MirrorBlocked("base type Behavior<T>: AssociatedObject comes from Microsoft.Xaml.Behaviors, Mathcad uses System.Windows.Interactivity")]
    private void AddTrialAndFreemiumToolTip(object toolTipObject) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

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
