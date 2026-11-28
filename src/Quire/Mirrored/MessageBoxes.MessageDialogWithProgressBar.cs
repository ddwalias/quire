using System.Windows.Controls.Primitives;
using System.Windows.Markup;

#nullable disable

using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Quire.Controls.Core.Dialogs;
using Quire.Wpf;

namespace Quire.MessageBoxes;

public partial class MessageDialogWithProgressBar
{
    public string ProgressBarMessageFormat { get; set; }

    protected override TextBlock Message => _message;

    protected override Image Image => null;

    protected override ItemsControl Buttons => _buttons;

    public static SaveAndSyncDialogResult Show(Window ownerWindow, string message, string title, ProgressBarData progressBarData)
    {
        MessageDialogWithProgressBar messageDialogWithProgressBar = new MessageDialogWithProgressBar(ownerWindow, title, progressBarData);
        messageDialogWithProgressBar.AddButton("SaveWithoutSync", SaveAndSyncDialogResult.SaveWithoutSync);
        messageDialogWithProgressBar.AddButton("Cancel", SaveAndSyncDialogResult.Cancel);
        messageDialogWithProgressBar.SetMessageImageAndButtons(message, MessageBoxImage.None, "SaveWithoutSync", "Cancel");
        if (progressBarData != null && !progressBarData.ProgressNotifier.IsTrackingInProgress)
        {
            progressBarData.ProgressNotifier.StartProgressTracking();
        }

        if (progressBarData == null || progressBarData.ProgressNotifier.IsTrackingInProgress)
        {
            messageDialogWithProgressBar.ShowDialog();
        }

        if (!DebugTools.AssertNotNull(messageDialogWithProgressBar.Result, null).Failed)
        {
            return messageDialogWithProgressBar.Result.Value;
        }

        return SaveAndSyncDialogResult.None;
    }

    private void HandleProgressStopped(bool finished)
    {
        SetDialogResultAndClose(SaveAndSyncDialogResult.SaveAndSync);
    }

    private void HandleProgressValueChanged(object sender, ProgressChangedEventArgs progressArgs)
    {
        _progressBar.Value = progressArgs.ProgressPercentage;
        if (!string.IsNullOrEmpty(ProgressBarMessageFormat))
        {
            _progressBarMessage.Text = string.Format(ProgressBarMessageFormat, progressArgs.ProgressPercentage);
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        if (_progressBarProgressNotifier != null)
        {
            _progressBarProgressNotifier.ProgressChanged -= HandleProgressValueChanged;
            _progressBarProgressNotifier.ProgressStopped -= HandleProgressStopped;
        }
    }

    private TextBlock _message;

    private TextBlock _progressBarMessage;

    private ProgressBar _progressBar;

    private ItemsControl _buttons;

    private readonly INotifyProgress _progressBarProgressNotifier;

    private MessageDialogWithProgressBar(Window ownerWindow, string title, ProgressBarData progressBarData)
        : base(ownerWindow, title)
    {
        InitializeComponent();
        if (progressBarData != null)
        {
            _progressBar.Visibility = Visibility.Visible;
            if (!string.IsNullOrEmpty(progressBarData.MessageFormat))
            {
                _progressBarMessage.Visibility = Visibility.Visible;
                ProgressBarMessageFormat = progressBarData.MessageFormat;
            }
            if (DebugTools.DevAssert(progressBarData.ProgressNotifier != null, null).Passed)
            {
                _progressBarProgressNotifier = progressBarData.ProgressNotifier;
                _progressBar.Maximum = 100.0;
                _progressBarProgressNotifier.ProgressChanged += HandleProgressValueChanged;
                _progressBarProgressNotifier.ProgressStopped += HandleProgressStopped;
            }
        }
    }

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/messageboxes/messagedialogwithprogressbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _message = (TextBlock)target;
                break;
            case 2:
                _progressBarMessage = (TextBlock)target;
                break;
            case 3:
                _progressBar = (ProgressBar)target;
                break;
            case 4:
                _buttons = (ItemsControl)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IStyleConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 5)
        {
            EventSetter eventSetter = new EventSetter();
            eventSetter.Event = ButtonBase.ClickEvent;
            eventSetter.Handler = new RoutedEventHandler(OnButtonClick);
            ((Style)target).Setters.Add(eventSetter);
        }
    }
}
