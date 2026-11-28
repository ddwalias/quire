using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using Quire.Calculation.Core;
using Quire.Controls.Core.Whiteboard;
using Quire.Controls.ExcelComponent;
using Quire.Controls.Plots.View;
using Quire.Controls.Text;
using Quire.Controls.Worksheet;
using Quire.Core;
using Quire.Undo;
using Quire.Wpf;

namespace Quire.Controls.Core;

[Serializable]
public partial class RegionCollectionWithProperty : DependencyObject, IRegionCollectionWithProperty, ICurrentNumberFormatProperty, INotifyPropertyChanged, ICurrentMatrixFormatProperty, ICurrentTextFormatProperty, IMathFormatElementCollection, IMathFormatOwner, ICurrentMathFormatProperty, ICurrentProofingLanguageProperty
{
    private static readonly Type _typeOfThis;

    public static readonly DependencyProperty TextFormatProperty;

    public static readonly DependencyProperty CalcIsDisabledProperty;

    public static readonly DependencyProperty ShowAxisExpressionsProperty;

    public static readonly DependencyProperty ShowTicksProperty;

    public static readonly DependencyProperty ShowNumbersProperty;

    public static readonly DependencyProperty PlotBackgroundTypeProperty;

    public static readonly DependencyProperty PlotCameraTypeProperty;

    private NumberFormat _currentNumberFormat;

    private MatrixFormat _currentMatrixFormat;

    private TextFormat _currentTextFormat;

    private XmlLanguage _currentProofingLanguage = XmlLanguage.Empty;

    private readonly ObservableRangeCollection<IWhiteboardItem> _regions;

    static RegionCollectionWithProperty()
    {
        _typeOfThis = typeof(RegionCollectionWithProperty);
        TextFormatProperty = TextFormat.TextFormatProperty.AddOwner(_typeOfThis, new FrameworkPropertyMetadata(null, HandleTextFormatChanged));
        CalcIsDisabledProperty = AttachedProperties.CalcIsDisabledProperty.AddOwner(_typeOfThis);
        ShowAxisExpressionsProperty = PlotCommonProperties.ShowAxisExpressionsProperty.AddOwner(_typeOfThis);
        ShowTicksProperty = PlotCommonProperties.ShowTicksProperty.AddOwner(_typeOfThis);
        ShowNumbersProperty = PlotCommonProperties.ShowNumbersProperty.AddOwner(_typeOfThis);
        PlotBackgroundTypeProperty = AttachedProperties.PlotBackgroundTypeProperty.AddOwner(_typeOfThis);
        PlotCameraTypeProperty = AttachedProperties.PlotCameraTypeProperty.AddOwner(_typeOfThis);
    }

    public bool ShowAxisExpressions
    {
        get
        {
            return (bool)GetValue(ShowAxisExpressionsProperty);
        }
        set
        {
            SetValue(ShowAxisExpressionsProperty, value);
        }
    }

    public bool ShowTicks
    {
        get => (bool)GetValue(ShowTicksProperty);
        set => SetValue(ShowTicksProperty, value);
    }

    public bool ShowNumbers
    {
        get => (bool)GetValue(ShowNumbersProperty);
        set => SetValue(ShowNumbersProperty, value);
    }

    public TextFormat TextFormat
    {
        get => (TextFormat)GetValue(TextFormatProperty);
        set => SetValue(TextFormatProperty, value);
    }

    public bool CalcIsDisabled
    {
        get => (bool)GetValue(CalcIsDisabledProperty);
        set => SetValue(CalcIsDisabledProperty, value);
    }

    public BackgroundTypeE PlotBackgroundType
    {
        get
        {
            return (BackgroundTypeE)GetValue(PlotBackgroundTypeProperty);
        }
        set
        {
            SetValue(PlotBackgroundTypeProperty, value);
        }
    }

    public CameraType3D PlotCameraType
    {
        get
        {
            return (CameraType3D)GetValue(PlotCameraTypeProperty);
        }
        set
        {
            SetValue(PlotCameraTypeProperty, value);
        }
    }

    public NumberFormat CurrentNumberFormat
    {
        get => _currentNumberFormat;
        set
        {
            _currentNumberFormat = value;
            FirePropertyChanged(new PropertyChangedEventArgs("CurrentNumberFormat"));
        }
    }

    public MatrixFormat CurrentMatrixFormat
    {
        get => _currentMatrixFormat;
        set
        {
            _currentMatrixFormat = value;
            FirePropertyChanged(new PropertyChangedEventArgs("CurrentMatrixFormat"));
        }
    }

    public TextFormat CurrentTextFormat
    {
        get => _currentTextFormat;
        set
        {
            _currentTextFormat = value;
            FirePropertyChanged(new PropertyChangedEventArgs("CurrentTextFormat"));
        }
    }

    public XmlLanguage CurrentProofingLanguage
    {
        get => _currentProofingLanguage;
        private set
        {
            _currentProofingLanguage = value;
            FirePropertyChanged(new PropertyChangedEventArgs("CurrentProofingLanguage"));
        }
    }

    public RegionCollectionWithProperty(IEnumerable<IWhiteboardItem> regions)
    {
        _regions = (DebugTools.AssertNotNull(regions, null).Passed ? new ObservableRangeCollection<IWhiteboardItem>(regions) : new ObservableRangeCollection<IWhiteboardItem>());
        _regions.RangeChanged += HandleCollectionChanged;
        HandleCollectionChanged(_regions, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, _regions));
    }

    public IEnumerable<IWhiteboardItem> Regions => _regions;

    public void HandleMathFormatChanged(DependencyPropertyChangedEventArgs e)
    {
    }

    public MathFormat MathFormat { get; private set; }

    public MathFormat CurrentMathFormat
    {
        get => MathFormat;
        set => throw new NotImplementedException();
    }

    public IEnumerable<ICurrentMathFormatProperty> MathFormatElements => Regions.OfType<ICurrentMathFormatProperty>();

    public IEnumerable<IRichTextBase> TextBlocks => Regions.OfType<IRichTextBase>();

    private static void SetTextFormatPropertyValueWithCommand(DependencyPropertyChangedEventArgs e, ITextFormatOwner owner, RegionCollectionWithProperty collection)
    {
        DelegateFunction0<bool> doMethod = () =>
        {
            owner.SetTextFormatPropertyValue(e.Property, e.NewValue, isUndoRedo: false);
            return true;
        };
        Delegate0 undoMethod = () =>
        {
            owner.SetTextFormatPropertyValue(e.Property, e.OldValue, isUndoRedo: true);
            collection.TextFormat.UpdateAccordingTo(GetTextFormat(collection._regions, null));
        };
        Delegate0 redoMethod = () =>
        {
            owner.SetTextFormatPropertyValue(e.Property, e.NewValue, isUndoRedo: true);
            collection.TextFormat.UpdateAccordingTo(GetTextFormat(collection._regions, null));
        };
        CommandBuffer.Execute(new UndoableCommand("ApplyPropertyValueFormat", doMethod, undoMethod, redoMethod));
    }

    private static void HandleTextFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        TextFormat oldFormat = args.OldValue as TextFormat;
        TextFormat newFormat = args.NewValue as TextFormat;
        if (d is RegionCollectionWithProperty regionCollectionWithProperty)
        {
            regionCollectionWithProperty.HandleTextFormatChanged(oldFormat, newFormat);
        }
    }

    private void HandleTextFormatChanged(TextFormat oldFormat, TextFormat newFormat)
    {
        if (oldFormat != null)
        {
            oldFormat.FormatChanged -= OnTextFormattingChanged;
        }

        if (newFormat != null)
        {
            newFormat.FormatChanged += OnTextFormattingChanged;
        }

        CurrentTextFormat = TextFormat;
    }

    private void OnTextFormattingChanged(DependencyPropertyChangedEventArgs eventArgs)
    {
        if (EnvironmentScope.IsCurrentlyInsideUndoOrRedo)
        {
            return;
        }

        using (new CommandScope("SetTextFormatOnRegionCollectionCmd"))
        {
            foreach (IWhiteboardItem region in _regions)
            {
                if (region is ITextFormatOwner owner)
                {
                    SetTextFormatPropertyValueWithCommand(eventArgs, owner, this);
                }
                else
                {
                    if (!(region is IWhiteboardControl whiteboardControl))
                    {
                        continue;
                    }

                    foreach (ITextFormatOwner item in whiteboardControl.WhiteboardItems.OfType<ITextFormatOwner>())
                    {
                        SetTextFormatPropertyValueWithCommand(eventArgs, item, this);
                    }
                }
            }
        }
    }

    private void HandleCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        IList list = null;
        NumberFormat compareTo = null;
        MatrixFormat compareTo2 = null;
        TextFormat tf = null;
        bool? initialVal = null;
        BackgroundTypeE? globalType = null;
        CameraType3D? globalValue = null;
        bool? globalValue2 = null;
        XmlLanguage xmlLanguage = XmlLanguage.Empty;
        MathFormat = new MathFormat(this);
        switch (e.Action)
        {
        case NotifyCollectionChangedAction.Add:
            if (_regions.Count - e.NewItems.Count > 0)
            {
                compareTo = CurrentNumberFormat;
                compareTo2 = CurrentMatrixFormat;
                tf = TextFormat;
                initialVal = CalcIsDisabled;
                globalType = PlotBackgroundType;
                globalValue = PlotCameraType;
                globalValue2 = OleObjectAutoResize;
                xmlLanguage = CurrentProofingLanguage;
            }
            list = e.NewItems;
            break;
        default:
            list = _regions;
            break;
        case NotifyCollectionChangedAction.Move:
            break;
        }
        if (list != null)
        {
            CurrentProofingLanguage = ((xmlLanguage == null) ? null : (GetProofingLanguageForRegions(list).Concat(((xmlLanguage == XmlLanguage.Empty) ? null : xmlLanguage).YieldOrEmpty()).HasCommonValue(out var commonValue) ? commonValue : null));
            CurrentNumberFormat = NumberFormat.GetCommonNumberFormat(GetNumberFormatsForRegions(list), compareTo);
            CurrentMatrixFormat = MatrixFormat.GetCommonMatrixFormat(GetMatrixFormatsForRegions(list), compareTo2);
            TextFormat = GetTextFormat(list, tf);
            CalcIsDisabled = GetCalcIsDisabled(list, initialVal);
            PlotBackgroundType = GetPlotBackgroundType(list, globalType);
            PlotCameraType = GetPlotCameraType(list, globalValue);
            UpdateShowAxisExpressions();
            UpdateShowTicks();
            UpdateShowNumbers();
            OleObjectAutoResize = GetOleObjectAutoResizeState(list, globalValue2);
            if (MathFormatElements.All((ICurrentMathFormatProperty mathFormatElement) => mathFormatElement.CurrentMathFormat == null))
            {
                MathFormat = null;
            }
        }
    }

    private void UpdateShowNumbers()
    {
        ShowNumbers = GetPlotsCommonState((IPlotRegionCommonProperties plot) => plot.ShowNumbers, (bool)ShowNumbersProperty.DefaultMetadata.DefaultValue);
    }

    private void UpdateShowTicks()
    {
        ShowTicks = GetPlotsCommonState((IPlotRegionCommonProperties plot) => plot.ShowTicks, (bool)ShowTicksProperty.DefaultMetadata.DefaultValue);
    }

    private void UpdateShowAxisExpressions()
    {
        ShowAxisExpressions = GetPlotsCommonState((IPlotRegionCommonProperties plot) => plot.ShowAxisExpressions, (bool)ShowAxisExpressionsProperty.DefaultMetadata.DefaultValue);
    }

    private TValue GetPlotsCommonState<TValue>(Func<IPlotRegionCommonProperties, TValue> getState, TValue defaultValue)
    {
        return PlotRegions.GetCommonValue(getState, defaultValue);
    }

    private IEnumerable<IPlotRegionCommonProperties> PlotRegions => _regions.OfType<IPlotRegionCommonProperties>();

    private static IEnumerable<NumberFormat> GetNumberFormatsForRegions(IList regions)
    {
        return regions.OfType<ICurrentNumberFormatProperty>().Select((ICurrentNumberFormatProperty region) =>
        {
            if (region is PlotControlBase && region.CurrentNumberFormat != null)
            {
                NumberFormat numberFormat = region.CurrentNumberFormat.Clone();
                numberFormat.ExponentialThreshold = 3;
                return numberFormat;
            }
            return region.CurrentNumberFormat;
        }).ToList();
    }

    private static IEnumerable<XmlLanguage> GetProofingLanguageForRegions(IList regions)
    {
        IEnumerable<ICurrentProofingLanguageProperty> enumerable = regions.OfType<ICurrentProofingLanguageProperty>();
        if (!enumerable.IsNullOrEmpty())
        {
            return enumerable.Select((ICurrentProofingLanguageProperty region) => region.CurrentProofingLanguage);
        }
        return XmlLanguage.Empty.Yield();
    }

    private static IEnumerable<MatrixFormat> GetMatrixFormatsForRegions(IList regions)
    {
        return (from region in regions.OfType<ICurrentMatrixFormatProperty>()
            select region.CurrentMatrixFormat).ToList();
    }

    private static TextFormat GetTextFormat(IList regions, TextFormat tf)
    {
        foreach (IWhiteboardItem region in regions)
        {
            if (region is IRichTextBase)
            {
                tf = new TextFormat((region as IRichTextBase).GetTextFormatForWholeDocument(), tf);
            }
            else if (region is ICurrentTextFormatProperty)
            {
                ICurrentTextFormatProperty currentTextFormatProperty = region as ICurrentTextFormatProperty;
                if (currentTextFormatProperty.CurrentTextFormat != null)
                {
                    tf = new TextFormat(currentTextFormatProperty.CurrentTextFormat, tf);
                }
            }
        }

        return tf;
    }

    private static bool GetCalcIsDisabled(IList regions, bool? initialVal)
    {
        if (initialVal.HasValue && !initialVal.Value)
        {
            return true;
        }
        return regions.OfType<ICalculationHideableChild>().All((ICalculationHideableChild hideable) => hideable == null || hideable.HideFromCalculationContext);
    }

    private static BackgroundTypeE GetPlotBackgroundType(IList regions, BackgroundTypeE? globalType)
    {
        if (globalType.HasValue && globalType.Value == BackgroundTypeE.Undefined)
        {
            return BackgroundTypeE.Undefined;
        }

        foreach (IWhiteboardItem region in regions)
        {
            DependencyObject val = region as DependencyObject;
            if (val.HasLocalValue(AttachedProperties.PlotBackgroundTypeProperty))
            {
                BackgroundTypeE plotBackgroundType = AttachedProperties.GetPlotBackgroundType(val);
                if (!globalType.HasValue)
                {
                    globalType = plotBackgroundType;
                }
                else if (globalType != plotBackgroundType)
                {
                    globalType = BackgroundTypeE.Undefined;
                    break;
                }
            }
        }

        if (!globalType.HasValue)
        {
            return BackgroundTypeE.Undefined;
        }

        return globalType.Value;
    }

    private static CameraType3D GetPlotCameraType(IList regionsList, CameraType3D? globalValue)
    {
        IEnumerable<IGrouping<CameraType3D, DependencyObject>> source = (from region in regionsList.OfType<DependencyObject>()
            where region.HasLocalValue(AttachedProperties.PlotCameraTypeProperty)
            select region).GroupBy(AttachedProperties.GetPlotCameraType);
        if (source.Count() == 1)
        {
            CameraType3D key = source.First().Key;
            if (!globalValue.HasValue || key == globalValue.Value)
            {
                return key;
            }
        }
        return (CameraType3D)AttachedProperties.PlotCameraTypeProperty.DefaultMetadata.DefaultValue;
    }

    public bool HideFromCalculationContext
    {
        get
        {
            return CalcIsDisabled;
        }
        set
        {
            using (new CommandScope("Change HideFromCalculationContext"))
            {
                CalcIsDisabled = value;
                foreach (IWhiteboardItem region in _regions)
                {
                    if (region is ICalculationHideableChild calculationHideableChild)
                    {
                        calculationHideableChild.HideFromCalculationContext = value;
                    }
                }
            }
        }
    }

    public bool AtLeastOneItemImplementsIPlotRegionCommonProperties => !PlotRegions.IsNullOrEmpty();

    public bool AreAllMathRegions
    {
        get
        {
            if (_regions.Count != 0)
            {
                return _regions.All((IWhiteboardItem region) => region is ICalculatable || region is ICalculatableContainer);
            }
            return false;
        }
    }

    public bool AreAllTextRegions
    {
        get
        {
            if (_regions.Count != 0)
            {
                return _regions.All((IWhiteboardItem region) => region is IRichTextBase);
            }
            return false;
        }
    }

    private bool? _oleObjectAutoResize;

    public bool? OleObjectAutoResize
    {
        get
        {
            return _oleObjectAutoResize;
        }
        set
        {
            if (value == _oleObjectAutoResize)
            {
                return;
            }
            _oleObjectAutoResize = value;
            FirePropertyChanged(new PropertyChangedEventArgs("OleObjectAutoResize"));
        }
    }

    private static bool? GetOleObjectAutoResizeState(IList regionsList, bool? globalValue)
    {
        if (DebugTools.DevAssert(regionsList.Count > 0, null).Failed)
        {
            return null;
        }
        IEnumerable<IOleObjectControl> source = regionsList.OfType<IOleObjectControl>();
        if (source.Count() != regionsList.Count)
        {
            return null;
        }
        bool stateToCompare = globalValue ?? source.First().OleObjectAutoResize;
        return source.All((IOleObjectControl oleObjectControl) => oleObjectControl.OleObjectAutoResize == stateToCompare) ? stateToCompare : true;
    }

    public bool CanToggleAutoResizeStateOfOleObjects()
    {
        if (!OleObjectAutoResize.HasValue)
        {
            return false;
        }
        IEnumerable<IOleObjectControl> source = _regions.OfType<IOleObjectControl>();
        DebugTools.DevAssert(source.Count() == _regions.Count, null);
        return source.All((IOleObjectControl ole) => ole.CanToggleAutoResize);
    }

    public bool CanResetSizeOfOleObjects()
    {
        return _regions.OfType<IOleObjectControl>().Any((IOleObjectControl ole) => ole.CanResetSize);
    }

    public bool CanUpdateLinkOfOleObjects()
    {
        return _regions.OfType<IOleObjectControl>().Any((IOleObjectControl ole) => ole.CanUpdateLink);
    }

    public bool CanExecuteOnAllRegions(RoutedCommand command, object parameter)
    {
        if (command == null)
        {
            DebugTools.DevAssert(false, null);
            return false;
        }
        return _regions.All((IWhiteboardItem region) => command.CanExecute(parameter, region as IInputElement));
    }

    public bool CanExecuteOnAnyRegion(RoutedCommand command, object parameter)
    {
        if (command == null)
        {
            DebugTools.DevAssert(false, null);
            return false;
        }
        return _regions.Any((IWhiteboardItem region) => command.CanExecute(parameter, region as IInputElement));
    }

    public void DispatchCommand(ICommand command, object parameter, PropertiesForUpdate propertyForUpdate)
    {
        if (command == null)
        {
            DebugTools.FailAssertion(null, Array.Empty<object>());
            return;
        }
        SetPropertyValueCommandParameter setPropertyValueCommandParameter = parameter as SetPropertyValueCommandParameter;
        using (new CommandScope(command.ToString()))
        {
            foreach (IWhiteboardItem region in _regions)
            {
                if (propertyForUpdate.Equals(PropertiesForUpdate.CurrentMatrixFormat))
                {
                    parameter = new SetPropertyValueCommandParameter((IPropertyAggregate)((DependencyObject)region).GetValue(AttachedProperties.ResultMatrixFormatProperty), setPropertyValueCommandParameter.PropertyName, setPropertyValueCommandParameter.DependencyPropVal);
                }
                if (command is RoutedCommand routedCommand)
                {
                    if (region is TextRegion textRegion && propertyForUpdate == PropertiesForUpdate.TextFormat)
                    {
                        textRegion.SelectAll();
                    }
                    routedCommand.Execute(parameter, region as IInputElement);
                }
                else
                {
                    command.Execute(parameter);
                }
            }
            switch (propertyForUpdate)
            {
            case PropertiesForUpdate.CurrentNumberFormat:
                if (CurrentNumberFormat == null)
                {
                    break;
                }
                else
                {
                    object commonPropertyValueForList2 = PropertyAggregateExtension.GetCommonPropertyValueForList(GetNumberFormatsForRegions(_regions), null, setPropertyValueCommandParameter.PropertyName);
                    CurrentNumberFormat.SetValueByName(setPropertyValueCommandParameter.PropertyName, commonPropertyValueForList2);
                }
                break;
            case PropertiesForUpdate.CurrentMatrixFormat:
                if (CurrentMatrixFormat != null)
                {
                    object commonPropertyValueForList = PropertyAggregateExtension.GetCommonPropertyValueForList(GetMatrixFormatsForRegions(_regions), null, setPropertyValueCommandParameter.PropertyName);
                    CurrentMatrixFormat.SetValueByName(setPropertyValueCommandParameter.PropertyName, commonPropertyValueForList);
                }
                break;
            case PropertiesForUpdate.CurrentNumberFormatClear:
                CurrentNumberFormat = NumberFormat.GetCommonNumberFormat(GetNumberFormatsForRegions(_regions), null);
                break;
            case PropertiesForUpdate.CurrentTextFormat:
                IWhiteboardItem whiteboardItem = _regions.FirstOrDefault((IWhiteboardItem region) => region is IRichTextBase);
                if (whiteboardItem != null)
                {
                    CurrentTextFormat = ((IRichTextBase)whiteboardItem).CurrentTextFormat;
                }
                break;
            case PropertiesForUpdate.PlotBackgroundType:
                PlotBackgroundType = GetPlotBackgroundType(_regions, null);
                break;
            case PropertiesForUpdate.ProofingLanguage:
                XmlLanguage oldLang = CurrentProofingLanguage;
                CommandBuffer.Execute(new UndoableCommand("SetCurrentProofingLanguageOnSelection", () =>
                {
                    CurrentProofingLanguage = (GetProofingLanguageForRegions(_regions).HasCommonValue(out var commonValue) ? commonValue : null);
                    return true;
                }, () =>
                {
                    CurrentProofingLanguage = oldLang;
                }));
                break;
            case PropertiesForUpdate.PlotCameraType:
                PlotCameraType = GetPlotCameraType(_regions, null);
                break;
            case PropertiesForUpdate.ShowAxisExpressions:
                UpdateShowAxisExpressions();
                break;
            case PropertiesForUpdate.ShowTicks:
                UpdateShowTicks();
                break;
            case PropertiesForUpdate.ShowNumbers:
                UpdateShowNumbers();
                break;
            case PropertiesForUpdate.CalcIsDisabled:
                CalcIsDisabled = GetCalcIsDisabled(_regions, null);
                break;
            case PropertiesForUpdate.TextFormat:
                TextFormat oldFormat = new TextFormat(TextFormat);
                DelegateFunction0<bool> doMethod3 = () =>
                {
                    TextFormat = GetTextFormat(_regions, null);
                    return true;
                };
                Delegate0 undoMethod3 = () =>
                {
                    TextFormat = oldFormat;
                };
                CommandBuffer.Execute(new UndoableCommand("UpdateCurrentTextFormat", doMethod3, undoMethod3));
                break;
            case PropertiesForUpdate.OleObjectAutoResize:
                bool? autoResizeOldValue = OleObjectAutoResize;
                bool? autoResizeNewValue = GetOleObjectAutoResizeState(_regions, null);
                DelegateFunction0<bool> doMethod2 = () =>
                {
                    OleObjectAutoResize = autoResizeNewValue;
                    return true;
                };
                Delegate0 undoMethod2 = () =>
                {
                    OleObjectAutoResize = autoResizeOldValue;
                };
                CommandBuffer.Execute(new UndoableCommand("OleObjectAutoResizeOnSelection", doMethod2, undoMethod2));
                break;
            case PropertiesForUpdate.IsRegionBorderVisible:
                ICollection<IWhiteboardItem> supportingRegions = GetSupportingRegionsBorder(_regions);
                DelegateFunction0<bool> doMethod = () =>
                {
                    ToggleSupportingRegionsBorder(supportingRegions);
                    return true;
                };
                Delegate0 undoMethod = () =>
                {
                    ToggleSupportingRegionsBorder(supportingRegions);
                };
                CommandBuffer.Execute(new UndoableCommand("Toggle Region Border Visibility", doMethod, undoMethod));
                break;
            default:
                DebugTools.DevAssert(false, null);
                break;
            case PropertiesForUpdate.None:
                break;
            }
        }
    }

    private void ToggleSupportingRegionsBorder(ICollection<IWhiteboardItem> supportingRegions)
    {
        DependencyObject obj = (supportingRegions.Any() ? (supportingRegions.First() as DependencyObject) : null);
        DebugTools.DevAssert(obj != null, "dependencyObject is null");
        List<ICollapsibleAreaControl> list = supportingRegions.OfType<ICollapsibleAreaControl>().ToList();
        if (list.Any())
        {
            list.Each((ICollapsibleAreaControl area) =>
            {
                area.OnBorderVisibilityCommand();
            });
            supportingRegions = supportingRegions.Where((IWhiteboardItem region) => !(region is ICollapsibleAreaControl)).ToList();
        }
        supportingRegions.OfType<DependencyObject>().Each(WhiteboardDependencyProperties.ToggleRegionBorderVisibility);
        (obj?.TryFindVisualAncestor<IWorksheetControl>())?.UpdateIsRegionBorderShownState();
    }

    private ICollection<IWhiteboardItem> GetSupportingRegionsBorder(ObservableRangeCollection<IWhiteboardItem> regions)
    {
        ICollection<IWhiteboardItem> regionBorderToggleItems = new List<IWhiteboardItem>();
        if (regions.Count() == 1)
        {
            regionBorderToggleItems.Add(regions.First());
        }
        else
        {
            List<IWhiteboardItem> list = regions?.OfType<IWhiteboardItem>().Where((IWhiteboardItem item) => item.IsSupportingRegionBorder()).ToList();
            if (list.All((IWhiteboardItem item) => !IsRegionBorderVisible(item)) || list.All((IWhiteboardItem item) => IsRegionBorderVisible(item)))
            {
                list.Each((IWhiteboardItem item) =>
                {
                    regionBorderToggleItems.Add(item);
                });
            }
            else
            {
                list.Each((IWhiteboardItem item) =>
                {
                    if (!IsRegionBorderVisible(item))
                    {
                        regionBorderToggleItems.Add(item);
                    }
                });
            }
        }
        return regionBorderToggleItems;
        static bool IsRegionBorderVisible(IWhiteboardItem item)
        {
            if (item is ICollapsibleAreaControl collapsibleAreaControl)
            {
                return collapsibleAreaControl.IsBorderVisible;
            }
            DependencyObject val = item as DependencyObject;
            if (val != null)
            {
                return WhiteboardDependencyProperties.GetIsRegionBorderVisible(val);
            }
            return false;
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    private void FirePropertyChanged(PropertyChangedEventArgs e)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, e);
        }
    }
}
