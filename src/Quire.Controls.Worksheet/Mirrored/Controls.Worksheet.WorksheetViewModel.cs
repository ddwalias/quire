using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using Quire.Calculation.Core;
using Quire.Controls.Core;
using Quire.Controls.Whiteboard;
using Quire.Services;
using System.Windows.Controls.Primitives;
using System.Windows.Controls;
using Quire.Controls.Core.Protection;
using Quire.Controls.Core.IORegions;
using Quire.Controls.ExcelComponent;
using Quire.Controls.ExcelComponent.View;
using Quire.Controls.Text;
using Quire.Controls.Worksheet.Printing;
using Quire.Undo;
using Quire.Controls.Core.Whiteboard;
using Quire.Controls.Include;
using Quire.Controls.CollapsibleArea;
using Quire.Controls.Core.BookmarkTags;
using Quire.Controls.Mathboard;
using Quire.Controls.Plots;
using Quire.Controls.Plots.View;
using Quire.Core;
using Quire.IO;
using Quire.PersistentData;
using Quire.PersistentDataObjects;
using Quire.Wpf;
using Quire.Wpf.Printing;

namespace Quire.Controls.Worksheet;

internal partial class WorksheetViewModel
{

private const string SpaceKeyCode = " ";

private bool _displayHFGrid;

private bool _displayFrame;

private bool _displayHeaderFrame;

private bool _displayFooterFrame;

private bool _useMajorGrid;

private bool _useHFMajorGridLines;

private bool _hasSelection;

private bool _isInLimbo;

private int _currentPageNumber;

private bool _enableEditCurrentPageNumber;

private bool _hideFromCalculationButtonEnabled;

private bool _hideFromCalculationButtonChecked;

private bool _oleObjectAutoResize;

private string _displayFilePath;

private bool _isSolveBlockLabelVisible;

private global::System.Windows.Markup.XmlLanguage _currentProofingLanguage = XmlLanguageHelper.FallbackXmlLanguage;

private global::Quire.Controls.Worksheet.DisposeStatus _disposeStatus;

private bool _isRegionBorderShown;

private static readonly global::System.Collections.Generic.IDictionary<global::System.Type, global::System.Collections.Generic.IEnumerable<global::System.Type>> _whiteboardExclusionMap;

private static readonly global::System.Collections.Generic.IDictionary<global::System.Type, global::System.Collections.Generic.IEnumerable<string>> _operatorExclusionMap;

private static readonly global::System.Collections.Generic.IEnumerable<global::System.Type> _gridRestrictionTypes;

private static global::Quire.Controls.Worksheet.IWorksheetItemManager _itemManager;

private global::Quire.Controls.Core.ITextStylesManager _textStylesManager;

private static global::Quire.Controls.Worksheet.IControlFactory _controlCreator;

private static global::Quire.Services.IMouseFacade _mouseFacadeService;

private int _startingPageNumber = 1;

public bool UNITTEST_CanCreateControlOfType<T>()
    {
        return CanCreateControlOfType<T>();
    }

public bool UNITTEST_CanCreatePageNumberControl()
    {
        return CanCreatePageNumberControl();
    }

public bool UNITTEST_CanCreateParagraphControl()
    {
        return CanCreateParagraphControl();
    }

public bool UNITTEST_CanCreateFileSpecificRegion<T>()
    {
        return CanCreateFileSpecificRegion<T>();
    }

[EditorBrowsable(EditorBrowsableState.Never)]
    public void UNITTEST_Evaluate()
    {
        Evaluate();
    }

[EditorBrowsable(EditorBrowsableState.Never)]
    public void UNITTEST_DirectionalMoveHandler(Direction direction)
    {
        DirectionalMoveHandler(direction);
    }

[EditorBrowsable(EditorBrowsableState.Never)]
    public bool UNITTEST_CanMoveInDirection(Direction direction)
    {
        return CanMoveInDirection(direction);
    }

[EditorBrowsable(EditorBrowsableState.Never)]
    public bool UNITTEST_CanPaste()
    {
        return CanPaste();
    }

[EditorBrowsable(EditorBrowsableState.Never)]
    public void UNITTEST_Paste()
    {
        Paste();
    }

internal static global::Quire.Controls.Worksheet.IWorksheetItemManager ItemManager
    {
        get
        {
            if (_itemManager == null || !_itemManager.IsConnected)
            {
                return _itemManager = AppServiceRegistry.GetService<IWorksheetItemManager>();
            }
            return _itemManager;
        }
    }

internal static global::Quire.Controls.Worksheet.IControlFactory ControlCreator
    {
        get
        {
            if (_controlCreator == null || !_controlCreator.IsConnected)
            {
                return _controlCreator = AppServiceRegistry.GetService<IControlFactory>();
            }
            return _controlCreator;
        }
    }

public bool HasScriptableControls { get; set; }

internal static global::Quire.Services.IMouseFacade MouseFacadeService
    {
        get
        {
            if (_mouseFacadeService == null || !_mouseFacadeService.IsConnected)
            {
                return _mouseFacadeService = AppServiceRegistry.GetService<IMouseFacade>();
            }
            return _mouseFacadeService;
        }
    }

static WorksheetViewModel()
{
    _whiteboardExclusionMap = new Dictionary<Type, IEnumerable<Type>>
    {
        { typeof(IWorksheetContent), new Type[1] { typeof(ITemplatedTextBox) } },
        {
            typeof(IHeaderFooterControl), new Type[8]
            {
                typeof(IPlotControl), typeof(IPlotControl<XyzEquation>), typeof(IParagraphControl), typeof(IIncludeWorksheetControl),
                typeof(IWorksheetPageBreak), typeof(ISolveBlockControl), typeof(ICollapsibleAreaControl), typeof(IChartComponentControl)
            }
        },
        {
            typeof(IAggregateMathboardControl), new Type[5]
            {
                typeof(IParagraphControl), typeof(IWorksheetPageBreak), typeof(IAggregateMathboardControl), typeof(ITemplatedTextBox),
                typeof(ICollapsibleAreaControl)
            }
        },
        {
            typeof(IOleBaseComponentControl), new Type[7]
            {
                typeof(IPlotControl), typeof(IPlotControl<XyzEquation>), typeof(ISpecTableControl), typeof(IIncludeWorksheetControl),
                typeof(IImageControl), typeof(IRichTextBase), typeof(IOleObjectControl)
            }
        },
        { typeof(ICollapsibleAreaControl), new Type[3] { typeof(IWorksheetPageBreak), typeof(ITemplatedTextBox), typeof(ICollapsibleAreaControl) } }
    };
    _operatorExclusionMap = new Dictionary<Type, IEnumerable<string>>
    {
        { typeof(ISolveBlockControl), new string[1] { "GLOBAL_DEFINITION" } }
    };
    _gridRestrictionTypes = new Type[1] { typeof(ICollapsibleAreaControl) };
    DebugTools.DevAssert(_gridRestrictionTypes.All((Type type) => typeof(IPageWideSizable).IsAssignableFrom(type)), null);
}

public global::Quire.Controls.Worksheet.IWorksheetPage ActivePage
    {
        get => _activePage;
        private set
        {
            if (_activePage == value || value == null)
            {
                return;
            }

            IWorksheetPage previousPage = _activePage;
            _activePage = value;
            CollapseIfPresent(_activePage.HeaderZombie);
            CollapseIfPresent(_activePage.FooterZombie);
            CollapseIfPresent(_activePage.FirstPageHeaderZombie);
            CollapseIfPresent(_activePage.FirstPageFooterZombie);
            CurrentPageNumber = _activePage.PageNumber;
            Pages.Each(page =>
            {
                ResetVisualBrushIfPresent(page.HeaderZombie);
                ResetVisualBrushIfPresent(page.FooterZombie);
                ResetVisualBrushIfPresent(page.FirstPageHeaderZombie);
                ResetVisualBrushIfPresent(page.FirstPageFooterZombie);
            });
            // The original materializes the page-number comparison as a bool before the test (ceq, not bne.un).
            bool isFirstPage = _activePage.PageNumber == 1;
            if (isFirstPage && IsFirstPageHeaderFooterDifferent)
            {
                _activePage.Header = FirstPageHeader;
                _activePage.Footer = FirstPageFooter;
            }
            else
            {
                _activePage.Header = Header;
                _activePage.Footer = Footer;
            }
            RestoreVisualBrushForAllPages();
            if (previousPage != null)
            {
                previousPage.Activate(isActive: false);
                bool isFirstPageHeaderFooter = previousPage.PageNumber == 1 && IsFirstPageHeaderFooterDifferent;
                ShowZombiesOnPage(previousPage, createIfNeeded: false);
                if (isFirstPageHeaderFooter)
                {
                    ShowIfPresent(previousPage.FirstPageHeaderZombie);
                    ShowIfPresent(previousPage.FirstPageFooterZombie);
                }
                else
                {
                    ShowIfPresent(previousPage.HeaderZombie);
                    ShowIfPresent(previousPage.FooterZombie);
                }
            }
        }
    }

private void CollapseIfPresent(IHeaderFooterZombie zombie)
    {
        zombie?.Collapse();
    }

private void ShowIfPresent(IHeaderFooterZombie zombie)
    {
        zombie?.Show();
    }

private void ResetVisualBrushIfPresent(IHeaderFooterZombie zombie)
    {
        zombie?.ResetVisualBrush();
    }

private void RestoreVisualBrushForAllPages()
    {
        ItemManager.ExecuteOnLoad(Header, () => Pages.Each(page =>
        {
            if (page.HeaderZombie != null)
            {
                page.HeaderZombie.RestoreVisualBrush();
            }
        }));
        ItemManager.ExecuteOnLoad(Footer, () => Pages.Each(page =>
        {
            if (page.FooterZombie != null)
            {
                page.FooterZombie.RestoreVisualBrush();
            }
        }));
        ItemManager.ExecuteOnLoad(FirstPageHeader, () => Pages.Each(page =>
        {
            if (page.FirstPageHeaderZombie != null)
            {
                page.FirstPageHeaderZombie.RestoreVisualBrush();
            }
        }));
        ItemManager.ExecuteOnLoad(FirstPageFooter, () => Pages.Each(page =>
        {
            if (page.FirstPageFooterZombie != null)
            {
                page.FirstPageFooterZombie.RestoreVisualBrush();
            }
        }));
    }

private int LinesPerPage => PageLayout.LinesPerPage;

private global::Quire.Calculation.Core.EngineError CurrentError
    {
        get
        {
            if (ActiveItem is ICalculationErrorOwner calculationErrorOwner)
            {
                return calculationErrorOwner.CurrentError;
            }
            return null;
        }
    }

private EngineError CurrentErrorChain { get; set; }



public WorksheetViewModel(global::Quire.Controls.Worksheet.IWorksheetModel model, global::System.Windows.ResourceDictionary resourceDictionary, global::Quire.Controls.Core.ITextStylesManager textStylesManager)
{
    _worksheetMouseDownHandler = new WorksheetMouseDownHandler(this);
    _model = model;
    _textStylesManager = textStylesManager;
    textStylesManager.TextStyleChangedHandler.StyleChanged += TextStyleChanged;
    _pasteHandler = new WorksheetPasteHandler(resourceDictionary, textStylesManager.TextStyleChangedHandler);
    textStylesManager.StyleCollectionChanged += OnStyleCollectionChanged;
    _worksheetGrid = new RestrictedAreaAlignmentGrid();
    _pageManager = new WorksheetPageManager();
    _worksheetGrid.GridCellSize = PageLayout.GridCellSize;
    WorksheetContent = new WorksheetControlContent(_model, _worksheetGrid, _pageManager.GetCustomSplitItemRenderSize);
    _pageManager.Pagebreaks = PageBreaks;
    Initialize();
    Resources = resourceDictionary;
}

public int DisplayMessageId(worksheetMessageIdType messageId)
    {
        // Button locals come first so Release local slots match Mathcad.
        string[] buttonsKey;
        string defaultButtonKey;
        string cancelButtonKey;
        CheckBoxData[] checkBoxesData = null;
        string empty = string.Empty;
        if (messageId == worksheetMessageIdType.ScriptableWarning)
        {
            empty = (string)_pasteHandler.WorksheetMessages["WorksheetMessages.ContainsScriptableObjects"];
            empty = empty.Replace("\\n", "\n");
            buttonsKey = new string[2] { "Yes", "No" };
            defaultButtonKey = "Yes";
            cancelButtonKey = "No";
        }
        else
        {
            return -1;
        }
        return VisualHelper.DisplayMessage(empty, MessageBoxImage.Exclamation, checkBoxesData, buttonsKey, defaultButtonKey, cancelButtonKey);
    }

private string GetMessageResource(worksheetMessageIdType id)
    {
        string key = string.Empty;
        if (id == worksheetMessageIdType.ScriptableWarning)
        {
            key = "WorksheetMessages.ContainsScriptableObjects";
        }
        return ((string)_pasteHandler.WorksheetMessages[key]).Replace("\\n", "\n");
    }

private void TextStyleChanged(ICollection<TextStyleData> arg)
    {
        foreach (TextStyleData item in arg)
        {
            if (item.StyleKey == "Normal")
            {
                TextStyle style = new TextStyle(item);
                SetStyleValues(ContentTextFormat, style);
                break;
            }
        }
    }

public void SetStyleValues(TextFormat textFormat, ITextStyle style)
    {
        textFormat.FontSize = (double)style.FontSize.Value;
        textFormat.FontFamily = style.FontFamily;
        textFormat.Foreground = style.Foreground;
        textFormat.Background = style.Background;
        textFormat.FontStyle = style.FontStyle.Value;
        textFormat.FontWeight = style.FontWeight.Value;
        textFormat.TextDecorations = style.TextDecorations;
    }

private void OnStyleCollectionChanged()
    {
        FireChanged();
    }

public global::Quire.Controls.Worksheet.IWorksheetVisualHelper VisualHelper => _pageManager.VisualHelper;

private void Initialize()
    {
        _model.ItemMoved += HandleItemMoved;
        _model.PropertyChanged += HandleModelPropertyChanged;
        WorksheetContent.InsertionPointSet += () => SetInsertionPointOnAppropriatePage(WorksheetContent.InsertionPoint);
        WorksheetContent.ActiveItemChanged += HandleActiveItemChanged;
        WorksheetContent.ActiveDescendantChanged += HandleActiveDescendantChanged;
        WorksheetContent.SelectedDescendantsChanged += HandleSelectedDescendantsChanged;
        WorksheetContent.Activated += () => ActiveSection = WorksheetContent;
        _pageManager.ContentActivated += () => ActiveSection = WorksheetContent;
        WorksheetContent.NonprintableSpaceWidthIncrease += newWidth =>
        {
            this.WidthWithNonprintableSpace = newWidth + 2.0 * _worksheetGrid.GridCellSize.Width;
        };
        HookupCollectionChangedHandlers();
        OleObjectAutoResize = true;
        SetupHeaderFooter();
        SetupDefaultPageLayout();
        SetupCommandBindings();
        SetupDisplayFormats();
        HookupDraggerHandlers();
    }

private int _offset;

private bool _isDifferentFirstPage;

private double _worksheetHeight;

private double _headerTop;

private double _footerTop;

private void HandleModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        OnPropertyChanged(e.PropertyName);
    }

public event global::System.EventHandler Changed;

public IHeaderFooterControl Header { get; private set; }

public IHeaderFooterControl Footer { get; private set; }

public IHeaderFooterControl FirstPageHeader { get; private set; }

public IHeaderFooterControl FirstPageFooter { get; private set; }

public bool IsSavedWorksheet { private get; set; }

public IWorksheetContent WorksheetContent { get; private set; }

public bool IsContentActive
    {
        get
        {
            return _isContentActive;
        }
        set
        {
            if (_isContentActive == value)
            {
                return;
            }
            _isContentActive = value;
            OnPropertyChanged("IsContentActive");
        }
    }

public bool IsFirstPageHeaderActive => ActiveSection == FirstPageHeader;

public bool IsFirstPageFooterActive => ActiveSection == FirstPageFooter;

public bool IsHeaderActive
    {
        get
        {
            if (ActiveSection != Header)
            {
                return ActiveSection == FirstPageHeader;
            }
            return true;
        }
    }

public bool IsFooterActive
    {
        get
        {
            if (ActiveSection != Footer)
            {
                return ActiveSection == FirstPageFooter;
            }
            return true;
        }
    }

public Point InsertionPoint
    {
        get
        {
            return ActiveSection.InsertionPoint;
        }
        set
        {
            ActiveSection.InsertionPoint = value;
        }
    }

public global::Quire.Controls.Core.IRestrictedAreaAlignmentGrid WorksheetGrid => _worksheetGrid;

public global::System.Windows.Markup.XmlLanguage CurrentProofingLanguage
    {
        get => _currentProofingLanguage;
        private set
        {
            if (!object.Equals(_currentProofingLanguage, value) && DebugTools.DevAssert(value != null && value != XmlLanguage.Empty, null).Passed)
            {
                _currentProofingLanguage = value;
                OnPropertyChanged("CurrentProofingLanguage");
                FireChanged();
            }
        }
    }

public IWhiteboardItem ActiveItem
    {
        get
        {
            if (ActiveSection == null)
            {
                return null;
            }
            return ActiveSection.ActiveItem;
        }
    }

public IWhiteboardItem ActiveDescendant
    {
        get
        {
            if (ActiveSection == null)
            {
                return null;
            }
            return ActiveSection.ActiveDescendant;
        }
    }

public IList<IWhiteboardItem> SelectedDescendants
    {
        get
        {
            if (ActiveSection == null)
            {
                return null;
            }
            return ActiveSection.SelectedDescendants;
        }
    }

public ObservableRangeCollection<IWorksheetPage> VisiblePages => _pageManager.VisiblePages;

public ObservableRangeCollection<IWorksheetPage> Pages => _pageManager.Pages;

public int PageCount
    {
        get
        {
            return _pageCount;
        }
        private set
        {
            _pageCount = value;
            OnPropertyChanged("PageCount");
        }
    }

public int TrailingEmptyPageCount => _pageManager.GetTrailingEmptyPageCount();

public int StartingPageNumber
    {
        get
        {
            return _startingPageNumber;
        }
        set
        {
            _startingPageNumber = value;
            OnPropertyChanged("StartingPageNumber");
            FireStartingPageNumberChanged();
            FireChanged();
        }
    }

public event global::System.Action StartingPageNumberChanged;

private void FireStartingPageNumberChanged()
    {
        StartingPageNumberChanged?.Invoke();
    }

public int TotalPagesOffset
    {
        get
        {
            return _offset;
        }
        set
        {
            _offset = value;
            OnPropertyChanged("TotalPagesOffset");
        }
    }

public bool IsFirstPageHeaderFooterDifferent
    {
        get
        {
            return _isDifferentFirstPage;
        }
        set
        {
            if (_isDifferentFirstPage == value)
            {
                return;
            }
            _isDifferentFirstPage = value;
            OnPropertyChanged(nameof(IsFirstPageHeaderFooterDifferent));
            UpdateFirstPageHeaderFooter();
            UpdateActiveSectionForDifferentFirstPage();
            FireChanged();
        }
    }

private void UpdateFirstPageHeaderFooter()
    {
        if (Pages.IsEmpty())
        {
            return;
        }
        IWorksheetPage worksheetPage = Pages[0];
        if (IsFirstPageHeaderFooterDifferent)
        {
            createFirstPageZombiesIfNeeded(worksheetPage);
            if (ActivePage == worksheetPage)
            {
                worksheetPage.Header = FirstPageHeader;
                worksheetPage.Footer = FirstPageFooter;
            }
            else
            {
                ApplyFirstPageHeaderFooterToInactive(worksheetPage);
            }
        }
        else if (ActivePage == worksheetPage)
        {
            worksheetPage.Header = Header;
            worksheetPage.Footer = Footer;
        }
        else
        {
            ApplyRegularHeaderFooterToInactive(worksheetPage);
        }
    }

private void createFirstPageZombiesIfNeeded(IWorksheetPage page)
    {
        if (page.FirstPageHeaderZombie == null)
        {
            page.FirstPageHeaderZombie = ControlCreator.CreateHeaderFooterZombieControl(FirstPageHeader);
        }
        if (page.FirstPageFooterZombie == null)
        {
            page.FirstPageFooterZombie = ControlCreator.CreateHeaderFooterZombieControl(FirstPageFooter);
        }
    }

private void ApplyFirstPageHeaderFooterToInactive(IWorksheetPage page)
    {
        page.Header = page.FirstPageHeaderZombie;
        page.Footer = page.FirstPageFooterZombie;
        ShowIfPresent(page.FirstPageHeaderZombie);
        ShowIfPresent(page.FirstPageFooterZombie);
        CollapseIfPresent(page.HeaderZombie);
        CollapseIfPresent(page.FooterZombie);
    }

private void ApplyRegularHeaderFooterToInactive(IWorksheetPage page)
    {
        page.Header = page.HeaderZombie;
        page.Footer = page.FooterZombie;
        CollapseIfPresent(page.FirstPageHeaderZombie);
        CollapseIfPresent(page.FirstPageFooterZombie);
        ShowIfPresent(page.HeaderZombie);
        ShowIfPresent(page.FooterZombie);
    }

private void UpdateActiveSectionForDifferentFirstPage()
    {
        IWorksheetPage worksheetPage = Pages[0];
        if (ActivePage == worksheetPage)
        {
            if (IsHeaderActive)
            {
                ActivateHeader(InsertionPoint);
            }
            else if (IsFooterActive)
            {
                ActivateFooter(InsertionPoint);
            }
        }
    }

public void UpdateTotalPagesOffsetOnPageChange(int updatedPageNumberDifference)
    {
        if (TotalPagesOffset != 0)
        {
            TotalPagesOffset = Math.Max(0, TotalPagesOffset - updatedPageNumberDifference);
        }
    }

public double WorksheetHeight
    {
        get
        {
            return _worksheetHeight;
        }
        private set
        {
            if (_worksheetHeight == value)
            {
                return;
            }
            _worksheetHeight = value;
            OnPropertyChanged("WorksheetHeight");
        }
    }

private void UpdateWorksheetHeight()
    {
        WorksheetHeight = WorksheetPageLayoutDisplayHeight * (double)Pages.Count;
    }

public double HeaderTop
    {
        get
        {
            return _headerTop;
        }
        private set
        {
            if (_headerTop == value)
            {
                return;
            }
            _headerTop = value;
            OnPropertyChanged("HeaderTop");
        }
    }

public double FooterTop
    {
        get
        {
            return _footerTop;
        }
        private set
        {
            if (_footerTop == value)
            {
                return;
            }
            _footerTop = value;
            OnPropertyChanged("FooterTop");
        }
    }

private void UpdateHeaderFooterTops()
    {
        double num = (CurrentPageNumber - 1) * PageLayout.DisplayHeight;
        HeaderTop = num;
        FooterTop = num + PageLayout.PageMargin.Top + PageLayout.PageBodyHeight;
    }

public global::Quire.Wpf.ObservableRangeCollection<global::Quire.Controls.Core.IWorksheetPageBreak> PageBreaks => WorksheetContent.PageBreaks;

public void SetCopyWhiteboardItemsDelegate(Func<IEnumerable<IWhiteboardItem>, bool> copyWhiteboardItems)
    {
        WorksheetContent.SetCopyWhiteboardItemsDelegate(copyWhiteboardItems);
    }

public void HandleTabOutOfText(CustomRoutedEventArgs<FocusNavigationDirection> eventArgs)
    {
        eventArgs.Handled = true;
        HandleTab(eventArgs.Parameter);
    }

public void TraverseWhiteboardItems(Func<IWhiteboardItem, bool, bool> function)
    {
        TraverseWhiteboardItems(_model.WhiteboardItems, function, isWorksheetContentItems: true);
        TraverseWhiteboardItems(Footer.WhiteboardItems, function, isWorksheetContentItems: false);
        TraverseWhiteboardItems(Header.WhiteboardItems, function, isWorksheetContentItems: false);
        TraverseWhiteboardItems(FirstPageFooter.WhiteboardItems, function, isWorksheetContentItems: false);
        TraverseWhiteboardItems(FirstPageHeader.WhiteboardItems, function, isWorksheetContentItems: false);
    }

public bool IsValidInsertionPoint(Point point)
    {
        return WorksheetContent.IsValidInsertionPoint(point);
    }

public void ApplyWorksheetData(IWorksheetPersistentData worksheetData)
    {
        PageLayout.WorksheetRecreateSuggested -= RecreateDocumentAfterPageSizeChange;
        HasScriptableControls = worksheetData.WorksheetContent.MsgId == worksheetMessageIdType.ScriptableWarning;
        try
        {
            if (worksheetData.LayoutSize != null && Enum.IsDefined(typeof(PageSize), worksheetData.LayoutSize))
            {
                PageLayout.SetPageSize((PageSize)Enum.Parse(typeof(PageSize), worksheetData.LayoutSize, ignoreCase: false), updateCustomMargins: false);
            }
            if (worksheetData.GridSize != null && Enum.IsDefined(typeof(GridSize), worksheetData.GridSize))
            {
                PageLayout.GridSize = (GridSize)Enum.Parse(typeof(GridSize), worksheetData.GridSize, ignoreCase: false);
            }
            if (worksheetData.PageOrientation != null && Enum.IsDefined(typeof(PageOrientation), worksheetData.PageOrientation))
            {
                PageLayout.SetPageOrientation((PageOrientation)Enum.Parse(typeof(PageOrientation), worksheetData.PageOrientation, ignoreCase: false), updateCustomMargins: false);
            }
            _ = worksheetData.PageBackgroundColor;
            PageLayout.PageBackgroundColor = worksheetData.PageBackgroundColor;
            Thickness? pageMargin = worksheetData.PageMargin;
            PageMarginType? pageMarginType = null;
            if (worksheetData.MarginType != null && Enum.IsDefined(typeof(PageMarginType), worksheetData.MarginType))
            {
                pageMarginType = (PageMarginType)Enum.Parse(typeof(PageMarginType), worksheetData.MarginType, ignoreCase: false);
            }
            if (pageMarginType.HasValue)
            {
                bool flag = pageMarginType.Value == PageMarginType.Custom;
                if (flag && pageMargin.HasValue)
                {
                    PageLayout.SetCustomMargin(pageMargin.Value);
                }
                else
                {
                    if (!flag)
                    {
                        PageLayout.SetMarginType(pageMarginType.Value);
                    }
                    DebugTools.DevAssert(pageMargin.HasValue == flag, null);
                }
            }
            DisplayGrid = worksheetData.DisplayGrid;
            DisplayHFGrid = worksheetData.DisplayHFGrid;
            DisplayFrame = worksheetData.DisplayFrame;
            DisplayHeaderFrame = worksheetData.DisplayHeaderFrame;
            DisplayFooterFrame = worksheetData.DisplayFooterFrame;
            UseMajorGridLines = worksheetData.UseMajorGridLines;
            UseHFMajorGridLines = worksheetData.UseHFMajorGridLines;
            OleObjectAutoResize = worksheetData.OleObjectAutoResize;
            IsSolveBlockLabelVisible = worksheetData.IsSolveBlockLabelVisible;
            StartingPageNumber = worksheetData.StartingPageNumber;
            TotalPagesOffset = worksheetData.TotalPagesOffset;
            IsFirstPageHeaderFooterDifferent = worksheetData.IsFirstPageHeaderFooterDifferent;
            CurrentProofingLanguage = worksheetData.ProofingLanguage ?? XmlLanguageHelper.FallbackXmlLanguage;
        }
        finally
        {
            PageLayout.WorksheetRecreateSuggested += RecreateDocumentAfterPageSizeChange;
        }
        foreach (IWorksheetPage page in _pageManager.Pages)
        {
            page.PageBody.GridCellSize = PageLayout.GridCellSize;
        }
    }

public global::Quire.Controls.Core.WorksheetPageLayout PageLayout => _pageManager.PageLayout;

public global::Quire.Controls.Core.PageLayoutMode WorksheetPageLayoutMode
{
    get => _viewMode;
    set
    {
        if (_viewMode == value)
        {
            return;
        }
        _viewMode = value;
        UpdateWorksheetHeight();
        if (WorksheetPageLayoutMode == PageLayoutMode.PageMode)
        {
            if ((ActiveOrSelectedItems.Any() && ActiveOrSelectedItems.All((IWhiteboardItem item) => GetWorksheetSectionItemLocation(item).X.IsGreaterThan(PageLayout.PageBodyWidth))) || InsertionPoint.X.IsGreaterThan(PageLayout.PageBodyWidth))
            {
                InsertionPoint = new Point(PageLayout.PageBodyWidth, InsertionPoint.Y);
                if (_viewMode == PageLayoutMode.DraftMode)
                {
                    return;
                }
            }
            if (ActiveItem is ICollapsibleAreaControl)
            {
                ICollapsibleAreaControl area = ActiveItem as ICollapsibleAreaControl;
                if ((area.ActiveOrSelectedItems.Any() && area.ActiveOrSelectedItems.All((IWhiteboardItem item) => area.GetItemLocation(item).X.IsGreaterThan(PageLayout.PageBodyWidth))) || area.InsertionPoint.X.IsGreaterThan(PageLayout.PageBodyWidth))
                {
                    area.InsertionPoint = new Point(PageLayout.PageBodyWidth, area.InsertionPoint.Y);
                }
                if (_viewMode == PageLayoutMode.DraftMode)
                {
                    return;
                }
            }
            Pages.Each(UpdateNonprintableSpaceIndicator);
            WorksheetContent.BoundDirectionalMoveByContentWidth = true;
        }
        else
        {
            if (IsHeaderActive || IsFooterActive)
            {
                ActivateContent();
            }
            WorksheetContent.BoundDirectionalMoveByContentWidth = false;
        }
        OnPropertyChanged("WorksheetPageLayoutMode");
    }
}

public double WorksheetPageLayoutDisplayHeight
    {
        get
        {
            if (WorksheetPageLayoutMode != PageLayoutMode.PageMode)
            {
                return PageLayout.PageBodyHeight;
            }
            return PageLayout.DisplayHeight;
        }
    }

public global::Quire.Wpf.ObservableRangeCollection<global::Quire.Controls.Core.IWhiteboardItem> WorksheetItems => WorksheetContent.WhiteboardItems;

public global::Quire.Wpf.INotifyCollectionRangeChanged<global::Quire.Controls.Core.IWhiteboardItem> SelectedItems => ActiveSection.SelectedItems;

public global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> ActiveOrSelectedItems => ActiveSection.ActiveOrSelectedItems;

public void TraverseWhiteboardItems(IEnumerable<IWhiteboardItem> wbiCollection, Func<IWhiteboardItem, bool, bool> function, bool isWorksheetContentItems)
    {
        foreach (IWhiteboardItem item in wbiCollection)
        {
            if (function(item, isWorksheetContentItems) && item is IWhiteboardItemContainer)
            {
                IWhiteboardItemContainer whiteboardItemContainer = (IWhiteboardItemContainer)item;
                TraverseWhiteboardItems(whiteboardItemContainer.WhiteboardItems, function, isWorksheetContentItems);
            }
        }
    }

private global::Quire.Controls.Worksheet.WorksheetDragger _worksheetDragHandler;

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Closure ordinal 205 as Mathcad (field _worksheetDragHandler declared before this method). Body parked on the flag store: Mathcad emits ldc.i4.0/stloc.1 for flag = false after the early returns; Roslyn Release drops that constant store in every shape measured (flag declared at the bottom: first difference #17 with Size before bool; declared at the top: #5; declared after the checks: #17; bool flag; flag = false; after the checks: #17). The store is elided, so the local slot cannot be produced by a Roslyn-emitted bool store of false.")]
    public bool CanDeleteVerticalSpace(Direction direction) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

public void DeleteActiveItem()
    {
        IWhiteboardItem activeItem = ActiveItem;
        WorksheetCommand command = new RemoveActiveItemCommand(this);
        command.Execute();
        HandlePageWideSizableDeletion(new IWhiteboardItem[1] { activeItem });
    }

public void CreateTextRegionFromEquationControl(IEquationControl sender)
{
    string content = sender.CurrentNodeSExpression + " ";
    bool isRegionBorderVisible = WhiteboardDependencyProperties.GetIsRegionBorderVisible(sender as DependencyObject);
    XmlLanguage language = XmlLanguage.GetLanguage(System.Windows.Forms.InputLanguage.CurrentInputLanguage.Culture.Name);
    IRichTextBase textRegion = ControlCreator.CreateTextboxControl(GetCurrentTextFormatClone(GetCurrentTextFormat()), language, content, DataFormats.Text, caretPositionAtTheEnd: true, _textStylesManager.TextStyleChangedHandler, isRegionBorderVisible);
    WorksheetCommand worksheetCommand = null;
    if (ActiveItem is EquationControl)
    {
        worksheetCommand = new CreateTextRegionFromEquationControlCommand(this, textRegion, sender);
    }
    else if (ActiveItem is CollapsibleAreaControl collapsibleAreaControl && collapsibleAreaControl.ActiveItem is SolveBlockControl activeItem && activeItem.ActiveItem is EquationControl)
    {
        worksheetCommand = new CreateTextRegionFromWhiteboardControlCommand((IMathboardViewModel)activeItem.DataContext, textRegion, sender);
    }
    else if (ActiveItem is CollapsibleAreaControl collapsibleAreaControl2 && collapsibleAreaControl2.ActiveItem is EquationControl)
    {
        worksheetCommand = new CreateTextRegionFromWhiteboardControlCommand((IMathboardViewModel)collapsibleAreaControl2.DataContext, textRegion, sender);
    }
    else if (ActiveItem is SolveBlockControl solveBlockControl && solveBlockControl.ActiveItem is EquationControl)
    {
        worksheetCommand = new CreateTextRegionFromWhiteboardControlCommand((IMathboardViewModel)solveBlockControl.DataContext, textRegion, sender);
    }

    worksheetCommand?.Execute();
}

public double NonprintableSpaceButtonHeight
    {
        get
        {
            return _nonprintableSpaceButtonHeight;
        }
        private set
        {
            if (_nonprintableSpaceButtonHeight == value)
            {
                return;
            }
            _nonprintableSpaceButtonHeight = value;
            OnPropertyChanged("NonprintableSpaceButtonHeight");
        }
    }

public global::Quire.Core.TextFormat ContentTextFormat { get => _contentTextFormat; set => _contentTextFormat = value; }

public TextFormat HeaderTextFormat
    {
        get
        {
            return Header.TextFormat;
        }
        set
        {
            Header.TextFormat = value;
        }
    }

public TextFormat FooterTextFormat
    {
        get
        {
            return Footer.TextFormat;
        }
        set
        {
            Footer.TextFormat = value;
        }
    }

public TextFormat FirstPageHeaderTextFormat
    {
        get
        {
            return FirstPageHeader.TextFormat;
        }
        set
        {
            FirstPageHeader.TextFormat = value;
        }
    }

public TextFormat FirstPageFooterTextFormat
    {
        get
        {
            return FirstPageFooter.TextFormat;
        }
        set
        {
            FirstPageFooter.TextFormat = value;
        }
    }

public NumberFormat DisplayNumberFormat { get; set; }

public global::System.Collections.Generic.IDictionary<global::Quire.Controls.Core.IdLabels, global::Quire.Controls.Core.ExtendedFont> LabeledIdFormat { get => WorksheetContent.LabeledIdFormat; set => WorksheetContent.LabeledIdFormat = value; }

public MatrixFormat ResultMatrixFormat { get; set; }

private global::System.Windows.ResourceDictionary Resources;

private readonly global::System.Collections.Generic.IDictionary<global::Quire.Controls.Core.IWhiteboardItem, global::System.Collections.Generic.IList<global::Quire.Controls.Core.Whiteboard.WhiteboardItemSizeChangedEventHandler>> _itemSizeChangedHandlerMap = new Dictionary<IWhiteboardItem, IList<WhiteboardItemSizeChangedEventHandler>>();

public bool DisplayGrid
    {
        get
        {
            return _displayGrid;
        }
        set
        {
            if (_displayGrid == value)
            {
                return;
            }
            _displayGrid = value;
            OnPropertyChanged(nameof(DisplayGrid));
            FireChanged();
        }
    }

public bool DisplayHFGrid
    {
        get
        {
            return _displayHFGrid;
        }
        set
        {
            if (_displayHFGrid == value)
            {
                return;
            }
            _displayHFGrid = value;
            OnPropertyChanged(nameof(DisplayHFGrid));
            FireChanged();
        }
    }

public bool DisplayFrame
    {
        get
        {
            return _displayFrame;
        }
        set
        {
            if (_displayFrame == value)
            {
                return;
            }
            _displayFrame = value;
            OnPropertyChanged(nameof(DisplayFrame));
            FireChanged();
        }
    }

public bool DisplayHeaderFrame
    {
        get
        {
            return _displayHeaderFrame;
        }
        set
        {
            if (_displayHeaderFrame == value)
            {
                return;
            }
            _displayHeaderFrame = value;
            OnPropertyChanged(nameof(DisplayHeaderFrame));
            FireChanged();
        }
    }

public bool DisplayFooterFrame
    {
        get
        {
            return _displayFooterFrame;
        }
        set
        {
            if (_displayFooterFrame == value)
            {
                return;
            }
            _displayFooterFrame = value;
            OnPropertyChanged(nameof(DisplayFooterFrame));
            FireChanged();
        }
    }

public bool UseMajorGridLines
    {
        get
        {
            return _useMajorGrid;
        }
        set
        {
            if (_useMajorGrid == value)
            {
                return;
            }
            _useMajorGrid = value;
            OnPropertyChanged(nameof(UseMajorGridLines));
            FireChanged();
        }
    }

public bool UseHFMajorGridLines
    {
        get
        {
            return _useHFMajorGridLines;
        }
        set
        {
            if (_useHFMajorGridLines == value)
            {
                return;
            }
            _useHFMajorGridLines = value;
            OnPropertyChanged(nameof(UseHFMajorGridLines));
            FireChanged();
        }
    }

public global::System.Windows.Thickness NonprintableSpaceButtonPosition
    {
        get => _nonprintableSpaceButtonPosition;
        set
        {
            if (_nonprintableSpaceButtonPosition == value)
            {
                return;
            }
            _nonprintableSpaceButtonPosition = value;
            OnPropertyChanged("NonprintableSpaceButtonPosition");
        }
    }

public double WidthWithNonprintableSpace
    {
        get
        {
            return _widthWithNonprintableSpace;
        }
        private set
        {
            if (_widthWithNonprintableSpace == value)
            {
                return;
            }
            _widthWithNonprintableSpace = value;
            OnPropertyChanged("WidthWithNonprintableSpace");
        }
    }

public bool HasSelection
    {
        get
        {
            return _hasSelection;
        }
        set
        {
            if (_hasSelection == value)
            {
                return;
            }
            _hasSelection = value;
            OnPropertyChanged("HasSelection");
        }
    }

public bool IsInLimbo
    {
        get
        {
            return _isInLimbo;
        }
        set
        {
            if (_isInLimbo == value)
            {
                return;
            }
            _isInLimbo = value;
            OnPropertyChanged("IsInLimbo");
        }
    }

public bool HideFromCalculationButtonEnabled
    {
        get
        {
            return _hideFromCalculationButtonEnabled;
        }
        set
        {
            _hideFromCalculationButtonEnabled = value;
            OnPropertyChanged("HideFromCalculationButtonEnabled");
        }
    }

public IPageSnapshot GetPageSnapshot(int pageIndex)
    {
        return VisualHelper.CreatePageSnapshot(this, pageIndex);
    }

public PageIndexRange GetPagesContaining(IWhiteboardItem item)
    {
        return _pageManager.GetPagesContaining(item);
    }

public IList<IWhiteboardItem> GetWorksheetItemParts(IWhiteboardItem item)
    {
        return _pageManager.GetWorksheetItemParts(item);
    }

public bool HideFromCalculationButtonChecked
    {
        get
        {
            return _hideFromCalculationButtonChecked;
        }
        set
        {
            _hideFromCalculationButtonChecked = value;
            OnPropertyChanged("HideFromCalculationButtonChecked");
        }
    }

public WorksheetDragger WorksheetDragHandler
    {
        get
        {
            return _worksheetDragHandler;
        }
        set
        {
            _worksheetDragHandler = value;
            OnPropertyChanged("WorksheetDragHandler");
        }
    }

public bool IsAutoCalcChecked => IsAutoCalcOn;

public bool IsCalculationsEnabled
    {
        get
        {
            return _model.IsCalculationsEnabled;
        }
        set
        {
            if (_model.IsCalculationsEnabled != value)
            {
                _model.IsCalculationsEnabled = value;
                OnPropertyChanged(nameof(IsCalculationsEnabled));
            }
        }
    }

public bool IsAutoCalcOn
    {
        get
        {
            return _model.IsAutoCalcOn;
        }
        set
        {
            if (_model.IsAutoCalcOn != value)
            {
                _model.IsAutoCalcOn = value;
                OnPropertyChanged(nameof(IsAutoCalcOn));
                OnPropertyChanged("IsAutoCalcChecked");
            }
        }
    }

public bool IsCalculating => _model.IsCalculating;

    public global::Quire.Calculation.Core.ICalculatable GetLastVisibleCalculatable()
        {
            for (int pageIndex = VisiblePages.Count - 1; pageIndex >= 0; pageIndex--)
            {
                IWorksheetPage worksheetPage = VisiblePages[pageIndex];
                IWorksheetControl worksheetControl = VisualHelper.FindWorksheetControlAncestor(worksheetPage);
                List<IWhiteboardItem> source = ItemManager.SortItemsByLocation(worksheetPage.WhiteboardItems.Where((IWhiteboardItem item) => !(item is IWhiteboardItemZombie)), descending: false).ToList();
                for (int itemIndex = source.Count() - 1; itemIndex >= 0; itemIndex--)
                {
                    IWhiteboardItem whiteboardItem = source.ElementAt(itemIndex);
                    if (whiteboardItem != null && VisualHelper.IsItemInView(whiteboardItem, worksheetControl))
                    {
                        ICalculatable calculatableFromVisibleWhiteBoardItem = GetCalculatableFromVisibleWhiteBoardItem(whiteboardItem, worksheetControl);
                        if (calculatableFromVisibleWhiteBoardItem != null && !IsCalculableHiddenFromCalculationContext(calculatableFromVisibleWhiteBoardItem))
                        {
                            return calculatableFromVisibleWhiteBoardItem;
                        }
                    }
                }
            }
            return null;
        }

public ICalculatable GetCalculatableFromVisibleWhiteBoardItem(IWhiteboardItem item, IWorksheetControl wc)
    {
        if (item is ICalculatable result)
        {
            return result;
        }
        if (item is ICalculatableContainer calculatableContainer && !(calculatableContainer is ICalculatableAggregate))
        {
            if (calculatableContainer is IPlotControl || calculatableContainer is IPlotControl<XyzEquation>)
            {
                ICalculatable calculatable = calculatableContainer.CalculatableChildren.LastOrDefault();
                if (calculatable != null)
                {
                    return calculatable;
                }
            }
            if (calculatableContainer is ICollapsibleAreaControl collapsibleAreaControl)
            {
                if (collapsibleAreaControl.IsCollapsed)
                {
                    return calculatableContainer.CalculatableChildren.LastOrDefault();
                }
                for (int index = collapsibleAreaControl.WhiteboardItems.Count - 1; index >= 0; index--)
                {
                    if (VisualHelper.IsItemInView(collapsibleAreaControl.WhiteboardItems[index], wc))
                    {
                        ICalculatable calculatableFromVisibleWhiteBoardItem = GetCalculatableFromVisibleWhiteBoardItem(collapsibleAreaControl.WhiteboardItems[index], wc);
                        if (calculatableFromVisibleWhiteBoardItem != null && !IsCalculableHiddenFromCalculationContext(calculatableFromVisibleWhiteBoardItem))
                        {
                            return calculatableFromVisibleWhiteBoardItem;
                        }
                    }
                }
            }
        }
        if (item is IRichTextWithEmbeddedItem richTextWithEmbeddedItem && richTextWithEmbeddedItem.EmbeddedObjects.Any())
        {
            foreach (object embeddedItem in richTextWithEmbeddedItem.EmbeddedObjects.Reverse())
            {
                if (embeddedItem is ICalculatable embeddedCalculatable && VisualHelper.IsItemInView(item, wc))
                {
                    return embeddedCalculatable;
                }
            }
        }
        return null;
    }

public bool IsCalculableHiddenFromCalculationContext(ICalculatable calc)
    {
        if (calc is ICalculationHideableChild calculationHideableChild)
        {
            return calculationHideableChild.HideFromCalculationContext;
        }
        return false;
    }

private bool _preRecalculateAll;

public bool PreRecalculateAll
    {
        get
        {
            return _preRecalculateAll;
        }
        set
        {
            _preRecalculateAll = value;
            OnPropertyChanged("PreRecalculateAll");
        }
    }

public StaticMathFormat ContentMathFormat
    {
        get
        {
            return WorksheetContent.MathFormat;
        }
        set
        {
            WorksheetContent.MathFormat = value;
        }
    }

public event global::System.Action CurrentElementChanged = () => { };

private string _textCache = string.Empty;

public global::Quire.Controls.Worksheet.IWorksheetPageManager PageManager => _pageManager;

public bool OleObjectAutoResize
    {
        get
        {
            return _oleObjectAutoResize;
        }
        set
        {
            if (_oleObjectAutoResize == value)
            {
                return;
            }
            _oleObjectAutoResize = value;
            OnPropertyChanged(nameof(OleObjectAutoResize));
            FireChanged();
        }
    }

public string DisplayFilePath
    {
        get
        {
            return _displayFilePath;
        }
        set
        {
            if (_displayFilePath == value)
            {
                return;
            }
            _displayFilePath = value;
            OnPropertyChanged(nameof(DisplayFilePath));
        }
    }

public bool IsSolveBlockLabelVisible
    {
        get
        {
            return _isSolveBlockLabelVisible;
        }
        set
        {
            if (_isSolveBlockLabelVisible == value)
            {
                return;
            }
            _isSolveBlockLabelVisible = value;
            OnPropertyChanged(nameof(IsSolveBlockLabelVisible));
            FireChanged();
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Three measured shapes (this round). Natural source: first difference at #40 (source local slot 2 against Mathcad slot 1; lambda ldftn b__0 against Mathcad b__2 at #24). Source declared above the if: first difference at #86 (Quire brtrue.s 2 over ret against Mathcad brfalse.s 28). Positive if in place of the early return: first difference at #86 (brfalse.s 30 against 28, Quire body two bytes longer).")]
    public void AddItemAtLocation(global::Quire.Controls.Core.IWhiteboardItem item, global::System.Windows.Point location) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

public IEquationControl CreateNewEquation(string sExpression)
    {
        IEquationControl equationControl = ControlCreator.CreateEquationControl(sExpression);
        equationControl.ChangeToTextBox += CreateTextRegionFromEquationControl;
        AddItemAtInsertionPointAndActivate(equationControl, "Add EquationControl");
        return equationControl;
    }

private IEquationControl CreateNewEquation(ICommand command, object parameter)
    {
        IEquationControl equationControl = ControlCreator.CreateEquationControl();
        if (command is EquationInsertCommand { Name: "InsertValue" })
        {
            equationControl.ChangeToTextBox += CreateTextRegionFromEquationControl;
        }
        if (!VisualHelper.ExecuteCommandOnItem(equationControl, command, parameter))
        {
            return null;
        }
        AddItemAtInsertionPointAndActivate(equationControl, "Add EquationControl and execute command");
        if (equationControl.IsCommitted)
        {
            equationControl.Commit();
        }
        return equationControl;
    }

private void CreateNewEquationWithInputControl(ICommand command, InputControlTypes? parameter)
    {
        CreateNewEquation(command, parameter).InputControlOnEquationActivated(parameter);
    }

public IImageControl CreateImageControl()
    {
        IImageControl imageControl = ControlCreator.CreateImageControl();
        if (imageControl != null)
        {
            AddItemAtInsertionPointAndActivate(imageControl, "Add Image");
        }
        return imageControl;
    }

public IImageControl CreateImageControl(string fileName)
    {
        IImageControl imageControl = new ImageControl();
        imageControl.OriginalImageUri = new Uri(fileName);
        if (imageControl.OriginalImageUri != null)
        {
            AddItemAtInsertionPointAndActivate(imageControl, "Add Image");
            return imageControl;
        }
        return null;
    }

private TextFormat GetCurrentTextFormat()
    {
        TextFormat result = ContentTextFormat;
        if (ActiveSection == FirstPageHeader)
        {
            result = FirstPageHeaderTextFormat;
        }
        else if (ActiveSection == FirstPageFooter)
        {
            result = FirstPageFooterTextFormat;
        }
        else if (IsHeaderActive)
        {
            result = HeaderTextFormat;
        }
        else if (IsFooterActive)
        {
            result = FooterTextFormat;
        }
        return result;
    }

public TextFormat GetCurrentTextFormatClone(TextFormat inputTextFormat)
    {
        TextFormat textFormat = inputTextFormat.Clone();
        if (textFormat.StyleKey == "areaLayoutStyle" || textFormat.StyleKey == "headerLayoutStyle" || textFormat.StyleKey == "footerLayoutStyle")
        {
            textFormat.StyleKey = "Normal";
        }
        return textFormat;
    }

public IRichTextBase CreateTextboxControl(string text = default)
    {
        IRichTextBase textbox = ControlCreator.CreateTextboxControl(GetCurrentTextFormatClone(GetCurrentTextFormat()), CurrentProofingLanguage, text, DataFormats.Text, false, _textStylesManager.TextStyleChangedHandler, false);
        AddItemAtInsertionPointAndActivate(textbox, "Add Textbox");
        return textbox;
    }

public IFileNameControl CreateFileNameControl()
    {
        IFileNameControl fileNameControl = ControlCreator.CreateFileNameControl(GetCurrentTextFormat());
        AddItemAtInsertionPointAndActivate(fileNameControl, "Add FileName Region");
        return fileNameControl;
    }

public IFilePathControl CreateFilePathControl()
    {
        IFilePathControl filePathControl = ControlCreator.CreateFilePathControl(GetCurrentTextFormat());
        AddItemAtInsertionPointAndActivate(filePathControl, "Add FilePath Region");
        return filePathControl;
    }

public IPageNumberControl CreatePageNumberControl(string template)
    {
        IPageNumberControl pageNumberControl = ActiveItem as IPageNumberControl;
        if (pageNumberControl == null)
        {
            IEnumerable<IPageNumberControl> source = SelectedItems.OfType<IPageNumberControl>();
            if (source.Count() > 0)
            {
                pageNumberControl = source.First();
            }
        }
        if (pageNumberControl != null)
        {
            pageNumberControl.TemplateFormat = template;
            return pageNumberControl;
        }
        pageNumberControl = ControlCreator.CreatePageNumberControl(template, GetCurrentTextFormat());
        AddItemAtInsertionPointAndActivate(pageNumberControl, "Add PageNumber Region");
        return pageNumberControl;
    }

public ISavedDateControl CreateSavedDateControl(string template)
    {
        ISavedDateControl savedDateControl = ActiveItem as ISavedDateControl;
        if (savedDateControl == null)
        {
            IEnumerable<ISavedDateControl> source = SelectedItems.OfType<ISavedDateControl>();
            if (source.Count() > 0)
            {
                savedDateControl = source.First();
            }
        }
        if (savedDateControl != null)
        {
            savedDateControl.TemplateFormat = template;
            return savedDateControl;
        }
        savedDateControl = ControlCreator.CreateSavedDateControl(template, GetCurrentTextFormat());
        AddItemAtInsertionPointAndActivate(savedDateControl, "Add Saved Date Region");
        return savedDateControl;
    }

private void RemoveRegionOfType<T>()
    {
        ActiveSection.WhiteboardItems.OfType<T>().ToList().Each(item =>
        {
            ActiveSection.RemoveItem(item as IWhiteboardItem);
        });
    }

public IPlotControl CreateXYPlotControl(string xSExpression, string ySExpression)
    {
        IPlotControl plotControl = ControlCreator.CreateXYPlotControl(GetCurrentTextFormatClone(GetCurrentTextFormat()));
        if (plotControl is PlotControlBase plotControlBase)
        {
            plotControlBase.TextStyleChangedHandler = _textStylesManager.TextStyleChangedHandler;
        }
        using (new CommandScope(new CompoundCommand()))
        {
            InitializePlotControl(plotControl, xSExpression, ySExpression);
        }
        AddItemAtInsertionPointAndActivate(plotControl, "Add XYPlot");
        return plotControl;
    }

public IPlotControl CreateXYPlotControl()
    {
        return CreateXYPlotControl(string.Empty, string.Empty);
    }

public IPlotControl CreatePolarPlotControl(string xSExpression, string ySExpression)
    {
        IPlotControl plotControl = ControlCreator.CreatePolarPlotControl(GetCurrentTextFormatClone(GetCurrentTextFormat()));
        if (plotControl is PlotControlBase plotControlBase)
        {
            plotControlBase.TextStyleChangedHandler = _textStylesManager.TextStyleChangedHandler;
        }
        using (new CommandScope(new CompoundCommand()))
        {
            InitializePlotControl(plotControl, xSExpression, ySExpression);
        }
        AddItemAtInsertionPointAndActivate(plotControl, "Add PolarPlot");
        return plotControl;
    }

public IPlotControl CreatePolarPlotControl()
    {
        return CreatePolarPlotControl(string.Empty, string.Empty);
    }

public IPlotControl<XyzEquation> CreateContourPlotControl()
    {
        return CreateContourPlotControl(null, null, null);
    }

public IPlotControl<XyzEquation> Create3DPlotControl()
    {
        return Create3DPlotControl(null, null, null);
    }

public IPlotControl<XyzEquation> CreateContourPlotControl(string xSExpression, string ySExpression, string zSExpression)
    {
        IPlotControl<XyzEquation> plotControl = ControlCreator.CreateContourPlotControl();
        InitializeXYZPlotControl(plotControl, xSExpression, ySExpression, zSExpression);
        AddItemAtInsertionPointAndActivate(plotControl, "Add ContourPlot.");
        return plotControl;
    }

public IPlotControl<XyzEquation> Create3DPlotControl(string xSExpression, string ySExpression, string zSExpression)
    {
        IPlotControl<XyzEquation> plotControl;
        using (new CommandScope(new CompoundCommand()))
        {
            plotControl = ControlCreator.Create3DPlotControl();
            InitializeXYZPlotControl(plotControl, xSExpression, ySExpression, zSExpression);
        }
        AddItemAtInsertionPointAndActivate(plotControl, "Add 3D plot.");
        return plotControl;
    }

public ISpecTableControl CreateSpecTableControl(object dimensions)
    {
        return CreateSpecTableControl((dimensions as TableCoordinate?) ?? (TypeDescriptor.GetConverter(typeof(TableCoordinate)).ConvertFrom(dimensions) as TableCoordinate?));
    }

public ISpecTableControl CreateSpecTableControl(TableCoordinate? dimensions)
    {
        ISpecTableControl specTableControl;
        using (new CommandScope("CreateSpecTableControl"))
        {
            specTableControl = ControlCreator.CreateSpecTableControl(dimensions);
            AddItemAtInsertionPointAndActivate(specTableControl, "Add SpecTable");
        }
        return specTableControl;
    }

public IAggregateMathboardControl CreateSolveBlockControl()
    {
        IAggregateMathboardControl aggregateMathboardControl = ControlCreator.CreateSolveBlockControl(_worksheetGrid.GridCellSize);
        AddItemAtInsertionPointAndActivate(aggregateMathboardControl, "Add SolveBlock");
        return aggregateMathboardControl;
    }

public IAggregateMathboardControl CreateExcelComponentControl()
    {
        try
        {
            IAggregateMathboardControl control = ControlCreator.CreateExcelComponentControl(_worksheetGrid.GridCellSize);
            AddItemAtInsertionPointAndActivate(control, "Add ExcelComponent");
            control.Commit();
            return control;
        }
        catch (ApplicationException ex)
        {
            VisualHelper.DisplayWarningMessage(ex.Message);
            return null;
        }
    }

public IOleObjectControl CreateOleObjectControl(OleObjectControlCreationMethod creationMethod)
    {
        if (creationMethod == null)
        {
            creationMethod = new OleObjectControl.CreationMethodWithDialog(Application.Current.MainWindow);
        }

        try
        {
            IOleObjectControl oleObjectControl = ControlCreator.CreateOleObjectControl(new OleObjectControlCreationOptions(creationMethod, OleObjectAutoResize), DisplayFilePath);
            if (oleObjectControl != null)
            {
                AddItemAtInsertionPointAndActivate(oleObjectControl, "Insert Object");
            }

            return oleObjectControl;
        }
        catch (ApplicationException ex)
        {
            VisualHelper.DisplayWarningMessage(ex.Message);
            return null;
        }
    }

public IAggregateMathboardControl CreateChartComponentControl()
    {
        try
        {
            IAggregateMathboardControl control = ControlCreator.CreateChartComponentControl(_worksheetGrid.GridCellSize);
            AddItemAtInsertionPointAndActivate(control, "Add ChartComponent");
            control.Commit();
            return control;
        }
        catch (ApplicationException ex)
        {
            VisualHelper.DisplayWarningMessage(ex.Message);
            return null;
        }
    }

private ICollapsibleAreaControl CreateCollapsibleAreaControl()
    {
        ICollapsibleAreaControl collapsibleAreaControl = ControlCreator.CreateCollapsibleAreaControl(_worksheetGrid.GridCellSize);
        double majorGridLines = PageLayout.MajorGridLines;
        ItemManager.SetHeight(collapsibleAreaControl, majorGridLines);
        AddItemAtInsertionPointAndActivate(collapsibleAreaControl, "Add CollapsibleArea");
        return collapsibleAreaControl;
    }

private bool CanCreateExcelComponent()
    {
        if (CanCreateControlOfType<IExcelComponentControl>())
        {
            return OleUtils.CanCreateExcelContainer();
        }
        return false;
    }

private bool CanCreateOleObjectControl()
    {
        return CanCreateControlOfType<IOleObjectControl>();
    }

private bool CanCreateChartComponent()
    {
        return CanCreateControlOfType<IChartComponentControl>();
    }

public IParagraphControl CreateTextBlockControl(string text = default)
    {
        IParagraphControl textBlock = ControlCreator.CreateTextBlockControl(GetCurrentTextFormatClone(ContentTextFormat), CurrentProofingLanguage, text, DataFormats.Text, _textStylesManager.TextStyleChangedHandler);
        AddItemAtInsertionPointAndActivate(textBlock, "Add TextBlock");
        return textBlock;
    }

public IIncludeWorksheetControl CreateIncludeControl(string filePath)
    {
        IIncludeWorksheetControl includeControl;
        using (new CommandScope("CreateIncludeControl"))
        {
            includeControl = ControlCreator.CreateIncludeControl();
            AddItemAtInsertionPointAndActivate(includeControl, "Add IncludeControl");
            includeControl.IncludedFilePath = filePath;
        }

        return includeControl;
    }

public IIncludeWorksheetControl CreateIncludeControl()
    {
        return CreateIncludeControl("");
    }

public ISpecTableControl CreateSpecTableControl()
    {
        return CreateSpecTableControl(null);
    }

public IWorksheetPageBreak CreatePageBreakControl()
    {
        return ControlCreator.CreatePageBreakControl();
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Three measured shapes (this round). Query-expression source: calls differ at #17 (Max lambda ldftn b__3 against Mathcad b__2) and first difference at #55 (bne.un.s 22 against 20). Method-chain source: same. Expression-bodied Max/Min lambdas: same.")]
    private bool CanMoveInDirection(Direction direction) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void DirectionalMoveHandler(Direction direction)
    {
        Vector offset = default;
        switch (direction)
        {
            case Direction.Up:
                offset = new Vector(0.0, -_worksheetGrid.GridCellSize.Height);
                break;
            case Direction.Down:
                offset = new Vector(0.0, _worksheetGrid.GridCellSize.Height);
                break;
            case Direction.Right:
                offset = new Vector(_worksheetGrid.GridCellSize.Width, 0.0);
                break;
            case Direction.Left:
                offset = new Vector(-_worksheetGrid.GridCellSize.Width, 0.0);
                break;
        }
        DirectionalMoveHandler(direction, offset);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Three measured shapes for the Direction, Vector overload (this round). Pattern test on IsCollapsed: calls differ at #22 (Mathcad allocates DisplayClass358_1 at the foreach body start), first difference at #64. Capture local moved above the test: calls differ at #23, first difference at #69. As-cast test: same as the previous shape.")]
    private void DirectionalMoveHandler(Direction direction, Vector offset) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

public bool HandleTextInput(string text)
    {
        if (WpfUtils.ShouldSuspendInputMethod())
        {
            _textCache += text;
            ItemManager.BlockUntilInput();
            if (string.IsNullOrEmpty(_textCache))
            {
                return true;
            }
            text = _textCache;
            _textCache = string.Empty;
        }
        if (string.IsNullOrEmpty(text))
        {
            return false;
        }
        if (!CanCreateControlOfType<IEquationControl>())
        {
            return false;
        }
        IEquationControl equationControl;
        using (new CommandScope("Create Equation Control Via Keypress"))
        {
            equationControl = ControlCreator.CreateEquationControlWithTextInput(text);
            if (equationControl != null)
            {
                equationControl = CreateNewEquation(null);
                ItemManager.BlockUntilLoaded();
                equationControl.Keypress(text[0].ToString());
            }
        }
        if (equationControl != null && text.Length > 1)
        {
            equationControl.Keypress(text.Substring(1));
        }
        return equationControl != null;
    }

private bool _headerFooterZombiesReady;
public bool HandleKeyDown(System.Windows.Input.KeyEventArgs args)
    {
        if (!CanCreateControlOfType<IEquationControl>())
        {
            return false;
        }
        if (ActiveDescendant is IRichTextWithEmbeddedItem)
        {
            return false;
        }
        IEquationControl equationControl = null;
        SymbolDescriptor symbolDescriptor = SearchSymbolDescriptorsForKeygesture(args, VisualOperatorDescriptorTable.Default.Values.OfType<SymbolDescriptor>()) ?? SearchSymbolDescriptorsForKeygesture(args, VisualConstantDescriptorTable.Default.Values.OfType<SymbolDescriptor>());
        if (symbolDescriptor != null && FunctionalityServiceWrapper.Instance.IsFunctionalityEnabled(symbolDescriptor.FunctionalityKey))
        {
            if (symbolDescriptor is VisualOperatorDescriptor visualOperatorDescriptor && !CanInsertOperator(visualOperatorDescriptor.CanonicalName))
            {
                return false;
            }
            equationControl = CreateNewEquation(symbolDescriptor.Command, symbolDescriptor.CommandParameter);
        }
        return equationControl != null;
    }

private static global::Quire.Controls.SymbolDescriptor SearchSymbolDescriptorsForKeygesture(global::System.Windows.Input.KeyEventArgs e, global::System.Collections.Generic.IEnumerable<global::Quire.Controls.SymbolDescriptor> symbols)
    {
        return symbols.FirstOrDefault((SymbolDescriptor descriptor) => descriptor.Keybinding != null && descriptor.Keybinding.Matches(e));
    }

public void HandleDelete()
    {
        if (DeleteSelectedItems())
        {
            return;
        }
        if (!CanDeleteVerticalSpace(Direction.Down))
        {
            return;
        }
        WorksheetCommand command = new RemoveSpaceCommand(this, 1, Direction.Down);
        command.Execute();
    }

public void HandleBackspace()
    {
        if (DeleteSelectedItems())
        {
            return;
        }
        if (!CanDeleteVerticalSpace(Direction.Up))
        {
            return;
        }
        WorksheetCommand command = new RemoveSpaceCommand(this, 1, Direction.Up);
        command.Execute();
    }

public void HandleEnter()
    {
        if (ActiveOrSelectedItems.Count() == 0)
        {
            WorksheetCommand command = new InsertSpaceCommand(this, 1, pushInsertionPoint: true);
            command.Execute();
            return;
        }
        IWhiteboardItem firstItem;
        double left;
        double bottom;
        firstItem = ActiveOrSelectedItems.First();
        left = GetWorksheetSectionItemLocation(firstItem).X;
        bottom = ItemManager.GetRenderSize(firstItem).Height + GetWorksheetSectionItemLocation(firstItem).Y + firstItem.VerticalAlignmentOffset;
        foreach (IWhiteboardItem selectedItem in ActiveOrSelectedItems)
        {
            Point selectedItemLocation = GetWorksheetSectionItemLocation(selectedItem);
            left = Math.Min(left, selectedItemLocation.X);
            bottom = Math.Max(bottom, selectedItemLocation.Y + ItemManager.GetRenderSize(selectedItem).Height + selectedItem.VerticalAlignmentOffset);
        }
        InsertionPoint = new Point(left, bottom + PageLayout.GridCellSize.Height);
    }

public void HandleTab(FocusNavigationDirection direction)
    {
        IWhiteboardItem whiteboardItem = FindNextItemForTabNavigation(direction);
        if (whiteboardItem == null)
        {
            return;
        }
        ItemManager.TabInto(whiteboardItem, direction);
    }

public void HandleControlEnter()
    {
        if (ActiveOrSelectedItems.Count() == 0)
        {
            InsertPageBreak();
        }
        else if (ActiveItem != null)
        {
            ToggleItemSelection(ActiveItem, includeActiveItem: true);
        }
        else
        {
            ToggleItemSelection(SelectedItems.Last(), includeActiveItem: true);
        }
    }

public void HandleSelectAll()
    {
        ActiveSection.SelectAllItems();
    }

public void HandleGoToPage(object pageNumber)
    {
        int pageNum = 1;
        if (int.TryParse(pageNumber.ToString(), out pageNum) && pageNum > 0 && pageNum <= PageManager.Pages.Count)
        {
            PageManager.GoToPage(PageManager.Pages[pageNum - 1]);
        }
    }

public void ToggleItemSelection(IWhiteboardItem item, bool includeActiveItem)
    {
        ActiveSection.ToggleItemSelection(item, includeActiveItem);
    }

public void SelectContiguous(IWhiteboardItem item)
    {
        ActiveSection.SelectContiguous(item);
    }

public void SelectItem(IWhiteboardItem item)
    {
        ActiveSection.SelectItem(item);
    }

public void SelectItems(IEnumerable<IWhiteboardItem> items)
    {
        ActiveSection.SelectItems(items);
    }

public void ClearSelection()
    {
        ActiveSection.ClearSelection();
    }

public void SetWorksheetSectionItemLocation(IWhiteboardItem item, Point worksheetLocation)
    {
        ActiveSection.SetItemLocation(item, worksheetLocation);
    }

public Point GetWorksheetSectionItemLocation(IWhiteboardItem item)
    {
        return ActiveSection.GetItemLocation(item);
    }

public DragMode CurrentDragMode { get; set; }

public global::Quire.Controls.Worksheet.IWorksheetSection ActiveSection
    {
        get => _activeSection;
        private set
        {
            if (_activeSection == value)
            {
                return;
            }

            if (_activeSection != null)
            {
                if (_activeSection == WorksheetContent && ActivePage != null)
                {
                    ActivePage.Activate(isActive: false);
                }
                else
                {
                    _activeSection.ActivateWhiteboard(isActive: false);
                }
            }

            _activeSection = value;
            IsContentActive = _activeSection == WorksheetContent;
            _activeSection.ActivateWhiteboard(isActive: true);
            UpdateIsRegionBorderShownState();
            UpdateCalculationButtonStatus();
            OnPropertyChanged("ActiveSection");
        }
    }

protected override void OnPropertyChanged(string propertyName)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName == "ActiveSection")
        {
            OnPropertyChanged("ActiveItem");
            OnPropertyChanged("SelectedItems");
            OnPropertyChanged("IsHeaderActive");
            OnPropertyChanged("IsFooterActive");
            return;
        }

        if (propertyName == "ActiveItem")
        {
            OnPropertyChanged("ActiveDescendant");
            OnPropertyChanged("SelectedDescendants");
            return;
        }

        if (propertyName == "SelectedItems")
        {
            OnPropertyChanged("SelectedDescendants");
            return;
        }

        if (propertyName == "ActiveDescendant")
        {
            UpdateIsInLimboProperty();
            CurrentElementChanged();
            return;
        }

        if (propertyName == "SelectedDescendants")
        {
            UpdateHasSelectionProperty();
            CurrentElementChanged();
        }
    }

public int CurrentPageNumber
    {
        get
        {
            return _currentPageNumber;
        }
        private set
        {
            if (_currentPageNumber == value)
            {
                return;
            }
            _currentPageNumber = value;
            UpdateHeaderFooterTops();
            OnPropertyChanged(nameof(CurrentPageNumber));
        }
    }

public bool EnableEditCurrentPageNumber
    {
        get
        {
            return _enableEditCurrentPageNumber;
        }
        set
        {
            _enableEditCurrentPageNumber = value;
            OnPropertyChanged("EnableEditCurrentPageNumber");
        }
    }

public bool HandlePreviewMouseDown(object originalSource, Point position, bool mouseDoubleClicked, bool rightButton)
    {
        bool handled;
        _worksheetMouseDownHandler.HandlePreviewMouseDown(originalSource, position, mouseDoubleClicked, rightButton, out handled);
        return handled;
    }

public bool HandleMouseDown(object originalSource, bool alreadyHandled)
    {
        return _worksheetMouseDownHandler.HandleMouseDown(originalSource, alreadyHandled);
    }

public void HandleBlockedPreviewMouseButton(object originalSource)
    {
        _worksheetMouseDownHandler.HandleBlockedPreviewMouseButton(originalSource);
    }

public bool HandlePreviewMouseUp(object originalSource)
    {
        return _worksheetMouseDownHandler.HandlePreviewMouseUp(originalSource);
    }

public bool HandleMouseUp(object originalSource, Point position, bool rightButton)
    {
        return _worksheetMouseDownHandler.HandleMouseUp(originalSource, rightButton);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Three measured shapes (this round). Natural switch: calls differ at #20 (Mathcad calls get_ItemManager where Roslyn creates DisplayClass396_2) and first difference at #29 (switch temporary in slot 3 against Roslyn slot 2). Case braces removed: first difference at #29. Drag mode copied to a local: field accesses differ at #6, first difference at #23.")]
    public void OnRequestMoveAndResize(global::Quire.Controls.Worksheet.IWorksheetControl worksheetControl, global::Quire.Controls.Core.ResizeEventMouseArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

public void HandleCaretLeavesTextArea(IWorksheetControl worksheetControl, CommonRoutedEvents.CaretLeavesTextRegionEventArgs args)
    {
        Direction direction = Direction.Down;
        switch (args.LeavingDirection)
        {
            case CommonRoutedEvents.CaretLeavesTextRegionEventArgs.TextAreaLeavingDirection.Down:
                direction = Direction.Down;
                break;
            case CommonRoutedEvents.CaretLeavesTextRegionEventArgs.TextAreaLeavingDirection.Up:
                direction = Direction.Up;
                break;
            case CommonRoutedEvents.CaretLeavesTextRegionEventArgs.TextAreaLeavingDirection.Left:
                direction = Direction.Left;
                break;
            case CommonRoutedEvents.CaretLeavesTextRegionEventArgs.TextAreaLeavingDirection.Right:
                direction = Direction.Right;
                break;
        }
        DirectionalMoveHandler(direction);
    }

public bool GetItemIgnoreForHorizontalMovementAndWidth(IWhiteboardItem item)
    {
        return ItemManager.GetIgnoreForHorizontalMovementAndWidth(item);
    }

public void ActivateHeader()
    {
        WorksheetPageLayoutMode = PageLayoutMode.PageMode;
        IHeaderFooterControl headerControl = IsFirstPageHeaderFooterDifferent && ActivePage?.PageNumber == 1 ? FirstPageHeader : Header;
        ActivateSection(headerControl, ActivePage, null);
        headerControl.RestoreVisualState();
    }

public void ActivateFooter()
    {
        WorksheetPageLayoutMode = PageLayoutMode.PageMode;
        IHeaderFooterControl footerControl = IsFirstPageHeaderFooterDifferent && ActivePage?.PageNumber == 1 ? FirstPageFooter : Footer;
        ActivateSection(footerControl, ActivePage, null);
        footerControl.RestoreVisualState();
    }

public void ActivateContent()
    {
        MakeContentActive();
        WorksheetContent.RestoreVisualState();
    }

public void ActivateHeader(Point pt)
    {
        IHeaderFooterControl headerControl = IsFirstPageHeaderFooterDifferent && ActivePage?.PageNumber == 1 ? FirstPageHeader : Header;
        ActivateSection(headerControl, ActivePage, pt);
        headerControl.RestoreVisualState();
    }

public void ActivateFooter(Point pt)
    {
        IHeaderFooterControl footerControl = IsFirstPageHeaderFooterDifferent && ActivePage?.PageNumber == 1 ? FirstPageFooter : Footer;
        ActivateSection(footerControl, ActivePage, pt);
        footerControl.RestoreVisualState();
    }

public void ActivateContent(Point insertionPoint)
    {
        MakeContentActive();
        WorksheetContent.InsertionPoint = insertionPoint;
        SetInsertionPointOnAppropriatePage(WorksheetContent.InsertionPoint);
    }

public void InsertPageBreak()
    {
        InsertPageBreak(InsertionPoint);
    }

public void ExpandToIncludePoint(global::System.Windows.Point pointToInclude)
    {
        global::System.Windows.Point point = VisualHelper.TranslateWorksheetItemsCanvasPointToWorksheet(pointToInclude, this, global::Quire.Direction.Down);
        global::System.Windows.Rect gridArea = _worksheetGrid.GridArea;
        if (gridArea.Contains(point))
        {
            return;
        }
        if (point.Y > 0.0)
        {
            int pageIndex = GetPageIndex(point.Y);
            Pages.Count.UpTo(pageIndex, (int num) =>
            {
                _pageManager.AppendNewPage();
            });
        }
        WorksheetContent.SetWidthWithNonprintableSpace(point.X);
        ItemManager.BlockUntilLoaded();
    }

public void PopulateZombies()
    {
        foreach (IWorksheetPage page in Pages)
        {
            DebugTools.AssertNotNull(page.HeaderZombie, null);
            DebugTools.AssertNotNull(page.FooterZombie, null);
        }
    }

public void ScrollToActiveArea()
    {
        if (ActiveSection.IsCrosshairVisible)
        {
            IWorksheetPageSection pageSection;
            IWhiteboardControl section;
            if (ActiveSection is IWorksheetPageSection)
            {
                pageSection = ActiveSection as IWorksheetPageSection;
                section = ActiveSection;
            }
            else
            {
                DebugTools.DevAssert(IsContentActive);
                pageSection = ActivePage.PageBody;
                section = ActivePage.PageBody;
            }

            VisualHelper.BringIntoView(pageSection, section.GetInsertionPointRect());
        }
        else
        {
            VisualHelper.BringIntoView(ActiveOrSelectedItems.First());
        }
    }

public void MoveItem(IWhiteboardItem item, Point point)
    {
        Point worksheetSectionItemLocation = GetWorksheetSectionItemLocation(item);
        Vector offset = point - worksheetSectionItemLocation;
        MoveItemsBy(new[] { item }, offset);
    }

public void MoveItemsBy(IEnumerable<IWhiteboardItem> items, Vector offset)
    {
        if (IsContentActive)
        {
            // Release IL calls Execute through a local (callvirt); a new(...).Execute() call compiles to call.
            MoveItemsCommand command = new MoveItemsCommand(this, offset, items, bringItemsIntoView: true);
            command.Execute();
        }
        else
        {
            ActiveSection.MoveItemsBy(items, offset);
        }
    }

public bool CanInsertSpace()
    {
        if (!IsContentActive)
        {
            return false;
        }
        return ActiveOrSelectedItems.Count() == 0;
    }

public bool CanGotopage(object pageNumber)
    {
        int pageNum = 1;
        if (int.TryParse(pageNumber.ToString(), out pageNum) && pageNum > 0 && pageNum <= PageManager.Pages.Count)
        {
            return true;
        }

        return false;
    }

public void InsertSpace(int? numberOfLines)
    {
        int numberOfLines2 = numberOfLines ?? 1;
        // Release IL calls Execute through a local (callvirt); a new(...).Execute() call compiles to call.
        InsertSpaceCommand command = new InsertSpaceCommand(this, numberOfLines2, pushInsertionPoint: false);
        command.Execute();
    }

public bool CanRemoveSpace(Direction direction)
    {
        return CanDeleteVerticalSpace(direction);
    }

public void RemoveSpace(int? numberOfLines, Direction direction)
    {
        int numberOfLines2 = numberOfLines ?? WhiteboardControl.DeleteEmptySpaceDefaultLinesCount;
        // Release IL calls Execute through a local (callvirt); a new(...).Execute() call compiles to call.
        RemoveSpaceCommand command = new RemoveSpaceCommand(this, numberOfLines2, direction);
        command.Execute();
    }

public void ToggleShowGrid()
    {
        if (IsContentActive)
        {
            DisplayGrid = !DisplayGrid;
        }
        else if (IsHeaderActive || IsFooterActive)
        {
            DisplayHFGrid = !DisplayHFGrid;
        }
        else
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
        }
    }

public void ToggleIsSolveBlockLabelVisible()
    {
        Action toggleIsSolveBlockLabelVisible = () => IsSolveBlockLabelVisible = !IsSolveBlockLabelVisible;
        DelegateFunction0<bool> doMethod = () =>
        {
            toggleIsSolveBlockLabelVisible();
            return true;
        };
        Delegate0 undoMethod = () => toggleIsSolveBlockLabelVisible();
        CommandBuffer.Execute(new UndoableCommand("Toggle IsSolveBlockLabelVisible visibility", doMethod, undoMethod));
    }

private bool CanToggleIsSolveBlockLabelVisible()
    {
        return !SelectedDescendants.Any();
    }

public void ToggleShowFrame()
    {
        if (IsContentActive)
        {
            DisplayFrame = !DisplayFrame;
        }
        else if (IsHeaderActive)
        {
            DisplayHeaderFrame = !DisplayHeaderFrame;
        }
        else if (IsFooterActive)
        {
            DisplayFooterFrame = !DisplayFooterFrame;
        }
        else
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
        }
    }

private void ToggleShowMajorGridlines()
    {
        if (IsContentActive)
        {
            UseMajorGridLines = !UseMajorGridLines;
        }
        else
        {
            UseHFMajorGridLines = !UseHFMajorGridLines;
        }
    }

public void ToggleHideFromCalculationContext()
    {
        IEnumerable<ICalculationHideableChild> hideableItems = from hideable in SelectedItems.OfType<ICalculationHideableChild>()
            where !hideable.HideFromCalculationContext
            select hideable;
        using (new CommandScope("Changing HideFromCalculationContext"))
        {
            try
            {
                if (hideableItems.FirstOrDefault() != null)
                {
                    hideableItems.Each((ICalculationHideableChild hideable) => hideable.HideFromCalculationContext = true);
                }
                else
                {
                    SelectedItems.OfType<ICalculationHideableChild>().Each((ICalculationHideableChild hideable) => hideable.HideFromCalculationContext = false);
                }
            }
            catch (InvalidOperationException)
            {
            }
        }
        UpdateCalculationButtonStatus();
    }

public void HandleStopRunningCalculations()
    {
        IsCalculationsEnabled = false;
        FireChanged();
        if (IsAutoCalcOn)
        {
            IsAutoCalcOn = false;
        }
        IsCalculationsEnabled = true;
        FireChanged();
    }

public bool CanReCalculateAll()
    {
        return IsCalculationsEnabled;
    }

public void FireRecalculateAll()
    {
        PreRecalculateAll = true;
        CommitActive(ActiveItem);
        WpfUtils.DoWork(() => _model.FireRecalculateAll());
        PreRecalculateAll = false;
    }

public void FireCalculateNow()
    {
        if (IsAutoCalcOn || IsCalculating)
        {
            return;
        }
        if (ActiveItem != null)
        {
            IWorksheetControl worksheetControl = VisualHelper.FindWorksheetControlAncestor(ActiveItem);
            if (worksheetControl != null && VisualHelper.IsItemInView(ActiveItem, worksheetControl))
            {
                _model.FireCalculateRegionNow(ActiveItem);
            }
        }
        _model.LastVisibleCalculatable = GetLastVisibleCalculatable();
        _model.FireCalculateNow();
    }

public void HandleToggleAutoCalculation(bool newState)
    {
        IsAutoCalcOn = newState;
        FireChanged();
    }

private static void CommitActive(IWhiteboardItem activeItem)
    {
        if (activeItem == null)
        {
            return;
        }

        if (activeItem is ICalculatable)
        {
            // The IL re-tests the type for the call; a pattern variable would add a local.
            (activeItem as ICalculatable).Commit();
            return;
        }

        if (activeItem is IWhiteboardControl)
        {
            CommitActive((activeItem as IWhiteboardControl).ActiveDescendant);
            return;
        }

        if (activeItem is ICalculatableContainer)
        {
            foreach (ICalculatable calculatable in (activeItem as ICalculatableContainer).CalculatableChildren)
            {
                calculatable.Commit();
            }
        }
    }

protected void FireChanged()
    {
        Changed?.Invoke(this, EventArgs.Empty);
    }

public void GoToLastError()
    {
        if (ErrorCanTraceForward() && CurrentErrorChain != null)
        {
            _model.ShowError(CurrentErrorChain);
        }
    }

public void GoToNextError()
    {
        if (ErrorCanTraceForward())
        {
            for (EngineError engineError = CurrentErrorChain.FindNextError(CurrentError); engineError != null; engineError = CurrentErrorChain.FindNextError(engineError))
            {
                if (_model.ContainsError(engineError))
                {
                    _model.ShowError(engineError);
                    break;
                }
            }
        }
    }

public void GoToFirstError()
    {
        if (ErrorCanTraceBackward())
        {
            if (CurrentErrorChain == null || !CurrentErrorChain.IsAncestorOf(CurrentError))
            {
                CurrentErrorChain = CurrentError;
            }
            EngineError engineError = CurrentError;
            while (engineError.OriginalError != null)
            {
                engineError = engineError.OriginalError;
            }
            _model.ShowError(engineError);
        }
    }

public void GoToPreviousError()
    {
        if (ErrorCanTraceBackward())
        {
            if (CurrentErrorChain == null || !CurrentErrorChain.IsAncestorOf(CurrentError))
            {
                CurrentErrorChain = CurrentError;
            }
            for (EngineError originalError = CurrentError.OriginalError; originalError != null; originalError = originalError.OriginalError)
            {
                if (_model.ContainsError(originalError))
                {
                    _model.ShowError(originalError);
                    break;
                }
            }
        }
    }

public void HandleRemoveAnnotations()
    {
        WorksheetCommand command = new RemoveAnnotationCommand(this);
        command.Execute();
        FireChanged();
    }

public void InsertFileName(string fileName)
    {
        CalculationVariables docCalculationVariables = _model.DocCalculationVariables;
        if (docCalculationVariables != null)
        {
            string parameter = FileUtils.EvaluateRelativePath(docCalculationVariables.CurrentWorkingDirectory, fileName, stripSingleLeadingDot: false);
            if (ActiveOrSelectedItems.Count() == 0)
            {
                CreateNewEquation(EquationCommands.InsertString, parameter);
            }
            else if (ActiveDescendant != null)
            {
                EquationCommands.InsertString.Execute(parameter, ActiveDescendant as IInputElement);
            }
        }
    }

public int GetItemWorksheetPageIndex(IWhiteboardItem item)
    {
        return _pageManager.GetPageIndex(item);
    }

public bool FindOnce(string text, bool startFromCaret, LogicalDirection direction, FindOptions options, List<Pair<int, int>> subscriptPositions)
    {
        if (!IsContentActive)
        {
            IHeaderFooterControl headerFooter = IsFirstPageHeaderFooterDifferent && ActivePage?.PageNumber == 1 ? FirstPageHeader : Header;
            IHeaderFooterControl firstPageFooter = IsFirstPageHeaderFooterDifferent && ActivePage?.PageNumber == 1 ? FirstPageFooter : Footer;
            IFindRestrictor findRestrictor = HeaderFooterSearchRestrictor.CreateFindRestrictor(headerFooter);
            IFindRestrictor findRestrictor2 = HeaderFooterSearchRestrictor.CreateFindRestrictor(firstPageFooter);
            if (!findRestrictor.CanSearch || !findRestrictor2.CanSearch)
            {
                return false;
            }
            if (startFromCaret)
            {
                if (direction == LogicalDirection.Forward && IsFooterActive)
                {
                    return findRestrictor2.FindOnce(text, true, direction, options, subscriptPositions);
                }
                if (direction == LogicalDirection.Backward && IsHeaderActive)
                {
                    return findRestrictor.FindOnce(text, true, direction, options, subscriptPositions);
                }
            }
            IFindRestrictor findRestrictor3 = direction == LogicalDirection.Forward ? findRestrictor : findRestrictor2;
            IFindRestrictor findRestrictor4 = findRestrictor3 == findRestrictor ? findRestrictor2 : findRestrictor;
            if (!findRestrictor3.FindOnce(text, startFromCaret, direction, options, subscriptPositions))
            {
                return findRestrictor4.FindOnce(text, false, direction, options, subscriptPositions);
            }
            return true;
        }
        IEnumerable<IFindRestrictor> enumerable;
        if (LogicalDirection.Forward == direction)
        {
            enumerable = GetSearchableRegions(startFromCaret ? (ActiveItem ?? _model.FirstItemInDirection(WorksheetItems, Direction.Right, InsertionPoint)) : null, null);
        }
        else
        {
            enumerable = GetSearchableRegions(null, startFromCaret ? (ActiveItem ?? _model.FirstItemInDirection(WorksheetItems, Direction.Left, InsertionPoint)) : null).Reverse();
        }
        startFromCaret = startFromCaret && enumerable.IsNotEmpty() && enumerable.First().SearchableRegion == ActiveItem;
        foreach (IFindRestrictor item in enumerable)
        {
            if (item.FindOnce(text, startFromCaret, direction, options, subscriptPositions))
            {
                return true;
            }
            startFromCaret = false;
        }
        return false;
    }

public Point GetDescendantInsertionPoint()
    {
        if (SelectedItems.Any())
        {
            return default;
        }
        if (ActiveItem is IWhiteboardControl whiteboardControl)
        {
            Point descendantInsertionPoint = whiteboardControl.GetDescendantInsertionPoint();
            Point itemWorksheetLocation = ItemManager.GetItemWorksheetLocation(ActiveItem);
            return new Point(itemWorksheetLocation.X + descendantInsertionPoint.X, itemWorksheetLocation.Y + descendantInsertionPoint.Y);
        }
        if (ActiveItem != null)
        {
            return ItemManager.GetItemWorksheetLocation(ActiveItem);
        }
        return InsertionPoint;
    }

public void PageDown()
    {
        MoveByPage(Direction.Down);
    }

public void PageUp()
    {
        MoveByPage(Direction.Up);
    }

public void ToggleInputRegions()
    {
        _model.InputOutputRegionManager.ToggleInputRegions(GetInputRegions());
    }

public void ToggleOutputRegions()
    {
        _model.InputOutputRegionManager.ToggleOutputRegions(GetOutputRegions());
    }

public bool CanToggleRegionsAsInput()
    {
        if (!CanToggleIORegions<IInputRegion>())
        {
            return false;
        }
        IEnumerable<IIORegion> inputRegions = GetInputRegions();
        if (inputRegions.Count() == 0)
        {
            return false;
        }
        return _model.InputOutputRegionManager.CanToggleRegionsAsInput(inputRegions);
    }

public bool CanToggleRegionsAsOutput()
    {
        if (!CanToggleIORegions<IOutputRegion>())
        {
            return false;
        }
        IEnumerable<IIORegion> outputRegions = GetOutputRegions();
        if (outputRegions.Count() == 0)
        {
            return false;
        }
        return _model.InputOutputRegionManager.CanToggleRegionsAsOutput(outputRegions);
    }

protected override void OnDispose()
{
    if (_disposeStatus == global::Quire.Controls.Worksheet.DisposeStatus.Disposed)
    {
        return;
    }

    _disposeStatus = global::Quire.Controls.Worksheet.DisposeStatus.Disposing;
    try
    {
        IsCalculationsEnabled = false;
        _model.Dispose();
        WorksheetItems.OfType<global::System.Windows.UIElement>()
            .Where(global::Quire.Controls.Core.Serialization.MC14ConversionAnnotation.HasConversionAnnotations)
            .Each(global::Quire.Controls.Core.Serialization.MC14ConversionAnnotation.ClearConversionAnnotations);
        WorksheetItems.OfType<global::Quire.Controls.Core.Whiteboard.IWhiteboardControl>()
            .SelectMany(whiteboard => whiteboard.WhiteboardItems.Cast<global::System.Windows.UIElement>()
                .Where(global::Quire.Controls.Core.Serialization.MC14ConversionAnnotation.HasConversionAnnotations))
            .Each(global::Quire.Controls.Core.Serialization.MC14ConversionAnnotation.ClearConversionAnnotations);
        WorksheetContent.Dispose();
        _pageManager.Dispose();
        Header.Dispose();
        Footer.Dispose();
        FirstPageHeader.Dispose();
        FirstPageFooter.Dispose();
        global::Quire.Calculation.Core.ResultManager.Instance.Clear();
        _worksheetGrid.Dispose();
    }
    finally
    {
        _disposeStatus = global::Quire.Controls.Worksheet.DisposeStatus.Disposed;
    }
}

private bool CanToggleHideFromCalculationContext()
    {
        return HideFromCalculationButtonEnabled;
    }

private bool CanDeleteSelectedItems()
    {
        return !SelectedItems.IsNullOrEmpty();
    }

private bool DeleteSelectedItems()
    {
        IList<IWhiteboardItem> items = new List<IWhiteboardItem>(SelectedItems);
        bool deleted = ActiveSection.HandleDelete();
        if (deleted)
        {
            HandlePageWideSizableDeletion(items);
        }
        return deleted;
    }

private bool CanDeleteActiveOrSelectedItems()
    {
        return !ActiveOrSelectedItems.IsNullOrEmpty();
    }

private bool CanTogglePageLayout(object param)
{
    if (param is PageLayoutMode requestedLayout && requestedLayout != PageLayoutMode.PageMode)
    {
        return true;
    }

    IWhiteboardItem activeItem;
    double rightEdge;
    double itemX;
    ICollapsibleAreaControl collapsibleArea;

    if (ActiveItem != null)
    {
        if (ActiveItem is IParagraphControl)
        {
            return true;
        }

        activeItem = ActiveItem;
        rightEdge = PageLayout.PageBodyWidth + PageLayout.PageMargin.Right;
        itemX = GetWorksheetSectionItemLocation(activeItem).X;
        collapsibleArea = ActiveItem as ICollapsibleAreaControl;
        if (collapsibleArea != null)
        {
            if (collapsibleArea.ActiveItem == null)
            {
                return true;
            }

            activeItem = collapsibleArea.ActiveItem;
            itemX = collapsibleArea.GetItemLocation(activeItem).X;
        }

        if (itemX.IsGreaterThan(rightEdge))
        {
            return true;
        }

        return (itemX + ItemManager.GetDesiredSize(activeItem).Width).IsLessThan(rightEdge);
    }

    return true;
}

private void DeleteActiveOrSelectedItems()
    {
        if (CanDeleteActiveItem())
        {
            DeleteActiveItem();
        }
        else if (CanDeleteSelectedItems())
        {
            DeleteSelectedItems();
        }
    }

private bool CanCreateInputControlOfType<T>(InputControlTypes? inputControlTypes)
    {
        if ((inputControlTypes != InputControlTypes.ComboBoxControl && inputControlTypes != InputControlTypes.ListBoxScriptableControl && inputControlTypes != InputControlTypes.CheckBoxScriptableControl && inputControlTypes != InputControlTypes.ButtonScriptableControl && inputControlTypes != InputControlTypes.RadioButtonScriptableControl && inputControlTypes != InputControlTypes.SliderScriptableControl && inputControlTypes != InputControlTypes.TextBoxScriptableControl) || (inputControlTypes != InputControlTypes.ComboBoxControl && GetAddableContainerControl(isExcludeWorksheetControlContent: true) != null) || (inputControlTypes != InputControlTypes.ComboBoxControl && ActiveSection is HeaderFooterControl))
        {
            return false;
        }
        return CanCreateControlOfType<T>();
    }

private bool CanCreateControlOfType<T>(global::Quire.Controls.Core.Whiteboard.IWhiteboardItemContainer containerControl = default)
    {
        if (containerControl == null)
        {
            containerControl = GetAddableContainerControl();
        }
        if (containerControl == null || ForbidsCreatingControls(containerControl))
        {
            return false;
        }
        return CanCreateControlOfType(containerControl.GetType(), typeof(T));
    }

private bool ForbidsCreatingControls(IWhiteboardItemContainer containerControl)
    {
        if (!(containerControl is IWhiteboardControl whiteboardControl))
        {
            return false;
        }
        return !whiteboardControl.CanAddItems;
    }

private IWhiteboardItemContainer GetAddableContainerControl(bool isExcludeWorksheetControlContent = false)
    {
        if (ActiveItem == null && SelectedItems.Count() == 0)
        {
            if (IsContentActive && OverlapsVerticallyWithRegionOfType<IParagraphControl>(InsertionPoint))
            {
                return null;
            }
            if (isExcludeWorksheetControlContent && ActiveSection is WorksheetControlContent)
            {
                return null;
            }
            return ActiveSection;
        }
        if (!(ActiveDescendant is IWhiteboardItemContainer { CanAddItems: not false } whiteboardItemContainer))
        {
            return null;
        }
        if (isExcludeWorksheetControlContent && whiteboardItemContainer is CollapsibleAreaControl)
        {
            return null;
        }
        return whiteboardItemContainer;
    }

private static bool CanCreateControlOfType(global::System.Type containerType, global::System.Type controlType)
    {
        if (typeof(IRichTextWithEmbeddedItem).IsAssignableFrom(containerType))
        {
            return typeof(IWhiteboardItemInText).IsAssignableFrom(controlType);
        }
        return !_whiteboardExclusionMap.Any((KeyValuePair<Type, IEnumerable<Type>> pair) => pair.Key.IsAssignableFrom(containerType) && pair.Value.Any((Type type) => type.IsAssignableFrom(controlType)));
    }

private static bool CanCreateInputControl(Type containerType, IWhiteboardItem control)
    {
        EquationControl equationControl = control as EquationControl;
        if (equationControl != null && equationControl.IsScriptableControl && containerType != typeof(WorksheetControlContent) && containerType != typeof(CollapsibleAreaControl))
        {
            return false;
        }

        return true;
    }

private bool CanCreateFileSpecificRegion<T>()
    {
        if (!CanCreateControlOfType<T>())
        {
            return false;
        }
        if (ActiveSection.WhiteboardItems.Any((IWhiteboardItem item) => item is T))
        {
            return false;
        }
        return true;
    }

private bool CanCreateSavedDateControl()
    {
        if (ActiveItem is ISavedDateControl)
        {
            return true;
        }
        if (SelectedItems.Any((IWhiteboardItem item) => item is ISavedDateControl))
        {
            return true;
        }
        return CanCreateFileSpecificRegion<ISavedDateControl>();
    }

private bool CanCreatePageNumberControl()
    {
        if (ActiveItem is IPageNumberControl)
        {
            return true;
        }
        if (SelectedItems.Any((IWhiteboardItem item) => item is IPageNumberControl))
        {
            return true;
        }
        if (!CanCreateControlOfType<IPageNumberControl>())
        {
            return false;
        }
        return !ActiveSection.WhiteboardItems.Any((IWhiteboardItem item) => item is IPageNumberControl);
    }

private bool CanRemoveRegionOfType<T>()
    {
        return ActiveSection.WhiteboardItems.Any((IWhiteboardItem item) => item is T);
    }

private bool CanCreateParagraphControl()
    {
        if (!CanCreateControlOfType<IParagraphControl>())
        {
            return false;
        }
        IWhiteboardControl whiteboardControl = ActiveItem as IWhiteboardControl;
        Point insertionPoint;
        if (whiteboardControl != null)
        {
            insertionPoint = whiteboardControl.InsertionPoint;
            return insertionPoint.X <= PageLayout.PageBodyWidth;
        }
        insertionPoint = InsertionPoint;
        return insertionPoint.X <= PageLayout.PageBodyWidth;
    }

private void InitializePlotControl(IPlotControl control, string xSExpression, string ySExpression)
    {
        control.AddEquations(new XyEquation(xSExpression, ySExpression));
        control.Width = PageLayout.PageBodyWidth / 2.0;
        control.Height = control.Width;
    }

private void InitializeXYZPlotControl(IPlotControl<XyzEquation> control, string xSExpression, string ySExpression, string zSExpression)
    {
        if (zSExpression != null)
        {
            control.AddEquations(new XyzEquation(xSExpression, ySExpression, zSExpression));
        }
    }

private IPlotControl CreateXYPlotControl(XyEquation xyEquation)
    {
        if (xyEquation != null)
        {
            return CreateXYPlotControl(xyEquation.XsExpression, xyEquation.YsExpression);
        }
        return CreateXYPlotControl();
    }

private IPlotControl CreatePolarPlotControl(XyEquation xyEquation)
    {
        if (xyEquation != null)
        {
            return CreatePolarPlotControl(xyEquation.XsExpression, xyEquation.YsExpression);
        }
        return CreatePolarPlotControl();
    }

private IPlotControl<XyzEquation> CreateContourPlotControl(XyzEquation xyzEquation)
    {
        if (xyzEquation != null)
        {
            return CreateContourPlotControl(xyzEquation.XsExpression, xyzEquation.YsExpression, xyzEquation.ZsExpression);
        }
        return CreateContourPlotControl();
    }

private IPlotControl<XyzEquation> Create3DPlotControl(XyzEquation xyzEquation)
    {
        if (xyzEquation != null)
        {
            return Create3DPlotControl(xyzEquation.XsExpression, xyzEquation.YsExpression, xyzEquation.ZsExpression);
        }
        return Create3DPlotControl();
    }

private bool OverlapsVerticallyWithRegionOfType<T>(global::System.Windows.Point point) where T : global::Quire.Controls.Core.IWhiteboardItem
    => WorksheetItems.OfType<T>().Any(item =>
    {
        Rect itemRect = GetItemRect(item);
        return itemRect.Top <= point.Y && itemRect.Bottom >= point.Y;
    });

private Rect GetItemRect(IWhiteboardItem item)
    {
        return ItemManager.GetItemRect(item);
    }

private bool ItemsOverlapped(IEnumerable<IWhiteboardItem> items)
    {
        return ItemManager.ItemsOverlapped(items);
    }

private bool CanCopySelection()
    {
        return SelectedItems.Count() > 0;
    }

private void CopySelection()
    {
        if (!CanCopySelection())
        {
            return;
        }
        try
        {
            Mouse.OverrideCursor = Cursors.Wait;
            ActiveSection.CopySelection();
        }
        finally
        {
            Mouse.OverrideCursor = null;
        }
    }

private bool CanCutSelection()
    {
        return SelectedItems.Count() > 0;
    }

private void CutSelection()
    {
        if (!CanCutSelection())
        {
            return;
        }
        try
        {
            IList<IWhiteboardItem> items = new List<IWhiteboardItem>(SelectedItems);
            Mouse.OverrideCursor = Cursors.Wait;
            ActiveSection.CutSelection();
            HandlePageWideSizableDeletion(items);
        }
        finally
        {
            Mouse.OverrideCursor = null;
        }
    }

private bool CanPaste()
    {
        bool canPaste;
        using (MathFormatForPaste.SetDefault())
        {
            if (ActiveSection.ActiveDescendant is IRichTextWithEmbeddedItem richTextWithEmbeddedItem)
            {
                canPaste = _pasteHandler.ClipboardContainsSingleEmbeddableItemForText && richTextWithEmbeddedItem.CanAddItems;
            }
            else
            {
                IWhiteboardControl whiteboardControl = ActiveSection.ActiveDescendant as IWhiteboardControl;
                if (!ActiveOrSelectedItems.IsNullOrEmpty() && whiteboardControl == null)
                {
                    canPaste = false;
                }
                else if (!_pasteHandler.ClipboardContainsRecognizedFormat)
                {
                    canPaste = false;
                }
                else
                {
                    canPaste = whiteboardControl?.CanAddItems ?? true;
                }
            }
        }
        return canPaste;
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Three measured shapes (this round). Natural source: calls differ at #39, field accesses at #7, first difference at #31. Provider cast inline: same. Descendant cast in its own local: calls differ at #39 and first difference at #15. The captured locals still differ in slot order (Mathcad slots 2 and 3).")]
    private void Paste() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

private bool CanDeleteActiveItem()
    {
        if (IsContentActive)
        {
            return ActiveItem != null;
        }
        return false;
    }

private static void ShowWaitCursor(Action action)
    {
        Cursor overrideCursor = MouseFacadeService.ShowWaitCursor();
        try
        {
            action();
        }
        finally
        {
            MouseFacadeService.SetOverrideCursor(overrideCursor);
        }
    }

private void EvaluateItem(IWhiteboardItem item)
    {
        if (item is IHasPreCalculationAction hasPreCalculationAction)
        {
            hasPreCalculationAction.PreCalculationAction();
        }
        _model.CommitItem(item);
    }

private void Evaluate()
    {
        IEnumerable<IWhiteboardItem> itemsToEvaluate = ActiveOrSelectedItems;
        if (itemsToEvaluate.IsNullOrEmpty())
        {
            itemsToEvaluate = WorksheetItems;
        }
        WpfUtils.DoWork(() =>
        {
            itemsToEvaluate.Each(EvaluateItem);
        });
    }

private void AddItemAtInsertionPointAndActivate(IWhiteboardItem item, string name)
    {
        IWhiteboardItemContainer whiteboardItemContainer = ActiveItem as IWhiteboardItemContainer;
        if (item is IEquationControl equationControl && ((whiteboardItemContainer != null && !(whiteboardItemContainer is CollapsibleAreaControl { ActiveItem: null })) || ActiveSection is HeaderFooterControl))
        {
            equationControl.ProhibitInputControl = true;
        }
        if (whiteboardItemContainer != null)
        {
            whiteboardItemContainer.AddItem(item);
        }
        else
        {
            // Release IL calls Execute through a local (callvirt); a new(...).Execute() call compiles to call.
            AddItemAtInsertionPointAndActivateCommand command = new AddItemAtInsertionPointAndActivateCommand(this, item, name);
            command.Execute();
        }
    }

private void HandlePageWideSizableDeletion(global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> items)
    {
        IEnumerable<IWhiteboardItem> sizableItems = items.Where(item => item is IPageWideSizable && !(item is IIncludeWorksheetControl));
        if (!sizableItems.Any())
        {
            return;
        }
        sizableItems.Each(item =>
        {
            Point location = GetWorksheetSectionItemLocation(item);
            UpdateItemPositionsAfterPageWideSizableRemoved(item, location, null);
        });
    }

private void UpdateItemPositionsAfterPageWideSizableRemoved(global::Quire.Controls.Core.IWhiteboardItem item, global::System.Windows.Point location, global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> companionItems)
{
    IEnumerable<IWhiteboardItem> items = WorksheetItems.SkipWhile(candidate =>
    {
        Point candidateLocation = GetWorksheetSectionItemLocation(candidate);
        return candidateLocation.Y.IsLessThanOrEqual(location.Y);
    });
    IWorksheetPageBreak firstPageBreakBelow = PageBreaks.FirstOrDefault(pageBreak =>
    {
        Point pageBreakLocation = WorksheetContent.GetItemLocation(pageBreak);
        return pageBreakLocation.Y.IsGreaterThanOrEqual(location.Y);
    });
    if (firstPageBreakBelow != null)
    {
        items = items.Where(candidate =>
        {
            Point candidateLocation = GetWorksheetSectionItemLocation(candidate);
            double candidateY = candidateLocation.Y;
            candidateLocation = WorksheetContent.GetItemLocation(firstPageBreakBelow);
            return candidateY.IsLessThan(candidateLocation.Y);
        });
    }
    if (companionItems != null)
    {
        items = items.Contains(item) ? items.Union(companionItems) : items.Except(companionItems);
    }
    if (!items.Any())
    {
        return;
    }

    double verticalOffset;
    Rect itemRect = GetItemRect(item);
    verticalOffset = -itemRect.Height;
    OffsetItemsVertically(verticalOffset, items);
}

private global::Quire.Core.TextFormat _contentTextFormat;

private void SetInsertionPointOnAppropriatePage(Point insertionPoint)
    {
        ActivePage = _pageManager.SetInsertionPointOnAppropriatePage(insertionPoint);
        if (ActivePage.ActiveItem == null)
        {
            WorksheetContent.ActiveItem = null;
        }

        ClearSelection();
    }

private void DeleteItemIfNeeded(global::Quire.Controls.Core.IWhiteboardItem item)
{
    if (item == null || !WorksheetItems.Contains(item))
    {
        return;
    }
    if (!ItemManager.ShouldItemBeDeletedIfEmpty(item) || SelectedItems.Contains(item))
    {
        return;
    }
    if (item.IsEmpty)
    {
        WorksheetCommand worksheetCommand = new RemoveItemCommand(this, item, activateItemOnUndo: true);
        worksheetCommand.Execute();
    }
}

private void UpdateWorksheetGridSize()
    {
        double num = (double)Pages.Count * PageLayout.PageBodyHeight;
        _worksheetGrid.GridArea = new Rect(new Size(WidthWithNonprintableSpace, num));
    }

private void PageRequestScrollHandler(IWorksheetPageSection section, Rect target)
    {
        VisualHelper.BringIntoView(section, target);
    }

private void ShowZombiesOnPage(IWorksheetPage page, bool createIfNeeded = true)
    {
        if (createIfNeeded && (page.HeaderZombie == null || page.FooterZombie == null))
        {
            DebugTools.DevAssert(page.HeaderZombie == page.FooterZombie, null);
            page.HeaderZombie = ControlCreator.CreateHeaderFooterZombieControl(Header);
            page.FooterZombie = ControlCreator.CreateHeaderFooterZombieControl(Footer);
            page.HeaderZombie?.SubscribeToZombieIsInitialized(OnZombieInitializationComplete);
            page.FooterZombie?.SubscribeToZombieIsInitialized(OnZombieInitializationComplete);
            bool isPageVisible = VisiblePages.Contains(page);
            ItemManager.SetElementIsOnVisiblePage(page.HeaderZombie, isPageVisible);
            ItemManager.SetElementIsOnVisiblePage(page.FooterZombie, isPageVisible);
        }
        if (createIfNeeded && page.PageNumber == 1 && (page.FirstPageHeaderZombie == null || page.FirstPageFooterZombie == null))
        {
            page.FirstPageHeaderZombie = ControlCreator.CreateHeaderFooterZombieControl(FirstPageHeader);
            page.FirstPageFooterZombie = ControlCreator.CreateHeaderFooterZombieControl(FirstPageFooter);
            bool isPageVisible2 = VisiblePages.Contains(page);
            ItemManager.SetElementIsOnVisiblePage(page.FirstPageHeaderZombie, isPageVisible2);
            ItemManager.SetElementIsOnVisiblePage(page.FirstPageFooterZombie, isPageVisible2);
        }
        if (page.PageNumber == 1 && IsFirstPageHeaderFooterDifferent)
        {
            page.Header = page.FirstPageHeaderZombie;
            page.Footer = page.FirstPageFooterZombie;
        }
        else
        {
            page.Header = page.HeaderZombie;
            page.Footer = page.FooterZombie;
        }
    }

public bool HeaderFooterZombiesReady
    {
        get
        {
            return _headerFooterZombiesReady;
        }
        set
        {
            _headerFooterZombiesReady = value;
            OnPropertyChanged("HeaderFooterZombiesReady");
        }
    }

public void OnZombieInitializationComplete()
    {
        HeaderFooterZombiesReady = true;
        Pages.Each(page =>
        {
            page.HeaderZombie?.UnsubscribeFromZombieIsInitialized(OnZombieInitializationComplete);
            page.FooterZombie?.UnsubscribeFromZombieIsInitialized(OnZombieInitializationComplete);
        });
    }

private static void RemoveZombiesFromPage(IWorksheetPage page)
    {
        if (page.HeaderZombie != null)
        {
            page.HeaderZombie.Dispose();
            page.HeaderZombie = null;
        }

        if (page.FooterZombie != null)
        {
            page.FooterZombie.Dispose();
            page.FooterZombie = null;
        }

        if (page.FirstPageHeaderZombie != null)
        {
            page.FirstPageHeaderZombie.Dispose();
            page.FirstPageHeaderZombie = null;
        }

        if (page.FirstPageFooterZombie != null)
        {
            page.FirstPageFooterZombie.Dispose();
            page.FirstPageFooterZombie = null;
        }

        page.Header = null;
        page.Footer = null;
    }

private void HandleItemsCollectionChanging(object sender, NotifyCollectionChangedEventArgs args)
    {
        switch (args.Action)
        {
        case NotifyCollectionChangedAction.Remove:
        case NotifyCollectionChangedAction.Move:
            args.OldItems.OfType<IWhiteboardItem>().Each((IWhiteboardItem item) =>
            {
                ItemManager.SetHandleChangesEnabled(item, value: false);
            });
            break;
        default:
            DebugTools.FailAssertion("Unsupported action: {0}", args.Action);
            break;
        case NotifyCollectionChangedAction.Add:
            break;
        }
    }

private void HandleItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
    {
        switch (args.Action)
        {
            case NotifyCollectionChangedAction.Add:
                HandleItemsAdded(args.NewItems.OfType<IWhiteboardItem>());
                break;
            case NotifyCollectionChangedAction.Remove:
                HandleItemsRemoved(args.OldItems.OfType<IWhiteboardItem>());
                break;
            default:
                DebugTools.FailAssertion("Unsupported action: {0}", args.Action);
                break;
            case NotifyCollectionChangedAction.Move:
                break;
        }
    }

private void HandleItemMoved(IWhiteboardItem item, Point oldLocation)
    {
        _pageManager.HandleItemMoved(item, oldLocation);
        FireChanged();
    }

private void HandleItemsAdded(IEnumerable<IWhiteboardItem> items)
    {
        items.Each(HandleItemAddedWithoutNotification);
        if (DebugTools.DevAssert(_disposeStatus == DisposeStatus.Alive, null).Passed)
        {
            FireChanged();
        }
    }

private void HandleIsOnVisiblePagePropertyChanged(object sender, DependencyPropertyChangedEventArgs args)
    {
        CheckFlagsAndSplitItemIfNeeded(sender as IWhiteboardItem, (bool)args.NewValue);
    }

private void CheckFlagsAndSplitItemIfNeeded(IWhiteboardItem item, bool isOnVisiblePage)
    {
        if (isOnVisiblePage && ItemManager.GetItemSplitCheckIsRequired(item))
        {
            PageManager.ExecuteOrScheduleSplitAttempt(item, null, false);
        }
    }

    private void HandleItemAddedWithoutNotification(IWhiteboardItem item)
    {
        item.OnGotFocusEvent += HandleItemGotFocus;
        item.RequestRemove += RemoveItemAndSetInsertionPoint;
        if (item is IMathboardControl mathboardControl)
        {
            PageLayout.GridCellSizeChanged += mathboardControl.GridCellSizeChangedHandler;
            mathboardControl.RequestMaximumSize += RequestMaximumSizeHandler;
            mathboardControl.ChildTriggeredResize += ChildTriggeredResizeHandler;
            mathboardControl.RequestActivatePartContainingChild += HandleActivatePartContainingChildRequested;
            if (mathboardControl.BookmarksManager == null)
            {
                mathboardControl.BookmarksManager = _model.BookmarksManager;
            }
        }

        if (item is IIORegionContainer { InputOutputRegionManager: null } regionContainer)
        {
            regionContainer.InputOutputRegionManager = _model.InputOutputRegionManager;
        }

        if (item is IRichTextWithEmbeddedItem { BookmarksManager: null } richTextWithEmbeddedItem)
        {
            richTextWithEmbeddedItem.BookmarksManager = _model.BookmarksManager;
        }

        WhiteboardItemSizeChangedEventHandler handler = ItemManager.HookupSizeChanged(item, HandleItemSizeChanged);
        AddSizeChangedHandlerToItemMap(item, handler);
        ItemManager.AddItemIsOnVisiblePageChangedHandler(item, HandleIsOnVisiblePagePropertyChanged);
        ItemManager.HookupAreaBorderChanged(item);
        CheckFlagsAndSplitItemIfNeeded(item, ItemManager.GetItemIsOnVisiblePage(item));
        IPageWideSizable pageWideSizable = item as IPageWideSizable;
        if (item is ICollapsibleAreaControl)
        {
            (item as ICollapsibleAreaControl).CollapsedStateChanged += HandleCollapsedStateChanged;
        }

        if (item is IProtectableControl)
        {
            (item as IProtectableControl).ProtectedStateChanged += HandleProtectedStateChanged;
        }

        if (item is ICustomSplitItem)
        {
            (item as ICustomSplitItem).SplitItemIfNeeded += HandleItemSplitRequest;
        }

        if (pageWideSizable != null && !(pageWideSizable is IIncludeWorksheetControl))
        {
            Action del = () =>
            {
                handler = ItemManager.HookupSizeChanged(item, HandlePageWideSizableSizeChanged);
                AddSizeChangedHandlerToItemMap(item, handler);
            };
            if (pageWideSizable.NotHookupSizeChangedHandlerUntilLoaded)
            {
                pageWideSizable.NotHookupSizeChangedHandlerUntilLoaded = false;
                Action wrappedDel = null;
                wrappedDel = () =>
                {
                    UpdateGridRestrictedAreaForItem(item);
                    del();
                    pageWideSizable.HookupSizeChangedHandler -= wrappedDel;
                };
                pageWideSizable.HookupSizeChangedHandler += wrappedDel;
            }
            else
            {
                del();
            }
        }

        IEquationControl eq = item as IEquationControl;
        if (eq != null)
        {
            eq.RootNodeChanged += () => SetEqResizable(eq);
        }

        if (item is IResizeToFitWhiteboardItem resizeToFitItem)
        {
            if (resizeToFitItem.ResizeState != ResizeToFitState.ResizingNotInitialized)
            {
                ItemManager.ClearMaxSize(item);
            }
            else
            {
                resizeToFitItem.RequestResizeToFitOrClearRestriction += HandleRequestResizeToFitOrClearRestriction;
            }
        }

        AddItemToAppropriatePage(item);
    }

private void HandleProtectedStateChanged(IProtectableControl control)
    {
        ICollapsibleAreaControl collapsibleAreaControl = control as ICollapsibleAreaControl;
        if (DebugTools.AssertNotNull(collapsibleAreaControl, null).Failed || DebugTools.DevAssert(IsContentActive, null).Failed)
        {
            return;
        }
        if (!collapsibleAreaControl.ProtectionLevel.IsProtected())
        {
            if (!collapsibleAreaControl.IsCollapsed)
            {
                RemoveGridRestrictedAreaForItem(collapsibleAreaControl);
                ActivateAndNavigateIntoArea(collapsibleAreaControl);
                return;
            }
            // Release IL branches collapsed areas to the shared method exit.
            goto Done;
        }
        UpdateGridRestrictedAreaForItem(collapsibleAreaControl);
        bool cannotActivate = !_itemManager.GetCanActivate(collapsibleAreaControl) && ActiveItem == collapsibleAreaControl;
        bool cannotSelect = !collapsibleAreaControl.GetCanSelect() && SelectedItems.Contains(collapsibleAreaControl);
        if (cannotActivate | cannotSelect)
        {
            if (cannotSelect)
            {
                ActiveSection.UnSelectItem(collapsibleAreaControl);
            }
            NavigateOutsideMovingAreaDownIfNeeded(collapsibleAreaControl, Direction.Up, moveDown: true);
        }
        else
        {
            DebugTools.DevAssert(_itemManager.GetCanActivate(collapsibleAreaControl) || !GetItemRect(collapsibleAreaControl).ContainsAccountingForMeasurementError(InsertionPoint), null);
        }
    Done: // lint-ok: Release IL requires the collapsed path to branch to the shared exit.
        ;
    }

private void HandleActivatePartContainingChildRequested(IWhiteboardItemContainer wbContainer, IWhiteboardItem item)
    {
        IWhiteboardItem whiteboardItem = wbContainer as IWhiteboardItem;
        if (whiteboardItem != null && ItemManager.IsItemLoaded(item) && ItemManager.GetIsBringToView(item))
        {
            _pageManager.ActivateDescendantParentIfNeeded(whiteboardItem, item);
        }
    }

private void HandleItemSplitRequest(ICustomSplitItem customSplitItem)
    {
        customSplitItem.ValidateLayout();
        _pageManager.SplitItemIfNeeded(customSplitItem, null, false);
    }

private void HandleCollapsedStateChanged(ICollapsibleAreaControl item)
    {
        if (!item.IsCollapsed && !SelectedItems.Contains(item) && _itemManager.GetCanActivate(item))
        {
            ActivateAndNavigateIntoArea(item);
        }

        UpdateNonprintableSpaceIndicatorWhenAreaHeightChanged(item);
    }

private void NavigateOutsideMovingAreaDownIfNeeded(global::Quire.Controls.Core.ICollapsibleAreaControl area, global::Quire.Direction direction, bool moveDown)
    {
        DebugTools.DevAssert(!moveDown || direction == Direction.Up, null);
        Point itemWorksheetLocation = ItemManager.GetItemWorksheetLocation(area);
        Point nextIntersection = _worksheetGrid.GetNextIntersectionIgnoringRestrictedAreas(new Point(_worksheetGrid.GridCellSize.Width, itemWorksheetLocation.Y), direction);
        if ((direction == Direction.Up & moveDown) && !IsValidInsertionPoint(nextIntersection))
        {
            InsertSpaceCommand command = new InsertSpaceCommand(this, 1, pushInsertionPoint: false, new InsertSpaceCommand.CreationInfo
            {
                ReferencePoint = itemWorksheetLocation,
                IgnoreIfEncounteredPageBreakBeforeItem = false,
                IncludeReferenceLine = true
            });
            command.Execute();
            nextIntersection = itemWorksheetLocation;
            DebugTools.DevAssert(IsValidInsertionPoint(nextIntersection), null);
        }
        InsertionPoint = nextIntersection;
    }

private void ActivateAndNavigateIntoArea(global::Quire.Controls.Core.ICollapsibleAreaControl item)
    {
        ActiveSection.ActiveItem = item;
        ItemManager.ExecuteInBackground(() => item.InsertionPoint = item.DefaultInsertionPoint);
    }

private void UpdateNonprintableSpaceIndicatorWhenAreaHeightChanged(global::Quire.Controls.Core.ICollapsibleAreaControl area)
    {
        if (area.WhiteboardItems.Any(child => area.GetItemLocation(child).X.IsGreaterThan(PageLayout.PageBodyWidth))
            || area.InsertionPoint.X.IsGreaterThan(PageLayout.PageBodyWidth))
        {
            UpdateNonprintableSpaceIndicator(ItemManager.GetContainingPage(area) ?? ActivePage);
        }
    }

private void AddSizeChangedHandlerToItemMap(IWhiteboardItem item, WhiteboardItemSizeChangedEventHandler eventHandler)
    {
        IList<WhiteboardItemSizeChangedEventHandler> handlers;
        if (!_itemSizeChangedHandlerMap.TryGetValue(item, out handlers))
        {
            handlers = new List<WhiteboardItemSizeChangedEventHandler>();
            _itemSizeChangedHandlerMap.Add(item, handlers);
        }

        handlers.Add(eventHandler);
    }

private void HandleItemsRemoved(IEnumerable<IWhiteboardItem> items)
    {
        items.Each(HandleItemRemovedWithoutNotification);
        if (_disposeStatus == DisposeStatus.Alive)
        {
            FireChanged();
        }
    }

private void HandleItemRemovedWithoutNotification(global::Quire.Controls.Core.IWhiteboardItem item)
    {
        item.OnGotFocusEvent -= HandleItemGotFocus;
        item.RequestRemove -= RemoveItemAndSetInsertionPoint;
        if (item is IMathboardControl mathboardControl)
        {
            PageLayout.GridCellSizeChanged -= mathboardControl.GridCellSizeChangedHandler;
            mathboardControl.RequestActivatePartContainingChild -= HandleActivatePartContainingChildRequested;
            mathboardControl.RequestMaximumSize -= RequestMaximumSizeHandler;
            mathboardControl.ChildTriggeredResize -= ChildTriggeredResizeHandler;
            if (mathboardControl.BookmarksManager != null)
            {
                mathboardControl.BookmarksManager = null;
            }
        }

        if (item is IIORegionContainer regionContainer)
        {
            regionContainer.InputOutputRegionManager = null;
        }

        if (item is IRichTextWithEmbeddedItem { BookmarksManager: not null } richTextWithEmbeddedItem)
        {
            richTextWithEmbeddedItem.BookmarksManager = null;
        }

        _itemSizeChangedHandlerMap[item].Each((WhiteboardItemSizeChangedEventHandler handler) =>
            ItemManager.UnhookSizeChanged(item, handler));
        _itemSizeChangedHandlerMap.Remove(item);
        ItemManager.RemoveItemIsOnVisiblePageChangedHandler(item, HandleIsOnVisiblePagePropertyChanged);

        if (item is ICollapsibleAreaControl)
        {
            (item as ICollapsibleAreaControl).CollapsedStateChanged -= HandleCollapsedStateChanged;
        }

        if (item is IProtectableControl)
        {
            (item as IProtectableControl).ProtectedStateChanged -= HandleProtectedStateChanged;
        }

        if (item is IResizeToFitWhiteboardItem resizeToFitItem)
        {
            resizeToFitItem.RequestResizeToFitOrClearRestriction -= HandleRequestResizeToFitOrClearRestriction;
        }

        if (item is ICustomSplitItem customSplitItem)
        {
            customSplitItem.SplitItemIfNeeded -= HandleItemSplitRequest;
        }

        RemoveItemFromPage(item, _disposeStatus == DisposeStatus.Alive);
    }

private void HandleItemSizeChanged(IWhiteboardItem item, Size oldSize, Size newSize)
    {
        if (!ItemManager.IsResizingItem(item))
        {
            _pageManager.HandleItemSizeChanged(item, oldSize, newSize);
        }

        if (item == ActiveItem || ItemManager.IsResizingItem(item))
        {
            ChangePageLayoutAndGridAreaIfNeeded(item);
        }

        SetEqResizable(item);
    }

private void SetEqResizable(IWhiteboardItem item)
{
    IEquationControl equation = item as IEquationControl;
    if (equation != null)
    {
        Action action = () =>
        {
            WhiteboardDependencyProperties.SetShowResizeIndicator(equation as DependencyObject, equation.IsShrunk);
            WhiteboardDependencyProperties.SetUserResizable(equation as DependencyObject, equation.IsResizable);
        };
        equation.ExecuteOnRootLoaded(action);
    }
}

private void RemoveItemAndSetInsertionPoint(IWhiteboardItem item, Direction deleteDirection)
    {
        if (item == ActiveItem)
        {
            DeleteActiveItem();
        }
    }

private void HandleSelectedItemsChanged(object sender, global::System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
            {
                IWorksheetPage page = null;
                e.NewItems.OfType<IWhiteboardItem>().Each(item =>
                {
                    page = _pageManager.GetItemPage(item);
                    page.PageBody.SelectItem(item);
                    ItemManager.SelectItem(item);
                });
                _model.InputOutputRegionManager.HandleElementsListSelectedInParentContainer(e.NewItems.OfType<IIORegionBase>());
                ActivePage = page;
                break;
            }
            case NotifyCollectionChangedAction.Remove:
                if (_disposeStatus == DisposeStatus.Alive)
                {
                    e.OldItems.OfType<IWhiteboardItem>().Each(item =>
                    {
                        _pageManager.GetItemPage(item).PageBody.UnSelectItem(item);
                        ItemManager.DeselectItem(item);
                    });
                }
                break;
            default:
                DebugTools.FailAssertion("Unsupported action: {0}", e.Action);
                break;
        }
        if (_disposeStatus == DisposeStatus.Alive && IsContentActive)
        {
            UpdateIsRegionBorderShownState();
            UpdateCalculationButtonStatus();
            OnPropertyChanged("SelectedItems");
        }
    }

private void HandleActiveDescendantChanged()
    {
        if (IsContentActive)
        {
            IWhiteboardItem activeItem = ActiveItem;
            IWhiteboardItem activeDescendant = ActiveDescendant;
            if (activeItem != activeDescendant && ItemManager.IsItemLoaded(activeDescendant) && ItemManager.GetIsBringToView(activeItem))
            {
                _pageManager.ActivateDescendantParentIfNeeded(activeItem, activeDescendant);
            }

            UpdateIsRegionBorderShownState();
            OnPropertyChanged("ActiveDescendant");
        }
    }

private void HandleSelectedDescendantsChanged()
    {
        if (IsContentActive)
        {
            UpdateIsRegionBorderShownState();
            OnPropertyChanged("SelectedDescendants");
        }
    }

private void HandleActiveItemChanged(IWhiteboardItem oldItem, IWhiteboardItem newItem)
    {
        DeleteItemIfNeeded(oldItem);
        if (IsContentActive)
        {
            UpdateIsRegionBorderShownState();
            UpdateCalculationButtonStatus();
            OnPropertyChanged("ActiveItem");
        }
        if (oldItem is IWhiteboardItemContainer)
        {
            oldItem.PropertyChanged -= HandleActiveContainerPropertyChanged;
        }
        if (newItem is IWhiteboardItemContainer)
        {
            newItem.PropertyChanged += HandleActiveContainerPropertyChanged;
        }
    }

private void HandleActiveContainerPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (!IsContentActive)
        {
            return;
        }

        if (sender != ActiveItem)
        {
            return;
        }

        IHideFromCalculationButtonStatus status = sender as IHideFromCalculationButtonStatus;
        if (status == null)
        {
            return;
        }

        if (e.PropertyName == "HideFromCalculationButtonEnabled")
        {
            HideFromCalculationButtonEnabled = status.HideFromCalculationButtonEnabled;
            return;
        }

        if (e.PropertyName == "HideFromCalculationButtonChecked")
        {
            HideFromCalculationButtonChecked = status.HideFromCalculationButtonChecked;
        }
    }

private void HandleFooterPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (!IsFooterActive)
        {
            return;
        }

        if (e.PropertyName != "ActiveDescendant" && e.PropertyName != "SelectedDescendants")
        {
            return;
        }

        UpdateIsRegionBorderShownState();
        OnPropertyChanged(e.PropertyName);
    }

private void HandleHeaderPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (!IsHeaderActive)
        {
            return;
        }

        if (e.PropertyName != "ActiveDescendant" && e.PropertyName != "SelectedDescendants")
        {
            return;
        }

        UpdateIsRegionBorderShownState();
        OnPropertyChanged(e.PropertyName);
    }

private void UpdateHasSelectionProperty()
    {
        HasSelection = SelectedDescendants.Any();
    }

private void UpdateIsInLimboProperty()
    {
        IsInLimbo = ActiveDescendant == null || ActiveDescendant is IWhiteboardControl;
    }

private void HandlePagesCollectionChanged(object sender, global::System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                e.NewItems.OfType<IWorksheetPage>().Each(page =>
                {
                    page.RequestScrollTo += PageRequestScrollHandler;
                    ShowZombiesOnPage(page);
                });
                break;
            case NotifyCollectionChangedAction.Remove:
                e.OldItems.OfType<IWorksheetPage>().Each(page =>
                {
                    page.RequestScrollTo -= PageRequestScrollHandler;
                    RemoveZombiesFromPage(page);
                });
                break;
            default:
                DebugTools.FailAssertion("Unsupported action: {0}", e.Action);
                break;
        }
        UpdateWorksheetHeight();
        UpdateTotalPagesOffsetOnPageChange(Pages.Count - PageCount);
        PageCount = Pages.Count;
        if (_disposeStatus == DisposeStatus.Alive)
        {
            UpdateWorksheetGridSize();
        }
    }

private void RemoveItemFromPage(IWhiteboardItem item, bool removeEmptyPages)
    {
        _pageManager.RemoveItemFromAppropriatePage(item, removeEmptyPages);
        RemoveGridRestrictedAreaForItem(item);
    }

private int GetPageIndex(double yOffset)
    {
        if (PageLayout.PageBodyHeight != 0.0)
        {
            return (int)((yOffset + PageLayout.GridCellSize.Height / 2.0) / PageLayout.PageBodyHeight);
        }
        return 0;
    }

private void AddItemToAppropriatePage(IWhiteboardItem item)
    {
        _pageManager.AddItemToAppropriatePage(item);
        UpdateGridRestrictedAreaForItem(item);
    }

private void HandleItemGotFocus(IWhiteboardItem item)
    {
        WorksheetContent.HandleItemGotFocus(item);
        ChangePageLayoutAndGridAreaIfNeeded(item);
        IWhiteboardItem activeDescendant = WorksheetContent.ActiveDescendant;
        if (ItemManager.SmartDescendantsSatisfyingCondition(item, ItemManager.IsSuppressBringIntoView).IsNullOrEmpty())
        {
            // Release IL tests activeDescendant != item first, so the BringIntoView(item) case is the else branch.
            if (activeDescendant != item)
            {
                if (ItemManager.IsItemLoaded(activeDescendant))
                {
                    VisualHelper.BringIntoView(item, ItemManager.TransformBoundsToAncestor(activeDescendant, item, new Rect(ItemManager.GetRenderSize(activeDescendant))));
                }
            }
            else
            {
                VisualHelper.BringIntoView(item);
            }
        }

        SetActivePage(item);
    }

private void SetActivePage(IWhiteboardItem activeItem)
    {
        ActivePage = _pageManager.GetItemPage(activeItem);
        if (DebugTools.DevAssert(ActivePage.PageBody.WhiteboardItems.Contains(activeItem), null).Passed)
        {
            ActivePage.PageBody.ActiveItem = activeItem;
        }
    }

[global::Quire.Mirror.MirrorStub]
[global::Quire.Mirror.MirrorBlocked("Three measured shapes (this round). Natural source: first difference at #9; Mathcad allocates DisplayClass530_1 before reading area.ActiveItem (calls differ at #25). Captured local in its own nested block: field accesses differ at #10. Pattern variable for area: field accesses differ at #4 and type operations at #2.")]
private void ChangePageLayoutAndGridAreaIfNeeded(global::Quire.Controls.Core.IWhiteboardItem item) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

 private void RemoveActiveSectionItemAndRestoreInsertionPoint(global::Quire.Controls.Core.IWhiteboardItem item, global::System.Windows.Point insertionPoint)
    {
        if (!IsContentActive)
        {
            using (new CommandScope(new CompoundCommand()))
            {
                ActiveSection.RemoveItem(item);
                return;
            }
        }

        _model.RemoveItem(item);
        ItemManager.ExecuteOnUnload(item, () => InsertionPoint = insertionPoint);
    }

    private void SetupDefaultPageLayout()
    {
        DisplayGrid = true;
        DisplayFrame = false;
        DisplayHeaderFrame = false;
        DisplayFooterFrame = false;
        IsSolveBlockLabelVisible = true;
        WidthWithNonprintableSpace = PageLayout.PageBodyWidth;
        WorksheetContent.ContentAreaWidth = PageLayout.PageBodyWidth;
        WorksheetContent.BoundDirectionalMoveByContentWidth = true;
        Header.IsCrosshairVisible = false;
        Footer.IsCrosshairVisible = false;
        WorksheetPageLayoutMode = PageLayoutMode.PageMode;
        PageLayout.GridCellSizeChanged += (Size oldSize, Size newSize) =>
        {
            _worksheetGrid.GridCellSize = newSize;
            using (new CommandScope(new CompoundCommand()))
            {
                foreach (IWhiteboardItem item in WorksheetItems.ToList())
                {
                    Point itemLocation = WorksheetContent.GetItemLocation(item);
                    Point value = new Point(itemLocation.X / oldSize.Width, itemLocation.Y / oldSize.Height);
                    ItemManager.SetItemWorksheetLocation(item, _worksheetGrid.ConvertGridCoordinatesToDips(value));
                }
            }
            if (ActiveSection.IsCrosshairVisible)
            {
                IRestrictedAreaAlignmentGrid worksheetGrid = _worksheetGrid;
                Point insertionPoint = InsertionPoint;
                double num = insertionPoint.X / oldSize.Width;
                insertionPoint = InsertionPoint;
                InsertionPoint = worksheetGrid.ConvertGridCoordinatesToDips(new Point(num, insertionPoint.Y / oldSize.Height));
            }
            foreach (IWorksheetPageBreak pageBreak in PageBreaks.ToList())
            {
                Point itemLocation2 = WorksheetContent.GetItemLocation(pageBreak);
                Point pageBreakPosition = new Point(itemLocation2.X / oldSize.Width, itemLocation2.Y / oldSize.Height);
                WorksheetContent.SetItemLocation(pageBreak, _worksheetGrid.ConvertGridCoordinatesToDips(pageBreakPosition));
            }
            WorksheetItems.Where((IWhiteboardItem item) => item is ICollapsibleAreaControl).Each((IWhiteboardItem area) =>
            {
                ((ICollapsibleAreaControl)area).GridCellSizeChangedAction = () =>
                {
                    IList<WhiteboardItemSizeChangedEventHandler> sizeChangedHandlers = _itemSizeChangedHandlerMap[area];
                    _itemSizeChangedHandlerMap[area].Each((WhiteboardItemSizeChangedEventHandler handler) =>
                    {
                        ItemManager.UnhookSizeChanged(area, handler);
                    });
                    Size size = ItemManager.GetSize(area);
                    double height = size.Height * newSize.Height / oldSize.Height;
                    ItemManager.SetHeight(area, height);
                    ItemManager.ExecuteInBackground(() =>
                    {
                        sizeChangedHandlers.Each((WhiteboardItemSizeChangedEventHandler handler) =>
                        {
                            ItemManager.HookupSizeChanged(area, handler);
                        });
                        UpdateGridRestrictedAreaForItem(area);
                    }, asynch: true);
                };
            });
        };
        PageLayout.HeaderFooterGridCellSizeChanged += (Size oldSize, Size newSize) =>
        {
            Header.GridCellSize = newSize;
            Footer.GridCellSize = newSize;
            Header.UpdateItemLocationsAfterGridSizeChanged(oldSize);
            Footer.UpdateItemLocationsAfterGridSizeChanged(oldSize);
            if (Header.IsCrosshairVisible || Footer.IsCrosshairVisible)
            {
                Point insertionPoint = InsertionPoint;
                double num = insertionPoint.X / oldSize.Width * newSize.Width;
                insertionPoint = InsertionPoint;
                InsertionPoint = new Point(num, insertionPoint.Y / oldSize.Height * newSize.Height);
            }
        };
        PageLayout.WorksheetRecreateSuggested += RecreateDocumentAfterPageSizeChange;
        PageLayout.PropertyChanged += (object? sender, PropertyChangedEventArgs args) =>
        {
            switch (args.PropertyName)
            {
                case "PageBodyHeight":
                    UpdateWorksheetGridSize();
                    break;
                case "PageBodyWidth":
                    WidthWithNonprintableSpace = PageLayout.PageBodyWidth;
                    WorksheetContent.ContentAreaWidth = PageLayout.PageBodyWidth;
                    break;
                case "PageOrientation":
                case "GridSize":
                case "PageSize":
                case "PageMargin":
                    UpdateWorksheetHeight();
                    UpdateHeaderFooterTops();
                    break;
            }
        };
        ActiveSection = WorksheetContent;
        WorksheetContent.InsertionPoint = PageLayout.InitialInsertionPoint;
    }

private void SetupCommandBindings()
    {
        CreateCommandBinding(EditingCommands.MoveDownByLine, (object param) =>
        {
            DirectionalMoveHandler(Direction.Down);
        }, (object param) => CanMoveInDirection(Direction.Down));
        CreateCommandBinding(EditingCommands.MoveUpByLine, (object param) =>
        {
            DirectionalMoveHandler(Direction.Up);
        }, (object param) => CanMoveInDirection(Direction.Up));
        CreateCommandBinding(EditingCommands.MoveRightByCharacter, (object param) =>
        {
            DirectionalMoveHandler(Direction.Right);
        });
        CreateCommandBinding(EditingCommands.MoveLeftByCharacter, (object param) =>
        {
            DirectionalMoveHandler(Direction.Left);
        });
        CreateCommandBinding(EditingCommands.Delete, (object param) =>
        {
            HandleDelete();
        });
        CreateCommandBinding(EditingCommands.Backspace, (object param) =>
        {
            HandleBackspace();
        });
        CreateCommandBinding(EditingCommands.EnterParagraphBreak, (object param) =>
        {
            HandleEnter();
        });
        CreateCommandBinding(EditingCommands.TabForward, (object param) =>
        {
            HandleTab((FocusNavigationDirection)0);
        });
        CreateCommandBinding(EditingCommands.TabBackward, (object param) =>
        {
            HandleTab((FocusNavigationDirection)1);
        });
        CreateCommandBinding(EquationCommands.InsertOperator, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquation(cmd, param);
        }, CanInsertOperator);
        CreateCommandBinding(EquationCommands.InsertEvaluation, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquation(cmd, param);
        }, (object param) => CanCreateControlOfType<IEquationControl>());
        CreateCommandBinding(EquationCommands.InsertSymbolicEvaluation, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquation(cmd, param);
        }, (object param) => CanCreateControlOfType<IEquationControl>());
        CreateCommandBinding(EquationCommands.InsertValue, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquation(cmd, param);
        }, (object param) => CanCreateControlOfType<IEquationControl>());
        CreateCommandBinding(EquationCommands.InsertId, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquation(cmd, param);
        }, (object param) => CanCreateControlOfType<IEquationControl>());
        CreateCommandBinding(EquationCommands.InsertMatrix, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquation(cmd, param);
        }, (object param) => CanCreateControlOfType<IEquationControl>());
        CreateCommandBinding(EquationCommands.InsertInputControl, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquationWithInputControl(cmd, param as InputControlTypes?);
        }, (object param) => CanCreateInputControlOfType<IEquationControl>(param as InputControlTypes?));
        CreateCommandBinding(EquationCommands.InsertFunction, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquation(cmd, param);
        }, (object param) => CanCreateControlOfType<IEquationControl>());
        CreateCommandBinding(EquationCommands.InsertString, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquation(cmd, param);
        }, (object param) => CanCreateControlOfType<IEquationControl>());
        CreateCommandBinding(EquationCommands.InsertKeyword, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquation(cmd, param);
        }, (object param) => CanCreateControlOfType<IEquationControl>());
        CreateCommandBinding(EquationCommands.InsertModifier, (RoutedCommand cmd, object param) =>
        {
            CreateNewEquation(cmd, param);
        }, (object param) => CanCreateControlOfType<IEquationControl>());
        CreateCommandBinding(OleBaseComponentCommands.NewOleComponentExpression, (object param) =>
        {
            CreateNewEquation(param as string);
        });
        CreateCommandBinding(WorksheetCommands.NewMathRegion, (object param) =>
        {
            CreateNewEquation(param as string);
        }, (object param) => CanCreateControlOfType<IEquationControl>());
        CreateCommandBinding(WorksheetCommands.NewImageRegion, (object param) =>
        {
            CreateImageControl();
        }, (object param) => CanCreateControlOfType<IImageControl>());
        CreateCommandBinding(WorksheetCommands.NewImageRegionFromPath, (object param) =>
        {
            CreateImageControl(param as string);
        }, (object param) => CanCreateControlOfType<IImageControl>());
        CreateCommandBinding(WorksheetCommands.NewTextRegion, (object param) =>
        {
            CreateTextboxControl(param as string);
        }, (object param) => CanCreateControlOfType<IRichTextBase>());
        CreateCommandBinding(WorksheetCommands.NewPlot, (object param) =>
        {
            CreateXYPlotControl(param as XyEquation);
        }, (object param) => CanCreateControlOfType<IPlotControl>());
        CreateCommandBinding(WorksheetCommands.NewPolarPlot, (object param) =>
        {
            CreatePolarPlotControl(param as XyEquation);
        }, (object param) => CanCreateControlOfType<IPlotControl>());
        CreateCommandBinding(WorksheetCommands.NewContourPlot, (object param) =>
        {
            CreateContourPlotControl(param as XyzEquation);
        }, (object param) => CanCreateControlOfType<IPlotControl>());
        CreateCommandBinding(WorksheetCommands.New3DPlot, (object param) =>
        {
            Create3DPlotControl(param as XyzEquation);
        }, (object param) => CanCreateControlOfType<IPlotControl>());
        CreateCommandBinding(WorksheetCommands.NewSpecTable, (object param) =>
        {
            CreateSpecTableControl(param);
        }, (object param) => CanCreateControlOfType<ISpecTableControl>());
        CreateCommandBinding(WorksheetCommands.NewSolveBlock, (object param) =>
        {
            CreateSolveBlockControl();
        }, (object param) => CanCreateControlOfType<ISolveBlockControl>());
        CreateCommandBinding(WorksheetCommands.NewExcelComponent, (object param) =>
        {
            CreateExcelComponentControl();
        }, (object param) => CanCreateExcelComponent());
        CreateCommandBinding(WorksheetCommands.InsertOleObject, (object param) =>
        {
            CreateOleObjectControl(param as OleObjectControlCreationMethod);
        }, (object param) => CanCreateOleObjectControl());
        CreateCommandBinding(WorksheetCommands.NewChartComponent, (object param) =>
        {
            CreateChartComponentControl();
        }, (object param) => CanCreateChartComponent());
        CreateCommandBinding(WorksheetCommands.NewCollapsibleArea, (object param) =>
        {
            CreateCollapsibleAreaControl();
        }, (object param) => CanCreateControlOfType<ICollapsibleAreaControl>());
        CreateCommandBinding(WorksheetCommands.NewParagraph, (object param) =>
        {
            CreateTextBlockControl(param as string);
        }, (object param) => CanCreateParagraphControl());
        CreateCommandBinding(WorksheetCommands.NewIncludeRegion, (object param) =>
        {
            CreateIncludeControl(param as string);
        }, (object param) => CanCreateControlOfType<IIncludeWorksheetControl>());
        CreateCommandBinding(WorksheetCommands.NewFileNameRegion, (object param) =>
        {
            CreateFileNameControl();
        }, (object param) => CanCreateFileSpecificRegion<IFileNameControl>());
        CreateCommandBinding(WorksheetCommands.NewFilePathRegion, (object param) =>
        {
            CreateFilePathControl();
        }, (object param) => CanCreateFileSpecificRegion<IFilePathControl>());
        CreateCommandBinding(WorksheetCommands.NewSavedDateRegion, (object param) =>
        {
            CreateSavedDateControl(param as string);
        }, (object param) => CanCreateSavedDateControl());
        CreateCommandBinding(WorksheetCommands.NewPageNumberRegion, (object param) =>
        {
            CreatePageNumberControl(param as string);
        }, (object param) => CanCreatePageNumberControl());
        CreateCommandBinding(WorksheetCommands.NewPageBreak, (object param) =>
        {
            InsertPageBreak();
        }, (object param) => CanCreateControlOfType<IWorksheetPageBreak>());
        CreateCommandBinding(WorksheetCommands.RemoveFileNameRegion, (object param) =>
        {
            RemoveRegionOfType<IFileNameControl>();
        }, (object param) => CanRemoveRegionOfType<IFileNameControl>());
        CreateCommandBinding(WorksheetCommands.RemoveFilePathRegion, (object param) =>
        {
            RemoveRegionOfType<IFilePathControl>();
        }, (object param) => CanRemoveRegionOfType<IFilePathControl>());
        CreateCommandBinding(WorksheetCommands.RemoveSavedDateRegion, (object param) =>
        {
            RemoveRegionOfType<ISavedDateControl>();
        }, (object param) => CanRemoveRegionOfType<ISavedDateControl>());
        CreateCommandBinding(WorksheetCommands.RemovePageNumberRegion, (object param) =>
        {
            RemoveRegionOfType<IPageNumberControl>();
        }, (object param) => CanRemoveRegionOfType<IPageNumberControl>());
        CreateCommandBinding(WhiteboardCommands.DeleteActiveItem, (object param) =>
        {
            DeleteActiveItem();
        }, (object param) => CanDeleteActiveItem());
        CreateCommandBinding(WhiteboardCommands.DeleteSelectedItems, (object param) =>
        {
            DeleteSelectedItems();
        }, (object param) => CanDeleteSelectedItems());
        CreateCommandBinding(WhiteboardCommands.DeleteActiveOrSelectedItems, (object param) =>
        {
            DeleteActiveOrSelectedItems();
        }, (object param) => CanDeleteActiveOrSelectedItems());
        CreateCommandBinding(WorksheetCommands.TogglePageLayout, (object param) =>
        {
            WorksheetPageLayoutMode = (PageLayoutMode)param;
        }, (object param) => CanTogglePageLayout(param));
        CreateCommandBinding(WorksheetCommands.ControlEnterContextCommand, (object param) =>
        {
            HandleControlEnter();
        });
        CreateCommandBinding(WhiteboardCommands.SelectAllRegions, (object param) =>
        {
            HandleSelectAll();
        });
        CreateCommandBinding(WorksheetCommands.GotoPage, (object param) =>
        {
            HandleGoToPage(param);
        }, (object param) => CanGotopage(param));
        CreateCommandBinding(ApplicationCommands.Copy, (object param) =>
        {
            CopySelection();
        }, (object param) => CanCopySelection());
        CreateCommandBinding(ApplicationCommands.Cut, (object param) =>
        {
            CutSelection();
        }, (object param) => CanCutSelection());
        CreatePreviewCommandBinding(ApplicationCommands.Paste, (object param) =>
        {
            Paste();
        }, (object param) => CanPaste());
        CreateCommandBinding(WorksheetCommands.InsertSpace, (object param) =>
        {
            InsertSpace(param as int?);
        }, (object param) => CanInsertSpace());
        CreateCommandBinding(WorksheetCommands.RemoveSpaceBelow, (object param) =>
        {
            RemoveSpace(param as int?, Direction.Down);
        }, (object param) => CanRemoveSpace(Direction.Down));
        CreateCommandBinding(WorksheetCommands.RemoveSpaceAbove, (object param) =>
        {
            RemoveSpace(param as int?, Direction.Up);
        }, (object param) => CanRemoveSpace(Direction.Up));
        CreateCommandBinding(WorksheetCommands.InsertPage, (object param) =>
        {
            InsertSpace(LinesPerPage);
        }, (object param) => CanInsertSpace());
        CreateCommandBinding(WorksheetCommands.ToggleShowGrid, (object param) =>
        {
            ToggleShowGrid();
        });
        CreateCommandBinding(WorksheetCommands.ToggleSolveBlockLabelsVisibilityCommand, (object param) =>
        {
            ToggleIsSolveBlockLabelVisible();
        }, (object param) => CanToggleIsSolveBlockLabelVisible());
        CreateCommandBinding(WorksheetCommands.ShowMajorGridlinesCommand, (object param) =>
        {
            ToggleShowMajorGridlines();
        });
        CreateCommandBinding(WorksheetCommands.ToggleShowFrame, (object param) =>
        {
            ToggleShowFrame();
        });
        CreateCommandBinding(EquationCommands.Commit, (object param) =>
        {
            Evaluate();
        });
        CreateCommandBinding(EquationCommands.ToggleHideFromCalculationContext, (object param) =>
        {
            ToggleHideFromCalculationContext();
        }, (object param) => CanToggleHideFromCalculationContext());
        CreateCommandBinding(WorksheetCommands.GoToFirstError, (object param) =>
        {
            GoToFirstError();
        }, (object param) => ErrorCanTraceBackward());
        CreateCommandBinding(WorksheetCommands.GoToPreviousError, (object param) =>
        {
            GoToPreviousError();
        }, (object param) => ErrorCanTraceBackward());
        CreateCommandBinding(WorksheetCommands.GoToLastError, (object param) =>
        {
            GoToLastError();
        }, (object param) => ErrorCanTraceForward());
        CreateCommandBinding(WorksheetCommands.GoToNextError, (object param) =>
        {
            GoToNextError();
        }, (object param) => ErrorCanTraceForward());
        CreateCommandBinding(WorksheetCommands.StopRunningCalculations, (object param) =>
        {
            HandleStopRunningCalculations();
        });
        CreateCommandBinding(WorksheetCommands.RecalculateWorksheet, (object param) =>
        {
            FireRecalculateAll();
        });
        CreateCommandBinding(WorksheetCommands.CalculateNow, (object param) =>
        {
            FireCalculateNow();
        });
        CreateCommandBinding(WorksheetCommands.ToggleAutoCalculation, (object param) =>
        {
            HandleToggleAutoCalculation((bool)param);
        });
        CreateCommandBinding(WorksheetCommands.RemoveAnnotations, (object param) =>
        {
            HandleRemoveAnnotations();
        }, (object param) => RemoveAnnotationsCanExecute());
        CreateCommandBinding(WhiteboardCommands.SeparateOverlappedItemsVertically, (object param) =>
        {
            SeparateOverlappedItems(Dimension.Vertical);
        }, (object param) => CanSeparateOverlappedItems(Dimension.Vertical));
        CreateCommandBinding(WhiteboardCommands.SeparateOverlappedItemsHorizontally, (object param) =>
        {
            SeparateOverlappedItems(Dimension.Horizontal);
        }, (object param) => CanSeparateOverlappedItems(Dimension.Horizontal));
        CreateCommandBinding(IORegionCommands.ToggleInputRegion, (object param) =>
        {
            ToggleInputRegions();
        }, (object param) => CanToggleRegionsAsInput());
        CreateCommandBinding(IORegionCommands.ToggleOutputRegion, (object param) =>
        {
            ToggleOutputRegions();
        }, (object param) => CanToggleRegionsAsOutput());
        CreateCommandBinding(EditingCommands.MoveUpByPage, (object param) =>
        {
            PageUp();
        });
        CreateCommandBinding(EditingCommands.MoveDownByPage, (object param) =>
        {
            PageDown();
        });
        CreateCommandBinding(RichTextBase.AddToDictionaryCommand, (object param) =>
        {
            HandleAddToDictionary();
        }, (object param) => CanAddToDictionary());
        CreateCommandBinding(RichTextBase.TextStyleCreateFromCommand, (object param) =>
        {
            HandleCreateStyleFrom();
        }, (object param) => CanCreateStyleFrom());
        CreateCommandBinding(RegionCommands.TagCommand, (object param) =>
        {
            HandleBookmarkTag();
        }, (object param) => CanBookmarkTag());
        CreateCommandBinding(RegionCommands.RemoveTagCommand, (object param) =>
        {
            HandleRemoveBookmarkTag();
        }, (object param) => CanRemoveBookmarkTag());
        CreateCommandBinding(WorksheetCommands.EditHeader, (object param) =>
        {
            ToggleHeaderActivation();
        });
        CreateCommandBinding(WorksheetCommands.EditFooter, (object param) =>
        {
            ToggleFooterActivation();
        });
    }

private void ToggleHeaderActivation()
    {
        if (!IsHeaderActive)
        {
            ActivateHeader();
        }
        else
        {
            ActivateContent();
        }
    }

private void ToggleFooterActivation()
    {
        if (!IsFooterActive)
        {
            ActivateFooter();
        }
        else
        {
            ActivateContent();
        }
    }

public bool IsRegionBorderShown
    {
        get
        {
            return _isRegionBorderShown;
        }
        set
        {
            if (_isRegionBorderShown == value)
            {
                return;
            }
            _isRegionBorderShown = value;
            OnPropertyChanged("IsRegionBorderShown");
        }
    }

public void UpdateIsRegionBorderShownState()
{
    if (SelectedDescendants.Any())
    {
        List<DependencyObject> selectedDescendants = SelectedDescendants.OfType<DependencyObject>().ToList();
        IsRegionBorderShown = selectedDescendants.Count > 0 && (selectedDescendants?.All((DependencyObject region) =>
        {
            if (region is ICollapsibleAreaControl collapsibleArea)
            {
                return collapsibleArea.IsBorderVisible;
            }
            return RegionBorder.GetRegionBorder(region)?.BorderVisibility ?? false;
        })).Value;
    }
    else if (ActiveDescendant is ICollapsibleAreaControl collapsibleArea)
    {
        IsRegionBorderShown = collapsibleArea.IsBorderVisible;
    }
    else if (ActiveDescendant is PlotControlBase plotControl)
    {
        PlotItem plotItem = (Keyboard.FocusedElement as DependencyObject)?.TryFindAncestorIncludingSelf<PlotItem>();
        bool showPlotItemBorder = plotItem?.DataContext is IPlotItemWithToggleableBorder && plotItem.TryFindAncestorIncludingSelf<PlotControlBase>() == plotControl;
        if (showPlotItemBorder)
        {
            IsRegionBorderShown = plotItem.IsBorderVisible;
            return;
        }
        IWhiteboardItem activeDescendant = ActiveDescendant;
        DependencyObject dependencyObject = activeDescendant as DependencyObject;
        RegionBorder regionBorder = null;
        if (dependencyObject != null)
        {
            regionBorder = RegionBorder.GetRegionBorder(dependencyObject);
        }
        IsRegionBorderShown = regionBorder?.BorderVisibility ?? false;
    }
    else
    {
        IWhiteboardItem activeDescendant = ActiveDescendant;
        DependencyObject dependencyObject = activeDescendant as DependencyObject;
        RegionBorder regionBorder = null;
        if (dependencyObject != null)
        {
            regionBorder = RegionBorder.GetRegionBorder(dependencyObject);
        }
        IsRegionBorderShown = regionBorder?.BorderVisibility ?? false;
    }
}

public void HandleSetCurrentProofingLanguage(CultureInfo culture)
    {
        CurrentProofingLanguage = XmlLanguageHelper.ConvertCultureInfoToXmlLanguage(culture);
    }

public void OnRequestRestoreInsertionPoint(IWorksheetControl worksheetControl, RoutedEventArgs eventArgs)
    {
        Activate(worksheetControl);
        eventArgs.Handled = true;
    }

    public void Activate(global::Quire.Controls.Worksheet.IWorksheetControl worksheetControl)
    {
        if (ActiveDescendant != null)
        {
            ItemManager.SuppressBringIntoViewIfNeededAndExecute(ActiveDescendant, () =>
            {
                ActiveDescendant.Activate(isActive: true);
            }, suppressBringToView: true);
        }
        else if (PageManager.VisiblePages.IsNotEmpty())
        {
            if (PageManager.VisiblePages.Contains(ActivePage))
            {
                IWorksheetPageSection pageSection;
                IWhiteboardControl activePageSectionWhiteboardControl;
                if (IsHeaderActive)
                {
                    IHeaderFooterControl headerSection = ((ActiveSection == FirstPageHeader) ? FirstPageHeader : Header);
                    pageSection = headerSection;
                    activePageSectionWhiteboardControl = headerSection;
                }
                else if (IsFooterActive)
                {
                    IHeaderFooterControl footerSection = ((ActiveSection == FirstPageFooter) ? FirstPageFooter : Footer);
                    pageSection = footerSection;
                    activePageSectionWhiteboardControl = footerSection;
                }
                else
                {
                    DebugTools.DevAssert(IsContentActive, null);
                    pageSection = ActivePage.PageBody;
                    activePageSectionWhiteboardControl = ActivePage.PageBody;
                }
                VisualHelper.SuppressBringIntoViewAndExecute(pageSection, () =>
                {
                    activePageSectionWhiteboardControl.ActivateWhiteboard(isActive: true);
                });
            }
            else
            {
                WorksheetVisiblePages.PassFocusToPagesAncestor(worksheetControl);
            }
        }
    }

private bool CanAddToDictionary()
    {
        if (ActiveDescendant is ISpellCheckRegion spellCheckRegion)
        {
            return spellCheckRegion.CanAddToDictionary();
        }
        return false;
    }

 private void HandleAddToDictionary()
    {
        if (ActiveDescendant is ISpellCheckRegion spellCheckRegion)
        {
            new AddWordToDictionaryCommand(this, spellCheckRegion.GetWordToAddToDictionary()).Execute();
        }
    }

private void HandleCreateStyleFrom()
{
    TextFormat textFormat = ((IRichTextWithEmbeddedItem)ActiveDescendant).CurrentTextFormat.Clone();
    if (ActiveDescendant is IRichTextWithEmbeddedItem richTextWithEmbeddedItem && richTextWithEmbeddedItem.Document.Blocks.FirstBlock is System.Windows.Documents.Paragraph paragraph)
    {
        textFormat.TextIndent = paragraph.TextIndent;
        if (paragraph.Inlines?.Count > 0)
        {
            if (paragraph.Inlines.FirstInline.TextDecorations?.Count > 0)
            {
                textFormat.TextDecorations = paragraph.Inlines.FirstInline.TextDecorations;
            }
        }

        if (richTextWithEmbeddedItem.Document.Background != null && textFormat.Background == null)
        {
            textFormat.Background = richTextWithEmbeddedItem.Document.Background;
        }
    }

    if (ActiveDescendant is IRichTextWithEmbeddedItem richTextWithEmbeddedItem2 && richTextWithEmbeddedItem2.Document.Blocks.LastBlock is System.Windows.Documents.List list)
    {
        textFormat.MarkerStyle = list.MarkerStyle;
        textFormat.TextAlignment = list.ListItems.LastListItem.Blocks.FirstBlock.TextAlignment;
        if (list.ListItems.LastListItem.Blocks.FirstBlock is System.Windows.Documents.Paragraph paragraph2)
        {
            textFormat.TextIndent = paragraph2.TextIndent;
        }
    }

    ((IRichTextWithEmbeddedItem)ActiveDescendant).CurrentTextFormat.StyleKey = _textStylesManager.StyleCreateRequest(textFormat);
}

private bool CanCreateStyleFrom()
    {
        if (ActiveDescendant is RichTextBase richTextBase)
        {
            List<Run> list = richTextBase.Selection.EnumerateRunsInRange().ToList();
            if (list.Count() > 1)
            {
                for (int i = 1; i < list.Count; i++)
                {
                    if (!RichTextBase.compareRuns(list[0], list[i]))
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        return false;
    }

public void RefreshDictionary()
    {
        WorksheetContent.WhiteboardItems.Concat(Header.WhiteboardItems).Concat(Footer.WhiteboardItems).Concat(FirstPageHeader.WhiteboardItems)
            .Concat(FirstPageFooter.WhiteboardItems)
            .GetRegionsOfType<ISpellCheckRegion>()
            .Each((ISpellCheckRegion region) => region.RefreshDictionary());
    }

internal bool AddWordToDictionary(string word)
    {
        if (!DictionaryHelper.AddWordToDictionary(word))
        {
            return false;
        }
        RefreshDictionary();
        FireDictionaryUpdated();
        return true;
    }

internal void RemoveFromDictionary(string word)
    {
        if (!DictionaryHelper.RemoveFromDictionary(word))
        {
            return;
        }
        RefreshDictionary();
        FireDictionaryUpdated();
    }

public event global::System.Action DictionaryUpdated;

private void FireDictionaryUpdated()
    {
        DictionaryUpdated?.Invoke();
    }

private bool CanInsertOperator(object operatorName)
    {
        IWhiteboardItemContainer addableContainerControl = GetAddableContainerControl();
        if (addableContainerControl == null)
        {
            return false;
        }
        if (!CanCreateControlOfType<IEquationControl>(addableContainerControl))
        {
            return false;
        }
        Type containerType = addableContainerControl.GetType();
        return !_operatorExclusionMap.Any((KeyValuePair<Type, IEnumerable<string>> pair) => pair.Key.IsAssignableFrom(containerType) && pair.Value.Contains(operatorName));
    }

    private void MoveByPage(Direction direction)
    {
        if (direction != Direction.Up && direction != Direction.Down)
        {
            return;
        }
        if (!IsContentActive)
        {
            return;
        }
        if (SelectedDescendants.Any())
        {
            return;
        }
        IWorksheetPage activePage = ActivePage;
        Rect mainScrollViewerBounds;
        IScrollInfo scrollViewerRect = VisualHelper.GetScrollViewerRect(activePage, out mainScrollViewerBounds);
        if (scrollViewerRect == null)
        {
            DebugTools.FailAssertion("ScrollViewer is null.");
            return;
        }
        IWorksheetControl worksheetControl = VisualHelper.FindWorksheetControlAncestor(activePage);
        Point insertionPoint = GetDescendantInsertionPoint();
        double viewportY = VisualHelper.TranslateWorksheetLocationToScrollViewport(scrollViewerRect, worksheetControl, insertionPoint.Y);
        if (viewportY.IsLessThanOrEqual(mainScrollViewerBounds.Top) || viewportY.IsGreaterThanOrEqual(mainScrollViewerBounds.Bottom))
        {
            viewportY = direction == Direction.Up ? mainScrollViewerBounds.Bottom : mainScrollViewerBounds.Top;
        }
        double scrollDistance = direction == Direction.Up ? mainScrollViewerBounds.Top : scrollViewerRect.ExtentHeight - mainScrollViewerBounds.Bottom;
        double pageDistance = scrollDistance.IsGreaterThan(mainScrollViewerBounds.Height) ? mainScrollViewerBounds.Height : scrollDistance;
        if (direction == Direction.Up)
        {
            pageDistance = -pageDistance;
        }
        double targetViewportY = viewportY + pageDistance;
        double worksheetY = VisualHelper.TranslateScrollViewportLocationToWorksheet(scrollViewerRect, worksheetControl, targetViewportY, direction);
        Point nearestInsertionPoint = _worksheetGrid.GetNearestInsertionPointIgnoringRestrictedAreas(new Point(insertionPoint.X, worksheetY));
        if (nearestInsertionPoint.Y.IsGreaterThanOrEqual(_worksheetGrid.GridArea.Height, double.NaN))
        {
            nearestInsertionPoint.Y = _worksheetGrid.GridArea.Height - PageLayout.GridCellSize.Height;
        }
        if (nearestInsertionPoint.Y.IsLessThan(0.0))
        {
            nearestInsertionPoint.Y = 0.0;
        }
        if (direction == Direction.Up)
        {
            scrollViewerRect.PageUp();
        }
        else
        {
            scrollViewerRect.PageDown();
        }
        if (nearestInsertionPoint.Y == insertionPoint.Y)
        {
            return;
        }
        InsertionPoint = nearestInsertionPoint;
        IWhiteboardItem activeDescendant = ActiveDescendant;
        if (activeDescendant != null && !(activeDescendant is IWhiteboardControl))
        {
            activeDescendant.NavigateIntoItem(direction);
        }
    }

private bool CanSeparateOverlappedItems(global::Quire.Dimension dimension)
{
    if (!IsContentActive)
    {
        return false;
    }
    if (ActiveItem != null)
    {
        return false;
    }

    INotifyCollectionRangeChanged<IWhiteboardItem> selectedItems = SelectedItems.Any()
        ? SelectedItems
        : WorksheetItems;
    IEnumerable<IWhiteboardItem> items = selectedItems;
    if (items.OfType<IWhiteboardControl>().Any(control => control.CanSeparateOverlappedItems(dimension)))
    {
        return true;
    }
    if (dimension == Dimension.Horizontal)
    {
        items = items.Where(item => !IsPageWideSizablePredicate(item));
    }
    return ItemsOverlapped(items);
}

private void SeparateOverlappedItems(global::Quire.Dimension dimension)
    {
        INotifyCollectionRangeChanged<IWhiteboardItem> selectedItems = SelectedItems.Any() ? SelectedItems : WorksheetItems;
        IEnumerable<IWhiteboardItem> items = selectedItems;
        IEnumerable<IWhiteboardItem> itemsToSeparate = items;
        if (dimension == Dimension.Horizontal)
        {
            itemsToSeparate = itemsToSeparate.Where(item => !IsPageWideSizablePredicate(item));
        }

        using (new CommandScope("Separate Overlapped Items"))
        {
            items.OfType<IWhiteboardControl>()
                .Where(control => control.CanSeparateOverlappedItems(dimension))
                .ToList()
                .Each(control => control.SeparateOverlappedItems(dimension));
            new SeparateOverlappedItemsCommand(this, itemsToSeparate, dimension).Execute();
        }
    }

private void SetupHeaderFooter()
    {
        Header = ControlCreator.CreateHeaderFooterControl(PageLayout.HeaderFooterGridCellSize, HeaderFooterRole.Header);
        Footer = ControlCreator.CreateHeaderFooterControl(PageLayout.HeaderFooterGridCellSize, HeaderFooterRole.Footer);
        FirstPageHeader = ControlCreator.CreateHeaderFooterControl(PageLayout.HeaderFooterGridCellSize, HeaderFooterRole.Header);
        FirstPageFooter = ControlCreator.CreateHeaderFooterControl(PageLayout.HeaderFooterGridCellSize, HeaderFooterRole.Footer);
        PageLayout.HeaderFooterGridCellSizeChanged += Header.GridCellSizeChangedHandler;
        PageLayout.HeaderFooterGridCellSizeChanged += Footer.GridCellSizeChangedHandler;
        PageLayout.HeaderFooterGridCellSizeChanged += FirstPageHeader.GridCellSizeChangedHandler;
        PageLayout.HeaderFooterGridCellSizeChanged += FirstPageFooter.GridCellSizeChangedHandler;
        Header.Activated += () => ActiveSection = Header;
        Footer.Activated += () => ActiveSection = Footer;
        FirstPageHeader.Activated += () => ActiveSection = FirstPageHeader;
        FirstPageFooter.Activated += () => ActiveSection = FirstPageFooter;
        Action<Direction, bool> navigateOut = (direction, navigateByPage) =>
        {
            if (!navigateByPage)
            {
                HandleHeaderFooterNavigation(direction);
            }
            else if (direction == Direction.Up)
            {
                HandleHeaderFooterPageUp();
            }
            else
            {
                HandleHeaderFooterPageDown();
            }
        };
        Header.NavigateOutOfHeaderFooter += navigateOut;
        Footer.NavigateOutOfHeaderFooter += navigateOut;
        FirstPageHeader.NavigateOutOfHeaderFooter += navigateOut;
        FirstPageFooter.NavigateOutOfHeaderFooter += navigateOut;
        Header.PropertyChanged += HandleHeaderPropertyChanged;
        Footer.PropertyChanged += HandleFooterPropertyChanged;
        FirstPageHeader.PropertyChanged += HandleHeaderPropertyChanged;
        FirstPageFooter.PropertyChanged += HandleFooterPropertyChanged;
    }

private global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> ItemsInRelativeBounds(global::System.Windows.Rect bounds, object boundsRelativeTo)
    {
        List<IWhiteboardItem> itemsInBounds = new List<IWhiteboardItem>();
        ActiveSection.WhiteboardItems.Each((IWhiteboardItem item) =>
        {
            Rect itemBounds = new Rect(ItemManager.GetDesiredSize(item));
            Rect transformedBounds = VisualHelper.TransformBounds(item, boundsRelativeTo, itemBounds);
            if (bounds.IntersectsWith(transformedBounds))
            {
                itemsInBounds.Add(item);
            }
        });
        return itemsInBounds;
    }

private global::Quire.Controls.Core.IWhiteboardItem FindNextItemForTabNavigation(global::System.Windows.Input.FocusNavigationDirection direction)
    {
        List<IWhiteboardItem> list = ((ActiveItem == null) ? GetTabNavigatableItems().ToList() : GetTabNavigatableItems(includingActiveItem: true).ToList());
        if (!list.Any((IWhiteboardItem item) => ItemManager.IsTabNavigatable(item)))
        {
            return null;
        }
        if (ActiveItem == null)
        {
            Direction direction2 = ((direction == FocusNavigationDirection.Next) ? Direction.Right : Direction.Left);
            IWhiteboardItem whiteboardItem = _model.FirstItemInDirection(list, direction2, InsertionPoint);
            return whiteboardItem ?? ((direction == FocusNavigationDirection.Next) ? list.First() : list.Last());
        }
        else
        {
            int activeIndex = list.IndexOf(ActiveItem);
            if (activeIndex != -1)
            {
                switch (direction)
                {
                    case FocusNavigationDirection.Next:
                        if (ActiveItem != list.Last())
                        {
                            return list[activeIndex + 1];
                        }
                        return list.First();
                    case FocusNavigationDirection.Previous:
                        if (ActiveItem != list.First())
                        {
                            return list[activeIndex - 1];
                        }
                        return list.Last();
                    default:
                        throw new InvalidOperationException("Tab navigation handles only previous/next directions!");
                }
            }
            if (!IsHeaderActive && !IsFooterActive)
            {
                DebugTools.FailAssertion("ActiveItem exists but is not part of the worksheet items list.");
            }
            return null;
        }
    }

private global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> GetTabNavigatableItems(bool includingActiveItem = false)
{
    // The active-item predicate is written first: Mathcad's closure ordinals follow this source order.
    return includingActiveItem ? WorksheetItems.Where(item => ItemManager.IsTabNavigatable(item) || item == ActiveItem) : WorksheetItems.Where(item => ItemManager.IsTabNavigatable(item));
}

private void ActivateSection(global::Quire.Controls.Worksheet.IWorksheetSection section, global::Quire.Controls.Worksheet.IWorksheetPage page, global::System.Nullable<global::System.Windows.Point> position)
    {
        if (ActiveSection != section)
        {
            ActiveSection.SaveVisualState();
            ActiveSection.ClearVisualState();
        }

        ActivePage = page;
        ActiveSection = section;
        ItemManager.BlockUntilLoaded();
        if (position.HasValue)
        {
            _pageManager.ScrollToPageIfNeeded(page);
            ItemManager.ExecuteOnLoad(page, () =>
            {
                section.InsertionPoint = position.Value;
                section.ActivateWhiteboard(isActive: true);
            });
        }
    }

private void MakeContentActive()
    {
        if (!IsContentActive)
        {
            ActiveSection.SaveVisualState();
            ActiveSection.ClearVisualState();
            ActiveSection = WorksheetContent;
        }
    }

public void SelectItemsInBounds(IWorksheetControl worksheet, Point start, Point end)
    {
        IEnumerable<IWhiteboardItem> itemsInBounds = ItemsInRelativeBounds(new Rect(start, end), worksheet);
        if (itemsInBounds.Any())
        {
            ClearSelection();
            try
            {
                SelectItems(itemsInBounds);
            }
            catch (InvalidOperationException exception)
            {
                DebugTools.FailAssertion(exception.StackTrace, Array.Empty<object>());
            }
            return;
        }
        IWorksheetPageSection section = VisualHelper.FindPageSectionContainingPoint(end, worksheet);
        if (!(section is IWorksheetPageBody))
        {
            return;
        }
        Point translatedPoint = VisualHelper.TranslatePoint(end, worksheet, section);
        IWorksheetPage page = VisualHelper.FindWorksheetPageAncestor(section);
        InsertionPoint = new Point(translatedPoint.X, translatedPoint.Y + PageLayout.PageBodyHeight * Pages.IndexOf(page));
    }

private void HandleDragSelection(global::System.Windows.UIElement originalSource, global::System.Windows.Point position)
{
    IWorksheetControl worksheet = VisualHelper.FindWorksheetControlAncestor(originalSource);
    if (worksheet == null)
    {
        return;
    }

    Point worksheetPosition = VisualHelper.TranslatePoint(position, originalSource, worksheet);
    ControlCreator.CreateSelectionDragger(worksheet, worksheetPosition).DragDone += endPoint =>
    {
        if (!VisualHelper.IsSignificantDistance(worksheetPosition - endPoint))
        {
            return;
        }
        SelectItemsInBounds(worksheet, worksheetPosition, endPoint);
    };
}

private void UpdateNonprintableSpaceIndicator(IWorksheetPage page)
    {
        page.UpdateNonPrintableSpaceIndicator(PageLayout.PageBodyWidth);
    }

private void RecreateDocumentAfterPageSizeChange()
{
    DebugTools.LogData("Worksheet.RecreateDocumentAfterPageSizeChange: Enter");
    List<IWhiteboardItem> itemsBeforePagebreaks = new List<IWhiteboardItem>();
    IEnumerable<IWhiteboardItem> sortedItems = WorksheetItems
        .OrderByDescending(item => WorksheetContent.GetItemLocation(item).Y);
    PageBreaks.Each(pagebreak =>
    {
        Point location = WorksheetContent.GetItemLocation(pagebreak);
        itemsBeforePagebreaks.Add(sortedItems.FirstOrDefault(item =>
            WorksheetContent.GetItemLocation(item).Y < location.Y));
    });
    PageBreaks.ToList().Each(RemovePageBreakForPageResize);

    IWhiteboardItem activeItem = null;
    if (ActiveItem != null)
    {
        activeItem = ActiveItem;
        ItemManager.SetIsBringToView(activeItem, value: false);
    }
    _pageManager.RemoveAllPages();
    WorksheetItems.Each(AddItemToAppropriatePage);
    UpdateFirstPageHeaderFooter();
    Point insertionPoint = WorksheetContent.InsertionPoint;
    using (new CommandScope(new CompoundCommand()))
    {
        itemsBeforePagebreaks.Each(item =>
        {
            if (item == null)
            {
                InsertPageBreak(default);
            }
            else
            {
                Point itemLocation = WorksheetContent.GetItemLocation(item);
                InsertPageBreak(new Point(
                    itemLocation.X,
                    itemLocation.Y + Math.Floor(PageLayout.GridCellSize.Height)));
            }
        });
    }
    ItemManager.BlockUntilLoaded();
    if (WorksheetContent.IsCrosshairVisible)
    {
        if (WorksheetPageLayoutMode == PageLayoutMode.PageMode && insertionPoint.X > PageLayout.PageBodyWidth)
        {
            insertionPoint = new Point(PageLayout.PageBodyWidth, insertionPoint.Y);
        }
        WorksheetContent.InsertionPoint = insertionPoint;
        SetInsertionPointOnAppropriatePage(WorksheetContent.InsertionPoint);
    }
    else if (activeItem != null)
    {
        ItemManager.ExecuteOnLoad(activeItem, () =>
        {
            activeItem.Activate(isActive: true);
            ItemManager.SetIsBringToView(activeItem, value: true);
        });
    }
}

private void InsertPageBreak(Point location)
    {
        // Release IL calls Execute through a local (callvirt); a new(...).Execute() call compiles to call.
        PageBreakCommand command = new PageBreakCommand(this, location);
        command.Execute();
    }

private void RemovePageBreakForPageResize(global::Quire.Controls.Core.IWorksheetPageBreak pageBreak)
{
    DebugTools.LogData("Worksheet.RemovePageBreakForPageResize: Enter");
    Point location = WorksheetContent.GetItemLocation(pageBreak);
    IWhiteboardItem previousItem = WorksheetItems
        .OrderByDescending(item => WorksheetContent.GetItemLocation(item).Y)
        .FirstOrDefault(item => WorksheetContent.GetItemLocation(item).Y < location.Y);
    Vector offset = previousItem == null
        ? new Vector(0.0, -location.Y)
        : new Vector(0.0, WorksheetContent.GetItemLocation(previousItem).Y - location.Y + PageLayout.GridCellSize.Height);

    IWorksheetPageBreak nextPageBreak = PageBreaks.FirstOrDefault(item => WorksheetContent.GetItemLocation(item).Y > location.Y);
    Point upperBound = nextPageBreak == null
        ? new Point(0.0, double.PositiveInfinity)
        : WorksheetContent.GetItemLocation(nextPageBreak);
    foreach (IWhiteboardItem item in WorksheetItems.ToList())
    {
        Point itemLocation = WorksheetContent.GetItemLocation(item);
        if (itemLocation.Y >= location.Y && itemLocation.Y < upperBound.Y)
        {
            ItemManager.SetItemWorksheetLocation(item, new Point(itemLocation.X + offset.X, itemLocation.Y + offset.Y));
        }
    }

    PageBreaks.Remove(pageBreak);
}

private void HandlePagebreaksChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add)
        {
            e.NewItems.OfType<IWorksheetPageBreak>().Each(SetPagebreakVisualOffset);
            return;
        }
        DebugTools.DevAssert(e.NewItems == null, "Got new items on unsupported action: {0}", e.Action);
    }

private void SetPagebreakVisualOffset(IWorksheetPageBreak pagebreak)
    {
        Point location = WorksheetContent.GetItemLocation(pagebreak);
        int pageIndex = GetPageIndex(location.Y);
        double margin = (PageLayout.DisplayHeight - PageLayout.PageHeight) / 2.0;
        pagebreak.VerticalPosition = PageLayout.DisplayHeight * pageIndex - margin - 2.0 * PageBreaks.IndexOf(pagebreak);
    }

private void RequestMaximumSizeHandler(IWhiteboardControl whiteboard)
    {
        IWhiteboardItem item = whiteboard as IWhiteboardItem;
        if (item == null)
        {
            return;
        }

        Size sizeLimit = FindSizeLimit(item);
        whiteboard.UpdateSizeLimits(new Size(sizeLimit.Width, double.PositiveInfinity));
        if (!(whiteboard is IPageWideSizable))
        {
            whiteboard.ForbidGrowingMovementRight = OverlapsRightMargin(item);
        }
    }

private void UpdateSizeLimit(IWhiteboardControl whiteBoard)
    {
        Size sizeLimit = FindSizeLimit((IWhiteboardItem)whiteBoard);
        whiteBoard.UpdateSizeLimits(new Size(sizeLimit.Width, sizeLimit.Height));
    }

 private global::System.Windows.Size FindSizeLimit(global::Quire.Controls.Core.IWhiteboardItem whiteboardItem)
    {
        List<IWhiteboardItem> overlappingItems = GetOverlappingItems(whiteboardItem).ToList();
        WorksheetItems.Where(item => item is IParagraphControl).Each(overlappingItems.Add);
        bool considerMargin = WorksheetPageLayoutMode == PageLayoutMode.PageMode && !OverlapsRightMargin(whiteboardItem);
        return FindSizeLimit(whiteboardItem, overlappingItems, considerMargin);
    }

 private global::System.Windows.Size FindSizeLimit(global::Quire.Controls.Core.IWhiteboardItem item, global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> itemsToIgnore, bool considerMargin)
    {
        double minimumWidth = double.PositiveInfinity;
        double minimumHeight = double.PositiveInfinity;
        Point itemLocation = GetWorksheetSectionItemLocation(item);
        Size itemSize = ItemManager.GetRenderSize(item);
        foreach (IWhiteboardItem worksheetItem in WorksheetItems)
        {
            if (item != worksheetItem && !itemsToIgnore.Contains(worksheetItem))
            {
                Point worksheetItemLocation = GetWorksheetSectionItemLocation(worksheetItem);
                worksheetItemLocation.Offset(0.0, worksheetItem.VerticalAlignmentOffset);
                Size worksheetItemSize = ItemManager.GetRenderSize(worksheetItem);
                if (worksheetItemSize.Width + worksheetItemLocation.X > itemLocation.X
                    && worksheetItemLocation.X < itemLocation.X + itemSize.Width
                    && worksheetItemLocation.Y + worksheetItemSize.Height > itemLocation.Y)
                {
                    minimumHeight = Math.Min(minimumHeight, Math.Max(0.0, worksheetItemLocation.Y - itemLocation.Y));
                }

                if (worksheetItemSize.Height + worksheetItemLocation.Y > itemLocation.Y
                    && worksheetItemLocation.Y < itemLocation.Y + itemSize.Height
                    && worksheetItemLocation.X + worksheetItemSize.Width > itemLocation.X)
                {
                    minimumWidth = Math.Min(minimumWidth, worksheetItemLocation.X - itemLocation.X);
                }

                if (itemLocation.X + itemSize.Width == worksheetItemLocation.X
                    && itemLocation.Y + itemSize.Height == worksheetItemLocation.Y)
                {
                    minimumHeight = Math.Min(minimumHeight, Math.Max(0.0, worksheetItemLocation.Y - itemLocation.Y));
                }
            }
        }

        if (considerMargin)
        {
            minimumWidth = Math.Min(minimumWidth, PageLayout.PageBodyWidth - itemLocation.X);
        }

        return new Size(minimumWidth, minimumHeight);
    }

 private global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> GetOverlappingItems(global::Quire.Controls.Core.IWhiteboardItem item, bool includingNonPrintableArea = false)
    {
        Rect itemRect = GetItemRect(item);
        if (includingNonPrintableArea && item is IPageWideSizable)
        {
            itemRect.Width = double.PositiveInfinity;
        }

        return WorksheetItems.Where(otherItem =>
            otherItem != item && itemRect.IntersectsWithAccountingForMeasurementError(GetItemRect(otherItem)));
    }

private bool OverlapsRightMargin(IWhiteboardItem item)
    {
        Size renderSize = ItemManager.GetRenderSize(item);
        Point worksheetSectionItemLocation = GetWorksheetSectionItemLocation(item);
        if (WorksheetPageLayoutMode == PageLayoutMode.PageMode)
        {
            return renderSize.Width + worksheetSectionItemLocation.X >= PageLayout.PageBodyWidth;
        }
        return false;
    }

    private void ChildTriggeredResizeHandler(global::Quire.Controls.Core.Whiteboard.IWhiteboardControl whiteboard, global::System.Windows.Size oldSize, global::System.Windows.Size newSize)
    {
        IWhiteboardItem item = whiteboard as IWhiteboardItem;
        if (item == null)
        {
            return;
        }
        CommandBuffer.ExecuteAndAttach(new WorksheetControlContent.ResizeItemCommandWithSizeEffects(WorksheetContent, item, oldSize, newSize));
        if (item is IPageWideSizable)
        {
            return;
        }
        double overlap = 0.0;
        IWhiteboardItem baselineRegion = null;
        Point itemLocation = GetWorksheetSectionItemLocation(item);
        itemLocation.Offset(0.0, item.VerticalAlignmentOffset);
        Size renderSize = newSize;
        if (newSize.Height > oldSize.Height)
        {
            foreach (IWhiteboardItem worksheetItem in WorksheetItems)
            {
                if (item == worksheetItem)
                {
                    continue;
                }
                double x = GetWorksheetSectionItemLocation(worksheetItem).X;
                double y = GetWorksheetSectionItemLocation(worksheetItem).Y + worksheetItem.VerticalAlignmentOffset;
                Size worksheetItemSize = ItemManager.GetRenderSize(worksheetItem);
                if (!(x + worksheetItemSize.Width > itemLocation.X) || !(x < renderSize.Width + itemLocation.X) || !(newSize.Height + itemLocation.Y > y) || !(oldSize.Height + itemLocation.Y <= y))
                {
                    continue;
                }
                overlap = Math.Max(overlap, newSize.Height + itemLocation.Y - y);
                if (baselineRegion != null)
                {
                    if (!(y < GetWorksheetSectionItemLocation(baselineRegion).Y))
                    {
                        continue;
                    }
                }
                baselineRegion = item;
            }
        }
        if (overlap > 0.0)
        {
            double offset = overlap;
            Size gridCellSize = PageLayout.GridCellSize;
            overlap = offset + gridCellSize.Height * 0.5;
            CommandBuffer.ExecuteAndAttach(new MoveItemsCommandWithSideEffects(this, new Vector(0.0, overlap), WorksheetItems.Where((IWhiteboardItem other) =>
            {
                double y = GetWorksheetSectionItemLocation(other).Y;
                return y >= GetWorksheetSectionItemLocation(baselineRegion).Y && other != item;
            }).ToList()));
        }
    }

private void UpdateGridRestrictedAreaForItem(global::Quire.Controls.Core.IWhiteboardItem item)
    {
        if (!WorksheetItems.Contains(item))
        {
            return;
        }
        if (!_gridRestrictionTypes.Any((Type type) => type.IsAssignableFrom(item.GetType())))
        {
            return;
        }
        ICollapsibleAreaControl area;
        double top;
        double bottom;
        Pair<double, double> verticalBounds;
        Point itemLocation;
        area = item as ICollapsibleAreaControl;
        if (area != null && !area.IsCollapsed && ItemManager.GetCanActivate(area))
        {
            RemoveGridRestrictedAreaForItem(area);
            return;
        }
        itemLocation = WorksheetContent.GetItemLocation(item);
        top = itemLocation.Y + item.VerticalAlignmentOffset;
        bottom = top + ItemManager.GetRenderSize(item).Height;
        verticalBounds = new Pair<double, double>(top, bottom);
        if (area == null || area.IsCollapsed)
        {
            if (_worksheetGrid.RestrictedAreas.ContainsKey(item))
            {
                _worksheetGrid.RestrictedAreas[item] = verticalBounds;
            }
            else
            {
                _worksheetGrid.RestrictedAreas.Add(item, verticalBounds);
            }
        }
        if (area != null && !ItemManager.GetCanActivate(area))
        {
            if (_worksheetGrid.ProtectedAreas.ContainsKey(item))
            {
                _worksheetGrid.ProtectedAreas[item] = verticalBounds;
            }
            else
            {
                _worksheetGrid.ProtectedAreas.Add(item, verticalBounds);
            }
        }
    }

private void RemoveGridRestrictedAreaForItem(IWhiteboardItem item)
    {
        _worksheetGrid.RestrictedAreas.Remove(item);
        _worksheetGrid.ProtectedAreas.Remove(item);
    }

[global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Three measured shapes (this round), all first differing at #106 (brfalse 208 against Mathcad 207: one instruction more inside the if (whiteboardItem != null) block, not located by the window). Natural source; gridCellSize hoisted to the method top; num3 assigned by an if/else instead of a ternary.")]
private void HandlePageWideSizableHeightChanged(IWhiteboardItem item, Size oldSize, Size newSize) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

private void HandlePageWideSizableSizeChanged(IWhiteboardItem item, Size oldSize, Size newSize)
    {
        HandlePageWideSizableHeightChanged(item, oldSize, newSize);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Three measured shapes (this round), all first differing at #2. Ternary for headerX: calls differ at #6 (InsertionPoint read where Mathcad reads ActiveItem first). if/else for headerX and footerX: calls differ at #11. Also if/else for firstPageFooter: calls differ at #13.")]
    private void HandleHeaderFooterNavigation(Direction direction) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

private void HandleHeaderFooterPageUp()
    {
        bool isFirstPage = ActivePage?.PageNumber == 1;
        if (IsHeaderActive)
        {
            if (ActivePage != Pages.First())
            {
                IWorksheetPage page = Pages[Pages.IndexOf(ActivePage) - 1];
                ActivateSection(Footer, page, InsertionPoint);
            }
        }
        else if (IsFooterActive)
        {
            IHeaderFooterControl section = ((IsFirstPageHeaderFooterDifferent & isFirstPage) ? FirstPageHeader : Header);
            ActivateSection(section, ActivePage, InsertionPoint);
        }
    }

private void HandleHeaderFooterPageDown()
    {
        bool isFirstPage = ActivePage?.PageNumber == 1;
        if (IsHeaderActive)
        {
            IHeaderFooterControl section = ((IsFirstPageHeaderFooterDifferent & isFirstPage) ? FirstPageFooter : Footer);
            ActivateSection(section, ActivePage, InsertionPoint);
        }
        else if (IsFooterActive && ActivePage != Pages.Last())
        {
            IWorksheetPage page = Pages[Pages.IndexOf(ActivePage) + 1];
            ActivateSection(Header, page, InsertionPoint);
        }
    }

private void HookupCollectionChangedHandlers()
    {
        Pages.RangeChanged += HandlePagesCollectionChanged;
        PageBreaks.RangeChanged += HandlePagebreaksChanged;
        WorksheetItems.RangeChanging += HandleItemsCollectionChanging;
        WorksheetItems.RangeChanged += HandleItemsCollectionChanged;
        WorksheetContent.SelectedItems.RangeChanged += HandleSelectedItemsChanged;
    }

private void SetupDisplayFormats()
    {
        ContentTextFormat = new TextFormat("areaLayoutStyle");
        DisplayNumberFormat = new NumberFormat();
        HeaderTextFormat = new TextFormat("headerLayoutStyle");
        FooterTextFormat = new TextFormat("footerLayoutStyle");
        FirstPageHeaderTextFormat = new TextFormat("headerLayoutStyle");
        FirstPageFooterTextFormat = new TextFormat("footerLayoutStyle");
        LabeledIdFormat = VisualHelper.GetDefaultLabeledIdFormat();
    }

private void HookupDraggerHandlers()
    {
        WorksheetDragHandler = new WorksheetDragger();
        WorksheetDragger dragger = WorksheetDragHandler;
        dragger.OnDragDropEnd = (Action<Vector, IEnumerable<IWhiteboardItem>>)Delegate.Combine(dragger.OnDragDropEnd,
            (Action<Vector, IEnumerable<IWhiteboardItem>>)((offset, items) =>
            {
                MoveItemsCommand moveItemsCommand = new MoveItemsCommand(this, offset, items.ToList(), bringItemsIntoView: true);
                moveItemsCommand.AssertOnRestrictedItemLocations = false;
                moveItemsCommand.Execute();
                HandleItemsOverlapWithPageWideSizables(items);
                HandlePageWideSizableMoved(items, offset.Y);
                Dictionary<object, Pair<double, double>>.ValueCollection boundsList = _worksheetGrid.ProtectedAreas.Values;
                DebugTools.DevAssert(items.Aggregate(seed: true, (valid, item) =>
                {
                    if (valid)
                    {
                        Point loc = ItemManager.GetItemWorksheetLocation(item);
                        valid = boundsList.All(bounds => !loc.Y.IsBetween(bounds.First, bounds.Second));
                    }

                    return valid;
                }), null);
                ItemManager.BlockUntilLoaded();
            }));
        WorksheetDragger draggerForMove = WorksheetDragHandler;
        draggerForMove.OnDragDropMove = (Action<Point>)Delegate.Combine(draggerForMove.OnDragDropMove, new Action<Point>(ExpandToIncludePoint));
    }

    internal partial class RemoveAnnotationCommand
    {
        private readonly global::System.Collections.Generic.Dictionary<global::System.Windows.UIElement, global::Quire.Controls.Core.Serialization.AnnotationTypeList> _annotationsRemoved = new();

        internal RemoveAnnotationCommand(global::Quire.Controls.Worksheet.IWorksheetViewModel viewModel)
            : base(viewModel, "Remove Annotations")
        {
            global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> source = new global::Quire.Controls.Worksheet.IWorksheetSection[3]
            {
                viewModel.Header,
                viewModel.Footer,
                viewModel.WorksheetContent
            }.SelectMany(section => section.WhiteboardItems);

            source.OfType<global::System.Windows.UIElement>()
                .Where(global::Quire.Controls.Core.Serialization.MC14ConversionAnnotation.HasConversionAnnotations)
                .Concat(source.OfType<global::Quire.Controls.Core.Serialization.IHasRegionsWithConverterAnnotations>()
                    .SelectMany(item => item.RegionsWithConverterAnnotations))
                .Each(region => _annotationsRemoved.Add(region, global::Quire.Controls.Core.Serialization.MC14ConversionAnnotation.GetConversionAnnotations(region)));
        }

        public override bool Do()
        {
            _annotationsRemoved.Keys.Each(global::Quire.Controls.Core.Serialization.MC14ConversionAnnotation.ClearConversionAnnotations);
            return true;
        }

        public override void Undo()
        {
            _annotationsRemoved.Each(pair => global::Quire.Controls.Core.Serialization.MC14ConversionAnnotation.SetConversionAnnotations(pair.Key, pair.Value));
        }

        public override void Redo()
        {
            Do();
        }
    }

    private void HandleItemsOverlapWithPageWideSizables(IEnumerable<IWhiteboardItem> items)
    {
        ItemManager.BlockUntilLoaded();
        IEnumerable<IWhiteboardItem> source = WorksheetItems.Except(items);
        if (!source.Any(IsPageWideSizablePredicate))
        {
            return;
        }
        double itemsTopEdge = items.Min((IWhiteboardItem item) =>
        {
            Rect itemRect2 = GetItemRect(item);
            return itemRect2.Top;
        });
        double itemsBottomEdge = items.Max((IWhiteboardItem item) =>
        {
            Rect itemRect2 = GetItemRect(item);
            return itemRect2.Bottom;
        });
        IWhiteboardItem whiteboardItem = source.Where(IsPageWideSizablePredicate).FirstOrDefault((IWhiteboardItem item) =>
        {
            double value = itemsTopEdge;
            Rect itemRect2 = GetItemRect(item);
            if (value.IsLessThanOrEqual(itemRect2.Top))
            {
                double itemsBottomEdgeValue = itemsBottomEdge;
                itemRect2 = GetItemRect(item);
                return itemsBottomEdgeValue.IsGreaterThanOrEqual(itemRect2.Top);
            }
            return false;
        });
        double firstOverlappedPageWideSizableTop;
        // Preserve Mathcad's local slots: the enumerable and offset precede the struct temporaries.
        IEnumerable<IWhiteboardItem> enumerable;
        double num;
        if (whiteboardItem == null)
        {
            return;
        }
        firstOverlappedPageWideSizableTop = GetItemRect(whiteboardItem).Top;
        enumerable = source.Where((IWhiteboardItem item) =>
        {
            Point worksheetSectionItemLocation = GetWorksheetSectionItemLocation(item);
            return worksheetSectionItemLocation.Y.IsGreaterThanOrEqual(firstOverlappedPageWideSizableTop);
        });
        if (enumerable.IsNullOrEmpty())
        {
            return;
        }
        num = 0.0;
        if (_worksheetGrid.GetNearestIntersectionPoint(new Point(0.0, itemsBottomEdge)).Y.IsLessThanOrEqual(itemsBottomEdge))
        {
            num = _worksheetGrid.GridCellSize.Height;
        }
        OffsetItemsVertically(itemsBottomEdge - firstOverlappedPageWideSizableTop + num, enumerable);
    }

private void HandlePageWideSizableMoved(global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> items, double verticalOffset)
{
    if (!items.Any(IsPageWideSizablePredicate))
    {
        return;
    }

    IEnumerable<IWhiteboardItem> pageWideSizableItems = items.Where(IsPageWideSizablePredicate);
    IEnumerable<IWhiteboardItem> unmovedItems = WorksheetItems.Except(items);
    double offset = PushDownPageWideSizableToAvoidOverlap(items, unmovedItems);
    verticalOffset += offset;
    pageWideSizableItems.Each(item =>
    {
        Point itemLocation = WorksheetContent.GetItemLocation(item);
        Point oldItemLocation = new(itemLocation.X, itemLocation.Y - verticalOffset);
        if (unmovedItems.Any(unmovedItem =>
        {
            double unmovedItemY = WorksheetContent.GetItemLocation(unmovedItem).Y;
            return unmovedItemY.IsBetween(oldItemLocation.Y, itemLocation.Y, isInclusive: false) ||
                   unmovedItemY.IsBetween(itemLocation.Y, oldItemLocation.Y, isInclusive: false);
        }))
        {
            UpdateItemPositionsAfterPageWideSizableRemoved(item, oldItemLocation, items);
        }
    });
    PushDownOverlappedBackgroundItems(pageWideSizableItems, unmovedItems);
}

[global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Three measured shapes (this round). Method-group predicate with the positive if: first difference at #11 (<>O cache). Lambda predicates: calls differ at #0 and first difference at #1. Local Func predicate: calls differ at #3, field accesses at #2, first difference at #0.")]
private void HandlePageWideSizablePasted(IEnumerable<IWhiteboardItem> items)
{
    if (!items.Any(IsPageWideSizablePredicate))
    {
        return;
    }
    IEnumerable<IWhiteboardItem> foregroundPageWideSizables = items.Where(IsPageWideSizablePredicate);
    IEnumerable<IWhiteboardItem> backgroundItems = WorksheetItems.Except(items);
    PushDownPageWideSizableToAvoidOverlap(items, backgroundItems);
    PushDownOverlappedBackgroundItems(foregroundPageWideSizables, backgroundItems);
}

private double PushDownPageWideSizableToAvoidOverlap(global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> foregroundItems, global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> backgroundItems)
{
    IWhiteboardItem firstPastedItem = foregroundItems.FirstOrDefault();
    if (IsPageWideSizablePredicate(firstPastedItem))
    {
        IEnumerable<IWhiteboardItem> source = WorksheetItems.Where(whiteboardItem =>
        {
            if (whiteboardItem != firstPastedItem)
            {
                Point worksheetSectionItemLocation = GetWorksheetSectionItemLocation(whiteboardItem);
                double value = worksheetSectionItemLocation.Y;
                Rect itemRect = GetItemRect(firstPastedItem);
                if (value.IsLessThanOrEqual(itemRect.Top))
                {
                    itemRect = GetItemRect(whiteboardItem);
                    double bottom = itemRect.Bottom;
                    itemRect = GetItemRect(firstPastedItem);
                    return bottom.IsGreaterThanOrEqual(itemRect.Top);
                }
            }
            return false;
        });
        if (source.Any())
        {
            Point itemLocation = GetWorksheetSectionItemLocation(firstPastedItem);
            double maxBottom = source.Max(item =>
            {
                Rect itemRect = ItemManager.GetItemRect(item);
                return itemRect.Bottom;
            }) - firstPastedItem.VerticalAlignmentOffset;
            double offset;
            Point nearestIntersection = _worksheetGrid.GetNearestIntersectionInDirection(new Point(itemLocation.X, maxBottom), Direction.Down);
            maxBottom = nearestIntersection.Y;
            offset = maxBottom - itemLocation.Y;
            if (!offset.IsEqualTo(0.0))
            {
                IEnumerable<IWhiteboardItem> itemsToOffset = foregroundItems.Union(backgroundItems.Where(item =>
                    GetWorksheetSectionItemLocation(item).Y.IsGreaterThan(itemLocation.Y)));
                OffsetItemsVertically(offset, itemsToOffset);
                return offset;
            }
        }
    }
    return 0.0;
}

private void PushDownOverlappedBackgroundItems(global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> foregroundPageWideSizables, global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> backgroundItems)
{
    double firstPastedPageWideSizableTop = foregroundPageWideSizables.Min(item =>
    {
        Rect itemRect = GetItemRect(item);
        return itemRect.Top;
    });
    double lastPastedPageWideSizableBottom = foregroundPageWideSizables.Max(item =>
    {
        Rect itemRect = GetItemRect(item);
        return itemRect.Bottom;
    });
    IEnumerable<IWhiteboardItem> source = backgroundItems.Where(item =>
    {
        Rect itemRect = GetItemRect(item);
        if (!itemRect.Top.IsBetween(firstPastedPageWideSizableTop, lastPastedPageWideSizableBottom))
        {
            itemRect = GetItemRect(item);
            if (!itemRect.Bottom.IsBetween(firstPastedPageWideSizableTop, lastPastedPageWideSizableBottom))
            {
                itemRect = GetItemRect(item);
                if (itemRect.Top.IsLessThanOrEqual(firstPastedPageWideSizableTop))
                {
                    itemRect = GetItemRect(item);
                    return itemRect.Bottom.IsGreaterThanOrEqual(lastPastedPageWideSizableBottom);
                }
                return false;
            }
        }
        return true;
    });
    if (source.Any())
    {
        double topMostItemEdge = source.Min(overlapItem =>
        {
            Rect itemRect = GetItemRect(overlapItem);
            return itemRect.Top;
        });
        IEnumerable<IWhiteboardItem> itemsToOffset = backgroundItems.Where(item =>
            GetWorksheetSectionItemLocation(item).Y.IsGreaterThanOrEqual(topMostItemEdge));
        double overlap = lastPastedPageWideSizableBottom - topMostItemEdge;
        double offset = ((overlap / _worksheetGrid.GridCellSize.Height).Floor() + 1.0)
            * _worksheetGrid.GridCellSize.Height;
        OffsetItemsVertically(offset, itemsToOffset);
    }
}

private void OffsetItemsVertically(double offset, IEnumerable<IWhiteboardItem> itemsToOffset)
    {
        CommandBuffer.ExecuteAndAttach(new MoveItemsCommandWithSideEffects(this, new Vector(0.0, offset), itemsToOffset.ToList()));
    }

private static bool IsPageWideSizablePredicate(IWhiteboardItem item)
    {
        return item is IPageWideSizable;
    }

private void UpdateCalculationButtonStatus()
{
    if (!IsContentActive)
    {
        HideFromCalculationButtonEnabled = false;
        HideFromCalculationButtonChecked = false;
        return;
    }

    bool canHideFromCalculationContext = false;
    List<ICalculationHideableChild> hideableItems = new();
    bool hideFromCalculationButtonChecked;
    IEnumerator<IWhiteboardItem> selectedItemsEnumerator;
    ICalculationHideableChild child;
    ICalculationHideableChild activeChild;
    // Keep the enumerator in slot 3 before the cast local, as in Mathcad's Release IL.
    {
        selectedItemsEnumerator = SelectedItems.GetEnumerator();
        try
        {
            while (selectedItemsEnumerator.MoveNext())
            {
                child = selectedItemsEnumerator.Current as ICalculationHideableChild;
                if (child != null)
                {
                    canHideFromCalculationContext |= child.CanHideFromCalculationContext;
                    if (child.CanHideFromCalculationContext)
                    {
                        hideableItems.Add(child);
                    }
                }
            }
        }
        finally
        {
            if (selectedItemsEnumerator != null)
            {
                selectedItemsEnumerator.Dispose();
            }
        }
    }
    if (ActiveItem != null)
    {
        activeChild = ActiveItem as ICalculationHideableChild;
        if (activeChild != null)
        {
            canHideFromCalculationContext |= activeChild.CanHideFromCalculationContext;
            if (activeChild.CanHideFromCalculationContext)
            {
                hideableItems.Add(activeChild);
            }
        }
    }

    hideFromCalculationButtonChecked = hideableItems.Count > 0;
    foreach (ICalculationHideableChild item in hideableItems)
    {
        if (!item.HideFromCalculationContext)
        {
            hideFromCalculationButtonChecked = false;
            break;
        }
    }
    HideFromCalculationButtonEnabled = canHideFromCalculationContext;
    HideFromCalculationButtonChecked = hideFromCalculationButtonChecked;
}

private bool ErrorCanTraceBackward()
    {
        if (CurrentError != null && CurrentError.OriginalError != null)
        {
            return true;
        }
        return false;
    }

private bool ErrorCanTraceForward()
    {
        if (CurrentError != null && CurrentErrorChain != null && CurrentErrorChain.FindNextError(CurrentError) != null)
        {
            return true;
        }
        return false;
    }

private bool RemoveAnnotationsCanExecute()
    {
        return new IWorksheetSection[] { Header, Footer, FirstPageHeader, FirstPageFooter, WorksheetContent }
            .Any(section => section.HasRegionsWithConverterAnnotations);
    }

public void ImportData(string fileName)
    {
        InsertFileName(fileName);
    }

public bool CanImportData()
    {
        if (ActiveOrSelectedItems.Count() == 0)
        {
            return true;
        }
        if (ActiveDescendant is EquationControl)
        {
            return true;
        }
        if (!(ActiveDescendant is IWhiteboardControl whiteboardControl))
        {
            return false;
        }
        if (whiteboardControl.SelectedItems.Count() == 0)
        {
            return true;
        }
        return false;
    }

public bool HandleRequestBringIntoView(DependencyObject intoViewObject, Rect bringIntoViewRect)
{
    IWhiteboardItem whiteboardItem = intoViewObject?.TryFindAncestorIncludingSelf<IWhiteboardItem>();
    if (whiteboardItem == null)
    {
        return false;
    }
    if (ItemManager.IsSuppressBringIntoView(whiteboardItem))
    {
        return true;
    }
    IWhiteboardItem topWhiteboardItem = VisualHelper.FindTopWhiteboardItemAncestorIncludingSelf(whiteboardItem as DependencyObject);
    if (ItemManager.IsSuppressBringIntoView(topWhiteboardItem))
    {
        return true;
    }
    if (ItemManager.SmartDescendantsSatisfyingCondition(whiteboardItem, new Predicate<IWhiteboardItem>(IsSuppressBringIntoViewAndNotIsResizing)).FirstOrDefault() != null)
    {
        return true;
    }
    if (DebugTools.IsDebug && topWhiteboardItem is EquationControl equationControl && !equationControl.IsScriptableControl)
    {
        DebugTools.DevAssert(!WpfUtils.AtLeastOneChildSatisfyPassedCondition(topWhiteboardItem as DependencyObject, new Predicate<IWhiteboardItem>(IsSuppressBringIntoViewAndNotIsResizing), out IWhiteboardItem satisfiesCondition), satisfiesCondition?.GetType().Name);
    }
    Rect transformedRect = bringIntoViewRect;
    if (whiteboardItem != intoViewObject)
    {
        if (transformedRect.IsEmpty)
        {
            transformedRect = new Rect(ItemManager.GetRenderSize(intoViewObject));
        }
        transformedRect = ItemManager.TransformBoundsToAncestor(intoViewObject, whiteboardItem, transformedRect);
    }
    IWhiteboardItem resizingItem = ItemManager.SmartDescendantsSatisfyingCondition(whiteboardItem, ItemManager.IsResizingItem).FirstOrDefault();
    if (resizingItem == null)
    {
        _pageManager.ActivateWorksheetItemPartForcingSplitIfNeeded(topWhiteboardItem, whiteboardItem, transformedRect, replaceOnly: true);
        if (topWhiteboardItem == ActiveItem)
        {
            SetActivePage(topWhiteboardItem);
        }
    }
    else if (DebugTools.IsDebug)
    {
        DebugTools.DevAssert(WpfUtils.AtLeastOneChildSatisfyPassedCondition(topWhiteboardItem as DependencyObject, (Predicate<IWhiteboardItem>)ItemManager.IsResizingItem, out IWhiteboardItem resizingDescendant) && resizingItem == resizingDescendant, null);
    }
    return false;

    static bool IsSuppressBringIntoViewAndNotIsResizing(IWhiteboardItem item)
    {
        if (ItemManager.IsSuppressBringIntoView(item))
        {
            return !ItemManager.IsResizingItem(item);
        }
        return false;
    }
}

public IDictionary<IdLabels, ExtendedFont> GetDefaultLabeledIdFormat()
    {
        return VisualHelper.GetDefaultLabeledIdFormat();
    }

private IEnumerable<IFindRestrictor> GetSearchableRegions(IWhiteboardItem fromElement, IWhiteboardItem toElement)
    {
        int startIndex = ((fromElement == null) ? 0 : WorksheetItems.IndexOf(fromElement));
        int endIndex = ((toElement == null) ? WorksheetItems.Count : (WorksheetItems.IndexOf(toElement) + 1));
        DebugTools.DevAssert(-1 != startIndex && -1 != endIndex && startIndex <= endIndex, null);
        return from restrictor in WorksheetItems.Skip(startIndex).Take(endIndex - startIndex).Select(WhiteboardItemSearchRestrictor.TryCreateFindRestrictor)
            where restrictor != null
            select restrictor;
    }

private bool CanToggleIORegions<T>() where T : IIORegion
    {
        if (!IsContentActive)
        {
            return false;
        }

        if (_model.InputOutputRegionManager == null)
        {
            return false;
        }

        if (GetIORegions<T>().Count() == 0)
        {
            return false;
        }

        return true;
    }

private IEnumerable<IIORegion> GetInputRegions()
    {
        return GetIORegions<IInputRegion>();
    }

private IEnumerable<IIORegion> GetOutputRegions()
    {
        return GetIORegions<IOutputRegion>();
    }

private global::System.Collections.Generic.IEnumerable<T> GetIORegions<T>(global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> items = default) where T : global::Quire.Controls.Core.IORegions.IIORegion
{
    if (items == null)
    {
        items = ActiveOrSelectedItems;
    }
    List<T> ioRegions = items.OfType<T>().ToList();
    items.OfType<IMathboardControl>().Each(mathboard =>
        ioRegions.AddRange(GetIORegions<T>(mathboard.ActiveOrSelectedItems)));
    return ioRegions;
}

private void HandleRequestResizeToFitOrClearRestriction(IResizeToFitWhiteboardItem item)
    {
        item.RequestResizeToFitOrClearRestriction -= HandleRequestResizeToFitOrClearRestriction;
        ResizeItemToFit(item, assertIsNotReady: true);
    }

private void ResizeItemToFit(IResizeToFitWhiteboardItem item, bool assertIsNotReady)
    {
        if (item.ResizeState == ResizeToFitState.ResizingNotInitialized)
        {
            if (assertIsNotReady)
            {
                DebugTools.FailAssertion(null, Array.Empty<object>());
            }
            return;
        }
        if (item.ResizeState != ResizeToFitState.ResizingEnabled)
        {
            ItemManager.ClearMaxSize(item);
            return;
        }
        Size size = ItemManager.GetSize(item);
        if (DebugTools.DevAssert(size.Width.IsValid() && size.Height.IsValid(), null).Failed)
        {
            return;
        }
            double index = PageLayout.PageBodyWidth;
            double lastIndex = PageLayout.PageBodyHeight;
            Size size2 = size;
            double offsetIndex = size2.Width / size2.Height;
            if ((index / lastIndex).IsGreaterThan(offsetIndex))
            {
                index = lastIndex * offsetIndex;
            }
            else
            {
                lastIndex = index / offsetIndex;
            }
            if (size2.Height.IsGreaterThan(lastIndex))
            {
                size2.Height = lastIndex;
                size2.Width = size2.Height * offsetIndex;
            }
            if (size2.Width.IsGreaterThan(index))
            {
                size2.Width = index;
                size2.Height = size2.Width / offsetIndex;
            }
            ItemManager.SetSize(item, size2);
    }

private bool CanBookmarkTag()
    {
        if (!IsHeaderActive && !IsFooterActive)
        {
            return ActiveOrSelectedItems.Count() == 1;
        }
        return false;
    }

private void HandleBookmarkTag()
    {
        IWhiteboardItem item = ActiveItem ?? SelectedItems.First();
        if (DebugTools.AssertNotNull(item).Failed || DebugTools.AssertNotNull(_model.BookmarksManager).Failed)
        {
            return;
        }

        string bookmarkTag = BookmarkTag.GetBookmarkTag(item as DependencyObject);
        BookmarkTagViewModel viewModel = new BookmarkTagViewModel(bookmarkTag);
        if (BookmarkTagDialog.ShowBookmarkTagsDialog(viewModel, Application.Current.MainWindow))
        {
            _model.BookmarksManager.SetBookmarkTagCommand(item, bookmarkTag, viewModel.Tag);
        }
    }

private bool CanRemoveBookmarkTag()
    {
        if (!IsHeaderActive && !IsFooterActive)
        {
            return ActiveOrSelectedItems.Any(item => BookmarkTag.HasBookmarkTag(item as DependencyObject));
        }
        return false;
    }

private readonly global::Quire.Controls.Worksheet.IWorksheetModel _model;

private readonly global::Quire.Controls.Worksheet.WorksheetViewModel.WorksheetMouseDownHandler _worksheetMouseDownHandler;

private readonly global::Quire.Controls.Worksheet.IWorksheetPageManager _pageManager;

private readonly global::Quire.Controls.Worksheet.IWorksheetPasteHandler _pasteHandler;

private int _pageCount;

private readonly global::Quire.Controls.Core.IRestrictedAreaAlignmentGrid _worksheetGrid;

private global::Quire.Controls.Core.PageLayoutMode _viewMode;

private global::Quire.Controls.Worksheet.IWorksheetSection _activeSection;

private bool _isContentActive;

private global::Quire.Controls.Worksheet.IWorksheetPage _activePage;

private double _widthWithNonprintableSpace;

private global::System.Windows.Thickness _nonprintableSpaceButtonPosition;

private double _nonprintableSpaceButtonHeight;

private bool _displayGrid;

private void HandleRemoveBookmarkTag()
    {
        if (DebugTools.AssertNotNull(ActiveOrSelectedItems).Failed || DebugTools.AssertNotNull(_model.BookmarksManager).Failed)
        {
            return;
        }

        foreach (IWhiteboardItem item in ActiveOrSelectedItems)
        {
            string bookmarkTag = BookmarkTag.GetBookmarkTag(item as DependencyObject);
            _model.BookmarksManager.RemoveBookmarkTagCommand(item, bookmarkTag);
        }
    }

public void RequestNavigateHandler(IWorksheetControl worksheetControl, global::System.Windows.Navigation.RequestNavigateEventArgs eventArgs)
    {
        if (DebugTools.AssertNotNull(eventArgs, null).Failed || DebugTools.AssertNotNull(eventArgs.Uri, null).Failed || DebugTools.AssertNotNull(eventArgs.OriginalSource, null).Failed)
        {
            return;
        }
        string uri = eventArgs.Uri.ToString();
        if (uri.Length > 1)
        {
            string valueTag = uri.Substring(1);
            IWhiteboardItem item = worksheetControl.TraverseWhiteboardItemsForBookmarkTag(WorksheetItems, valueTag);
            if (item != null)
            {
                VisualHelper.BringIntoView(item);
                if (eventArgs.OriginalSource is Hyperlink hyperlink)
                {
                    HyperlinkProperties.SetLinkVisited(hyperlink, value: true);
                }
            }
        }
    }

[global::Quire.Mirror.MirrorOf("Ptc.Controls.Worksheet.WorksheetViewModel+WorksheetCommand, Ptc.Controls.Worksheet")]
    internal abstract partial class WorksheetCommand : global::Quire.Undo.IUndoableCommand
    {
        protected global::Quire.Controls.Worksheet.IWorksheetViewModel _viewModel;
        protected global::Quire.Controls.Worksheet.IWorksheetSection _activeSection;
        protected global::Quire.Controls.Worksheet.WorksheetViewModel ViewModel => _viewModel as global::Quire.Controls.Worksheet.WorksheetViewModel;
        public string Name { get; private set; }

        protected WorksheetCommand(global::Quire.Controls.Worksheet.IWorksheetViewModel viewModel, string name)
        {
            _viewModel = viewModel;
            Name = name;
        }

        public virtual bool Do()
        {
            _activeSection = _viewModel.ActiveSection;
            return true;
        }

        public virtual void Undo() => ViewModel.ActiveSection = _activeSection;
        public virtual void Redo() => ViewModel.ActiveSection = _activeSection;
        public bool Execute() => global::Quire.Undo.CommandBuffer.Execute(this);
    }

[global::Quire.Mirror.MirrorOf("Ptc.Controls.Worksheet.WorksheetViewModel+AddWordToDictionaryCommand, Ptc.Controls.Worksheet")]
    internal partial class AddWordToDictionaryCommand : WorksheetCommand
    {
        private string _word;
        public AddWordToDictionaryCommand(global::Quire.Controls.Worksheet.IWorksheetViewModel viewModel, string word)
            : base(viewModel, "Add word to Dictionary") => _word = word;
        public override bool Do() => ViewModel.AddWordToDictionary(_word);
        public override void Undo() => ViewModel.RemoveFromDictionary(_word);
        public override void Redo() => ViewModel.AddWordToDictionary(_word);
    }

[global::Quire.Mirror.MirrorOf("Ptc.Controls.Worksheet.WorksheetViewModel+AddItemAtInsertionPointAndActivateCommand, Ptc.Controls.Worksheet")]
    internal partial class AddItemAtInsertionPointAndActivateCommand : WorksheetCommand
    {
        private readonly global::Quire.Controls.Core.IWhiteboardItem _item;
        private global::System.Windows.Point _insertionPoint;
        private readonly bool _shouldInsertionPointOnUndo;

        public AddItemAtInsertionPointAndActivateCommand(global::Quire.Controls.Worksheet.IWorksheetViewModel viewModel, string name, bool shouldInsertionPointOnUndo = true) : base(viewModel, name) => _shouldInsertionPointOnUndo = shouldInsertionPointOnUndo;
        public AddItemAtInsertionPointAndActivateCommand(global::Quire.Controls.Worksheet.IWorksheetViewModel viewModel, global::Quire.Controls.Core.IWhiteboardItem item, string name, bool shouldInsertionPointOnUndo = true) : base(viewModel, name) { _item = item; _shouldInsertionPointOnUndo = shouldInsertionPointOnUndo; }
        public AddItemAtInsertionPointAndActivateCommand(global::Quire.Controls.Worksheet.IWorksheetViewModel viewModel, global::Quire.Controls.Core.IWhiteboardItem item, string name, bool shouldInsertionPointOnUndo, global::System.Windows.Point insertionPoint) : base(viewModel, name) { _item = item; _insertionPoint = insertionPoint; _shouldInsertionPointOnUndo = shouldInsertionPointOnUndo; }
        public override bool Do() { base.Do(); if (_shouldInsertionPointOnUndo) _insertionPoint = _viewModel.InsertionPoint; AddItem(); return true; }
        public override void Undo() { base.Undo(); ViewModel.RemoveActiveSectionItemAndRestoreInsertionPoint(_item, _insertionPoint); }
        public override void Redo() { base.Redo(); AddItem(); }
        private void AddItem() { ViewModel.AddItemAtLocation(_item, _insertionPoint); _item.Activate(isActive: true); ViewModel.ActiveSection.ActiveItem = _item; }
    }

[global::Quire.Mirror.MirrorOf("Ptc.Controls.Worksheet.WorksheetViewModel+RemoveActiveItemCommand, Ptc.Controls.Worksheet")]
    internal partial class RemoveActiveItemCommand : WorksheetCommand
    {
        private global::Quire.Controls.Core.IWhiteboardItem _item;
        private global::System.Windows.Point _itemLocation;
        public RemoveActiveItemCommand(global::Quire.Controls.Worksheet.IWorksheetViewModel viewModel) : base(viewModel, "Remove Active Item") { }
        public override bool Do() { base.Do(); _item = _viewModel.ActiveItem; if (_item != null) { _itemLocation = _viewModel.GetWorksheetSectionItemLocation(_item); RemoveItem(); } return true; }
        public override void Undo() { base.Undo(); new AddItemAtInsertionPointAndActivateCommand(_viewModel, _item, "Undo RemoveActiveItemCommand", false, _itemLocation).Do(); _viewModel.WorksheetContent.CommitItem(_item); }
        public override void Redo() { base.Redo(); RemoveItem(); }
        private void RemoveItem() { ViewModel._model.RemoveItem(_item); _viewModel.InsertionPoint = _itemLocation; }
    }

[global::Quire.Mirror.MirrorOf("Ptc.Controls.Worksheet.WorksheetViewModel+CreateTextRegionFromEquationControlCommand, Ptc.Controls.Worksheet")]
    internal partial class CreateTextRegionFromEquationControlCommand : WorksheetCommand
    {
        private global::Quire.Controls.Core.IWhiteboardItem _mathRegion;
        private readonly global::Quire.Controls.Core.IWhiteboardItem _textRegion;
        private global::System.Windows.Point _insertionPoint;
        private global::System.Windows.Point _itemLocation;
        public CreateTextRegionFromEquationControlCommand(global::Quire.Controls.Worksheet.IWorksheetViewModel viewModel, global::Quire.Controls.Core.IWhiteboardItem textRegion, global::Quire.Controls.Core.IWhiteboardItem mathRegion) : base(viewModel, "create text region from equation control") { _textRegion = textRegion; _mathRegion = mathRegion; }
        public override bool Do() { base.Do(); if (_mathRegion != null) { _itemLocation = _viewModel.GetWorksheetSectionItemLocation(_mathRegion); RemoveItem(_mathRegion); } _insertionPoint = _viewModel.InsertionPoint; AddItem(_textRegion); _viewModel.WorksheetContent.CommitItem(_textRegion); return true; }
        private void AddItem(global::Quire.Controls.Core.IWhiteboardItem control) { ViewModel.AddItemAtLocation(control, _insertionPoint); control.Activate(isActive: true); ViewModel.ActiveSection.ActiveItem = control; }
        public override void Undo() { base.Undo(); RemoveItem(_textRegion); AddItem(_mathRegion); _viewModel.WorksheetContent.CommitItem(_mathRegion); }
        public override void Redo() { base.Redo(); RemoveItem(_mathRegion); AddItem(_textRegion); _viewModel.WorksheetContent.CommitItem(_textRegion); }
        private void RemoveItem(global::Quire.Controls.Core.IWhiteboardItem control) { ViewModel.ActiveSection.RemoveItem(control); _viewModel.InsertionPoint = _itemLocation; }
    }

[global::Quire.Mirror.MirrorOf("Ptc.Controls.Worksheet.WorksheetViewModel+CreateTextRegionFromWhiteboardControlCommand, Ptc.Controls.Worksheet")]
    internal partial class CreateTextRegionFromWhiteboardControlCommand : WorksheetCommand
    {
        private readonly global::Quire.Controls.Core.IWhiteboardItem _mathRegion;
        private readonly global::Quire.Controls.Core.IWhiteboardItem _textRegion;
        private new readonly global::Quire.Controls.Mathboard.IMathboardViewModel _viewModel;
        public CreateTextRegionFromWhiteboardControlCommand(global::Quire.Controls.Mathboard.IMathboardViewModel viewModel, global::Quire.Controls.Core.IWhiteboardItem textRegion, global::Quire.Controls.Core.IWhiteboardItem mathRegion) : base(null, null) { _textRegion = textRegion; _mathRegion = mathRegion; _viewModel = viewModel; }
        public override bool Do() { if (_mathRegion != null) RemoveItem(_mathRegion); AddItem(_textRegion); return true; }
        private void AddItem(global::Quire.Controls.Core.IWhiteboardItem control) => _viewModel.AddItemAndActivate(control);
        public override void Undo() { RemoveItem(_textRegion); AddItem(_mathRegion); }
        public override void Redo() { RemoveItem(_mathRegion); AddItem(_textRegion); }
        private void RemoveItem(global::Quire.Controls.Core.IWhiteboardItem control) => _viewModel.RemoveWhiteboardItem(control);
    }

private partial class WorksheetMouseDownHandler
    {
        private readonly WorksheetViewModel _worksheetViewModel;

        public WorksheetMouseDownHandler(WorksheetViewModel worksheetViewModel)
        {
            _worksheetViewModel = worksheetViewModel;
        }

        public bool HandlePreviewMouseUp(object originalSource)
        {
            IWhiteboardItem whiteboardItem = GetWhiteboardItem(originalSource);
            if (whiteboardItem != null && !ItemManager.GetIsBringToView(whiteboardItem))
            {
                ItemManager.SetIsBringToView(whiteboardItem, value: true);
            }

            return false;
        }

        public bool HandleMouseUp(object originalSource, bool rightButton)
        {
            if (!rightButton)
            {
                return false;
            }

            IWhiteboardItem whiteboardItem = GetWhiteboardItem(originalSource);
            IWhiteboardItem topAncestor = GetWhiteboardItemTopAncestor(whiteboardItem);
            if (topAncestor != null &&
                (!_worksheetViewModel.IsHeaderActive ||
                    (!_worksheetViewModel.Header.WhiteboardItems.Contains(topAncestor) &&
                     !_worksheetViewModel.FirstPageHeader.WhiteboardItems.Contains(topAncestor))) &&
                (!_worksheetViewModel.IsFooterActive ||
                    (!_worksheetViewModel.Footer.WhiteboardItems.Contains(topAncestor) &&
                     !_worksheetViewModel.FirstPageFooter.WhiteboardItems.Contains(topAncestor))) &&
                !_worksheetViewModel.IsContentActive)
            {
                return true;
            }

            if (whiteboardItem == null || ItemManager.IsItemSelected(whiteboardItem) || ItemManager.GetItemHandlesContextMenus(whiteboardItem))
            {
                return false;
            }

            return true;
        }

        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("Roslyn does not cache the captured Where delegate on this display class; Mathcad requires its <>9__0 cache field")]
        public void HandlePreviewMouseDown(object originalSource, Point position, bool mouseDoubleClicked, bool rightButton, out bool handled) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

        public void HandleBlockedPreviewMouseButton(object originalSource)
        {
            ResetBringIntoViewOfParentItem(originalSource);
        }

        public bool HandleMouseDown(object originalSource, bool alreadyHandled)
        {
            ResetBringIntoViewOfParentItem(originalSource);
            return true;
        }

        public void ResetBringIntoViewOfParentItem(object originalSource)
        {
            IWhiteboardItem whiteboardItem = GetWhiteboardItem(originalSource);
            if (whiteboardItem != null)
            {
                ItemManager.SetIsBringToView(whiteboardItem, value: true);
            }
        }

        private void HandleDoubleClick(UIElement originalUIElement, IWhiteboardItem item, Point position, IWorksheetPage worksheetPage, IWorksheetPageSection worksheetPageSection)
        {
            bool firstPage = worksheetPage?.PageNumber == 1;
            IHeaderFooterControl header = (_worksheetViewModel.IsFirstPageHeaderFooterDifferent & firstPage)
                ? _worksheetViewModel.FirstPageHeader
                : _worksheetViewModel.Header;
            IHeaderFooterControl footer = (_worksheetViewModel.IsFirstPageHeaderFooterDifferent & firstPage)
                ? _worksheetViewModel.FirstPageFooter
                : _worksheetViewModel.Footer;

            if (worksheetPageSection == worksheetPage.PageBody)
            {
                if (_worksheetViewModel.IsContentActive)
                {
                    if (item != null && item is CollapsibleAreaControl)
                    {
                        CollapsibleAreaControl collapsibleAreaControl = item as CollapsibleAreaControl;
                        if (collapsibleAreaControl.IsCollapsed && _worksheetViewModel.SelectedItems.Contains(collapsibleAreaControl))
                        {
                            _worksheetViewModel.ClearSelection();
                            CollapsibleAreaControl.AreaControlToggleCollapseState.Execute(null, collapsibleAreaControl);
                        }
                    }
                }
                else
                {
                    _worksheetViewModel.ActivateContent(GetInsertionPoint(GetTranslatedPoint(originalUIElement, worksheetPageSection, position), worksheetPage));
                }
            }
            else if ((worksheetPageSection == header || worksheetPageSection == _worksheetViewModel.Header) && !_worksheetViewModel.IsHeaderActive)
            {
                _worksheetViewModel.ActivateSection(header, worksheetPage, GetTranslatedPoint(originalUIElement, worksheetPageSection, position));
            }
            else if ((worksheetPageSection == footer || worksheetPageSection == _worksheetViewModel.Footer) && !_worksheetViewModel.IsFooterActive)
            {
                _worksheetViewModel.ActivateSection(footer, worksheetPage, GetTranslatedPoint(originalUIElement, worksheetPageSection, position));
            }
            else if ((worksheetPageSection == worksheetPage.HeaderZombie || worksheetPageSection == worksheetPage.FirstPageHeaderZombie) && !_worksheetViewModel.IsHeaderActive)
            {
                IHeaderFooterZombie headerZombie = worksheetPageSection as IHeaderFooterZombie;
                _worksheetViewModel.ActivateSection(header, worksheetPage, headerZombie.ItemToZombieTransform.Inverse.Transform(GetTranslatedPoint(originalUIElement, worksheetPageSection, position)));
            }
            else if ((worksheetPageSection == worksheetPage.FooterZombie || worksheetPageSection == worksheetPage.FirstPageFooterZombie) && !_worksheetViewModel.IsFooterActive)
            {
                IHeaderFooterZombie footerZombie = worksheetPageSection as IHeaderFooterZombie;
                _worksheetViewModel.ActivateSection(footer, worksheetPage, footerZombie.ItemToZombieTransform.Inverse.Transform(GetTranslatedPoint(originalUIElement, worksheetPageSection, position)));
            }
        }

        private bool HeaderOrFooterClicked(UIElement originalUIElement, Point position, IWorksheetPage worksheetPage, IWorksheetPageSection worksheetPageSection)
        {
            bool firstPage = worksheetPage?.PageNumber == 1;
            IHeaderFooterControl header = (_worksheetViewModel.IsFirstPageHeaderFooterDifferent & firstPage)
                ? _worksheetViewModel.FirstPageHeader
                : _worksheetViewModel.Header;
            IHeaderFooterControl footer = (_worksheetViewModel.IsFirstPageHeaderFooterDifferent & firstPage)
                ? _worksheetViewModel.FirstPageFooter
                : _worksheetViewModel.Footer;

            if (_worksheetViewModel.IsHeaderActive)
            {
                if (worksheetPageSection == header)
                {
                    return true;
                }
                if (worksheetPageSection == worksheetPage.HeaderZombie || worksheetPageSection == worksheetPage.FirstPageHeaderZombie)
                {
                    _worksheetViewModel.ActivateSection(header, worksheetPage, GetTranslatedPoint(originalUIElement, worksheetPageSection, position));
                    return true;
                }
                if (worksheetPageSection == worksheetPage.FooterZombie || worksheetPageSection == worksheetPage.FirstPageFooterZombie || worksheetPageSection == footer)
                {
                    _worksheetViewModel.ActivateSection(footer, worksheetPage, GetTranslatedPoint(originalUIElement, worksheetPageSection, position));
                    return true;
                }
            }
            if (_worksheetViewModel.IsFooterActive)
            {
                if (worksheetPageSection == footer)
                {
                    return true;
                }
                if (worksheetPageSection == worksheetPage.FooterZombie || worksheetPageSection == worksheetPage.FirstPageFooterZombie)
                {
                    _worksheetViewModel.ActivateSection(footer, worksheetPage, GetTranslatedPoint(originalUIElement, worksheetPageSection, position));
                    return true;
                }
                if (worksheetPageSection == worksheetPage.HeaderZombie || worksheetPageSection == worksheetPage.FirstPageHeaderZombie || worksheetPageSection == header)
                {
                    _worksheetViewModel.ActivateSection(header, worksheetPage, GetTranslatedPoint(originalUIElement, worksheetPageSection, position));
                    return true;
                }
            }
            return false;
        }

        private bool HandleContentClicked(object originalSource, UIElement originalUIElement, IWhiteboardItem item, Point position, bool rightButton, IWorksheetPage worksheetPage)
        {
            if (item == null)
            {
                _worksheetViewModel.InsertionPoint = GetInsertionPoint(position, worksheetPage);
                if (_worksheetViewModel.ActiveItem == null)
                {
                    if (!rightButton)
                    {
                        _worksheetViewModel.HandleDragSelection(originalUIElement, position);
                    }
                    return true;
                }
                item = _worksheetViewModel.ActiveItem;
            }

            if (rightButton)
            {
                return ItemManager.IsItemSelected(item);
            }

            bool shouldToggleSelect = _worksheetViewModel.VisualHelper.ShouldToggleSelect;
            bool shouldContiguousSelect = _worksheetViewModel.VisualHelper.ShouldContiguousSelect;
            if (!shouldToggleSelect && !shouldContiguousSelect)
            {
                return false;
            }
            IIncludeWorksheetControl includeControl;
            if (shouldToggleSelect)
            {
                includeControl = item as IIncludeWorksheetControl;
                if (includeControl != null && includeControl.IncludedFilePath != null)
                {
                    return false;
                }
            }

            IRichTextWithEmbeddedItem richTextWithEmbeddedItem = item as IRichTextWithEmbeddedItem;
            if (shouldToggleSelect && richTextWithEmbeddedItem != null && richTextWithEmbeddedItem.HasHyperlinkInMouseContext(originalSource))
            {
                return false;
            }

            IWhiteboardItem whiteboardItem = item;
            while (whiteboardItem != null && !_worksheetViewModel.WorksheetItems.Contains(whiteboardItem))
            {
                whiteboardItem = _worksheetViewModel.VisualHelper.FindWhiteboardItemAncestor(whiteboardItem);
                if (whiteboardItem is IWhiteboardControl)
                {
                    return false;
                }
            }
            if (whiteboardItem == null)
            {
                return true;
            }
            if (!_worksheetViewModel.WorksheetItems.Contains(whiteboardItem))
            {
                return false;
            }

            if (shouldToggleSelect)
            {
                _worksheetViewModel.WorksheetContent.ToggleItemSelection(whiteboardItem, includeActiveItem: true);
            }
            else
            {
                _worksheetViewModel.WorksheetContent.SelectContiguous(whiteboardItem);
            }
            return true;
        }

        private Point GetInsertionPoint(Point position, IWorksheetPage page)
        {
            return new Point(position.X, position.Y + _worksheetViewModel.PageLayout.PageBodyHeight * (double)_worksheetViewModel.Pages.IndexOf(page));
        }

        private IWhiteboardItem GetWhiteboardItem(object originalSource)
        {
            return _worksheetViewModel.VisualHelper.FindWhiteboardItemAncestorIncludingSelf(originalSource);
        }

        private Point GetTranslatedPoint(object originalSource, object target, Point position)
        {
            return ItemManager.TranslatePoint(originalSource, target, position);
        }

        private IWhiteboardItem GetWhiteboardItemTopAncestor(IWhiteboardItem item)
        {
            return _worksheetViewModel.VisualHelper.FindTopWhiteboardItemAncestorIncludingSelf(item);
        }
    }

internal partial class RemoveItemCommand
    {
        protected global::Quire.Controls.Core.IWhiteboardItem _item;

        protected global::System.Windows.Point _itemLocation;

        private readonly bool _activateItemOnUndo;

        public RemoveItemCommand(global::Quire.Controls.Worksheet.IWorksheetViewModel viewModel, global::Quire.Controls.Core.IWhiteboardItem itemToRemove, bool activateItemOnUndo)
            : base(viewModel, "Remove item from worksheet")
        {
            _item = itemToRemove;
            _activateItemOnUndo = activateItemOnUndo;
        }

        public override bool Do()
        {
            base.Do();
            if (_item != null)
            {
                _itemLocation = _viewModel.GetWorksheetSectionItemLocation(_item);
                RemoveItem();
            }

            return true;
        }

        public override void Undo()
        {
            base.Undo();
            if (_activateItemOnUndo)
            {
                ItemManager.ExecuteOnLoad(_item, () => _item.Activate(isActive: true));
            }

            ViewModel.AddItemAtLocation(_item, _itemLocation);
            if (_item is global::Quire.Calculation.Core.ICalculatable calculatable)
            {
                calculatable.Commit();
            }
        }

        public override void Redo()
        {
            base.Redo();
            RemoveItem();
            if (_activateItemOnUndo)
            {
                _viewModel.InsertionPoint = _itemLocation;
            }
        }

        private void RemoveItem()
        {
            ViewModel._model.RemoveItem(_item);
        }
    }

    internal partial class PageBreakCommand
    {
        private void InsertThePageBreak()
        {
            _pageBreak.NextPage = ViewModel.GetPageIndex(_newInsertionPoint.Y);
            _viewModel.WorksheetContent.AddPageBreakAtLocation(_pageBreak, new Point(0.0, _newInsertionPoint.Y));
            MovePageBreakPositionsForward(_pageBreak, includeStart: false);

            if (_moveItemsAfterNextPageBreakCommand != null)
            {
                _moveItemsAfterNextPageBreakCommand.Do();
            }
            if (_moveItemsBeforeNextPageBreakCommand != null)
            {
                _moveItemsBeforeNextPageBreakCommand.Do();
            }

            _viewModel.InsertionPoint = _newInsertionPoint;
        }
    }

    internal partial class SeparateOverlappedItemsCommand
    {
        private readonly global::Quire.Controls.Worksheet.WorksheetViewModel.MoveItemsCommand _moveItemsCommand;

        public SeparateOverlappedItemsCommand(global::Quire.Controls.Worksheet.IWorksheetViewModel viewModel, global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> itemsToSeparate, global::Quire.Dimension dimension)
            : base(viewModel, "SeparateOverlappedRegions")
        {
            global::Quire.Controls.Whiteboard.IWhiteboardItemsSeparator separator = new global::Quire.Controls.Whiteboard.WhiteboardItemsSeparator(itemsToSeparate, dimension, ViewModel._worksheetGrid, ItemManager);
            if (!separator.CanSeparate())
            {
                return;
            }

            _moveItemsCommand = new MoveItemsCommand(_viewModel, separator.Separate());
        }

        public override bool Do()
        {
            if (_moveItemsCommand == null)
            {
                return false;
            }

            base.Do();
            _moveItemsCommand.Do();
            return true;
        }

        public override void Undo()
        {
            base.Undo();
            _moveItemsCommand.Undo();
        }

        public override void Redo()
        {
            base.Redo();
            _moveItemsCommand.Redo();
        }
    }

    internal partial class InsertSpaceCommand
    {
        public partial class CreationInfo
        {
            public Point? ReferencePoint;

            public bool IgnoreIfEncounteredPageBreakBeforeItem = true;

            public IEnumerable<IWhiteboardItem> ItemsIgnored;

            public bool IncludeReferenceLine;

            public CreationInfo()
            {
            }
        }
    }

    private partial class RemoveSpaceCommandWithSideEffects
    {
        public RemoveSpaceCommandWithSideEffects(IWorksheetViewModel viewModel, int numberOfLines, Direction direction, Point? referencePoint = null)
            : base(viewModel, numberOfLines, direction, referencePoint)
        {
        }
    }

    private partial class InsertSpaceCommandWithSideEffects
    {
        public InsertSpaceCommandWithSideEffects(IWorksheetViewModel viewModel, int numberOfLines, bool pushInsertionPoint, CreationInfo creationInfo)
            : base(viewModel, numberOfLines, pushInsertionPoint, creationInfo)
        {
            if (_moveCommand != null)
            {
                _moveCommand.AssertOnRestrictedItemLocations = false;
            }
        }
    }

    private partial class MoveItemsCommandWithSideEffects
    {
        public MoveItemsCommandWithSideEffects(IWorksheetViewModel viewModel, Vector offset, IEnumerable<IWhiteboardItem> itemsToMove)
            : base(viewModel, offset, itemsToMove)
        {
        }
    }

    internal partial class ItemsCommandWithKeepSelection
    {
        private readonly IWhiteboardControl _whiteboard;

        private readonly Func<bool> _commandAction;

        private readonly List<IWhiteboardItem> _regionsList;

        private readonly CompoundCommand _wrappingCommand;

        private bool HasCommandAction => _commandAction != null;

        private bool HasRegions => !_regionsList.IsNullOrEmpty();

        public string Name { get; private set; }

        public ItemsCommandWithKeepSelection(IWhiteboardControl topWhiteboard, string name, Func<bool> commandAction = null)
        {
            Name = name;
            if (DebugTools.AssertNotNull(topWhiteboard, null).Passed)
            {
                _whiteboard = (topWhiteboard.ActiveDescendant as IWhiteboardControl) ?? topWhiteboard;
                _regionsList = _whiteboard.SelectedItems.ToList();
            }
            _commandAction = commandAction;
            if (HasCommandAction)
            {
                _wrappingCommand = new CompoundCommand();
            }
            else
            {
                DebugTools.DevAssert(HasRegions, null);
            }
        }

        public bool Do()
        {
            bool result;
            if (HasCommandAction)
            {
                using (new CommandScope(_wrappingCommand))
                {
                    result = _commandAction();
                }
            }
            else
            {
                result = HasRegions;
            }
            return result;
        }

        public void Undo()
        {
            if (HasCommandAction)
            {
                _wrappingCommand.Undo();
            }
            if (HasRegions)
            {
                SelectRegions();
            }
        }

        public void Redo()
        {
            if (HasCommandAction)
            {
                _wrappingCommand.Redo();
            }
            if (HasRegions)
            {
                SelectRegions();
            }
        }

        private void SelectRegions()
        {
            _whiteboard.ClearSelection();
            _whiteboard.ActiveItem = null;
            _whiteboard.SelectItems(_regionsList);
        }

        public bool Execute()
        {
            return CommandBuffer.Execute(this);
        }
    }

}
