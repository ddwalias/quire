using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;

namespace Quire.Controls.InputControls;

public partial class InputControlEditor
{
    private readonly IInputControlEditorViewModel _viewModel;

    public InputControlEditor(string editorTitleResourceKey, Control compositePropertyTab, IInputControlEditorModel model)
    {
        _viewModel = new InputControlEditorViewModel(model);
        DataContext = _viewModel;
        InitializeComponent();
        PostInitializeComponent(editorTitleResourceKey, compositePropertyTab, model);
        tbScript.TextChanged += (sender, e) =>
        {
            _viewModel.CanRedo = tbScript.CanRedo;
            _viewModel.CanUndo = tbScript.CanUndo;
        };
    }

    internal TabControl TabControl;
    internal ComboBox cbLanguage;
    internal TextBox tbScript;
    internal Grid gridPropertyEditor;

    private void PostInitializeComponent(string editorTitleResourceKey, Control compositePropertyTab, IInputControlEditorModel model)
    {
        Title = TryFindResource(editorTitleResourceKey) as string;
        _viewModel.IsApplyEnabled = false;
        if (compositePropertyTab != null)
        {
            gridPropertyEditor.Children.Add(compositePropertyTab);
        }
        else
        {
            TabControl.Items.RemoveAt(1);
        }

        if (model is not IInputScriptableControlModel)
        {
            TabControl.Items.RemoveAt(0);
        }
    }

    private void ButtonFileOpen_OnClick(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        dialog.Filter = "Script Files (*.txt)|*.txt|All files (*.*)|*.*";
        // Release IL reads Nullable.Value here, not GetValueOrDefault
        if (dialog.ShowDialog().Value)
        {
            _ = dialog.FileName;
            StreamReader reader = new StreamReader(dialog.OpenFile());
            try
            {
                string text = reader.ReadToEnd();
                tbScript.Text = text;
            }
            finally
            {
                // Release IL disposes the reader local directly; `using` adds a copy local
                if (reader != null)
                {
                    ((IDisposable)reader).Dispose();
                }
            }
        }
    }

    private void ButtonFileSave_OnClick(object sender, RoutedEventArgs e)
    {
        Stream stream;
        SaveFileDialog dialog = new SaveFileDialog();
        dialog.Filter = "Script Files (*.txt)|*.txt|All files (*.*)|*.*";
        // Release IL reads Nullable.Value here, not GetValueOrDefault
        if (dialog.ShowDialog().Value)
        {
            _ = dialog.FileName;
            if ((stream = dialog.OpenFile()) != null)
            {
                byte[] bytes = Encoding.ASCII.GetBytes(tbScript.Text);
                stream.Write(bytes, 0, bytes.Length);
                stream.Close();
            }
        }
    }

    private void InputControlEditor_OnClosing(object sender, CancelEventArgs e)
    {
        if (DialogResult == null)
        {
            if (_viewModel.IsApplyEnabled)
            {
                _viewModel.InputScript = tbScript.Text;
                _viewModel.ApplyScript();
            }

            if (_viewModel.ValidationError != null)
            {
                e.Cancel = true;
            }
        }
    }

    protected void OnCancelButtonClick(object sender, RoutedEventArgs e)
    {
        _viewModel.CancelScript();
        DialogResult = false;
    }

    private void ButtonUndo_OnClick(object sender, RoutedEventArgs e)
    {
        tbScript.Undo();
    }

    private void ButtonRedo_OnClick(object sender, RoutedEventArgs e)
    {
        if (tbScript.CanRedo)
        {
            tbScript.Redo();
        }
    }

    private void TbScript_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        _viewModel.IsApplyEnabled = true;
    }

    private void TbScript_OnPreviewKeyDown(object sender, InputEventArgs e)
    {
        _viewModel.OnPreviewKeyDown(sender, e);
    }

    private void InfoMsgHide(object sender, RoutedEventArgs e)
    {
        _viewModel.IsInfoMsgHide = true;
    }

    protected void OnOkButtonClick(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsApplyEnabled)
        {
            _viewModel.InputScript = tbScript.Text;
            _viewModel.ApplyScript();
        }

        if (_viewModel.ValidationError == null && IsVisible)
        {
            DialogResult = true;
        }
    }

    private void OnApplyButtonClick(object sender, RoutedEventArgs e)
    {
        _viewModel.InputScript = tbScript.Text;
        _viewModel.ApplyScript();
        if (_viewModel.ValidationError == null)
        {
            _viewModel.IsApplyEnabled = false;
        }
    }

    private void ButtonFontSizeIncrease_OnClick(object sender, RoutedEventArgs e)
    {
        if (tbScript.FontSize < 25)
        {
            tbScript.FontSize += 1;
        }
    }

    private void ButtonFontSizeDecrease_OnClick(object sender, RoutedEventArgs e)
    {
        if (tbScript.FontSize > 5)
        {
            tbScript.FontSize -= 1;
        }
    }

    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }
        _contentLoaded = true;
        global::System.Uri resourceLocator = new global::System.Uri("/<self>;component/inputcontrols/editor/inputcontroleditor.xaml", global::System.UriKind.Relative);
        global::System.Windows.Application.LoadComponent(this, resourceLocator);
    }

    void System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                ((global::Quire.Controls.InputControls.InputControlEditor)target).Closing += InputControlEditor_OnClosing;
                break;
            case 2:
                TabControl = (global::System.Windows.Controls.TabControl)target;
                break;
            case 3:
                ((global::Quire.DevComponents.WpfRibbon.ButtonDropDown)target).Click += ButtonUndo_OnClick;
                break;
            case 4:
                ((global::Quire.DevComponents.WpfRibbon.ButtonDropDown)target).Click += ButtonRedo_OnClick;
                break;
            case 5:
                ((global::Quire.DevComponents.WpfRibbon.ButtonDropDown)target).Click += ButtonFileOpen_OnClick;
                break;
            case 6:
                ((global::Quire.DevComponents.WpfRibbon.ButtonDropDown)target).Click += ButtonFileSave_OnClick;
                break;
            case 7:
                ((global::Quire.DevComponents.WpfRibbon.ButtonDropDown)target).Click += ButtonFontSizeIncrease_OnClick;
                break;
            case 8:
                ((global::Quire.DevComponents.WpfRibbon.ButtonDropDown)target).Click += ButtonFontSizeDecrease_OnClick;
                break;
            case 9:
                cbLanguage = (global::System.Windows.Controls.ComboBox)target;
                break;
            case 10:
                tbScript = (global::System.Windows.Controls.TextBox)target;
                tbScript.TextChanged += TbScript_OnTextChanged;
                tbScript.PreviewKeyUp += TbScript_OnPreviewKeyDown;
                tbScript.PreviewMouseUp += TbScript_OnPreviewKeyDown;
                break;
            case 11:
                ((global::System.Windows.Controls.Button)target).Click += InfoMsgHide;
                break;
            case 12:
                gridPropertyEditor = (global::System.Windows.Controls.Grid)target;
                break;
            case 13:
                ((global::System.Windows.Controls.Button)target).Click += OnOkButtonClick;
                break;
            case 14:
                ((global::System.Windows.Controls.Button)target).Click += OnCancelButtonClick;
                break;
            case 15:
                ((global::System.Windows.Controls.Button)target).Click += OnApplyButtonClick;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }

    private bool _contentLoaded;
}
