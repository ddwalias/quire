#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace Quire.LicenseWizard;

public partial class ProductCode
{
    public static readonly DependencyProperty CodeProperty = DependencyProperty.Register("Code", typeof(global::Quire.License.ProductCode), typeof(ProductCode));

    internal ProductCode _this;

    internal TextBox FIELD1;

    internal TextBox FIELD2;

    internal TextBox FIELD3;

    private bool _contentLoaded;

    public global::Quire.License.ProductCode Code
    {
        get
        {
            global::Quire.License.ProductCode productCode = (global::Quire.License.ProductCode)GetValue(CodeProperty);
            if (productCode == null)
            {
                productCode = new global::Quire.License.ProductCode();
                Code = productCode;
            }

            return productCode;
        }
        set
        {
            SetValue(CodeProperty, value);
            FirePropertyChanged("Part1");
            FirePropertyChanged("Part2");
            FirePropertyChanged("Part3");
        }
    }

    public string Part1
    {
        get
        {
            return Code.Part1;
        }
        set
        {
            Code.Part1 = value;
            FirePropertyChanged("Part1");
            FirePropertyChanged("Code");
        }
    }

    public string Part2
    {
        get
        {
            if (Code == null)
            {
                return null;
            }

            return Code.Part2;
        }
        set
        {
            Code.Part2 = value;
            FirePropertyChanged("Part2");
            FirePropertyChanged("Code");
        }
    }

    public string Part3
    {
        get
        {
            if (Code == null)
            {
                return null;
            }

            return Code.Part3;
        }
        set
        {
            Code.Part3 = value;
            FirePropertyChanged("Part3");
            FirePropertyChanged("Code");
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public ProductCode()
    {
        InitializeComponent();
    }

    private void PasteCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        string clipboardText = Clipboard.GetText();
        e.CanExecute = clipboardText.Length > 0;
    }

    private void PasteExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        global::Quire.License.ProductCode pasted = new global::Quire.License.ProductCode
        {
            Code = Clipboard.GetText()
        };
        Part1 = pasted.Part1;
        Part2 = pasted.Part2;
        Part3 = pasted.Part3;
    }

    private void FirePropertyChanged(string property)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(property));
        }
    }

    private void GotFocusHandler(object sender, RoutedEventArgs e)
    {
        IInputElement focusedElement = FocusManager.GetFocusedElement(FocusManager.GetFocusScope(this));
        if (focusedElement != FIELD1 && focusedElement != FIELD2 && focusedElement != FIELD3)
        {
            FocusManager.SetFocusedElement(FocusManager.GetFocusScope(this), FIELD1);
        }
    }

    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.LicenseWizard;component/productcode.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (ProductCode)target;
                _this.GotFocus += GotFocusHandler;
                break;
            case 2:
                FIELD1 = (TextBox)target;
                break;
            case 3:
                ((CommandBinding)target).CanExecute += PasteCanExecute;
                ((CommandBinding)target).Executed += PasteExecuted;
                break;
            case 4:
                FIELD2 = (TextBox)target;
                break;
            case 5:
                FIELD3 = (TextBox)target;
                break;
            case 6:
                ((CommandBinding)target).CanExecute += PasteCanExecute;
                ((CommandBinding)target).Executed += PasteExecuted;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
