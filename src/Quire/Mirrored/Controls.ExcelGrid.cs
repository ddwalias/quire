using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using Quire.Controls.Core.Excel;

namespace Quire.Controls;

public partial class ExcelGrid
{
    private static readonly DependencyPropertyKey RowsPropertyKey = DependencyProperty.RegisterReadOnly("Rows", typeof(IEnumerable<ExcelRow>), typeof(ExcelGrid), new FrameworkPropertyMetadata(new List<ExcelRow>()));

    public static readonly DependencyProperty RowsProperty = RowsPropertyKey.DependencyProperty;

    public static readonly DependencyPropertyKey ColumnsPropertyKey = DependencyProperty.RegisterReadOnly("Columns", typeof(IEnumerable<string>), typeof(ExcelGrid), new FrameworkPropertyMetadata((object)null));

    public static readonly DependencyProperty ColumnsProperty = ColumnsPropertyKey.DependencyProperty;

    private static readonly DependencyPropertyKey SheetNamePropertyKey = DependencyProperty.RegisterReadOnly("SheetName", typeof(string), typeof(ExcelGrid), new FrameworkPropertyMetadata((object)null));

    public static readonly DependencyProperty SheetNameProperty = SheetNamePropertyKey.DependencyProperty;

    public static readonly DependencyProperty SelectedRangeProperty = DependencyProperty.Register("SelectedRange", typeof(string), typeof(ExcelGrid));

    public static readonly DependencyProperty SelectedColumnsProperty = DependencyProperty.Register("SelectedColumns", typeof(string), typeof(ExcelGrid), new FrameworkPropertyMetadata(SelectedRangeChanged));

    public static readonly DependencyProperty SelectedRowsProperty = DependencyProperty.Register("SelectedRows", typeof(string), typeof(ExcelGrid), new FrameworkPropertyMetadata(SelectedRangeChanged));

    private static readonly DependencyProperty SelectionValidProperty = DependencyProperty.Register("SelectionValid", typeof(bool), typeof(ExcelGrid), new FrameworkPropertyMetadata(false));

    public static readonly DependencyProperty ZoomProperty = DependencyProperty.Register("Zoom", typeof(double), typeof(ExcelGrid), new FrameworkPropertyMetadata(1.0));

    public static readonly DependencyProperty WorksheetHasDataProperty = DependencyProperty.Register("WorksheetHasData", typeof(bool), typeof(ExcelGrid), new FrameworkPropertyMetadata(false));

    private bool _userSelection;

    public ExcelGrid()
    {
        InitializeComponent();
    }

    public IEnumerable<ExcelRow> Rows
    {
        get
        {
            return (IEnumerable<ExcelRow>)GetValue(RowsProperty);
        }
        private set
        {
            SetValue(RowsPropertyKey, value);
        }
    }

    public IEnumerable<string> Columns
    {
        get
        {
            return (IEnumerable<string>)GetValue(ColumnsProperty);
        }
        private set
        {
            SetValue(ColumnsPropertyKey, value);
        }
    }

    public string SheetName
    {
        get
        {
            return (string)GetValue(SheetNameProperty);
        }
        private set
        {
            SetValue(SheetNamePropertyKey, value);
        }
    }

    public string SelectedRange
    {
        get
        {
            return (string)GetValue(SelectedRangeProperty);
        }
        set
        {
            SetValue(SelectedRangeProperty, value);
        }
    }

    public string SelectedColumns
    {
        get
        {
            return (string)GetValue(SelectedColumnsProperty);
        }
        set
        {
            SetValue(SelectedColumnsProperty, value);
        }
    }

    public string SelectedRows
    {
        get
        {
            return (string)GetValue(SelectedRowsProperty);
        }
        set
        {
            SetValue(SelectedRowsProperty, value);
        }
    }

    private static void SelectedRangeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ExcelGrid excelGrid = (ExcelGrid)d;
        if (excelGrid.IsLoaded)
        {
            excelGrid.SelectCells();
        }
        else
        {
            excelGrid.Dispatcher.BeginInvoke(new Action(excelGrid.SelectCells), DispatcherPriority.Loaded);
        }
    }

    public bool SelectionValid
    {
        get
        {
            return (bool)GetValue(SelectionValidProperty);
        }
        set
        {
            SetValue(SelectionValidProperty, value);
        }
    }

    public double Zoom
    {
        get
        {
            return (double)GetValue(ZoomProperty);
        }
        set
        {
            SetValue(ZoomProperty, value);
        }
    }

    public bool WorksheetHasData
    {
        get
        {
            return (bool)GetValue(WorksheetHasDataProperty);
        }
        set
        {
            SetValue(WorksheetHasDataProperty, value);
        }
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (!(DataContext is ExcelSheet excelSheet))
        {
            return;
        }

        dataGrid1.Columns.Clear();
        foreach (string column in excelSheet.Columns)
        {
            Binding binding = new Binding("Cells")
            {
                Converter = new GetCellValueAtColumnConverter(),
                ConverterParameter = column
            };
            DataGridTextColumn item = new DataGridTextColumn
            {
                Header = column,
                Binding = binding
            };
            dataGrid1.Columns.Add(item);
        }

        Rows = excelSheet.Rows;
        Columns = excelSheet.Columns;
        SheetName = excelSheet.Name;
        if (dataGrid1.IsLoaded)
        {
            SelectAllDataIfNotEmpty();
        }
        else
        {
            dataGrid1.Dispatcher.BeginInvoke(new Action(SelectAllDataIfNotEmpty), DispatcherPriority.Loaded);
        }
    }

    private void SelectAllDataIfNotEmpty()
    {
        WorksheetHasData = Rows.Count() > 0;
        if (WorksheetHasData)
        {
            dataGrid1.SelectAllCells();
        }
        else
        {
            ClearSelection();
        }
    }

    private void OnSelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
    {
        HandleSelectedCellsChanged();
    }

    private void HandleSelectedCellsChanged()
    {
        IList<DataGridCellInfo> selectedCells = dataGrid1.SelectedCells;
        if (selectedCells == null || selectedCells.Count <= 0)
        {
            ClearSelection();
            return;
        }

        DataGridCellInfo first = selectedCells.First();
        DataGridCellInfo last = selectedCells.Last();
        string firstColumn = first.Column.Header.ToString();
        string lastColumn = last.Column.Header.ToString();
        int firstRow = ((ExcelRow)first.Item).Row;
        int lastRow = ((ExcelRow)last.Item).Row;
        _userSelection = true;
        SelectedColumns = string.Format("{0} - {1}", firstColumn, lastColumn);
        SelectedRows = string.Format("{0} - {1}", firstRow, lastRow);
        _userSelection = false;
        SetSelectedRange(firstRow, lastRow, firstColumn, lastColumn);
        SelectionValid = true;
    }

    private void ClearSelection()
    {
        _userSelection = true;
        SelectedColumns = string.Empty;
        SelectedRows = string.Empty;
        SelectedRange = string.Empty;
        _userSelection = false;
        SelectionValid = false;
    }

    private void dataGrid1_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            e.Handled = true;
        }
    }

    private void SelectCells()
    {
        if (_userSelection || string.IsNullOrEmpty(SelectedRows) || string.IsNullOrEmpty(SelectedColumns))
        {
            return;
        }

        if (!new ColumnsValidationRule().GetFirstLastColumns(SelectedColumns, out string firstColumn, out string lastColumn))
        {
            return;
        }

        firstColumn = ExcelReader.MinColumn(firstColumn, Columns.Last());
        lastColumn = ExcelReader.MinColumn(lastColumn, Columns.Last());
        if (!new RowsValidationRule().GetFirstLastRows(SelectedRows, out int firstRow, out int lastRow))
        {
            return;
        }

        firstRow = Math.Min(firstRow, Rows.Count());
        lastRow = Math.Min(lastRow, Rows.Count());
        dataGrid1.SelectedCellsChanged -= OnSelectedCellsChanged;
        dataGrid1.SelectedCells.Clear();
        try
        {
            DataGridColumn first = dataGrid1.Columns.First(dataGridColumn => (string)dataGridColumn.Header == firstColumn);
            int firstColumnIndex = dataGrid1.Columns.IndexOf(first);
            DataGridColumn last = dataGrid1.Columns.First(dataGridColumn => (string)dataGridColumn.Header == lastColumn);
            int lastColumnIndex = dataGrid1.Columns.IndexOf(last);
            InvokeAddRegion(dataGrid1, firstRow, lastRow, firstColumnIndex, lastColumnIndex);
        }
        catch
        {
            List<ExcelRow> rows = Rows.ToList();
            for (int row = firstRow; row <= lastRow; row++)
            {
                string columnName = firstColumn;
                while (ExcelReader.CompareColumn(columnName, lastColumn) <= 0)
                {
                    string col1 = columnName;
                    ExcelRow excelRow = rows[row - 1];
                    DataGridColumn column = dataGrid1.Columns.First(dataGridColumn => (string)dataGridColumn.Header == col1);
                    dataGrid1.SelectedCells.Add(new DataGridCellInfo(excelRow, column));
                    columnName = ExcelReader.GetNextColumn(columnName);
                }
            }
        }

        dataGrid1.SelectedCellsChanged += OnSelectedCellsChanged;
        Dispatcher.BeginInvoke(new Action(HandleSelectedCellsChanged));
    }

    internal static void InvokeAddRegion(DataGrid dataGrid, int firstRow, int lastRow, int firstColumn, int lastColumn)
    {
        dataGrid.SelectedCells.GetType().GetMethod("AddRegion", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(dataGrid.SelectedCells, new object[4]
        {
            firstRow - 1,
            firstColumn,
            lastRow - firstRow + 1,
            lastColumn - firstColumn + 1
        });
    }

    private void SetSelectedRange(int firstRow, int lastRow, string firstColumn, string lastColumn)
    {
        SelectedRange = string.Format("{0}!{1}{2}:{3}{4}", SheetName, firstColumn, firstRow, lastColumn, lastRow);
    }

    internal ExcelGrid _this;

    internal DataGrid dataGrid1;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/controls/excelgrid.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (ExcelGrid)target;
                _this.DataContextChanged += OnDataContextChanged;
                break;
            case 2:
                dataGrid1 = (DataGrid)target;
                dataGrid1.SelectedCellsChanged += OnSelectedCellsChanged;
                dataGrid1.PreviewMouseDown += dataGrid1_PreviewMouseDown;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
