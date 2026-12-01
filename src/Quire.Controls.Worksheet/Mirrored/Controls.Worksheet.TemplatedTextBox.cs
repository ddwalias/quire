using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Quire.Controls.Core;
using Quire.Controls.Text;
using Quire.Core;
using Quire.PersistentData;
using Quire.PersistentDataObjects;
using Quire.Serialization;
using Quire.Services;
using Quire.Undo;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public partial class TemplatedTextBox
{
    public static partial class PropertyNames
    {
        public const string VerticalAlignmentOffsetPropertyName = "VerticalAlignmentOffset";
        public const string TemplateFormatPropertyName = "TemplateFormat";
    }

    private double? _baseline;

    private const int TemplateTextBoxMinWidth = 20;

    public event PropertyChangedEventHandler PropertyChanged = delegate
    {
    };

    public bool IsUnregisterWithCommand { get; set; }

    private void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public event Action<IWhiteboardItem> OnGotFocusEvent = delegate
    {
    };

    public event Action<IWhiteboardItem, Direction> RequestRemove;

    public TemplatedTextBox()
    {
        Language = XmlLanguageHelper.ConvertCultureInfoToXmlLanguage(CultureInfo.CurrentUICulture);
        TextChanged += (object sender, TextChangedEventArgs eventArgs) =>
        {
            _baseline = null;
        };
        WpfUtils.ExecuteOnLoad(this, () =>
        {
            if (CurrentTextFormat == null)
            {
                CurrentTextFormat = new TextFormat(this);
            }
        });
        CommandBindings.Add(new CommandBinding(RichTextBase.ClearTextFormatCommand, HandleClearTextFormat));
        MinWidth = 20.0;
    }

    private void HandleClearTextFormat(object sender, ExecutedRoutedEventArgs e)
    {
        object parameter = e.Parameter;
        TextFormat textFormat = parameter as TextFormat;
        if (textFormat != null)
        {
            TextFormat oldTextFormat = CurrentTextFormat.Clone();
            DelegateFunction0<bool> doMethod = () =>
            {
                SetTextFormatPropertiesAccordingTo(textFormat);
                CurrentTextFormat = textFormat.Clone();
                return true;
            };
            Delegate0 undoMethod = () =>
            {
                SetTextFormatPropertiesAccordingTo(oldTextFormat);
                CurrentTextFormat = oldTextFormat;
            };
            CommandBuffer.Execute(new UndoableCommand("Change TextFormat", doMethod, undoMethod));
        }
    }

    private void SetTextFormatPropertiesAccordingTo(TextFormat textFormat)
    {
        FontFamily = textFormat.FontFamily;
        FontSize = textFormat.FontSize;
        Foreground = textFormat.Foreground;
        Background = textFormat.Background;
        FontWeight = textFormat.FontWeight;
        FontStyle = textFormat.FontStyle;
        TextDecorations = textFormat.TextDecorations;
    }

    static TemplatedTextBox()
    {
        ChangedEvent = CommonRoutedEvents.ContentChangedEvent.AddOwner(typeof(ImageControl));
    }

    string ITemplatedTextBox.Text => Text;

    public virtual double VerticalAlignmentOffset
    {
        get
        {
            if (!_baseline.HasValue)
            {
                Typeface typeface = new Typeface(FontFamily, FontStyle, FontWeight, FontStretch);
                FormattedText formattedText = new FormattedText(Text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, typeface, FontSize, Foreground);
                _baseline = -(formattedText.Baseline + FontFamily.Baseline);
                FirePropertyChanged(PropertyNames.VerticalAlignmentOffsetPropertyName);
            }
            return _baseline.Value;
        }
    }

    public bool IsEmpty => string.IsNullOrEmpty(Text);

    public void Activate(bool isActive)
    {
        if (isActive)
        {
            AppServiceRegistry.GetService<IFrameworkElementFacade>().ExecuteOnLoad(this, () =>
            {
                Focus();
            });
        }
    }

    public Vector? NavigateIntoItem(Direction direction)
    {
        Activate(isActive: true);
        return null;
    }

    public void SimulateMouseClick(Point location, int numberOfClicks)
    {
        Activate(isActive: true);
    }

    protected override void OnGotFocus(RoutedEventArgs routedEventArgs)
    {
        base.OnGotFocus(routedEventArgs);
        OnGotFocusEvent(this);
    }

    private string _templateFormat;

    public virtual string TemplateFormat
    {
        get
        {
            return _templateFormat;
        }
        set
        {
            _templateFormat = value;
            FirePropertyChanged("TemplateFormat");
            FireChanged();
        }
    }

    public static readonly RoutedEvent ChangedEvent;

    private void FireChanged()
    {
        RaiseEvent(new RoutedEventArgs(ChangedEvent));
    }

    protected textType GetRegionTextPersistentData(IS11NProvider s11NProvider)
    {
        textType textType2 = new textType
        {
            SaveInline = true,
            istextblock = false
        };
        try
        {
            Run item = new Run(Text);
            System.Windows.Documents.Paragraph paragraph = new System.Windows.Documents.Paragraph();
            paragraph.Inlines.Add(item);
            FlowDocument flowDocument = new FlowDocument();
            flowDocument.Blocks.Add(paragraph);
            textType2.Document = flowDocument;
            CurrentTextFormat.ApplyAllTextFormatValuesToControl(textType2);
            System.Windows.Documents.TextRange textRange = new System.Windows.Documents.TextRange(flowDocument.ContentStart, flowDocument.ContentEnd);
            TextFormat.ApplyPropertyValueFormat(Inline.TextDecorationsProperty, CurrentTextFormat.TextDecorations, textRange);
            textType2.S11NProvider = s11NProvider;
        }
        catch (Exception ex)
        {
            DebugTools.FailAssertion("Problems creating FlowDocument for TemplatedTextBox content: " + ex.Message);
        }
        if (textType2.Any == null)
        {
            throw new NullReferenceException("Failed to generate text XML.");
        }
        return textType2;
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad keeps the as-cast fieldType in a local across its null check; this Roslyn stackifies the single later use into a dup")]
    public virtual IList<IRegionPersistentData> SetRegionPersistentData(IDeS11NProvider d11NProvider, object data)
    {
        fieldType fieldType2 = data as fieldType;
        if (fieldType2 == null)
        {
            throw new ArgumentException("should be of fieldType");
        }
        textType textType2 = fieldType2.text as textType;
        if (textType2 != null)
        {
            try
            {
                textType2.DeS11NProvider = d11NProvider;
                TextFormat textFormat = new TextFormat(textType2.Document);
                TextFormat textFormat2 = new TextFormat(new System.Windows.Documents.TextRange(textType2.Document.ContentStart, textType2.Document.ContentEnd));
                textFormat.TextDecorations = textFormat2.TextDecorations;
                if (textFormat.Background == null)
                {
                    textFormat.Background = Brushes.Transparent;
                }
                textFormat.ApplyAllTextFormatValuesToControl(this);
                CurrentTextFormat = textFormat;
            }
            catch (Exception innerException)
            {
                throw new FormatException("not a valid format while Loading xaml in text region", innerException);
            }
        }
        return null;
    }

    public virtual object GetRegionPersistentData(IS11NProvider s11NProvider)
    {
        return new fieldType
        {
            ItemElementName = ItemChoiceType1.pageNumber,
            text = GetRegionTextPersistentData(s11NProvider)
        };
    }

    private TextFormat _currentTextFormat;

    public TextFormat CurrentTextFormat
    {
        get
        {
            return _currentTextFormat;
        }
        set
        {
            if (_currentTextFormat != value)
            {
                if (_currentTextFormat != null)
                {
                    _currentTextFormat.FormatChanged -= HandleTextFormattingChanged;
                }
                if (value != null)
                {
                    value.FormatChanged += HandleTextFormattingChanged;
                }
                _currentTextFormat = value;
                _baseline = null;
                FirePropertyChanged("CurrentTextFormat");
            }
        }
    }

    private void HandleTextFormattingChanged(DependencyPropertyChangedEventArgs arg)
    {
        if (EnvironmentScope.IsCurrentlyInsideUndoOrRedo || IsUnregisterWithCommand)
        {
            ApplyTextFormatPropertyValueToControl(arg.Property, arg.NewValue);
        }
        else
        {
            DelegateFunction0<bool> doMethod = () =>
            {
                ApplyTextFormatPropertyValueToControl(arg.Property, arg.NewValue);
                return true;
            };
            Delegate0 undoMethod = () =>
            {
                ApplyTextFormatPropertyValueToControl(arg.Property, arg.OldValue);
            };
            CommandBuffer.Execute(new UndoableCommand("Change TextFormat", doMethod, undoMethod));
        }
        _baseline = null;
    }

    public void ApplyTextFormatPropertyValueToControl(DependencyProperty property, object value, Block block = null)
    {
        TextFormat.SetTextFormat(property, value, this);
    }

    public void SetTextFormatPropertyValue(DependencyProperty property, object value, bool isUndoRedo)
    {
        CurrentTextFormat.SetValueSafely(property, value);
    }

    public string GetHelpContext()
    {
        return null;
    }
}
