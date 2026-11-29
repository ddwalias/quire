#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;
using Quire.Controls;

namespace Quire;

public partial class MathFunctionsRibbonBar
{
    public MathFunctionsRibbonBar() => InitializeComponent();

    private void BesselFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "BesselCategoryForFunctions");
    }

    private void CurveFittingFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "CurveFittingAndSmoothingCategoryForFunctions");
    }

    private void DataAnalysisFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "DataAnalysisCategoryForFunctions");
    }

    private void DesignOfExperimentsFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "DesignOfExperimentsCategoryForFunctions");
    }

    private void DifferentialEquationsFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "DifferentialEquationsCategoryForFunctions");
    }

    private void FileAccessFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "FileAccessCategoryForFunctions");
    }

    private void ImageProcessingFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "ImageProcessingCategoryForFunctions");
    }

    private void ProbabilityFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "ProbabilityDistributionCategoryForFunctions");
    }

    private void SignalProcessingFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "SignalProcessingCategoryForFunctions");
    }

    private void SolvingFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "SolvingCategoryForFunctions");
    }

    private void StatisticsFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "StatisticsCategoryForFunctions");
    }

    private void VectorAndMatrixFunctions(object sender, FilterEventArgs e)
    {
        SymbolDescriptorFilter.FilterByCategoryKey(e, "VectorAndMatrixCategory");
    }

    internal MathFunctionsRibbonBar Part_MathFunctionsRibbonBar;

    internal ButtonDropDown besselFunctionsDropdown;

    internal ButtonDropDown curveFittingFunctionsDropdown;

    internal ButtonDropDown dataAnalysisFunctionsDropdown;

    internal ButtonDropDown designOfExperimentsFunctionsDropdown;

    internal ButtonDropDown differentialEquationsFunctionsDropdown;

    internal ButtonDropDown fileAccessFunctionsDropdown;

    internal ButtonDropDown imageProcessingFunctionsDropdown;

    internal ButtonDropDown probabilityFunctionsDropdown;

    internal ButtonDropDown signalProcessingFunctionsDropdown;

    internal ButtonDropDown solvingFunctionsDropdown;

    internal ButtonDropDown statisticsFunctionsDropdown;

    internal ButtonDropDown vectorAndMatrixFunctionsDropdown;

    internal ButtonDropDown allFunctionsDropdown;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/mathfunctionsribbonbar.xaml", UriKind.Relative);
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
                Part_MathFunctionsRibbonBar = (MathFunctionsRibbonBar)target;
                break;
            case 2:
                ((CollectionViewSource)target).Filter += BesselFunctions;
                break;
            case 3:
                ((CollectionViewSource)target).Filter += CurveFittingFunctions;
                break;
            case 4:
                ((CollectionViewSource)target).Filter += DataAnalysisFunctions;
                break;
            case 5:
                ((CollectionViewSource)target).Filter += DesignOfExperimentsFunctions;
                break;
            case 6:
                ((CollectionViewSource)target).Filter += DifferentialEquationsFunctions;
                break;
            case 7:
                ((CollectionViewSource)target).Filter += FileAccessFunctions;
                break;
            case 8:
                ((CollectionViewSource)target).Filter += ImageProcessingFunctions;
                break;
            case 9:
                ((CollectionViewSource)target).Filter += ProbabilityFunctions;
                break;
            case 10:
                ((CollectionViewSource)target).Filter += SignalProcessingFunctions;
                break;
            case 11:
                ((CollectionViewSource)target).Filter += SolvingFunctions;
                break;
            case 12:
                ((CollectionViewSource)target).Filter += StatisticsFunctions;
                break;
            case 13:
                ((CollectionViewSource)target).Filter += VectorAndMatrixFunctions;
                break;
            case 14:
                besselFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 15:
                curveFittingFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 16:
                dataAnalysisFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 17:
                designOfExperimentsFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 18:
                differentialEquationsFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 19:
                fileAccessFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 20:
                imageProcessingFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 21:
                probabilityFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 22:
                signalProcessingFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 23:
                solvingFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 24:
                statisticsFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 25:
                vectorAndMatrixFunctionsDropdown = (ButtonDropDown)target;
                break;
            case 26:
                allFunctionsDropdown = (ButtonDropDown)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
