#nullable disable
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class QatCustomizeButton
{
    [MirrorVerified("Release IL")]
    public QatCustomizeButton()
    {
        Ribbon.SetIsCustomizable(this, false);
    }

    [MirrorVerified("Release IL")]
    public override void OnApplyTemplate()
    {
        if (Header == null)
        {
            Path path = new Path();
            path.SnapsToDevicePixels = true;
            PathGeometry pathGeometry = new PathGeometry();
            PathSegment[] segments = new PathSegment[2];
            segments[0] = new LineSegment(new Point(2.5, 6.0), isStroked: false);
            segments[1] = new LineSegment(new Point(5.0, 3.0), isStroked: false);
            PathFigure figure = new PathFigure(new Point(0.0, 3.0), segments, closed: true);
            pathGeometry.Figures.Add(figure);
            segments = new PathSegment[1];
            segments[0] = new LineSegment(new Point(5.0, 0.5), isStroked: true);
            figure = new PathFigure(new Point(0.0, 0.5), segments, closed: false);
            pathGeometry.Figures.Add(figure);
            path.Data = pathGeometry;
            Binding binding = new Binding("Foreground");
            binding.Source = this;
            path.SetBinding(Shape.FillProperty, binding);
            path.SetBinding(Shape.StrokeProperty, binding);
            path.VerticalAlignment = VerticalAlignment.Center;
            path.HorizontalAlignment = HorizontalAlignment.Center;
            if (GetTemplateChild("PART_ButtonContent") is ContentPresenter contentPresenter)
            {
                contentPresenter.Margin = new Thickness(2.0, 1.0, 2.0, 1.0);
            }
            Header = path;
        }
        if (Items.Count == 0)
        {
            Ribbon ribbon = GetRibbon();
            if (ribbon != null)
            {
                FontSize = ribbon.FontSize;
                TextBlock textBlock = new TextBlock();
                textBlock.MinWidth = 190.0;
                textBlock.Text = ribbon.SystemText.QatCustomizeMenuLabel;
                textBlock.FontWeight = FontWeights.Bold;
                textBlock.Background = TryFindResource(new ComponentResourceKey(typeof(Ribbon), RibbonColors.QatCustomizeMenuLabelBackground)) as Brush;
                textBlock.Padding = new Thickness(6.0, 2.0, 2.0, 2.0);
                Items.Add(textBlock);
                Separator separator = new Separator();
                separator.Padding = new Thickness(0.0);
                separator.Margin = new Thickness(0.0);
                Items.Add(separator);
                ButtonDropDown buttonDropDown = null;
                buttonDropDown = new ButtonDropDown();
                Ribbon.SetIsCustomizable(buttonDropDown, value: false);
                buttonDropDown.Header = ribbon.SystemText.QatMoreCommandsText;
                buttonDropDown.Name = Ribbon.SystemCustomizeQatMenuItem;
                buttonDropDown.Role = eButtonRole.MenuItem;
                buttonDropDown.Click += MoreCommandsClick;
                Items.Add(buttonDropDown);
                buttonDropDown = new ButtonDropDown();
                Ribbon.SetIsCustomizable(buttonDropDown, value: false);
                if (ribbon.IsQuickAccessToolbarBelow)
                {
                    buttonDropDown.Header = ribbon.SystemText.QatPlaceAboveRibbonText;
                }
                else
                {
                    buttonDropDown.Header = ribbon.SystemText.QatPlaceBelowRibbonText;
                }
                buttonDropDown.Role = eButtonRole.MenuItem;
                buttonDropDown.Name = Ribbon.SystemQatChangePlacementMenuItem;
                buttonDropDown.Click += QatChangePlacement;
                Items.Add(buttonDropDown);
                separator = new Separator();
                Items.Add(separator);
                buttonDropDown = new ButtonDropDown();
                Ribbon.SetIsCustomizable(buttonDropDown, value: false);
                buttonDropDown.Role = eButtonRole.MenuItem;
                buttonDropDown.Name = Ribbon.SystemQatMinMaxRibbonMenuItem;
                if (ribbon.IsMinimized)
                {
                    buttonDropDown.Header = ribbon.SystemText.MaximizeRibbonText;
                }
                else
                {
                    buttonDropDown.Header = ribbon.SystemText.MinimizeRibbonText;
                }
                buttonDropDown.Click += QatMinMaxRibbon;
                Items.Add(buttonDropDown);
            }
        }
        base.OnApplyTemplate();
    }

    [MirrorVerified("Release IL")]
    private void QatChangePlacement(object sender, RoutedEventArgs e)
    {
        Ribbon ribbon = GetRibbon();
        if (ribbon != null)
        {
            ribbon.ChangeQatPlacement();
        }
    }

    [MirrorVerified("Release IL")]
    private void MoreCommandsClick(object sender, RoutedEventArgs e)
    {
        Ribbon ribbon = GetRibbon();
        if (ribbon != null)
        {
            ribbon.OnQatDialogCustomize();
        }
    }

    [MirrorVerified("Release IL")]
    private void QatMinMaxRibbon(object sender, RoutedEventArgs e)
    {
        Ribbon ribbon = GetRibbon();
        if (ribbon != null)
        {
            ribbon.ToggleRibbonMinimized();
        }
    }

    [MirrorVerified("Release IL")]
    protected override void OnPopupOpened(RoutedEventArgs e)
    {
        Ribbon ribbon = GetRibbon();
        if (ribbon != null)
        {
            foreach (object item in Items)
            {
                if (item is ButtonDropDown && ((ButtonDropDown)item).Name == Ribbon.SystemQatMinMaxRibbonMenuItem)
                {
                    ButtonDropDown buttonDropDown = (ButtonDropDown)item;
                    if (ribbon.IsMinimized)
                    {
                        buttonDropDown.Header = ribbon.SystemText.MaximizeRibbonText;
                    }
                    else
                    {
                        buttonDropDown.Header = ribbon.SystemText.MinimizeRibbonText;
                    }
                }
                else if (item is ButtonDropDown && ((ButtonDropDown)item).Name == Ribbon.SystemQatChangePlacementMenuItem)
                {
                    ButtonDropDown placementButton = (ButtonDropDown)item;
                    if (ribbon.IsQuickAccessToolbarBelow)
                    {
                        placementButton.Header = ribbon.SystemText.QatPlaceAboveRibbonText;
                    }
                    else
                    {
                        placementButton.Header = ribbon.SystemText.QatPlaceBelowRibbonText;
                    }
                }
            }
        }
        base.OnPopupOpened(e);
    }

    [MirrorVerified("Release IL")]
    private Ribbon GetRibbon()
    {
        if (Parent is Ribbon)
        {
            return Parent as Ribbon;
        }
        DependencyObject current = this;
        while (current != null)
        {
            if (current is Visual)
            {
                current = VisualTreeHelper.GetParent(current);
            }
            else
            {
                current = LogicalTreeHelper.GetParent(current);
            }

            if (current is Ribbon)
            {
                return current as Ribbon;
            }
        }

        return null;
    }

    [MirrorVerified("Release IL")]
    static QatCustomizeButton()
    {
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(QatCustomizeButton), new FrameworkPropertyMetadata((object)typeof(QatCustomizeButton)));
    }
}
