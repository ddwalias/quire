using System.Windows.Input;
using Quire.Controls.Core;
using Quire.Controls.Core.Whiteboard;
namespace Quire.Controls.Worksheet;

// Compile before Generated/: original placeholders retain the callback's Mathcad member ordinal.
partial class WorksheetControl
{
    public static readonly global::System.Windows.DependencyProperty WorksheetTopProperty;
    public static readonly global::System.Windows.DependencyProperty WorksheetLeftProperty;
    public static readonly global::System.Windows.DependencyProperty DragDropManagerProperty;
    public static readonly global::System.Windows.DependencyProperty PlotBackgroundTypeProperty;
    public static readonly global::System.Windows.DependencyProperty PlotCameraTypeProperty;
    public static readonly global::System.Windows.DependencyProperty DisplayNumberFormatProperty;
    public static readonly global::System.Windows.DependencyProperty ResultMatrixFormatProperty;
    public static readonly global::System.Windows.DependencyProperty LabeledIdFormatProperty;
    public static readonly global::System.Windows.DependencyProperty TextFormatProperty;
    public static readonly global::System.Windows.DependencyProperty DefaultUnitSystemProperty;
    public static readonly global::System.Windows.DependencyProperty CustomBaseUnitSystemProperty;
    public static readonly global::System.Windows.DependencyProperty SimplifyUnitSystemProperty;
    public static readonly global::System.Windows.DependencyProperty WorksheetNameProperty;
    private bool _spellCheckEnabled;
    private string _helpServerPath;
    public static readonly global::System.Windows.DependencyProperty ShowScriptableControlsWarningDialogProperty;
    public static readonly global::System.Windows.DependencyProperty DisableScriptableControlsProperty;
    public static readonly global::System.Windows.DependencyProperty IsScriptingRunWorksheetOpenProperty;
    public static readonly global::System.Windows.DependencyProperty IsScriptingRunWorksheetRecalculateProperty;
    public static readonly global::System.Windows.DependencyProperty CustomPathToPythonDirProperty;
    public const string WorksheetBackgroundBrushKey = "WorksheetBackgroundBrush";
    private readonly global::Quire.Controls.Core.NumberFormat _defaultDisplayNumberFormat = new global::Quire.Controls.Core.NumberFormat();
    private static global::System.Type _typeOfThis;
    private readonly global::Quire.Controls.Worksheet.IWorksheetViewModel _viewModel;
    private readonly global::Quire.Controls.Worksheet.IWorksheetModel _model;
    public static readonly global::System.Windows.RoutedEvent ChangedEvent;
    private readonly global::System.Collections.Generic.IList<string> _onPropertyChangedNotificationList = new global::System.Collections.Generic.List<string>
    {
        "CurrentPageNumber", "EnableEditCurrentPageNumber", "PageCount", "WorksheetPageLayoutMode", "ActiveDescendant", "SelectedDescendants", "IsHeaderActive", "IsFooterActive", "HideFromCalculationButtonEnabled", "HideFromCalculationButtonChecked",
        "IsAutoCalcOn", "IsRegionBorderShown", "IsCalculationsEnabled", "IsAutoCalcChecked", "IsCalculating", "IsContentActive", "DisplayGrid", "DisplayHFGrid", "DisplayFrame", "DisplayHeaderFrame",
        "DisplayFooterFrame", "UseHFMajorGridLines", "UseMajorGridLines", "OleObjectAutoResize", "DisplayFilePath", "CurrentProofingLanguage", "IsSolveBlockLabelVisible"
    };
    private readonly global::System.Windows.RoutedEventHandler _handleSpellCheckTimerStartEvent = (object sender, global::System.Windows.RoutedEventArgs args) =>
    {
        args.Handled = true;
    };
    public event global::System.ComponentModel.PropertyChangedEventHandler PropertyChanged = delegate
    {
    };
    public const string PageBodyWidthResourceKey = "PageBodyWidth";
    public const string PageBodyContentWidthResourceKey = "PageBodyContentWidth";
    private static readonly global::System.Windows.Media.SolidColorBrush TransparentBrushClone;
    public static readonly string ToggleShowGridMenuItemName;
    public static readonly string ToggleHideFromCalculationContextMenuItemName;
    private global::Quire.Controls.Core.NumberFormat _currentNumberFormat;
    private global::Quire.Controls.Core.MatrixFormat _currentMatrixFormat;
    private global::Quire.Core.TextFormat _currentTextFormat;
    private global::Quire.Core.TextFormat _oldTextFormat;
    private global::System.Windows.DependencyObject _currentElement;
    private static readonly global::System.Windows.DependencyProperty ShowInputOutputDesignationProperty;
    private static readonly global::System.Windows.DependencyProperty InputOutputRegionManagerProperty;
    private static readonly global::System.Windows.DependencyProperty BookmarksManagerProperty;
    private bool _useSavedAutoCalcStateOnLoad;
    internal global::System.Windows.Controls.ItemsControl VisiblePagesControl;
    internal global::System.Windows.Controls.ItemsControl PageBreaksControl;
    internal global::Quire.Controls.Worksheet.WorksheetItemsControl WorksheetItemsCanvasControl;
    internal global::System.Windows.Controls.Canvas HeaderFooterCanvasControl;
    private bool _contentLoaded;
    private static void HandleWorksheetTopChanged(global::System.Windows.DependencyObject obj, global::System.Windows.DependencyPropertyChangedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleWorksheetLeftChanged(global::System.Windows.DependencyObject obj, global::System.Windows.DependencyPropertyChangedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleDisplayNumberFormatChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleResultMatrixFormatChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleTextFormatChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleFilePathChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs eArgs) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleCacheWorksheetChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs eArgs) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleDocCalculationOptionsChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs eArgs) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleIsScriptingRunWorksheetRecalculateChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs eArgs) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleCustomPythonDirPathChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs eArgs) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleDocCalculationVariablesChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs eArgs) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleDefaultUnitSystemChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs eArgs) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public void HandleCustomBaseDerivedUnitsSystemChanged() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleSimplifyUnitSystemToggled(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs eArgs) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void HandleWorksheetNameChanged(global::System.Windows.DependencyObject d, global::System.Windows.DependencyPropertyChangedEventArgs eArgs) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public static double GetWorksheetTop(global::System.Windows.DependencyObject depObj)
    {
        return (double)depObj.GetValue(WorksheetTopProperty);
    }

    public static void SetWorksheetTop(global::System.Windows.DependencyObject depObj, double newTop)
    {
        depObj.SetValue(WorksheetTopProperty, (object)newTop);
    }

    public static double GetWorksheetLeft(global::System.Windows.DependencyObject depObj)
    {
        return (double)depObj.GetValue(WorksheetLeftProperty);
    }

    public static void SetWorksheetLeft(global::System.Windows.DependencyObject depObj, double newLeft)
    {
        depObj.SetValue(WorksheetLeftProperty, (object)newLeft);
    }
    public string GetEngineVersion() => _model.EngineVersion;
    public void BringFirstTagItemIntoView(string tag)
    {
        global::Quire.Controls.Core.IWhiteboardItem whiteboardItem = TraverseWhiteboardItemsForBookmarkTag(WorksheetItems, tag);
        if (whiteboardItem != null)
        {
            _viewModel.VisualHelper.BringIntoView(whiteboardItem);
        }
    }
    public global::Quire.Controls.Core.IWhiteboardItem TraverseWhiteboardItemsForBookmarkTag(global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> itemCollection, string valueTag) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    protected void FireChanged()
    {
        RaiseEvent(new global::System.Windows.RoutedEventArgs(ChangedEvent));
    }

    private void FireChanged(object sender, global::System.EventArgs e)
    {
        FireChanged();
    }

    private bool FireCopyWhiteboardItems(global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem> whiteboardItems)
    {
        global::Quire.Wpf.CustomRoutedEventArgs<global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem>> args =
            new global::Quire.Wpf.CustomRoutedEventArgs<global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IWhiteboardItem>>(
                global::Quire.Controls.Core.CommonRoutedEvents.CopyWhiteboardItemsEvent,
                whiteboardItems);
        RaiseEvent(args);
        return args.Handled;
    }
    private static void SetupServiceProviders()
    {
        global::Quire.Services.AppServiceRegistry.AddService<global::Quire.Controls.Worksheet.IWorksheetItemManager>(new global::Quire.Controls.Worksheet.WorksheetItemManager());
        global::Quire.Services.AppServiceRegistry.AddService<global::Quire.Controls.Worksheet.IControlFactory>(new global::Quire.Controls.Worksheet.ControlFactory());
        global::Quire.Services.AppServiceRegistry.AddService<global::Quire.Controls.Core.Whiteboard.IContainerItemManager>(new global::Quire.Controls.Core.Whiteboard.ContainerItemManager());
    }

    private void VisiblePagesControlSizeChangedHandler(object sender, global::System.Windows.SizeChangedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void OnPageLayoutPropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void OnDragSelectBeyondBorder(global::System.Windows.Rect rect, global::Quire.Controls.Whiteboard.WhiteboardControl control) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void SetupDisplayFormats() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void SetupCommandBindings() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void LaunchHeaderAndFooterOptionsDialog(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    internal global::System.Delegate _CreateDelegate(global::System.Type delegateType, string handler) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ToggleRegionBorderVisibility(global::System.Windows.Input.ExecutedRoutedEventArgs args, global::Quire.Controls.Core.PropertiesForUpdate propertiesForUpdate) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public void UpdateIsRegionBorderShownState() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void HandleEditGoToPage(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void CanSwitchToLineBreakOperator(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecuteClearMathFormat(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecuteIncreaseFontSize(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecuteDecreaseFontSize(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteFontSizeCommands(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteClearMathFormatCommands(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecuteChangeFontColorCommand(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecuteChangeHighlightColorCommand(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public void ExecuteChangeForegroundColorCommand(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public void HandleClearTextFormat(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public void ExecuteChangeBackgroundColorCommand(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static bool ShouldSetColor(global::System.Windows.Media.Brush oldBrush, global::System.Windows.Media.Brush newBrush) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public void HandleApplyTextStyle(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecuteCommandKeepingSelection(global::System.Func<bool> internalCommandDo, string name) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private bool IsBubbledBackCommand(global::System.Windows.RoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private bool IsBubbledBackBorderCommand(global::System.Windows.RoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecuteCommandOnRegionCollection(global::System.Windows.Input.ICommand command, object parameter, global::Quire.Controls.Core.PropertiesForUpdate propertiesForUpdate) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecuteCommandOnRegionCollection(global::System.Windows.Input.ExecutedRoutedEventArgs args, global::Quire.Controls.Core.PropertiesForUpdate propertiesForUpdate) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanSetPlotRegionCommonProperty(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteCommandOnSelfOrRegionCollectionFromLimbo(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args, global::System.Windows.Input.CanExecuteRoutedEventHandler canExecuteOnSelf, bool checkAllRegions) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteCommandOnAllRegionCollectionFromLimbo(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteCommandOnRegionCollectionFromLimbo(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args, bool checkAllRegions) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecutedCommandOnRegionCollectionFromLimbo(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecutedChangeProofingLanguagePropertyCommand(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecutedChangePlotPropertyCommand(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteToggleOleObjectAutoResize(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecutedToggleOleObjectAutoResize(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteOleObjectResetSize(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecutedOleObjectResetSize(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteUpdateOleObjectLink(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ExecutedUpdateOleObjectLink(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanChangeTextStyle(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void HandleTextStyleChangeFromLimbo(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void OnClearAllResultFormats(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanClearResultFormat(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteOnAllSelectionOrSelf(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteOnAnySelectedRegionOrSelf(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanExecuteOnSelectedOrSelf(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args, bool checkAllRegions) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public void HandleLabeledIdFormatChanged(global::System.Windows.DependencyPropertyChangedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public void HandleLabeledIdFormatDictionaryChanged(global::System.Windows.DependencyPropertyChangedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void HandleMatrixFormatChangeFromLimbo(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void OnRestoreDefaultLabeledIdFormat(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void HandleNumberFormatChangeFromLimbo(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ClearLocalDispalyNumberFormat() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void CanSetNumberFormat(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void InitializeCalculationOptionsAndSystemVariables() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void UpdateEngineRestrictedMode() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void ViewModelPropertyChangedHandler(object sender, global::System.ComponentModel.PropertyChangedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void AdjustScrollForPageLayoutModeChange() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void UpdateIsClickableSectionResources() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void HandleToggleCacheWorksheet(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void HandleToggleSpellCheckEnabled(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void HandleToggleCalculationOptions(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void HandleToggleBinOctHexModeCalculationOption(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void SetPageMarginsType(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void SetCustomPageMarginInDips(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void SetPageOrientation(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void SetPageSize(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void SetPageBackgroundColor(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private bool IsDisplayFilePathAvailable() => DisplayFilePath.IsNotEmpty();
    private void CanExecuteFilePathCommands(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs args)
    {
        args.CanExecute = IsDisplayFilePathAvailable();
    }

    private void CopyFilePathToClipboard(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    internal string GetContainingFolderPath()
    {
        if (DebugTools.DevAssert(IsDisplayFilePathAvailable(), null).Failed)
        {
            return "";
        }
        string? directoryName = global::System.IO.Path.GetDirectoryName(DisplayFilePath);
        DebugTools.DevAssert(directoryName.IsNotEmpty(), null);
        return directoryName;
    }

    private void HandleOpenContainingFolder(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void ConvertedFromMC14SetStatusSynchronized(global::System.Windows.DependencyObject control, bool isAutoCalcOn)
    {
        if (global::Quire.Controls.Core.Serialization.SerializationHelperUtils.IsConvertedFromMathcad14(control) & isAutoCalcOn)
        {
            SetStatusSynchronized(control);
        }
    }

    public WorksheetControl(global::Quire.Controls.Core.ITextStylesManager textStylesManager)
    {
        InitializeComponent();
        TextStylesManager = textStylesManager;
        global::System.Windows.ResourceDictionary resourceDictionary = (global::System.Windows.ResourceDictionary)Resources["WorksheetMessages"];
        _model = new WorksheetModel();
        _viewModel = new WorksheetViewModel(_model, resourceDictionary, textStylesManager);
        _viewModel.PageLayout.PropertyChanged += OnPageLayoutPropertyChanged;
        OnPageLayoutPropertyChanged(_viewModel.PageLayout, new global::System.ComponentModel.PropertyChangedEventArgs("PageBodyWidth"));
        HookupToViewModelEvents();
        DataContext = _viewModel;
        WorksheetPropertiesManager.SetOrRemoveWorksheetPropertiesSource(this, doSet: true);
        InitializeCalculationOptionsAndSystemVariables();
        SetupCommandBindings();
        SetupDisplayFormats();
        SetCurrentElement();
        UpdateIsClickableSectionResources();
        global::Quire.Controls.Whiteboard.WhiteboardControl.DragSelectBeyondBorder += OnDragSelectBeyondBorder;
        AddHandler(global::Quire.Controls.Text.RichTextBase.SpellCheckTimerStartEvent, _handleSpellCheckTimerStartEvent);
        SpellCheckEnabled = true;
    }
    private static void SetStatusSynchronized(object control) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public void ApplyWorksheetData(global::Quire.PersistentData.IWorksheetPersistentData worksheetData) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void HandleDisableScriptableControls(global::Quire.Controls.Core.IWhiteboardItem item) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public bool FindOnce(string text, bool startFromCaret, global::System.Windows.Documents.LogicalDirection direction, global::Quire.Controls.Core.FindOptions options, global::System.Collections.Generic.List<global::Quire.Pair<int, int>> subscriptPositions) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public global::Quire.PersistentData.IWorksheetPersistentData GetWorksheetData() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public void ScrollToActiveArea() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public global::Quire.Controls.Worksheet.Printing.IPageSnapshot GetPageSnapshot(int pageIndex) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public global::Quire.Wpf.Printing.PageIndexRange GetPagesContaining(global::Quire.Controls.Core.IWhiteboardItem whiteboardItem) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void AddRegionDataFromSection(global::Quire.Controls.Core.Whiteboard.IWhiteboardControl section, global::Quire.PersistentData.IWorksheetSectionPersistentData data, ref global::Quire.Controls.Worksheet.WorksheetRegionsInfo info) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void CanToggleRegionBorderVisibilityItems(object sender, CanExecuteRoutedEventArgs e)
    {
        if (SelectedDescendants.Any())
            e.CanExecute = SelectedDescendants.Any((IWhiteboardItem item) => item.IsSupportingRegionBorder());
        else
            e.CanExecute = ActiveDescendant != null && ActiveDescendant.IsSupportingRegionBorder();
    }
}
