using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using Quire.Controls.Core;
using Quire.Controls.Core.Serialization;
using Quire.Controls.Core.Whiteboard;
using Quire.Controls.Whiteboard;
using Quire.Core;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public partial class HeaderFooterControl
{
    private static readonly Type _typeOfThis;

    public static readonly DependencyProperty PageNumberProperty;

    public static readonly DependencyProperty TextFormatProperty;

    public int PageNumber
    {
        get
        {
            return (int)GetValue(PageNumberProperty);
        }
        set
        {
            SetValue(PageNumberProperty, value);
        }
    }

    public HeaderFooterRole Role { get; }

    public bool IsHeader => Role.IsHeaderRole();

    public bool IsFooter => Role.IsFooterRole();

    public TextFormat TextFormat
    {
        get
        {
            return (TextFormat)GetValue(TextFormatProperty);
        }
        set
        {
            SetValue(TextFormatProperty, value);
        }
    }

    Thickness IHeaderFooterControl.Margin => Margin;

    public Size BodySize
    {
        get
        {
            return new Size(Width, Height);
        }
    }

    private IHeaderFooterViewModel HFViewModel => ViewModel as IHeaderFooterViewModel;

    public event Action<IPageNumberControl> PageNumberControlMoved = delegate
    {
    };

    public event Action<Direction, bool> NavigateOutOfHeaderFooter;

    public ICommonContentsContainer CommonContents => HeaderFooterContainer.CommonItemsCanvas;

    public event Action<bool> PageNumberControlActivated = delegate
    {
    };

    static HeaderFooterControl()
    {
        _typeOfThis = typeof(HeaderFooterControl);
        PageNumberProperty = DependencyProperty.Register("PageNumber", typeof(int), _typeOfThis);
        FrameworkElement.MarginProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(HandleMarginChanged));
        FrameworkElement.WidthProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(HandleBodySizeChanged));
        FrameworkElement.HeightProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(HandleBodySizeChanged));
        TextFormatProperty = TextFormat.TextFormatProperty.AddOwner(_typeOfThis);
    }

    private static void HandleMarginChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (!(d is HeaderFooterControl headerFooterControl))
        {
            return;
        }
        headerFooterControl.HFViewModel.Margin = (Thickness)e.NewValue;
    }

    private static void HandleBodySizeChanged(DependencyObject depObj, DependencyPropertyChangedEventArgs args)
    {
        DebugTools.DevAssert(args.Property.Name == "Width" || args.Property.Name == "Height", null);
        if (depObj is HeaderFooterControl headerFooterControl)
        {
            headerFooterControl.FirePropertyChanged("BodySize");
        }
    }

    public HeaderFooterControl(bool handleUserInput = true, HeaderFooterRole role = HeaderFooterRole.None)
        : this(new WhiteboardModel(), handleUserInput, null, role)
    {
        DebugTools.DevAssert(role != HeaderFooterRole.None, null);
    }

    public HeaderFooterControl(Size? gridCellSize, HeaderFooterRole role)
        : this(new WhiteboardModel(), handleUserInput: true, gridCellSize, role)
    {
    }

    private HeaderFooterControl(IWhiteboardModel model, bool handleUserInput, Size? gridCellSize, HeaderFooterRole role)
        : base(new HeaderFooterViewModel(model, handleUserInput, gridCellSize))
    {
        Role = role;
        InitializeComponent();
        HFViewModel.NavigateOutOfHeaderFooter += (Direction direction, bool navigateByPage) =>
        {
            NavigateOutOfHeaderFooter(direction, navigateByPage);
        };
        HFViewModel.PageNumberControlMoved += (IPageNumberControl item) =>
        {
            PageNumberControlMoved(item);
        };
        HFViewModel.PageNumberControlActivated += (bool isActive) =>
        {
            PageNumberControlActivated(isActive);
        };
        InputBindings.Add(new KeyBinding(EditingCommands.MoveDownByPage, Gestures.PageDown));
        InputBindings.Add(new KeyBinding(EditingCommands.MoveUpByPage, Gestures.PageUp));
        ClearValue(EquationControl.DisplayNumberFormatProperty);
        ClearValue(EquationControl.ResultMatrixFormatProperty);
        AttachedProperties.SetIsOnVisiblePage(this, value: true);
        RequestBringIntoView += OnRequestBringIntoView;
    }

    private void OnRequestBringIntoView(object sender, RequestBringIntoViewEventArgs args)
    {
        if (args.TargetObject is IWorksheetPageSection worksheetPageSection && !AttachedProperties.GetIsBringToView((DependencyObject)worksheetPageSection))
        {
            args.Handled = true;
        }
    }

    public void HandleDirectionalMove(Direction direction)
    {
        NavigateOutOfHeaderFooter(direction, false);
    }

    public void MoveItemsBy(IEnumerable<IWhiteboardItem> items, Vector offset)
    {
        WhiteboardViewModel.MoveItemsCommand command = new WhiteboardViewModel.MoveItemsCommand(ViewModel, offset, allowGrowthDownOrRight: false, items);
        command.Execute();
    }

    public bool HandleDelete()
    {
        return HFViewModel.WorksheetHandleDelete();
    }

    public void UpdateItemLocationsAfterGridSizeChanged(Size oldGridCellSize)
    {
        HFViewModel.UpdateItemLocationsAfterGridSizeChanged(oldGridCellSize);
    }

    public event PropertyChangedEventHandler PropertyChanged = delegate
    {
    };

    private void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    protected override void ViewModelPropertyChangedHandler(object sender, PropertyChangedEventArgs e)
    {
        base.ViewModelPropertyChangedHandler(sender, e);
        if (e.PropertyName == "ActiveDescendant" || e.PropertyName == "SelectedDescendants")
        {
            FirePropertyChanged(e.PropertyName);
        }
    }

    public override void Dispose()
    {
        base.Dispose();
        ViewModel.PropertyChanged -= ViewModelPropertyChangedHandler;
    }

    public bool IsAssociatedWithPage(IWorksheetPage worksheetPage)
    {
        if (worksheetPage == null)
        {
            return false;
        }
        return worksheetPage.PageNumber == PageNumber;
    }

    internal HeaderFooterCanvas HeaderFooterContainer;

    private bool _contentLoaded;

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }
        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.Controls.Worksheet;component/headerfootercontrol.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 1)
        {
            HeaderFooterContainer = (HeaderFooterCanvas)target;
        }
        else
        {
            _contentLoaded = true;
        }
    }
}
