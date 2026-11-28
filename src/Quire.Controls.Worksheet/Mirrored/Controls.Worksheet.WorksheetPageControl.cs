using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Quire.Controls.Core;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public partial class WorksheetPageControl
{
    public static readonly DependencyProperty LabeledIdFormatProperty;

    private readonly WorksheetPageViewModel _viewModel;

    private readonly IList<IWhiteboardItem> _nonOwnedWhiteboardItems = new List<IWhiteboardItem>();

    private bool _contentLoaded;

    public ObservableRangeCollection<IWhiteboardItem> WhiteboardItems => PageBody.WhiteboardItems;

    public IList<IWhiteboardItem> NonOwnedWhiteboardItems => _nonOwnedWhiteboardItems;

    public Point InsertionPoint
    {
        get
        {
            return PageBody.InsertionPoint;
        }
        set
        {
            PageBody.SetInsertionPointWhenLoaded(value);
        }
    }

    public IWhiteboardItem ActiveItem => PageBody.ActiveItem;

    public IWorksheetPageBody PageBody => _viewModel.PageBody;

    public IHeaderFooter Header
    {
        get
        {
            return _viewModel.Header;
        }
        set
        {
            _viewModel.Header = value;
        }
    }

    public IHeaderFooter Footer
    {
        get
        {
            return _viewModel.Footer;
        }
        set
        {
            _viewModel.Footer = value;
        }
    }

    public IHeaderFooterZombie HeaderZombie
    {
        get
        {
            return _viewModel.HeaderZombie;
        }
        set
        {
            _viewModel.HeaderZombie = value;
        }
    }

    public IHeaderFooterZombie FooterZombie
    {
        get
        {
            return _viewModel.FooterZombie;
        }
        set
        {
            _viewModel.FooterZombie = value;
        }
    }

    public IHeaderFooterZombie FirstPageHeaderZombie
    {
        get
        {
            return _viewModel.FirstPageHeaderZombie;
        }
        set
        {
            _viewModel.FirstPageHeaderZombie = value;
        }
    }

    public IHeaderFooterZombie FirstPageFooterZombie
    {
        get
        {
            return _viewModel.FirstPageFooterZombie;
        }
        set
        {
            _viewModel.FirstPageFooterZombie = value;
        }
    }

    public int PageNumber
    {
        get
        {
            return _viewModel.PageNumber;
        }
        set
        {
            _viewModel.PageNumber = value;
        }
    }

    public bool HasPageBreak
    {
        get
        {
            return _viewModel.HasPageBreak;
        }
        set
        {
            _viewModel.HasPageBreak = value;
        }
    }

    public event Action PageBodyActivated
    {
        add
        {
            _viewModel.PageBodyActivated += value;
        }
        remove
        {
            _viewModel.PageBodyActivated -= value;
        }
    }

    public event Action<IWorksheetPageSection, Rect> RequestScrollTo
    {
        add
        {
            _viewModel.RequestScrollTo += value;
        }
        remove
        {
            _viewModel.RequestScrollTo -= value;
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    static WorksheetPageControl()
    {
        LabeledIdFormatProperty = AttachedProperties.LabeledIdFormatProperty.AddOwner(typeof(WorksheetPageControl), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits, HandleLabelIdChanged));
    }

    public WorksheetPageControl()
        : this(null)
    {
    }

    public WorksheetPageControl(Size? gridCellSize, bool isPrinting = false)
    {
        InitializeComponent();
        _viewModel = new WorksheetPageViewModel(gridCellSize, isPrinting);
        MathFormatDobjController mathFormatDobjController = new MathFormatDobjController((DependencyObject)PageBody);
        MathFormatDobjController mathFormat = new MathFormatDobjController(this);
        mathFormatDobjController.SetPropertiesFrom(mathFormat);
        ((DependencyObject)PageBody).SetValue(LabeledIdFormatProperty, GetValue(LabeledIdFormatProperty));
        DataContext = _viewModel;
        RequestBringIntoView += _viewModel.OnRequestBringIntoView;
    }

    public void AddItemAtLocation(IWhiteboardItem item, Point location)
    {
        _viewModel.AddItemAtLocation(item, location);
    }

    public void RemoveItem(IWhiteboardItem item)
    {
        _viewModel.RemoveItem(item);
    }

    public Point GetNavigateOutLocation(Direction direction)
    {
        return _viewModel.GetNavigateOutLocation(direction);
    }

    public void Activate(bool isActive)
    {
        PageBody.ActivateWhiteboard(isActive);
    }

    public void UpdateNonPrintableSpaceIndicator(double maxXLocation)
    {
        _viewModel.UpdateNonPrintableSpaceIndicator(maxXLocation);
    }

    public void RemoveItems(IEnumerable<IWhiteboardItem> items)
    {
        _viewModel.RemoveItems(items);
    }

    public void HandleMathFormatChanged(DependencyPropertyChangedEventArgs e)
    {
        ((DependencyObject)PageBody).SetValue(e.Property, e.NewValue);
    }

    private static void HandleLabelIdChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is WorksheetPageControl worksheetPageControl)
        {
            ((DependencyObject)worksheetPageControl.PageBody).SetValue(e.Property, e.NewValue);
        }
    }

    public void Dispose()
    {
        NonOwnedWhiteboardItems.Clear();
        RequestBringIntoView -= _viewModel.OnRequestBringIntoView;
        _viewModel.Dispose();
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }
        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.Controls.Worksheet;component/worksheetpagecontrol.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        _contentLoaded = true;
    }
}
