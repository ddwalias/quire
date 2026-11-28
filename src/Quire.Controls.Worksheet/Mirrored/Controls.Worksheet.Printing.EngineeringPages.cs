using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.Controls.Core.Whiteboard;
using Quire.Services;
using Quire.Wpf;

namespace Quire.Controls.Worksheet.Printing;

public partial class EngineeringPages
{
    private WorksheetPageLayout _pageLayout;

    private Size _pageSizeDips;

    private EngPagesPaginator _engPagesPaginator;

    public EngineeringPages()
    {
        InitializeComponent();
        _popup = new Popup
        {
            Child = this,
            Width = 0.0,
            Height = 0.0
        };
        _engPagesPaginator = new EngPagesPaginator(this);
    }

    public WorksheetPageLayout PageLayout
    {
        get => _pageLayout;
        set
        {
            _pageLayout = value;
            _pageSizeDips = new Size(PageLayout.PageWidth, PageLayout.PageHeight);
        }
    }

    public PageLayoutMode WorksheetPageLayoutMode => PageLayoutMode.PageMode;

    public bool DisplayGrid { get; set; }

    public bool IsSolveBlockLabelVisible { get; set; }

    public bool DisplayHFGrid { get; set; }

    public bool UseMajorGridLines { get; set; }

    public bool UseHFMajorGridLines { get; set; }

    public bool DisplayFrame { get; set; }

    public bool DisplayHeaderFrame { get; set; }

    public bool DisplayFooterFrame { get; set; }

    public int TotalPages { get; set; }

    public int StartingPageNumber { get; set; }

    public int TotalPagesOffset { get; set; }

    public bool IsFirstPageHeaderFooterDifferent { get; set; }

    public IHeaderFooterControl FirstPageHeader { get; set; }

    public IHeaderFooterControl FirstPageFooter { get; set; }

    public DateTime? DisplaySavedDate { get; set; }

    public string DisplayFileName { get; set; }

    public string DisplayFilePath { get; set; }

    public string DisplayDocumentName { get; set; }

    public long MaxUpdateLayoutTimeMsec { get; set; }

    public Size PageSizeDips => _pageSizeDips;

    public int PageCount => Items.Count;

    public void AddPage(IPageSnapshot page)
    {
        Items.Add(page);
    }

    public void CreateVisualTreeForPrinting(bool shouldEnrichPrintingTree)
    {
        DebugTools.LogData("EngineeringPages.CreateVisualTreeForPrinting: Enter");
        Items.OfType<IPageSnapshot>().SelectMany((IPageSnapshot page) => page.PageBody.WhiteboardItems).Each((IWhiteboardItem item) =>
        {
            WhiteboardItemContainerExtensions.ItemManager.SetItemIsOnVisiblePage(item, visible: true);
        });
        WpfUtils.CreateVisualTreeForPrinting(_popup, MaxUpdateLayoutTimeMsec);
        PrintTreeXpsDecorator.EnrichPrintingTree(Items.OfType<IPageSnapshot>(), shouldEnrichPrintingTree);
    }

    public void Dispose()
    {
        if (_popup != null)
        {
            _popup.IsOpen = false;
        }
        IFrameworkElementFacade service = AppServiceRegistry.GetService<IFrameworkElementFacade>();
        foreach (object item in (IEnumerable)Items)
        {
            service.SetHandleChangesEnabled(item, value: false);
        }
        List<IDisposable> items = Items.OfType<IDisposable>().ToList();
        Items.RemoveAll();
        items.Each((IDisposable disposable) =>
        {
            disposable.Dispose();
        });
    }

    private readonly Popup _popup;

    private bool _contentLoaded;

    public DocumentPaginator DocumentPaginator => _engPagesPaginator;

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }
        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.Controls.Worksheet;component/printing/engineeringpages.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "10.0.11.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        _contentLoaded = true;
    }

    private partial class EngPagesPaginator
    {
        private readonly EngineeringPages _engineeringPages;

        public EngPagesPaginator(EngineeringPages engineeringPages)
        {
            _engineeringPages = engineeringPages;
        }

        public override DocumentPage GetPage(int pageNumber)
        {
            if (pageNumber < 0 || pageNumber >= PageCount)
            {
                throw new ArgumentOutOfRangeException("pageNumber", pageNumber, "is an invalid page number.");
            }
            return new DocumentPage((Visual)_engineeringPages.Items[pageNumber], PageSize, new Rect(PageSize), new Rect(PageSize));
        }

        public override bool IsPageCountValid => true;

        public override int PageCount => _engineeringPages.PageCount;

        public override Size PageSize
        {
            get => _engineeringPages.PageSizeDips;
            set => throw new NotSupportedException();
        }

        public override IDocumentPaginatorSource Source => _engineeringPages;
    }
}
