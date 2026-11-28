using System;
using System.Collections.Generic;
using System.Windows.Input;
using Quire.Controls.Core;
using Quire.Controls.Whiteboard;
using Quire.FunctionalitiesLimitation;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public partial class WorksheetCommands
{
    private static readonly Type _typeOfWorksheetControl;
    private static readonly Type _typeOfIWorksheetControl;
    public static readonly RoutedUICommand NewMathRegion;
    public static readonly RoutedUICommand NewTextRegion;
    public static readonly RoutedUICommand NewParagraph;
    public static readonly RoutedUICommand NewImageRegion;
    public static readonly RoutedUICommand NewImageRegionFromPath;
    public static readonly RoutedUICommand NewSpecTable;
    public static readonly RoutedUICommand NewPlot;
    public static readonly RoutedUICommand NewPolarPlot;
    public static readonly RoutedUICommand NewContourPlot;
    public static readonly RoutedUICommand New3DPlot;
    public static readonly RoutedUICommand NewSolveBlock;
    public static readonly RoutedUICommand NewExcelComponent;
    public static readonly RoutedUICommand InsertOleObject;
    public static readonly RoutedUICommand NewChartComponent;
    public static readonly RoutedUICommand NewCollapsibleArea;
    public static readonly RoutedUICommand ImportData;
    public static readonly RoutedUICommand NewIncludeRegion;
    public static readonly RoutedUICommand NewPageNumberRegion;
    public static readonly RoutedUICommand RemovePageNumberRegion;
    public static readonly RoutedUICommand NewSavedDateRegion;
    public static readonly RoutedUICommand RemoveSavedDateRegion;
    public static readonly RoutedUICommand NewFileNameRegion;
    public static readonly RoutedUICommand RemoveFileNameRegion;
    public static readonly RoutedUICommand NewFilePathRegion;
    public static readonly RoutedUICommand RemoveFilePathRegion;
    public static readonly RoutedUICommand EditHeader;
    public static readonly RoutedUICommand EditFooter;
    public static readonly RoutedUICommand LaunchHeaderAndFooterOptionsDialogCommand;
    public static readonly RoutedUICommand NewPageBreak;
    public static readonly RoutedUICommand TogglePageLayout;
    public static readonly RoutedUICommand InsertSpace;
    public static readonly RoutedUICommand RemoveSpaceBelow;
    public static readonly RoutedUICommand RemoveSpaceAbove;
    public static readonly RoutedUICommand InsertPage;
    public static readonly RoutedUICommand ToggleShowGrid;
    public static readonly RoutedUICommand ShowMajorGridlinesCommand;
    public static readonly RoutedUICommand ToggleShowFrame;
    public static readonly RoutedUICommand SetPageMarginsTypeCommand;
    public static readonly RoutedUICommand LaunchCustomMarginsDialogCommand;
    public static readonly RoutedUICommand LaunchSystemUnitDialogCommand;
    public static readonly RoutedUICommand SetCustomPageMarginInDipsCommand;
    public static readonly RoutedUICommand SetPageOrientationCommand;
    public static readonly RoutedUICommand SetPageSizeCommand;
    public static readonly RoutedUICommand CopyFilePathToClipboardCommand;
    public static readonly RoutedUICommand OpenContainingFolderCommand;
    public static readonly RoutedUICommand SetPageBackgroundColorCommand;
    public static readonly RoutedUICommand GotoPage;
    public static readonly RoutedUICommand EditCurrentGotoPage;
    public static readonly RoutedUICommand GoToFirstError;
    public static readonly RoutedUICommand GoToPreviousError;
    public static readonly RoutedUICommand GoToNextError;
    public static readonly RoutedUICommand GoToLastError;
    public static readonly RoutedUICommand StopRunningCalculations;
    public static readonly RoutedUICommand ToggleAutoCalculation;
    public static readonly RoutedUICommand RecalculateWorksheet;
    public static readonly RoutedUICommand CalculateNow;
    public static readonly RoutedUICommand RestoreDefaultLabeledIdFormat;
    public static readonly RoutedUICommand ClearAllResultFormats;
    public static readonly RoutedUICommand ControlEnterContextCommand;
    public static readonly RoutedUICommand RemoveAnnotations;
    public static readonly RoutedUICommand ChangeForegroundColorCommand;
    public static readonly RoutedUICommand ChangeBackgroundColorCommand;
    public static readonly RoutedUICommand ClearTextFormatCommand;
    public static readonly RoutedUICommand ToggleCacheWorksheet;
    public static readonly RoutedUICommand ToggleSpellCheckEnabledCommand;
    public static readonly RoutedUICommand ToggleCalculationOptionsCommand;
    public static readonly RoutedUICommand UpdateWarningsDisplayFilterCommand;
    public static readonly RoutedUICommand ToggleRedefinitionWarningsCommand;
    public static readonly RoutedUICommand ToggleMultithreadingCalculationOptionCommand;
    public static readonly RoutedUICommand ToggleBinOctHexModeCalculationOptionCommand;
    public static readonly RoutedUICommand ToggleSolveBlockLabelsVisibilityCommand;

    static WorksheetCommands()
    {
        _typeOfWorksheetControl = typeof(WorksheetControl);
        _typeOfIWorksheetControl = typeof(IWorksheetControl);
        NewMathRegion = new RoutedUICommandWithFunctionalityKey("New Math Region", "NewMathRegion", _typeOfWorksheetControl, EnumFunctionalityKey.MathRegionCommand);
        NewTextRegion = new RoutedUICommandWithFunctionalityKey("New Text Region", "NewTextRegion", _typeOfWorksheetControl, EnumFunctionalityKey.TextBoxCommand);
        NewParagraph = new RoutedUICommandWithFunctionalityKey("New Paragraph", "NewParagraph", _typeOfWorksheetControl, EnumFunctionalityKey.TextBlockCommand);
        NewImageRegion = new RoutedUICommandWithFunctionalityKey("New Image Region", "NewImageRegion", _typeOfWorksheetControl, EnumFunctionalityKey.ImageCommand);
        NewImageRegionFromPath = new RoutedUICommand("New Image Region From Path", "NewImageRegionFromPath", _typeOfWorksheetControl);
        NewSpecTable = new RoutedUICommandWithFunctionalityKey("New Spec Table", "NewSpecTable", _typeOfWorksheetControl, EnumFunctionalityKey.SpecTableCommand);
        NewPlot = new RoutedUICommandWithFunctionalityKey("New Plot", "NewPlot", _typeOfWorksheetControl, EnumFunctionalityKey.PlotsCategoryXYPlotCommand);
        NewPolarPlot = new RoutedUICommandWithFunctionalityKey("New Polar Plot", "NewPolarPlot", _typeOfWorksheetControl, EnumFunctionalityKey.PlotsCategoryPolarPlotCommand);
        NewContourPlot = new RoutedUICommandWithFunctionalityKey("New Contour Plot", "NewContourPlot", _typeOfWorksheetControl, EnumFunctionalityKey.PlotsCategoryContourPlotCommand);
        New3DPlot = new RoutedUICommandWithFunctionalityKey("New 3D Plot", "New3DPlot", _typeOfWorksheetControl, EnumFunctionalityKey.PlotsCategory3DPlotCommand);
        NewSolveBlock = new RoutedUICommandWithFunctionalityKey("New Solve Block", "NewSolveBlock", _typeOfWorksheetControl, EnumFunctionalityKey.SolveBlockCommand);
        NewExcelComponent = new RoutedUICommandWithFunctionalityKey("New Excel Component", "NewExcelComponent", _typeOfWorksheetControl, EnumFunctionalityKey.IntegratedExcelTableNewExcelComponentCommand);
        InsertOleObject = new RoutedUICommandWithFunctionalityKey("Insert Object", "InsertOleObject", _typeOfWorksheetControl, EnumFunctionalityKey.InsertOleObjectCommand);
        NewChartComponent = new RoutedUICommandWithFunctionalityKey("New Chart Component", "NewChartComponent", _typeOfWorksheetControl, EnumFunctionalityKey.NewChartComponentCommand);
        NewCollapsibleArea = new RoutedUICommandWithFunctionalityKey("New Collapsible Area", "NewCollapsibleArea", _typeOfWorksheetControl, EnumFunctionalityKey.AreaRegionCommand);
        ImportData = new RoutedUICommand("ImportData", "Import Data", _typeOfWorksheetControl);
        NewIncludeRegion = new RoutedUICommandWithFunctionalityKey("New Include Region", "NewIncludeRegion", _typeOfWorksheetControl, EnumFunctionalityKey.IncludeWorksheetWithinWorksheetCommand);
        NewPageNumberRegion = new RoutedUICommand("New PageNumber Region", "NewPageNumberRegion", _typeOfWorksheetControl);
        RemovePageNumberRegion = new RoutedUICommand("RemovePageNumberRegion", "Delete PageNumber Region", _typeOfWorksheetControl);
        NewSavedDateRegion = new RoutedUICommand("NewSavedDateRegion", "New SavedDate Region", _typeOfWorksheetControl);
        RemoveSavedDateRegion = new RoutedUICommand("RemoveSavedDateRegion", "Delete SavedDate Region", _typeOfWorksheetControl);
        NewFileNameRegion = new RoutedUICommand("NewFileNameRegion", "New FileName Region", _typeOfWorksheetControl);
        RemoveFileNameRegion = new RoutedUICommand("RemoveFileNameRegion", "Delete FileName Region", _typeOfWorksheetControl);
        NewFilePathRegion = new RoutedUICommand("NewFilePathRegion", "New FilePath Region", _typeOfWorksheetControl);
        RemoveFilePathRegion = new RoutedUICommand("RemoveFilePathRegion", "Delete FilePath Region", _typeOfWorksheetControl);
        EditHeader = new RoutedUICommand("EditHeader", "Edit Header", _typeOfWorksheetControl);
        EditFooter = new RoutedUICommand("EditFooter", "Edit Footer", _typeOfWorksheetControl);
        LaunchHeaderAndFooterOptionsDialogCommand = new RoutedUICommandWithFunctionalityKey("LaunchHeaderAndFooterOptionsDialog", "LaunchHeaderAndFooterOptionsDialog", _typeOfWorksheetControl, EnumFunctionalityKey.LaunchHeaderAndFooterOptionsDialogCommand);
        NewPageBreak = new RoutedUICommandWithFunctionalityKey("New PageBreak Region", "NewPageBreak", _typeOfIWorksheetControl, EnumFunctionalityKey.PageBreakCommand);
        TogglePageLayout = new RoutedUICommandWithFunctionalityParameterKey("Toggle between PageMode and DraftMode", "TogglePageLayout", _typeOfIWorksheetControl, new Dictionary<object, EnumFunctionalityKey>
        {
            {
                PageLayoutMode.PageMode,
                EnumFunctionalityKey.PageViewCommand
            },
            {
                PageLayoutMode.DraftMode,
                EnumFunctionalityKey.DraftViewCommand
            }
        });
        InsertSpace = WhiteboardCommands.InsertVerticalSpace;
        RemoveSpaceBelow = WhiteboardCommands.DeleteVerticalSpaceBelow;
        RemoveSpaceAbove = WhiteboardCommands.DeleteVerticalSpaceAbove;
        InsertPage = new RoutedUICommand("InsertPage", "Insert page", _typeOfWorksheetControl);
        ToggleShowGrid = new RoutedUICommand("ToggleShowGrid", "Toggle Show Grid", _typeOfWorksheetControl);
        ShowMajorGridlinesCommand = new RoutedUICommandWithFunctionalityKey("Show Major Gridlines", "ShowMajorGridlines", _typeOfWorksheetControl, EnumFunctionalityKey.ShowMajorGridlines);
        ToggleShowFrame = new RoutedUICommandWithFunctionalityKey("Toggle Show Frame", "ToggleShowFrame", _typeOfWorksheetControl, EnumFunctionalityKey.ToggleShowFrame);
        SetPageMarginsTypeCommand = new RoutedUICommand("Set Page Margins Type", "SetPageMarginsType", _typeOfWorksheetControl);
        LaunchCustomMarginsDialogCommand = new RoutedUICommandWithFunctionalityKey("Launch Custom Margins Dialog", "LaunchCustomMarginsDialog", _typeOfWorksheetControl, EnumFunctionalityKey.SetCustomMargins);
        LaunchSystemUnitDialogCommand = new RoutedUICommandWithFunctionalityKey("Launch System Unit Dialog", "LaunchSystemUnitDialog", _typeOfWorksheetControl, EnumFunctionalityKey.LaunchSystemUnitDialogCommand);
        SetCustomPageMarginInDipsCommand = new RoutedUICommandWithFunctionalityKey("Set Custom Page Margin In Dips", "SetCustomPageMarginInDips", _typeOfWorksheetControl, EnumFunctionalityKey.SetCustomMargins);
        SetPageOrientationCommand = new RoutedUICommand("Set Page Orientation", "SetPageOrientation", _typeOfWorksheetControl);
        SetPageSizeCommand = new RoutedUICommandWithFunctionalityKey("Set Page Size", "SetPageSize", _typeOfWorksheetControl, EnumFunctionalityKey.SetPageSizeCommand);
        CopyFilePathToClipboardCommand = new RoutedUICommandWithFunctionalityKey("Copy Full File Path", "CopyFilePathToClipboard", _typeOfWorksheetControl, EnumFunctionalityKey.CopyFilePathToClipboardCommand);
        OpenContainingFolderCommand = new RoutedUICommandWithFunctionalityKey("Open Containing Folder", "HandleOpenContainingFolder", _typeOfWorksheetControl, EnumFunctionalityKey.OpenContainingFolderCommand);
        SetPageBackgroundColorCommand = new RoutedUICommandWithFunctionalityKey("Set Page Background color", "SetPageBackgroundColor", _typeOfWorksheetControl, EnumFunctionalityKey.SetPageBackgroundColor);
        GotoPage = new RoutedUICommandWithFunctionalityKey("goto page by user selection.", "GotoPage", _typeOfWorksheetControl, EnumFunctionalityKey.GotoPage);
        EditCurrentGotoPage = new RoutedUICommandWithFunctionalityKey("edit current page in goto page.", "EditCurrentGotoPage", _typeOfWorksheetControl, EnumFunctionalityKey.EditCurrentGotoPage);
        GoToFirstError = new RoutedUICommandWithFunctionalityKey("Go to first error", "GoToFirstError", _typeOfWorksheetControl, EnumFunctionalityKey.ErrorTracingFirstCommand);
        GoToPreviousError = new RoutedUICommandWithFunctionalityKey("Go to previous error", "GoToPreviousError", _typeOfWorksheetControl, EnumFunctionalityKey.ErrorTracingPreviousCommand);
        GoToNextError = new RoutedUICommandWithFunctionalityKey("Go to next error", "GoToNextError", _typeOfWorksheetControl, EnumFunctionalityKey.ErrorTracingNextCommand);
        GoToLastError = new RoutedUICommandWithFunctionalityKey("Go to last error", "GoToLastError", _typeOfWorksheetControl, EnumFunctionalityKey.ErrorTracingLastCommand);
        StopRunningCalculations = new RoutedUICommand("StopRunningCalculations", "Stop Running Calculations", _typeOfWorksheetControl);
        ToggleAutoCalculation = new RoutedUICommand("ToggleAutoCalculation", "Toggle Auto Calculation enabled stauts", _typeOfWorksheetControl);
        RecalculateWorksheet = new RoutedUICommandWithFunctionalityKey("Recalculate Document", "RecalculateWorksheet", _typeOfWorksheetControl, EnumFunctionalityKey.RecalculateWorksheetCommand);
        CalculateNow = new RoutedUICommandWithFunctionalityKey("CalculateNow", "CalculateNow", _typeOfWorksheetControl, EnumFunctionalityKey.CalculateNowCommand);
        RestoreDefaultLabeledIdFormat = new RoutedUICommand("Restore the specific labeled identifier format to default", "RestoreDefaultLabeledIdFormat", _typeOfWorksheetControl);
        ClearAllResultFormats = new RoutedUICommand("ClearAllResultFormats", "Clear all result Nnumber format", _typeOfWorksheetControl);
        ControlEnterContextCommand = new RoutedUICommand("Insert page break or toggle selection", "CtrlEnterCommand", _typeOfIWorksheetControl);
        RemoveAnnotations = new RoutedUICommand("RemoveAnnotations", "Remove Annotations", _typeOfWorksheetControl);
        ChangeForegroundColorCommand = new RoutedUICommand("ChangeForegroundColor", "Change Foreground Color", _typeOfWorksheetControl);
        ChangeBackgroundColorCommand = new RoutedUICommand("ChangeBackgroundColor", "Change Background Color", _typeOfWorksheetControl);
        ClearTextFormatCommand = new RoutedUICommandWithFunctionalityKey("OverrideTextFormat", "Clear Text Format", _typeOfWorksheetControl, EnumFunctionalityKey.ClearTextFormat);
        ToggleCacheWorksheet = new RoutedUICommandWithFunctionalityKey("Toggle Cache Worksheet", "ToggleCacheWorksheet", _typeOfWorksheetControl, EnumFunctionalityKey.CacheWorksheetCommand);
        ToggleSpellCheckEnabledCommand = new RoutedUICommandWithFunctionalityKey("Toggle Spell Check Enabled", "ToggleSpellCheckEnabled", _typeOfWorksheetControl, EnumFunctionalityKey.ToggleSpellCheckEnabledCommand);
        ToggleCalculationOptionsCommand = new RoutedUICommandWithFunctionalityParameterKey("Toggle calculation options", "ToggleCalculationOptions", _typeOfWorksheetControl, new Dictionary<object, EnumFunctionalityKey>
        {
            {
                CalculationOptions.StrictComparisionsProperty,
                EnumFunctionalityKey.CalculationOptionsApproximateEqualityCommand
            },
            {
                CalculationOptions.StringsIndexedFromOriginProperty,
                EnumFunctionalityKey.CalculationOptionsOriginInStringsCommand
            },
            {
                CalculationOptions.StrictSingularityCheckingProperty,
                EnumFunctionalityKey.CalculationOptionsStrictSingularityCheckCommand
            },
            {
                CalculationOptions.UnitsAndConstantsInSymbolicsProperty,
                EnumFunctionalityKey.CalculationOptionsUnitsOrConstantsInSymbolicsCommand
            }
        });
        UpdateWarningsDisplayFilterCommand = new RoutedUICommandWithFunctionalityKey("Update Redefinition Warnings filter", "UpdateWarningsDisplayFilter", _typeOfWorksheetControl, EnumFunctionalityKey.UpdateWarningsDisplayFilterCommand);
        ToggleRedefinitionWarningsCommand = new RoutedUICommandWithFunctionalityKey("Toggle Redefinition Warnings Command on/off and toggle its options", "ToggleRedefinitionWarnings", _typeOfWorksheetControl, EnumFunctionalityKey.ToggleRedefinitionWarningsCommand);
        ToggleMultithreadingCalculationOptionCommand = new RoutedUICommandWithFunctionalityKey("Toggle calculation multi-threading on/off", "ToggleMultithreadingCalculationOption", _typeOfWorksheetControl, EnumFunctionalityKey.CalculationOptionsMultithreadingCommand);
        ToggleBinOctHexModeCalculationOptionCommand = new RoutedUICommandWithFunctionalityKey("Toggle calculation bin/oct/hex mode on/off", "ToggleBinOctHexModeCalculationOption", _typeOfWorksheetControl, EnumFunctionalityKey.CalculationOptionsBinOctHexModeCommand);
        ToggleSolveBlockLabelsVisibilityCommand = new RoutedUICommandWithFunctionalityKey("Toggle visibility of Solve Block Labels", "ToggleSolveBlockLabelsVisibility", _typeOfWorksheetControl, EnumFunctionalityKey.ToggleSolveBlockLabelsVisibilityCommand);
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewMathRegion), Gestures.CtrlShiftM));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewTextRegion), Gestures.CtrlT));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewParagraph), Gestures.CtrlShiftT));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewSpecTable), Gestures.Ctrl6));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewSolveBlock), Gestures.Ctrl7));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewChartComponent), Gestures.Ctrl1));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewPlot), Gestures.Ctrl2));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewPolarPlot), Gestures.Ctrl4));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewContourPlot), Gestures.Ctrl5));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(New3DPlot), Gestures.Ctrl3));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewIncludeRegion), Gestures.CtrlShiftW));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewExcelComponent), Gestures.CtrlShiftE));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(InsertOleObject), Gestures.CtrlShiftO));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(NewCollapsibleArea), Gestures.CtrlShiftA));
        ControlEnterContextCommand.InputGestures.Add(Gestures.CtrlEnter);
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(CalculateNow), Gestures.F5));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(CalculateNow), Gestures.F9));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(RecalculateWorksheet), Gestures.CtrlF5));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(RecalculateWorksheet), Gestures.CtrlF9));
        CommandManager.RegisterClassInputBinding(_typeOfWorksheetControl, new InputBinding(new InputBindingFunctionalityCommandWrapper(EditCurrentGotoPage), Gestures.CtrlAltG));
    }
}
