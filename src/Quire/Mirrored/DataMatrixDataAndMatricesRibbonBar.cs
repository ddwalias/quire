using System.ComponentModel;
using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls;

namespace Quire;

public partial class DataMatrixDataAndMatricesRibbonBar
{
    public DataMatrixDataAndMatricesRibbonBar() => InitializeComponent();

    private void VectorAndMatrixFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "VectorAndMatrixCategory");
    }

    private void VectorAndMatrixOperators(object sender, FilterEventArgs e)
    {
        object[] visualOperatorDescriptors = new object[7]
        {
            VisualOperatorDescriptorTable.Default["CROSSPRODUCT"],
            VisualOperatorDescriptorTable.Default["DETERMINANT"],
            VisualOperatorDescriptorTable.Default["MATRIX_COLUMN"],
            VisualOperatorDescriptorTable.Default["MATRIX_INDEX"],
            VisualOperatorDescriptorTable.Default["MATRIX_ROW"],
            VisualOperatorDescriptorTable.Default["MATRIX_TRANSPOSE"],
            VisualOperatorDescriptorTable.Default["VECTORIZATION"]
        };
        SymbolDescriptorFilter.FilterByCanonicalName(e, visualOperatorDescriptors);
    }

    internal DimensionSelectorButton Part_DataAndMatrices_InsertMatrix_DimensionSelector;

    internal DimensionSelectorButton Part_DataAndMatrices_InsertTable_DimensionSelector;

    internal ButtonDropDown vectorAndMatrixOperatorsDropdown;

    internal ButtonDropDown vectorAndMatrixFunctionsDropdown;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/datamatrixdataandmatricesribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                ((CollectionViewSource)target).Filter += VectorAndMatrixOperators;
                break;
            case 2:
                ((CollectionViewSource)target).Filter += VectorAndMatrixFunctions;
                break;
            case 3:
                Part_DataAndMatrices_InsertMatrix_DimensionSelector = (DimensionSelectorButton)target;
                break;
            case 4:
                Part_DataAndMatrices_InsertTable_DimensionSelector = (DimensionSelectorButton)target;
                break;
            case 5:
                vectorAndMatrixOperatorsDropdown = (ButtonDropDown)target;
                break;
            case 6:
                vectorAndMatrixFunctionsDropdown = (ButtonDropDown)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
