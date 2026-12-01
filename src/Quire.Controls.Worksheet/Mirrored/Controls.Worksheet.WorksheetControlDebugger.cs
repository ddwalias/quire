using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public partial class WorksheetControlDebugger
{
    public const string VisibleObjectsCommand = "Visible Objects Debugging Command";
    public const string WorksheetControlUICommand = "WorksheetControl UI Debugging Command";

    private static WorksheetControlDebugger _instance;
    private WorksheetControlUI _worksheetControlUI;
    private VisibleObjects _visibleObjects;

    private readonly bool _isDebugMode = global::Quire.DebugTools.IsDebug;

    public static WorksheetControlDebugger Instance => _instance ?? (_instance = new WorksheetControlDebugger());

    private WorksheetControlDebugger()
    {
        if (!_isDebugMode)
        {
            return;
        }

        Application.Current.MainWindow.Closing += OnSpiritMainWindowClosing;
    }

    public void OnModeChanged(object spiritMainWindow, DependencyProperty activeDocumentProperty, ExecutedRoutedEventArgs e)
    {
        if (!_isDebugMode)
        {
            return;
        }

        string text = ((RoutedUICommand)e.Command).Text;
        if (text == "Visible Objects Debugging Command")
        {
            goto visibleObjectsCommand;
        }
        if (text == "WorksheetControl UI Debugging Command")
        {
            goto worksheetControlUICommand;
        }

        return;

        // Keep the command bodies in Mathcad's branch-target order.
        visibleObjectsCommand:
        if (_visibleObjects == null)
        {
            _visibleObjects = new VisibleObjects(spiritMainWindow, activeDocumentProperty);
            _visibleObjects.AskedCloseInstance += OnAskedCloseInstanceOfVisibleObjectsDebuggedObjects;
        }
        else
        {
            _visibleObjects.AskedCloseInstance -= OnAskedCloseInstanceOfVisibleObjectsDebuggedObjects;
            _visibleObjects.Dispose();
            _visibleObjects = null;
        }

        return;

        worksheetControlUICommand:
        if (_worksheetControlUI == null)
        {
            _worksheetControlUI = new WorksheetControlUI(spiritMainWindow, activeDocumentProperty);
            _worksheetControlUI.AskedCloseInstance += OnAskedCloseInstanceOfWorksheetControlUIDebuggedObjects;
        }
        else
        {
            _worksheetControlUI.AskedCloseInstance -= OnAskedCloseInstanceOfWorksheetControlUIDebuggedObjects;
            _worksheetControlUI.Dispose();
            _worksheetControlUI = null;
        }
    }

    private void DestroyInstance()
    {
        _instance = null;
    }

    private void OnAskedCloseInstanceOfWorksheetControlUIDebuggedObjects()
    {
        _worksheetControlUI.Dispose();
        _worksheetControlUI = null;
    }

    private void OnAskedCloseInstanceOfVisibleObjectsDebuggedObjects()
    {
        _visibleObjects.Dispose();
        _visibleObjects = null;
    }

    private void OnSpiritMainWindowClosing(object sender, CancelEventArgs e)
    {
        if (_visibleObjects != null)
        {
            _visibleObjects.AskedCloseInstance -= OnAskedCloseInstanceOfVisibleObjectsDebuggedObjects;
            _visibleObjects.Dispose();
            _visibleObjects = null;
        }
        if (_worksheetControlUI != null)
        {
            _worksheetControlUI.AskedCloseInstance -= OnAskedCloseInstanceOfWorksheetControlUIDebuggedObjects;
            _worksheetControlUI.Dispose();
            _worksheetControlUI = null;
        }
        Application.Current.MainWindow.Closing -= OnSpiritMainWindowClosing;
        DestroyInstance();
    }

    private abstract partial class DebuggedObject
    {
        private bool _isDebuggingEnabled;
        protected WorksheetControl WorksheetControlInst;
        protected WorksheetViewModel WorksheetViewModelInst;
        protected ScrollViewer ScrollViewerInst;
        private DependencyProperty _activeDocumentProperty;
        private DependencyObject _spiritMainWindowDependencyObject;

        public event CloseInstance AskedCloseInstance;

        protected abstract void DestructUI();

        protected abstract void SubscribeEvents();

        protected abstract void UnSubscribeEvents();

        protected DebuggedObject(object spiritMainWindow, DependencyProperty activeDocumentProperty)
        {
            global::Quire.DebugTools.DevAssert(!_isDebuggingEnabled, "Debugging already enabled.");
            _isDebuggingEnabled = true;
            DependencyObject spiritMainWindowDependencyObject = spiritMainWindow as DependencyObject;
            global::Quire.DebugTools.DevAssert(spiritMainWindowDependencyObject != null, "SpiritMainWindow should be DependencyObject.");
            global::Quire.Controls.Core.IEngineeringDocument engineeringDocument =
                spiritMainWindowDependencyObject.GetValue(activeDocumentProperty) as global::Quire.Controls.Core.IEngineeringDocument;
            global::Quire.DebugTools.DevAssert(engineeringDocument != null, "IEngineeringDocument should not be null.");
            FillDataForDebugging(engineeringDocument);
            SubscribeOnActiveTabChangedEvent(activeDocumentProperty, spiritMainWindowDependencyObject);
        }

        private void InvokeAskedCloseInstance()
        {
            CloseInstance askedCloseInstance = AskedCloseInstance;
            if (askedCloseInstance != null)
            {
                askedCloseInstance();
            }
        }

        private void UnSubscribeOnActiveTabChangedEvent()
        {
            global::Quire.Wpf.DependencyPropertyChangeManager.RemovePropertyChangedHandler(
                _activeDocumentProperty,
                _spiritMainWindowDependencyObject,
                HandlerOnActiveTabChanged);
        }

        private void SubscribeOnActiveTabChangedEvent(DependencyProperty activeDocumentProperty, DependencyObject spiritMainWindowDependencyObject)
        {
            _activeDocumentProperty = activeDocumentProperty;
            _spiritMainWindowDependencyObject = spiritMainWindowDependencyObject;
            global::Quire.Wpf.DependencyPropertyChangeManager.AddPropertyChangedHandler(
                _activeDocumentProperty,
                _spiritMainWindowDependencyObject,
                HandlerOnActiveTabChanged);
        }

        private void HandlerOnActiveTabChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (_isDebuggingEnabled)
            {
                UnSubscribeEvents();
                FillDataForDebugging(e.NewValue as global::Quire.Controls.Core.IEngineeringDocument);
                SubscribeEvents();
            }
        }

        private void FillDataForDebugging(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument)
        {
            WorksheetControlInst = ((global::System.Windows.Controls.ContentControl)engineeringDocument).Content as WorksheetControl;
            global::Quire.DebugTools.DevAssert(WorksheetControlInst != null, "WorksheetControl should not be null.");
            global::Quire.Wpf.WpfUtils.DoEvents();
            WorksheetViewModelInst = WorksheetControlInst.DataContext as WorksheetViewModel;
            global::Quire.DebugTools.DevAssert(WorksheetViewModelInst != null, "WorksheetViewModel should not be null.");
            global::System.Windows.Rect mainScrollViewerBounds;
            // Keep the helper in a local so Release IL uses Mathcad's callvirt here.
            WorksheetVisualHelper visualHelper = new WorksheetVisualHelper();
            global::System.Windows.Controls.Primitives.IScrollInfo scrollViewerRect =
                visualHelper.GetScrollViewerRect(WorksheetControlInst, out mainScrollViewerBounds);
            global::Quire.DebugTools.DevAssert(scrollViewerRect != null, "IScrollInfo should not be null.");
            ScrollViewerInst = scrollViewerRect.ScrollOwner;
            global::Quire.DebugTools.DevAssert(ScrollViewerInst != null, "ScrollViewer should not be null.");
        }

        public virtual void Dispose()
        {
            global::Quire.DebugTools.DevAssert(_isDebuggingEnabled, "Debugging already disabled.");
            UnSubscribeEvents();
            UnSubscribeOnActiveTabChangedEvent();
            DestructUI();
            _isDebuggingEnabled = false;
        }

        protected virtual void AskCloseInstance()
        {
            InvokeAskedCloseInstance();
        }

        protected virtual void InitializeUI()
        {
            SubscribeEvents();
        }
    }

    private sealed partial class WorksheetControlUI
    {
        private Window _win;
        private Grid _grid;

        private readonly int _propertyNameEnumCount = global::System.Enum.GetNames(typeof(PropertyName)).Count();
        private readonly int _coordinateSystemNameEnumCount = global::System.Enum.GetNames(typeof(CoordinateSystemName)).Count();

        private void InitializeDebugWindow()
        {
            if (_win == null)
            {
                _grid = new Grid();
                for (int row = 0; row < _propertyNameEnumCount; row++)
                {
                    _grid.RowDefinitions.Add(new RowDefinition
                    {
                        Height = new GridLength(0.0, GridUnitType.Auto)
                    });
                    for (int column = 0; column < _coordinateSystemNameEnumCount; column++)
                    {
                        _grid.ColumnDefinitions.Add(new ColumnDefinition
                        {
                            Width = new GridLength(0.0, GridUnitType.Auto)
                        });
                        TextBox textBox = new TextBox
                        {
                            Background = row % 2 == 0 ? Brushes.LightSkyBlue : Brushes.LightGray,
                            FontWeight = column == 0 || row == 0 ? FontWeights.Bold : FontWeights.Normal,
                            VerticalAlignment = VerticalAlignment.Stretch,
                            HorizontalAlignment = HorizontalAlignment.Stretch,
                            IsHitTestVisible = false
                        };
                        if (row == 0 && column == 0)
                        {
                            textBox.Text = "Property / Coordinate System";
                        }
                        else if (row == 0)
                        {
                            textBox.Text = global::System.Enum.GetName(typeof(CoordinateSystemName), column);
                        }
                        else if (column == 0)
                        {
                            Type type = ((PropertyName)row).GetType();
                            Attribute customAttribute;
                            PropertyName propertyName = (PropertyName)row;
                            customAttribute = Attribute.GetCustomAttribute(
                                type.GetField(propertyName.ToString()),
                                typeof(DescriptionAttribute));
                            if (customAttribute == null || customAttribute.IsDefaultAttribute())
                            {
                                textBox.Text = global::System.Enum.GetName(typeof(PropertyName), row);
                            }
                        }

                        textBox.SetValue(Grid.ColumnProperty, column);
                        textBox.SetValue(Grid.RowProperty, row);
                        _grid.Children.Add(textBox);
                    }
                }

                ScrollViewer content = new ScrollViewer
                {
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                    Content = _grid
                };
                _win = new Window
                {
                    Content = content,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    SizeToContent = SizeToContent.WidthAndHeight,
                    Title = "WorksheetCotrol UI Debugger",
                    Topmost = true,
                    ShowActivated = false,
                    ResizeMode = ResizeMode.CanResizeWithGrip,
                    Height = 731.0
                };
                _win.Closed += WorksheetControlUIDebugClosed;
                _win.Show();
            }
        }

        public WorksheetControlUI(object spiritMainWindow, DependencyProperty activeDocumentProperty)
            : base(spiritMainWindow, activeDocumentProperty)
        {
            InitializeDebugWindow();
            base.InitializeUI();
        }

        protected override void DestructUI()
        {
            DestroyDebugWindow();
        }

        protected override void SubscribeEvents()
        {
            if (WorksheetControlInst.PageManager != null)
            {
                WorksheetControlInst.PageManager.VisiblePages.RangeChanged += OnVisiblePagesCollectionChanged;
            }
            if (WorksheetViewModelInst != null)
            {
                WorksheetViewModelInst.PropertyChanged += OnWorksheetViewModelPropertyChanged;
                WorksheetViewModelInst.WorksheetContent.InsertionPointSet += OnWorksheetContentInsertionPointSet;
                WorksheetViewModelInst.Header.Activated += OnHeaderActivated;
                WorksheetViewModelInst.Footer.Activated += OnFooterActivated;
                WorksheetViewModelInst.PageLayout.PropertyChanged += OnPageLayoutPropertyChanged;
            }
            if (ScrollViewerInst != null)
            {
                ScrollViewerInst.ScrollChanged += OnScrollViewerChanged;
            }
            OnHeaderActivated();
            OnFooterActivated();
            OnVisiblePagesCollectionChanged(null, null);
            OnWorksheetViewModelPropertyChanged(null, null);
            OnWorksheetContentInsertionPointSet();
            OnScrollViewerChanged(null, null);
            OnPageLayoutPropertyChanged(null, null);
        }

        protected override void UnSubscribeEvents()
        {
            if (WorksheetControlInst.PageManager != null)
            {
                WorksheetControlInst.PageManager.VisiblePages.RangeChanged -= OnVisiblePagesCollectionChanged;
            }
            if (WorksheetViewModelInst != null)
            {
                WorksheetViewModelInst.PropertyChanged -= OnWorksheetViewModelPropertyChanged;
                WorksheetViewModelInst.WorksheetContent.InsertionPointSet -= OnWorksheetContentInsertionPointSet;
                WorksheetViewModelInst.Header.Activated -= OnHeaderActivated;
                WorksheetViewModelInst.Footer.Activated -= OnFooterActivated;
                WorksheetViewModelInst.PageLayout.PropertyChanged -= OnPageLayoutPropertyChanged;
            }
            if (ScrollViewerInst != null)
            {
                ScrollViewerInst.ScrollChanged -= OnScrollViewerChanged;
            }
        }

        private void OnWorksheetViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            UpdateWindowCellWorksheet(PropertyName.WorksheetHeight, WorksheetViewModelInst.WorksheetHeight.ToString("0.00"));
            UpdateDebugWindowCellsAll(PropertyName.ActivePageNumber, WorksheetViewModelInst.CurrentPageNumber.ToString());
            UpdateDebugWindowCellsAll(PropertyName.PagesCount, WorksheetControlInst.PageManager.Pages.Count.ToString());
        }

        private void OnWorksheetContentInsertionPointSet()
        {
            UpdateWindowCellWorksheet(PropertyName.InsertionPointX, WorksheetViewModelInst.InsertionPoint.X.ToString("0.00"));
            UpdateWindowCellWorksheet(PropertyName.InsertionPointY, WorksheetViewModelInst.InsertionPoint.Y.ToString("0.00"));
            Point pagePoint = WorksheetViewModelInst.InsertionPoint;
            int pageIndex = WorksheetViewModelInst.PageManager.GetPageIndex(pagePoint.Y);
            double pageOffsetY = pagePoint.Y - WorksheetViewModelInst.PageLayout.PageBodyHeight * pageIndex;
            pagePoint = new Point(pagePoint.X, pageOffsetY);
            UpdateDebugWindowCellPage(PropertyName.InsertionPointX, pagePoint.X.ToString("0.00"));
            UpdateDebugWindowCellPage(PropertyName.InsertionPointY, pagePoint.Y.ToString("0.00"));
            double canvasX = (WorksheetViewModelInst.WorksheetPageLayoutMode == PageLayoutMode.PageMode
                ? WorksheetViewModelInst.PageLayout.PageMargin.Left
                : 0.0) + WorksheetViewModelInst.InsertionPoint.X;
            double canvasY = ((WorksheetViewModelInst.WorksheetPageLayoutMode == PageLayoutMode.PageMode
                ? (WorksheetViewModelInst.PageLayout.DisplayHeight - WorksheetViewModelInst.PageLayout.PageBodyHeight) * pageIndex
                : 0.0)
                + (WorksheetViewModelInst.WorksheetPageLayoutMode == PageLayoutMode.PageMode
                    ? WorksheetViewModelInst.PageLayout.PageMargin.Top
                    : 0.0)) + WorksheetViewModelInst.InsertionPoint.Y;
            Point canvasPoint = new Point(canvasX, canvasY);
            UpdateWindowCellWorksheetItemsCanvas(PropertyName.InsertionPointX, canvasPoint.X.ToString("0.00"));
            UpdateWindowCellWorksheetItemsCanvas(PropertyName.InsertionPointY, canvasPoint.Y.ToString("0.00"));
            UpdateDebugWindowCellsAll(PropertyName.InsertionPointOnPageNumber, (pageIndex + 1).ToString());
        }

        private void OnPageLayoutPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            UpdateDebugWindowCellPage(PropertyName.DisplayHeight, WorksheetViewModelInst.PageLayout.DisplayHeight.ToString("0.00"));
            UpdateDebugWindowCellPage(
                PropertyName.PageWidthHeight,
                string.Format(
                    "{0},{1}",
                    WorksheetViewModelInst.PageLayout.PageWidth,
                    WorksheetViewModelInst.PageLayout.PageHeight));
            UpdateDebugWindowCellPage(
                PropertyName.PageBodyWidthHeight,
                string.Format(
                    "{0},{1}",
                    WorksheetViewModelInst.PageLayout.PageBodyWidth,
                    WorksheetViewModelInst.PageLayout.PageBodyHeight));
            UpdateDebugWindowCellPage(PropertyName.PageMargin, WorksheetViewModelInst.PageLayout.PageMargin.ToString());
            UpdateDebugWindowCellPage(PropertyName.GridCellSize, WorksheetViewModelInst.PageLayout.GridCellSize.ToString());
            UpdateDebugWindowCellPage(PropertyName.LinesPerPage, WorksheetViewModelInst.PageLayout.LinesPerPage.ToString());
            UpdateDebugWindowCellPage(
                PropertyName.PageBodyContentWidth,
                WorksheetViewModelInst.PageLayout.PageBodyContentWidth.ToString());
            UpdateDebugWindowCellHeaderFooter(PropertyName.HeaderMargin, WorksheetViewModelInst.PageLayout.HeaderMargin.ToString());
            UpdateDebugWindowCellHeaderFooter(PropertyName.FooterMargin, WorksheetViewModelInst.PageLayout.FooterMargin.ToString());
        }

        private void OnScrollViewerChanged(
            object sender,
            global::System.Windows.Controls.ScrollChangedEventArgs args)
        {
            // Use null-test ternaries to preserve Mathcad's branch orientation in Release IL.
            UpdateDebugWindowCellScrollViewer(
                PropertyName.ViewportHeight,
                (args == null ? ScrollViewerInst.ViewportHeight : args.ViewportHeight).ToString("0.00"));
            UpdateDebugWindowCellScrollViewer(
                PropertyName.ViewportWidth,
                (args == null ? ScrollViewerInst.ViewportWidth : args.ViewportWidth).ToString("0.00"));
            UpdateDebugWindowCellScrollViewer(
                PropertyName.ExtentHeight,
                (args == null ? ScrollViewerInst.ExtentHeight : args.ExtentHeight).ToString("0.00"));
            UpdateDebugWindowCellScrollViewer(
                PropertyName.ExtentWidth,
                (args == null ? ScrollViewerInst.ExtentWidth : args.ExtentWidth).ToString("0.00"));
            UpdateDebugWindowCellScrollViewer(
                PropertyName.VerticalOffset,
                (args == null ? ScrollViewerInst.VerticalOffset : args.VerticalOffset).ToString("0.00"));
            UpdateDebugWindowCellScrollViewer(
                PropertyName.HorizontalOffset,
                (args == null ? ScrollViewerInst.HorizontalOffset : args.HorizontalOffset).ToString("0.00"));
            if (args != null)
            {
                UpdateDebugWindowCellScrollViewer(PropertyName.ViewportHeightChange, args.ViewportHeightChange.ToString("0.00"));
                UpdateDebugWindowCellScrollViewer(PropertyName.ViewportWidthChange, args.ViewportWidthChange.ToString("0.00"));
                UpdateDebugWindowCellScrollViewer(PropertyName.ExtentHeightChange, args.ExtentHeightChange.ToString("0.00"));
                UpdateDebugWindowCellScrollViewer(PropertyName.ExtentWidthChange, args.ExtentWidthChange.ToString("0.00"));
                UpdateDebugWindowCellScrollViewer(PropertyName.VerticalChange, args.VerticalChange.ToString("0.00"));
                UpdateDebugWindowCellScrollViewer(PropertyName.HorizontalChange, args.HorizontalChange.ToString("0.00"));
            }

            UpdateWindowCellWorksheet(
                PropertyName.ViewportHeight,
                TranslatePoint(
                    new Point(0.0, args == null ? ScrollViewerInst.ViewportHeight : args.ViewportHeight),
                    ScrollViewerInst.Content,
                    WorksheetControlInst).Y.ToString("0.00"));
            UpdateWindowCellWorksheet(
                PropertyName.VerticalOffset,
                TranslatePoint(
                    new Point(0.0, args == null ? ScrollViewerInst.VerticalOffset : args.VerticalOffset),
                    ScrollViewerInst.Content,
                    WorksheetControlInst).Y.ToString("0.00"));
            UpdateWindowCellWorksheet(PropertyName.VisiblePagesPadding, WorksheetControlInst.VisiblePagesControl.Padding.ToString());
        }

        private void OnVisiblePagesCollectionChanged(
            object sender,
            global::System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            UpdateDebugWindowCellsAll(PropertyName.VisiblePagesCount, WorksheetControlInst.PageManager.VisiblePages.Count.ToString());
            if (WorksheetControlInst.PageManager.VisiblePages.Count > 0)
            {
                IWorksheetPage firstVisiblePage = WorksheetControlInst.PageManager.VisiblePages.First();
                IWorksheetPage lastVisiblePage = WorksheetControlInst.PageManager.VisiblePages.Last();
                UpdateDebugWindowCellsAll(
                    PropertyName.VisiblePagesNumbers,
                    string.Format(
                        "{0},...,{1}",
                        WorksheetControlInst.PageManager.Pages.IndexOf(firstVisiblePage) + 1,
                        WorksheetControlInst.PageManager.Pages.IndexOf(lastVisiblePage) + 1));
            }
        }

        private void WorksheetControlUIDebugClosed(object sender, EventArgs e)
        {
            AskCloseInstance();
        }

        private void DestroyDebugWindow()
        {
            if (_win != null)
            {
                _win.Closed -= WorksheetControlUIDebugClosed;
                _grid = null;
                _win.Close();
                _win = null;
            }
        }

        private void UpdateDebugWindowCell(PropertyName propertyName, CoordinateSystemName coordinateSystemName, string text)
        {
            int propertyIndex = (int)propertyName;
            int coordinateIndex = (int)coordinateSystemName;
            if (propertyIndex != 0)
            {
                if (coordinateIndex != 0)
                {
                    goto UpdateCell;
                }
            }
            return;

        UpdateCell:
            global::Quire.DebugTools.DevAssert(_grid != null, "Grid still is not initialized.");
            ((TextBox)_grid.Children[propertyIndex * _coordinateSystemNameEnumCount + coordinateIndex]).Text = text;
        }

        private void UpdateWindowCellWorksheetItemsCanvas(PropertyName propertyName, string text)
        {
            UpdateDebugWindowCell(propertyName, CoordinateSystemName.WorksheetItems, text);
        }

        private void UpdateWindowCellWorksheet(PropertyName propertyName, string text)
        {
            UpdateDebugWindowCell(propertyName, CoordinateSystemName.Worksheet, text);
        }

        private void UpdateDebugWindowCellPage(PropertyName propertyName, string text)
        {
            UpdateDebugWindowCell(propertyName, CoordinateSystemName.Page, text);
        }

        private void UpdateDebugWindowCellScrollViewer(PropertyName propertyName, string text)
        {
            UpdateDebugWindowCell(propertyName, CoordinateSystemName.ScrollViewer, text);
        }

        private void UpdateDebugWindowCellHeaderFooter(PropertyName propertyName, string text)
        {
            UpdateDebugWindowCell(propertyName, CoordinateSystemName.HeaderFooter, text);
        }

        private void OnHeaderActivated()
        {
            double x;
            int pageIndex;
            double pageTop;
            Point point;
            UpdateDebugWindowCellHeaderFooter(
                PropertyName.InsertionPointHeaderX,
                WorksheetViewModelInst.Header.InsertionPoint.X.ToString("0.00"));
            UpdateDebugWindowCellHeaderFooter(
                PropertyName.InsertionPointHeaderY,
                WorksheetViewModelInst.Header.InsertionPoint.Y.ToString("0.00"));
            x = WorksheetViewModelInst.PageLayout.HeaderMargin.Left
                + WorksheetViewModelInst.Header.InsertionPoint.X;
            pageIndex = WorksheetViewModelInst.CurrentPageNumber - 1;
            pageTop = WorksheetViewModelInst.PageLayout.DisplayHeight * pageIndex
                + WorksheetViewModelInst.PageLayout.HeaderMargin.Top
                + WorksheetViewModelInst.Header.InsertionPoint.Y;
            point = new Point(x, pageTop);
            UpdateWindowCellWorksheetItemsCanvas(PropertyName.InsertionPointHeaderX, point.X.ToString("0.00"));
            UpdateWindowCellWorksheetItemsCanvas(PropertyName.InsertionPointHeaderY, point.Y.ToString("0.00"));
        }

        private void OnFooterActivated()
        {
            double x;
            int pageIndex;
            double pageTop;
            Point point;
            UpdateDebugWindowCellHeaderFooter(
                PropertyName.InsertionPointFooterX,
                WorksheetViewModelInst.Footer.InsertionPoint.X.ToString("0.00"));
            UpdateDebugWindowCellHeaderFooter(
                PropertyName.InsertionPointFooterY,
                WorksheetViewModelInst.Footer.InsertionPoint.Y.ToString("0.00"));
            x = WorksheetViewModelInst.PageLayout.FooterMargin.Left
                + WorksheetViewModelInst.Footer.InsertionPoint.X;
            pageIndex = WorksheetViewModelInst.CurrentPageNumber - 1;
            pageTop = WorksheetViewModelInst.PageLayout.DisplayHeight * pageIndex
                + WorksheetViewModelInst.PageLayout.PageMargin.Top
                + WorksheetViewModelInst.PageLayout.PageBodyHeight
                + WorksheetViewModelInst.PageLayout.FooterMargin.Top
                + WorksheetViewModelInst.Footer.InsertionPoint.Y;
            point = new Point(x, pageTop);
            UpdateWindowCellWorksheetItemsCanvas(PropertyName.InsertionPointFooterX, point.X.ToString("0.00"));
            UpdateWindowCellWorksheetItemsCanvas(PropertyName.InsertionPointFooterY, point.Y.ToString("0.00"));
        }

        private void UpdateDebugWindowCellsAll(PropertyName propertyName, string text)
        {
            for (int index = 1; index < _coordinateSystemNameEnumCount; index++)
            {
                UpdateDebugWindowCell(propertyName, (CoordinateSystemName)index, text);
            }
        }

        private Point TranslatePoint(Point point, object source, object target)
        {
            return global::Quire.Controls.Whiteboard.WhiteboardViewModel.WhiteboardItemMgr.TranslatePoint(source, target, point);
        }
    }

    private sealed partial class VisibleObjects
    {
        private readonly StatusBar _statusBar;
        private TextBlock _indicationTextBlock;
        private StatusBarItem _indicationStatusBarItem;

        private string _textPages = string.Empty;
        private string _textVisiblePages = string.Empty;

        public VisibleObjects(object spiritMainWindow, DependencyProperty activeDocumentProperty)
            : base(spiritMainWindow, activeDocumentProperty)
        {
            _statusBar = TryFindVisualChild<global::System.Windows.Controls.Primitives.StatusBar>(
                spiritMainWindow as DependencyObject);
            global::Quire.DebugTools.DevAssert(_statusBar != null, "StatusBar was not found");
            AddStatusBarItemToStatusBar();
            InitializePreviewWindow();
            base.InitializeUI();
        }

        protected override void DestructUI()
        {
            RemoveStatusBarItemFromStatusBar();
            DestroyPreviewWindow();
        }

        protected override void SubscribeEvents()
        {
            SubscribePagesEvents();
            SubscribeWorksheetItemsEvents();
            EnableAdornerUpdates();
        }

        protected override void UnSubscribeEvents()
        {
            UnsSubscribePagesEvents();
            UnSubscribeWorksheetItemsEvents();
            DisableAdornerUpdates();
        }

        private T TryFindVisualChild<T>(DependencyObject parent) where T : class
        {
            if (parent == null)
            {
                return null;
            }

            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int index = 0; index < childrenCount; index++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, index);
                if (child is T result)
                {
                    return result;
                }

                T descendant = TryFindVisualChild<T>(child);
                if (descendant != null)
                {
                    return descendant;
                }
            }

            return null;
        }

        private void AddStatusBarItemToStatusBar()
        {
            if (_indicationTextBlock == null)
            {
                _indicationTextBlock = new TextBlock
                {
                    Foreground = Brushes.DarkRed,
                    FontWeight = FontWeights.Bold,
                    VerticalAlignment = VerticalAlignment.Center,
                    Visibility = Visibility.Visible
                };
            }
            if (_indicationStatusBarItem == null)
            {
                string toolTip = string.Format(
                    "{0}\n{1}\n{2}\n{3}",
                    [
                        "Counter of Pages and Items:",
                        "Pages: [t]                   -> (t) - number of pages",
                        "Visible Pages: (t) [#f - #l] -> (t) - number of visible pages, (f) - the first visible page number, (l) - the last visible page number",
                        "Items: [v(+ve)/t(+te)]       -> (v) - number of visible items, (+ve) - number of visible embedded items, (t) - number of items, (+te) - number of embedded items"
                    ]);
                _indicationStatusBarItem = new global::System.Windows.Controls.Primitives.StatusBarItem
                {
                    Content = _indicationTextBlock,
                    ToolTip = toolTip
                };
            }
            _statusBar.Items.Insert(4, _indicationStatusBarItem);
        }

        private void RemoveStatusBarItemFromStatusBar()
        {
            if (_indicationStatusBarItem != null && _statusBar.Items.Contains(_indicationStatusBarItem))
            {
                _statusBar.Items.Remove(_indicationStatusBarItem);
            }
            _indicationTextBlock = null;
            _indicationStatusBarItem = null;
        }

        private void UpdateIndicationInStatusBar()
        {
            if (_indicationTextBlock != null)
            {
                _indicationTextBlock.Text = string.Format("{0} | {1} | {2}", _textPages, _textVisiblePages, _textItemsPart);
            }
        }

        private void SubscribePagesEvents()
        {
            WorksheetViewModelInst.Pages.RangeChanged += WorksheetPagesCollectionChanged;
            WorksheetViewModelInst.VisiblePages.RangeChanged += WorksheetVisiblePagesCollectionChanged;
            WorksheetViewModelInst.PageManager.ContentActivated += OnPageManagerContentActivated;
            WorksheetControlInst.SizeChanged += WorksheetControlSizeChanged;
            WorksheetPagesCollectionChanged(null, null);
            WorksheetVisiblePagesCollectionChanged(null, null);
            foreach (IWorksheetPage visiblePage in WorksheetViewModelInst.VisiblePages)
            {
                UpdatePageZombiesVisibility(visiblePage, toBeClipped: true);
            }
            UpdateWorksheetItemsVisibilityAdorner(WorksheetViewModelInst.Header, isItemOnVisiblePage: true);
            UpdateWorksheetItemsVisibilityAdorner(WorksheetViewModelInst.Footer, isItemOnVisiblePage: true);
            UpdateWorksheetItemsVisibilityAdorner(
                ((global::System.Windows.Controls.Grid)(object)ScrollViewerInst.Parent).Children[1],
                isItemOnVisiblePage: true,
                toBeClipped: true);
            UpdatePreviewVisual();
        }

        private void UnsSubscribePagesEvents()
        {
            WorksheetViewModelInst.Pages.RangeChanged -= WorksheetPagesCollectionChanged;
            WorksheetViewModelInst.VisiblePages.RangeChanged -= WorksheetVisiblePagesCollectionChanged;
            WorksheetViewModelInst.PageManager.ContentActivated -= OnPageManagerContentActivated;
            WorksheetControlInst.SizeChanged -= WorksheetControlSizeChanged;
            foreach (IWorksheetPage visiblePage in WorksheetViewModelInst.VisiblePages)
            {
                UpdatePageZombiesVisibility(visiblePage);
            }
            UpdateWorksheetItemsVisibilityAdorner(WorksheetViewModelInst.Header, isItemOnVisiblePage: false);
            UpdateWorksheetItemsVisibilityAdorner(WorksheetViewModelInst.Footer, isItemOnVisiblePage: false);
            UpdateWorksheetItemsVisibilityAdorner(
                ((global::System.Windows.Controls.Grid)(object)ScrollViewerInst.Parent).Children[1],
                isItemOnVisiblePage: false);
        }

        private void WorksheetControlSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdatePreviewVisual();
        }

        private void WorksheetPagesCollectionChanged(
            object sender,
            global::System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            _textPages = string.Format("Pages: [{0}]", WorksheetControlInst.PageManager.Pages.Count);
        }

        private void WorksheetVisiblePagesCollectionChanged(
            object sender,
            global::System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            int firstPageNumber = 0;
            int lastPageNumber = 0;
            int count = WorksheetViewModelInst.VisiblePages.Count;
            if (count > 0)
            {
                firstPageNumber = WorksheetViewModelInst.VisiblePages.First().PageNumber;
                lastPageNumber = WorksheetViewModelInst.VisiblePages.Last().PageNumber;
            }

            _textVisiblePages = string.Format("Visible Pages: ({0}) [#{1} - #{2}]", count, firstPageNumber, lastPageNumber);
            UpdateIndicationInStatusBar();
            if (e != null)
            {
                if (e.NewItems != null)
                {
                    foreach (IWorksheetPage newItem in e.NewItems)
                    {
                        UpdatePageZombiesVisibility(newItem, toBeClipped: true);
                        global::Quire.Wpf.WpfUtils.ExecuteOnLoad(newItem as FrameworkElement, UpdatePreviewVisual);
                    }
                }

                if (e.OldItems != null)
                {
                    foreach (IWorksheetPage oldItem in e.OldItems)
                    {
                        UpdatePageZombiesVisibility(oldItem);
                        UpdatePreviewVisual();
                    }
                }

            }
        }

        private void OnPageManagerContentActivated()
        {
            foreach (IWorksheetPage page in WorksheetViewModelInst.Pages)
            {
                UpdatePageZombiesVisibility(page);
            }
            foreach (IWorksheetPage visiblePage in WorksheetViewModelInst.VisiblePages)
            {
                UpdatePageZombiesVisibility(visiblePage, toBeClipped: true);
            }
        }

        private void UpdatePageZombiesVisibility(IWorksheetPage page, bool toBeClipped = false)
        {
            if (page == null)
            {
                return;
            }
            UpdateWorksheetItemsVisibilityAdorner(page.HeaderZombie, toBeClipped);
            UpdateWorksheetItemsVisibilityAdorner(page.FooterZombie, toBeClipped);
            if (page.FirstPageHeaderZombie != null)
            {
                UpdateWorksheetItemsVisibilityAdorner(page.FirstPageHeaderZombie, toBeClipped);
            }
            if (page.FirstPageFooterZombie != null)
            {
                UpdateWorksheetItemsVisibilityAdorner(page.FirstPageFooterZombie, toBeClipped);
            }
        }

        private void SubscribeWorksheetItemsEvents()
        {
            if (WorksheetControlInst != null && WorksheetControlInst.WorksheetItems != null)
            {
                WorksheetControlInst.WorksheetItems.RangeChanged += WorksheetItemsCollectionChanged;
                foreach (global::Quire.Controls.Core.IWhiteboardItem worksheetItem in WorksheetControlInst.WorksheetItems)
                {
                    AddItemIsOnVisiblePageChangedHandler(worksheetItem, OnWhiteboardItemVisibilityChange);
                }
                UpdateVisibleItemsCounter();
            }
        }

        private void UnSubscribeWorksheetItemsEvents()
        {
            if (WorksheetControlInst != null && WorksheetControlInst.WorksheetItems != null)
            {
                WorksheetControlInst.WorksheetItems.RangeChanged -= WorksheetItemsCollectionChanged;
                foreach (global::Quire.Controls.Core.IWhiteboardItem worksheetItem in WorksheetControlInst.WorksheetItems)
                {
                    RemoveItemIsOnVisiblePageChangedHandler(worksheetItem, OnWhiteboardItemVisibilityChange);
                }
            }
        }

        private void WorksheetItemsCollectionChanged(
            object sender,
            global::System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            global::System.Collections.IList newItems = e.NewItems;
            global::System.Collections.IList oldItems = e.OldItems;
            if (oldItems != null)
            {
                foreach (global::Quire.Controls.Core.IWhiteboardItem item in oldItems)
                {
                    RemoveItemIsOnVisiblePageChangedHandler(item, OnWhiteboardItemVisibilityChange);
                    if (item is global::Quire.Controls.Core.Whiteboard.IWhiteboardControl)
                    {
                        (item as global::Quire.Controls.Core.Whiteboard.IWhiteboardControl).WhiteboardItems.RangeChanged -= WorksheetItemsCollectionChanged;
                    }
                }
            }
            if (newItems != null)
            {
                foreach (global::Quire.Controls.Core.IWhiteboardItem item in newItems)
                {
                    AddItemIsOnVisiblePageChangedHandler(item, OnWhiteboardItemVisibilityChange);
                    if (item is global::Quire.Controls.Core.Whiteboard.IWhiteboardControl)
                    {
                        (item as global::Quire.Controls.Core.Whiteboard.IWhiteboardControl).WhiteboardItems.RangeChanged += WorksheetItemsCollectionChanged;
                    }
                }
            }
            UpdateVisibleItemsCounter();
            DebugTools.DevAssert(oldItems != null || newItems != null, null);
        }

        private void OnWhiteboardItemVisibilityChange(object sender, DependencyPropertyChangedEventArgs args)
        {
            UpdateVisibleItemsCounter();
        }

        // Keep this declaration here to preserve Mathcad's b__25_0 lambda ordinal.
        private void UpdateVisibleItemsCounter()
        {
            int visibleItems = WorksheetControlInst.WorksheetItems.Sum(
                item => WorksheetViewModel.ItemManager.GetItemIsOnVisiblePage(item) ? 1 : 0);
            int embeddedItems = 0;
            int visibleEmbeddedItems = 0;
            foreach (IWhiteboardItem item in WorksheetControlInst.WorksheetItems)
            {
                if (item is global::Quire.Controls.Core.Whiteboard.IWhiteboardControl)
                {
                    global::Quire.Controls.Core.Whiteboard.IWhiteboardControl control =
                        item as global::Quire.Controls.Core.Whiteboard.IWhiteboardControl;
                    embeddedItems += control.WhiteboardItems.Count;
                    if (WorksheetViewModel.ItemManager.GetItemIsOnVisiblePage(item))
                    {
                        visibleEmbeddedItems += control.WhiteboardItems.Count;
                    }
                }
            }
            int itemCount = WorksheetControlInst.WorksheetItems.Count;
            _textItemsPart = string.Format(
                "Items: [{0}(+{1}e)/{2}(+{3}e)]",
                [visibleItems, visibleEmbeddedItems, itemCount, embeddedItems]);
            UpdateIndicationInStatusBar();
        }

        private void AddItemIsOnVisiblePageChangedHandler(
            global::Quire.Controls.Core.IWhiteboardItem whiteboardItem,
            DependencyPropertyChangedEventHandler handler)
        {
            WorksheetViewModel.ItemManager.AddItemIsOnVisiblePageChangedHandler(whiteboardItem, handler);
        }

        private void RemoveItemIsOnVisiblePageChangedHandler(
            global::Quire.Controls.Core.IWhiteboardItem item,
            DependencyPropertyChangedEventHandler handler)
        {
            WorksheetViewModel.ItemManager.RemoveItemIsOnVisiblePageChangedHandler(item, handler);
        }

        private void EnableAdornerUpdates()
        {
            WorksheetControlInst.PageManager.Pages.RangeChanged += PagesCollectionChanged;
            foreach (IWorksheetPage page in WorksheetControlInst.PageManager.Pages)
            {
                page.WhiteboardItems.RangeChanged += PageWhiteboardItemsCollectionChanged;
                foreach (global::Quire.Controls.Core.IWhiteboardItem whiteboardItem in page.WhiteboardItems)
                {
                    AddItemIsOnVisiblePageChangedHandler(whiteboardItem, OnPageWhiteboardItemVisibilityChange);
                    UpdateWorksheetItemsVisibilityAdorner(whiteboardItem, WorksheetViewModel.ItemManager.GetItemIsOnVisiblePage(whiteboardItem));
                }
            }
        }

        private void DisableAdornerUpdates()
        {
            WorksheetControlInst.PageManager.Pages.RangeChanged -= PagesCollectionChanged;
            foreach (IWorksheetPage page in WorksheetControlInst.PageManager.Pages)
            {
                page.WhiteboardItems.RangeChanged -= PageWhiteboardItemsCollectionChanged;
                foreach (global::Quire.Controls.Core.IWhiteboardItem whiteboardItem in page.WhiteboardItems)
                {
                    UpdateWorksheetItemsVisibilityAdorner(whiteboardItem, isItemOnVisiblePage: false);
                    RemoveItemIsOnVisiblePageChangedHandler(whiteboardItem, OnPageWhiteboardItemVisibilityChange);
                }
            }
        }

        private void PagesCollectionChanged(
            object sender,
            global::System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            global::System.Collections.IList newItems = e.NewItems;
            global::System.Collections.IList oldItems = e.OldItems;
            if (oldItems != null)
            {
                foreach (IWorksheetPage page in oldItems)
                {
                    page.WhiteboardItems.RangeChanged -= PageWhiteboardItemsCollectionChanged;
                    foreach (global::Quire.Controls.Core.IWhiteboardItem whiteboardItem in page.WhiteboardItems)
                    {
                        UpdateWorksheetItemsVisibilityAdorner(whiteboardItem, isItemOnVisiblePage: false);
                        RemoveItemIsOnVisiblePageChangedHandler(whiteboardItem, OnPageWhiteboardItemVisibilityChange);
                    }
                }
            }
            if (newItems != null)
            {
                foreach (IWorksheetPage page in newItems)
                {
                    page.WhiteboardItems.RangeChanged += PageWhiteboardItemsCollectionChanged;
                    foreach (global::Quire.Controls.Core.IWhiteboardItem whiteboardItem in page.WhiteboardItems)
                    {
                        AddItemIsOnVisiblePageChangedHandler(whiteboardItem, OnPageWhiteboardItemVisibilityChange);
                        UpdateWorksheetItemsVisibilityAdorner(whiteboardItem, WorksheetViewModel.ItemManager.GetItemIsOnVisiblePage(whiteboardItem));
                    }
                }
            }
            DebugTools.DevAssert(oldItems != null || newItems != null, null);
        }

        private void PageWhiteboardItemsCollectionChanged(
            object sender,
            global::System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            global::System.Collections.IList newItems = e.NewItems;
            global::System.Collections.IList oldItems = e.OldItems;
            if (oldItems != null)
            {
                foreach (global::Quire.Controls.Core.IWhiteboardItem item in oldItems)
                {
                    UpdateWorksheetItemsVisibilityAdorner(item, isItemOnVisiblePage: false);
                    RemoveItemIsOnVisiblePageChangedHandler(item, OnPageWhiteboardItemVisibilityChange);
                }
            }
            if (newItems != null)
            {
                foreach (global::Quire.Controls.Core.IWhiteboardItem item in newItems)
                {
                    AddItemIsOnVisiblePageChangedHandler(item, OnPageWhiteboardItemVisibilityChange);
                    UpdateWorksheetItemsVisibilityAdorner(item, WorksheetViewModel.ItemManager.GetItemIsOnVisiblePage(item));
                }
            }
            DebugTools.DevAssert(oldItems != null || newItems != null, null);
        }

        private void OnPageWhiteboardItemVisibilityChange(
            object sender,
            DependencyPropertyChangedEventArgs args)
        {
            UpdateWorksheetItemsVisibilityAdorner(sender as global::Quire.Controls.Core.IWhiteboardItem, (bool)args.NewValue);
        }

        private void UpdateWorksheetItemsVisibilityAdorner(object uiElement, bool isItemOnVisiblePage, bool toBeClipped = false)
        {
            FrameworkElement frameworkElement = uiElement as FrameworkElement;
            if (frameworkElement == null)
            {
                return;
            }
            if (isItemOnVisiblePage)
            {
                WpfUtils.ExecuteOnLoad(frameworkElement, () =>
                {
                    AdornerLayer loadedAdornerLayer = AdornerLayer.GetAdornerLayer(frameworkElement);
                    if (loadedAdornerLayer != null)
                    {
                        IndicationVisibilityAdorner existingIndicator = null;
                        Adorner[] layerAdorners = loadedAdornerLayer.GetAdorners(frameworkElement);
                        if (layerAdorners != null)
                        {
                            Adorner[] adornerArray = layerAdorners;
                            foreach (Adorner layerAdorner in adornerArray)
                            {
                                if (layerAdorner != null && layerAdorner is IndicationVisibilityAdorner)
                                {
                                    existingIndicator = layerAdorner as IndicationVisibilityAdorner;
                                    break;
                                }
                            }
                        }
                        if (existingIndicator != null)
                        {
                            loadedAdornerLayer.Remove(existingIndicator);
                        }
                        Brush borderBrush;
                        if (uiElement is IWhiteboardItemZombie)
                        {
                            borderBrush = Brushes.DarkOrange;
                        }
                        else if (uiElement is IWhiteboardItem)
                        {
                            borderBrush = Brushes.DeepSkyBlue;
                        }
                        else if (uiElement is HeaderFooterZombie)
                        {
                            borderBrush = Brushes.LightGreen;
                        }
                        else if (uiElement is HeaderFooterControl)
                        {
                            borderBrush = Brushes.Green;
                        }
                        else
                        {
                            borderBrush = Brushes.Violet;
                        }
                        loadedAdornerLayer.Add(new IndicationVisibilityAdorner(frameworkElement, ScrollViewerInst, toBeClipped)
                        {
                            Child = new Border
                            {
                                BorderThickness = new Thickness(2.0),
                                BorderBrush = borderBrush,
                                IsHitTestVisible = false
                            }
                        });
                    }
                });
                return;
            }
            AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(frameworkElement);
            if (adornerLayer != null)
            {
                IndicationVisibilityAdorner indicationVisibilityAdorner = null;
                Adorner[] adorners = adornerLayer.GetAdorners(frameworkElement);
                if (adorners != null)
                {
                    Adorner[] adornerArray = adorners;
                    foreach (Adorner adorner in adornerArray)
                    {
                        if (adorner != null && adorner is IndicationVisibilityAdorner)
                        {
                            indicationVisibilityAdorner = adorner as IndicationVisibilityAdorner;
                            break;
                        }
                    }
                }
                if (indicationVisibilityAdorner != null)
                {
                    adornerLayer.Remove(indicationVisibilityAdorner);
                }
            }
        }

        private string _textItemsPart = string.Empty;

        private Window _win2;

        private Grid _grid2;

        private Viewbox _viewbox;

        private const int InitialWinWidth = 200;

        private const int InitialWinHeight = 731;

        private void InitializePreviewWindow()
        {
            if (_win2 == null)
            {
                _grid2 = new global::System.Windows.Controls.Grid
                {
                    Background = WorksheetControlInst.TryFindResource("WorksheetBackgroundBrush") as global::System.Windows.Media.LinearGradientBrush,
                    HorizontalAlignment = global::System.Windows.HorizontalAlignment.Center,
                    VerticalAlignment = global::System.Windows.VerticalAlignment.Top
                };
                _grid2.RowDefinitions.Add(new global::System.Windows.Controls.RowDefinition());
                _grid2.RowDefinitions.Add(new global::System.Windows.Controls.RowDefinition());
                global::System.Windows.Controls.ScrollViewer content = new global::System.Windows.Controls.ScrollViewer
                {
                    Background = global::System.Windows.Media.Brushes.Gray,
                    HorizontalAlignment = global::System.Windows.HorizontalAlignment.Stretch,
                    VerticalAlignment = global::System.Windows.VerticalAlignment.Stretch,
                    VerticalScrollBarVisibility = global::System.Windows.Controls.ScrollBarVisibility.Auto,
                    HorizontalScrollBarVisibility = global::System.Windows.Controls.ScrollBarVisibility.Auto,
                    Content = _grid2
                };
                _win2 = new global::System.Windows.Window
                {
                    Content = content,
                    HorizontalAlignment = global::System.Windows.HorizontalAlignment.Stretch,
                    SizeToContent = global::System.Windows.SizeToContent.Width,
                    Title = "Preview",
                    Topmost = true,
                    ShowActivated = false,
                    ResizeMode = global::System.Windows.ResizeMode.CanResizeWithGrip,
                    Height = 731.0,
                    MinWidth = 200.0,
                    MaxWidth = 600.0
                };
                _win2.Show();
                _win2.Closed += WorksheetPreviewClosed;
                _win2.SizeChanged += OnWin2SizeChanged;
            }
        }

        private void UpdatePreviewVisual()
        {
            if (_win2 == null)
            {
                return;
            }

            global::System.Windows.Media.VisualBrush visualBrush = new global::System.Windows.Media.VisualBrush(WorksheetControlInst)
            {
                Stretch = global::System.Windows.Media.Stretch.Uniform
            };
            global::System.Windows.Rect descendantBounds =
                global::System.Windows.Media.VisualTreeHelper.GetDescendantBounds(visualBrush.Visual);
            double width = _win2.Width - 40.0;
            double scale = descendantBounds.Width / width;
            double height = descendantBounds.Height / scale;
            _grid2.Children.RemoveAll();
            _viewbox = new global::System.Windows.Controls.Viewbox
            {
                Child = new global::System.Windows.Shapes.Rectangle
                {
                    Fill = visualBrush,
                    Width = width,
                    Height = height
                }
            };
            if (descendantBounds.Y > 0.0)
            {
                double pixels = descendantBounds.Y / scale;
                _grid2.RowDefinitions[0].Height = new global::System.Windows.GridLength(pixels);
            }
            global::System.Windows.Controls.Border firstBorder = new global::System.Windows.Controls.Border
            {
                BorderBrush = global::System.Windows.Media.Brushes.Transparent,
                BorderThickness = new global::System.Windows.Thickness(2.0, 2.0, 2.0, 0.0)
            };
            _grid2.Children.Add(firstBorder);
            global::System.Windows.Controls.Grid.SetRow(firstBorder, 0);
            global::System.Windows.Controls.Border secondBorder = new global::System.Windows.Controls.Border
            {
                BorderBrush = global::System.Windows.Media.Brushes.Transparent,
                BorderThickness = new global::System.Windows.Thickness(2.0, 0.0, 2.0, 0.0)
            };
            _grid2.Children.Add(secondBorder);
            global::System.Windows.Controls.Grid.SetRow(secondBorder, 1);
            _grid2.Children.Add(_viewbox);
            global::System.Windows.Controls.Grid.SetRow(_viewbox, 1);
        }

        private void OnWin2SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdatePreviewVisual();
        }

        private void DestroyPreviewWindow()
        {
            if (_win2 != null)
            {
                _win2.Closed -= WorksheetPreviewClosed;
                _win2.SizeChanged -= OnWin2SizeChanged;
                _grid2 = null;
                _viewbox = null;
                _win2.Close();
                _win2 = null;
            }
        }

        private void WorksheetPreviewClosed(object sender, System.EventArgs e)
        {
            _win2.Closed -= WorksheetPreviewClosed;
            _win2.SizeChanged -= OnWin2SizeChanged;
            _grid2 = null;
            _win2 = null;
        }

        private partial class IndicationVisibilityAdorner
        {
            private readonly bool _toBeClipped;
            private UIElement _child;

            public IndicationVisibilityAdorner(
                global::System.Windows.UIElement adornedElement,
                global::System.Windows.Controls.ScrollViewer scrollViewerInst,
                bool toBeClipped)
                : base(adornedElement)
            {
                _toBeClipped = toBeClipped;
                Name = "ItemsVisibilityAddorner";
                if (_toBeClipped && AdornedElement.Clip != null)
                {
                    scrollViewerInst.ScrollChanged += UpdateOnScrollViewerChanged;
                }
            }

            public global::System.Windows.UIElement Child
            {
                get => _child;
                set
                {
                    AddVisualChild(value);
                    _child = value;
                }
            }

            protected override int VisualChildrenCount => _child != null ? 1 : 0;

            protected override global::System.Windows.Size ArrangeOverride(global::System.Windows.Size finalSize)
            {
                if (_child != null)
                {
                    _child.Arrange(new global::System.Windows.Rect(finalSize));
                }
                return finalSize;
            }

            protected override global::System.Windows.Media.Visual GetVisualChild(int index)
            {
                if (index == 0 && _child != null)
                {
                    return _child;
                }
                return base.GetVisualChild(index);
            }

            protected override void OnRender(DrawingContext drawingContext)
            {
                base.OnRender(drawingContext);
                if (_toBeClipped && AdornedElement.Clip != null)
                {
                    double width = ((FrameworkElement)AdornedElement).ActualWidth - AdornedElement.Clip.Bounds.Left;
                    if (width > 0.0)
                    {
                        drawingContext.DrawRectangle(Brushes.Transparent, new Pen(((Border)Child).BorderBrush, 3.0)
                        {
                            DashStyle = DashStyles.Dot
                        }, new Rect(AdornedElement.Clip.Bounds.Left, AdornedElement.Clip.Bounds.Top, width, ((FrameworkElement)AdornedElement).ActualHeight));
                    }
                }
            }

            private void UpdateOnScrollViewerChanged(object sender, System.EventArgs e)
            {
                if (_toBeClipped && AdornedElement.Clip != null)
                {
                    InvalidateVisual();
                }
            }
        }
    }
}
