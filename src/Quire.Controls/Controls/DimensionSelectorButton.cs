#nullable disable
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Quire.Mirror;

namespace Quire.Controls;

public partial class DimensionSelectorButton
{
    public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.RegisterAttached("IsSelected", typeof(bool), typeof(DimensionSelectorButton), new PropertyMetadata(false));

    public static readonly DependencyProperty TitleFormatProperty = DependencyProperty.Register("TitleFormat", typeof(string), typeof(DimensionSelectorButton), new PropertyMetadata(UpdateTitle));

    public static readonly DependencyProperty NoSelectionTitleProperty = DependencyProperty.Register("NoSelectionTitle", typeof(string), typeof(DimensionSelectorButton), new PropertyMetadata(UpdateTitle));

    public static readonly DependencyProperty RowDisplayTextProperty = DependencyProperty.Register("RowDisplayText", typeof(string), typeof(DimensionSelectorButton), new PropertyMetadata(UpdateTitle));

    public static readonly DependencyProperty ColumnDisplayTextProperty = DependencyProperty.Register("ColumnDisplayText", typeof(string), typeof(DimensionSelectorButton), new PropertyMetadata(UpdateTitle));

    private static readonly DependencyPropertyKey TitlePropertyKey = DependencyProperty.RegisterReadOnly("Title", typeof(string), typeof(DimensionSelectorButton), new PropertyMetadata());

    public static readonly DependencyProperty TitleProperty = TitlePropertyKey.DependencyProperty;

    private UniformGrid _child;

    private static void UpdateTitle(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        DimensionSelectorButton button = d as DimensionSelectorButton;
        if (button == null)
        {
            return;
        }
        if (button.TitleFormat == null || button.RowDisplayText == null || button.ColumnDisplayText == null)
        {
            button.Title = button.NoSelectionTitle;
            return;
        }
        try
        {
            button.Title = string.Format(button.TitleFormat, button.RowDisplayText, button.ColumnDisplayText);
        }
        catch
        {
            button.Title = button.NoSelectionTitle;
        }
    }

    public static bool GetIsSelected(DependencyObject obj) => (bool)obj.GetValue(IsSelectedProperty);

    public static void SetIsSelected(DependencyObject obj, bool value) => obj.SetValue(IsSelectedProperty, value);

    public event MouseOverCellHandler MouseOverCell;

    public event Delegate0 Commit;

    // Parked (measured, release IL): the body matches Mathcad (base call, Header, MouseLeave closure) once the members precede it in Mathcad order (fields, static accessors, events), but it is not kept: the body creates DimensionSelectorController, whose HandleMouseOverCell writes CommandParameter, and every CommandParameter shape below is a Release IL mismatch, so an exact constructor would reach a throwing setter. The constructor stays empty, as on main.
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("ctor body matches Release IL in Mathcad order; parked because CommandParameter cannot match (see below)")]
    public DimensionSelectorButton() { }

    public bool IsSelected { get => GetIsSelected(this); set => SetIsSelected(this, value); }

    public object Content => _child;

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        private set => SetValue(TitlePropertyKey, value);
    }

    public string TitleFormat
    {
        get => (string)GetValue(TitleFormatProperty);
        set => SetValue(TitleFormatProperty, value);
    }

    public string NoSelectionTitle
    {
        get => (string)GetValue(NoSelectionTitleProperty);
        set => SetValue(NoSelectionTitleProperty, value);
    }

    public string RowDisplayText
    {
        get => (string)GetValue(RowDisplayTextProperty);
        set => SetValue(RowDisplayTextProperty, value);
    }

    public string ColumnDisplayText
    {
        get => (string)GetValue(ColumnDisplayTextProperty);
        set => SetValue(ColumnDisplayTextProperty, value);
    }

    public int TotalRows
    {
        get => _child.Rows;
        set
        {
            _child.Rows = value;
            PopulateTiles();
        }
    }

    public int TotalColumns
    {
        get => _child.Columns;
        set
        {
            _child.Columns = value;
            PopulateTiles();
        }
    }

    private void PopulateTiles()
    {
        foreach (UIElement child in _child.Children)
        {
            child.MouseEnter -= OnCellMouseEnter;
        }
        _child.Children.Clear();
        for (int i = 0; i < TotalColumns * TotalRows; i++)
        {
            DimensionCell cell = new DimensionCell();
            cell.MouseEnter += OnCellMouseEnter;
            _child.Children.Add(cell);
        }
    }

    private void OnCellMouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (MouseOverCell != null)
        {
            int index = _child.Children.IndexOf(sender as UIElement);
            MouseOverCell(TotalColumns, index);
        }
    }

    public void SetSelection(params int[] cellIndexes)
    {
        foreach (UIElement child in _child.Children)
        {
            SetIsSelected(child, false);
        }
        foreach (int index in cellIndexes)
        {
            SetIsSelected(_child.Children[index], true);
        }
    }

    private void FireCommitIfNeeded(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (!(bool)e.NewValue && Commit != null)
        {
            Commit.Invoke();
        }
    }

    private void FireCommit()
    {
        if (Commit != null)
        {
            Commit.Invoke();
        }
    }

    // Parked (measured, release IL): Mathcad has only an explicit set_CommandParameter override forwarding to the base setter; its getter is the base's virtual member. Shapes tried: (1) explicit get and set forwarders to base: an extra explicit get_CommandParameter is emitted; (2) public new CommandParameter property: public get_ and set_ are emitted instead of the explicit override; (3) explicit property over the base's DependencyProperty accessors: an extra explicit get_CommandParameter with a different body. The base getter is non-virtual in Quire's ButtonDropDown, so no shape avoids the getter.
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("explicit interface getter: Mathcad has no explicit get_CommandParameter (its base getter is virtual); Quire's base getter is not virtual, so an explicit getter is required and adds a method")]
    object global::Quire.Controls.IDimensionSelectorView.CommandParameter { get => throw global::Quire.Mirror.MirrorStub.NotImplemented(); set => throw global::Quire.Mirror.MirrorStub.NotImplemented(); }
}
