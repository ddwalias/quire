#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Quire.Controls;
using Quire.Controls.Core;
using Quire.Controls.Plots.ViewModel;
using Quire.Undo;

namespace Quire.Controls.Plots;

public abstract partial class PlotGraphAxisBase
{
    private static readonly Type _typeOfThis;

    public const int TickMarksDefault = 11;

    protected static readonly SolidColorBrush NumbersBrush;

    protected readonly SolidColorBrush LineBrush = NumbersBrush.Clone();

    public static readonly DependencyProperty LineColorProperty;

    protected EquationControlWithTransform _startEquation;

    protected EquationControlWithTransform _secondTickEquation;

    protected EquationControlWithTransform _endEquation;

    protected bool LimitSExpressionChanging;

    protected VisualCollection VisualChildren;

    private IAxisViewModel _viewModel;

    public static readonly DependencyProperty ShowGridLinesProperty;

    public static readonly DependencyProperty GridLineColorProperty;

    internal readonly SolidColorBrush GridLineBrush = new SolidColorBrush(PlotCommonConstants.DefaultGridLineColor);

    public static readonly DependencyProperty TickMarksProperty;

    protected internal readonly Label _firstLabel = new AxisLimitLabel
    {
        LabelType = AxisLimitLabelType.Lower
    };

    protected internal readonly Label _secondLabel = new AxisLimitLabel
    {
        LabelType = AxisLimitLabelType.Interval
    };

    protected internal readonly Label _lastLabel = new AxisLimitLabel
    {
        LabelType = AxisLimitLabelType.Upper
    };

    protected abstract void UnhookFromViewModel();

    protected abstract void HookToViewModel();

    protected PlotGraphAxisBase()
    {
        VisualChildren = new VisualCollection(this);
        InitializeLimitEquation();
    }

    protected abstract void ShowLimitsExpressions();

    protected abstract void HideLimitsExpressions();

    static PlotGraphAxisBase()
    {
        _typeOfThis = typeof(PlotGraphAxisBase);
        NumbersBrush = new SolidColorBrush(Color.FromRgb(112, 112, 112));
        LineColorProperty = DependencyProperty.Register("LineColor", typeof(Color), _typeOfThis, new FrameworkPropertyMetadata(Color.FromRgb(112, 112, 112), FrameworkPropertyMetadataOptions.AffectsRender, LineColorChanged));
        ShowGridLinesProperty = DependencyProperty.Register("ShowGridLines", typeof(bool), _typeOfThis, new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, ShowGridLinesChanged));
        GridLineColorProperty = DependencyProperty.Register("GridLineColor", typeof(Color), _typeOfThis, new FrameworkPropertyMetadata(PlotCommonConstants.DefaultGridLineColor, FrameworkPropertyMetadataOptions.AffectsRender, GridLineColorChanged));
        TickMarksProperty = DependencyProperty.Register("TickMarks", typeof(int), _typeOfThis, CreateTickmarksPropertyMetadata(11));
    }

    public Color LineColor
    {
        get
        {
            return (Color)GetValue(LineColorProperty);
        }
        set
        {
            SetValue(LineColorProperty, value);
        }
    }

    public IAxisViewModel ViewModel
    {
        get
        {
            return _viewModel;
        }
        set
        {
            if (_viewModel != null)
            {
                UnhookFromViewModel();
            }
            DataContext = (_viewModel = value);
            if (_viewModel != null)
            {
                HookToViewModel();
            }
        }
    }

    public EquationControl StartExpressionEqn => _startEquation.Control;

    public EquationControl SecondTickExpressionEqn => _secondTickEquation.Control;

    public EquationControl EndExpressionEqn => _endEquation.Control;

    public bool ShowGridLines
    {
        get
        {
            return (bool)GetValue(ShowGridLinesProperty);
        }
        set
        {
            SetValue(ShowGridLinesProperty, value);
        }
    }

    public Color GridLineColor
    {
        get
        {
            return (Color)GetValue(GridLineColorProperty);
        }
        set
        {
            SetValue(GridLineColorProperty, value);
        }
    }

    private static void LineColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is PlotGraphAxisBase plotGraphAxisBase)
        {
            plotGraphAxisBase.LineBrush.Color = plotGraphAxisBase.LineColor;
        }
        else
        {
            DebugTools.DevAssert(false, null);
        }
    }

    private static void ShowGridLinesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is PlotGraphAxis plotGraphAxis)
        {
            plotGraphAxis.FireShowGridLinesChanged();
        }
    }

    private static void GridLineColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        Color color = (Color)e.NewValue;
        if (d is PlotGraphAxis plotGraphAxis)
        {
            plotGraphAxis.GridLineBrush.Color = color;
            plotGraphAxis.GridLineColorPropertyChanged();
        }
        else if (d is PlotGraphAxisBase plotGraphAxisBase)
        {
            plotGraphAxisBase.GridLineBrush.Color = color;
        }
        else
        {
            DebugTools.DevAssert(false, null);
        }
    }

    protected void InitializeLimitEquation()
    {
        using (new CommandScope(new CompoundCommand()))
        {
            _startEquation = new EquationControlWithTransform(8.0);
            InitializeLimitEquation(StartExpressionEqn);
            _secondTickEquation = new EquationControlWithTransform(8.0);
            InitializeLimitEquation(SecondTickExpressionEqn);
            _endEquation = new EquationControlWithTransform(8.0);
            InitializeLimitEquation(EndExpressionEqn);
        }
    }

    private void InitializeLimitEquation(EquationControl limitEquation)
    {
        limitEquation.Style = new Style(typeof(EquationControl));
        HideLimit(limitEquation);
        limitEquation.IsKeyboardFocusWithinChanged += LimitEditorLostFocus;
        limitEquation.SExpressionChanging += LimitEquationSExpressionChanging;
        VisualChildren.Add(limitEquation);
    }

    private void LimitEquationSExpressionChanging(string sExpression)
    {
        LimitSExpressionChanging = true;
    }

    private void LimitEditorLostFocus(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (StartExpressionEqn.IsKeyboardFocusWithin || EndExpressionEqn.IsKeyboardFocusWithin || SecondTickExpressionEqn.IsKeyboardFocusWithin)
        {
            ShowLimitsExpressions();
        }
        else
        {
            HideLimitsExpressions();
        }
    }

    protected static void ShowLimit(UIElement limit)
    {
        limit.Opacity = 1.0;
        limit.IsHitTestVisible = true;
    }

    private static void HideLimit(EquationControl limit)
    {
        if (!limit.IsKeyboardFocusWithin && limit.ErrorCount == 0)
        {
            limit.Opacity = 0.0;
            limit.IsHitTestVisible = false;
        }
    }

    public void ShowStartExpression()
    {
        ShowLimit(StartExpressionEqn);
    }

    public void ShowSecondTickExpression()
    {
        ShowLimit(SecondTickExpressionEqn);
    }

    public void ShowEndExpression()
    {
        ShowLimit(EndExpressionEqn);
    }

    public void HideStartExpression()
    {
        HideLimit(StartExpressionEqn);
    }

    public void HideSecondTickExpression()
    {
        HideLimit(SecondTickExpressionEqn);
    }

    // Compile-order device: the setter's closure display class is <>c__DisplayClass58_0 in Mathcad. Its ordinal
    // counts the members declared before it, so the property sits between HideSecondTickExpression and HideEndExpression.
    public int TickMarks
    {
        get
        {
            return (int)GetValue(TickMarksProperty);
        }
        set
        {
            Dispatch(() =>
            {
                SetValue(TickMarksProperty, value);
            });
        }
    }

    public void HideEndExpression()
    {
        HideLimit(EndExpressionEqn);
    }

    protected void InitializeLimitLabel(Control limitLabel, MouseButtonEventHandler eventHandler)
    {
        VisualChildren.Add(limitLabel);
        limitLabel.FontSize = 8.0;
        limitLabel.FontFamily = FontConstants.DefaultMathFontFamily;
        limitLabel.Foreground = NumbersBrush.CloneCurrentValue();
        limitLabel.Padding = new Thickness(0.0);
        limitLabel.MouseLeftButtonDown += eventHandler;
    }

    protected virtual void TickMarksChanged()
    {
        throw new NotImplementedException();
    }

    protected static void TickmarksChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        PlotGraphAxis plotGraphAxis = (PlotGraphAxis)d;
        if (plotGraphAxis != null)
        {
            plotGraphAxis.TickMarksChanged();
            plotGraphAxis.FireTickMarksChanged();
        }
    }

    protected static FrameworkPropertyMetadata CreateTickmarksPropertyMetadata(int defaultValue)
    {
        return new FrameworkPropertyMetadata(defaultValue, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender, TickmarksChanged);
    }

    protected void Dispatch(Action action)
    {
        if (Dispatcher.CheckAccess())
        {
            action();
        }
        else
        {
            Dispatcher.Invoke(DispatcherPriority.Normal, action);
        }
    }
}
