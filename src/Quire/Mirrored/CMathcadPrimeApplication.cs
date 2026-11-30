// Mathcad IL-order whole-class partial of Spirit.CMathcadPrimeApplication (MathcadPrime 12.0.1.0).
// Unfinished members are unmarked throw placeholders in Mathcad order.
#nullable disable
#pragma warning disable

using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Threading;
using Quire.Automation;
using Quire.Controls.Core;
using System.Collections.Generic;
using Quire.Controls.Core.IORegions;
using Quire.Controls.IO;
using Quire.Xml;

namespace Quire;

public partial class CMathcadPrimeApplication
{
    private global::Quire.Automation.IMathcadPrimeWorksheets _worksheets;
    private bool _isSubscribedApplicationEvents;
    private global::Quire.Automation.IMathcadPrimeEvents _events;
    private global::Quire.Automation.IMathcadPrimeEvents2 _events2;
    private readonly global::System.Collections.Generic.ICollection<global::Quire.Automation.MathcadPrimeEvents> _subscribedEvents2;
    private readonly bool _isUiInteractiveModeDisabled;

    private bool IsEventsInitialized => _events != null;

    private bool IsEventsInitialized2 => _events2 != null;


    private void SubscribesApplicationEvents()
    {
        if (_isSubscribedApplicationEvents)
        {
            return;
        }
        Delegate0 methodDelegate = () =>
        {
            try
            {
                MathcadPrimeComServerManager.Instance.PrimeApp.Exit += OnMathcadPrimeExit;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentSaved += OnDocumentSaved;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentInputsOutputsSelected += OnDocumentIOSelected;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentClosed += OnDocumentClosed;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentModified += OnDocumentModified;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentRenamed += OnDocumentRenamed;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentInputsOutputsStatesGeneratedWhenSave += OnDocumentInputsOutputsStatesGeneratedWhenSave;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentInputsOutputsStatesGeneratingBeforeSave += OnDocumentInputsOutputsStatesGeneratingBeforeSave;
                MathcadPrimeComServerManager.Instance.PrimeWindow.RequestToUpdateInputs += OnRequestToUpdateInputs;
                _isSubscribedApplicationEvents = true;
            }
            catch
            {
            }
        };
        MathcadPrimeComServerManager.Instance.InvokeDelegate(methodDelegate, (DispatcherPriority)9);
    }


    private void UnsubscribesApplicationEvents()
    {
        if (!_isSubscribedApplicationEvents)
        {
            return;
        }
        Delegate0 methodDelegate = () =>
        {
            try
            {
                MathcadPrimeComServerManager.Instance.PrimeApp.Exit -= OnMathcadPrimeExit;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentSaved -= OnDocumentSaved;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentInputsOutputsSelected -= OnDocumentIOSelected;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentClosed -= OnDocumentClosed;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentModified -= OnDocumentModified;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentRenamed -= OnDocumentRenamed;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentInputsOutputsStatesGeneratedWhenSave -= OnDocumentInputsOutputsStatesGeneratedWhenSave;
                MathcadPrimeComServerManager.Instance.PrimeWindow.DocumentInputsOutputsStatesGeneratingBeforeSave -= OnDocumentInputsOutputsStatesGeneratingBeforeSave;
                MathcadPrimeComServerManager.Instance.PrimeWindow.RequestToUpdateInputs -= OnRequestToUpdateInputs;
                _isSubscribedApplicationEvents = false;
            }
            catch
            {
            }
        };
        MathcadPrimeComServerManager.Instance.InvokeDelegate(methodDelegate, (DispatcherPriority)9);
    }

    private void OnMathcadPrimeExit(object sender, global::System.Windows.ExitEventArgs e)
    {
        FireOnExitEvent();
        FireOnExitEvent2();
    }

    private void OnDocumentSaved(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument)
    {
        if (engineeringDocument != null)
        {
            FireOnWorksheetSavedEvent(engineeringDocument.FilePath);
            FireOnWorksheetSavedEvent2(engineeringDocument.FilePath);
        }
    }

    private void OnDocumentIOSelected(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument, global::System.Collections.Generic.List<string> inputsList, global::System.Collections.Generic.List<string> outputsList)
    {
        FireOnWorksheetInputsOutputsSelectedEvent(inputsList, outputsList);
        FireOnWorksheetInputsOutputsSelectedEvent2(engineeringDocument, inputsList, outputsList);
    }

    private void OnDocumentClosed(string documentFullName, string documentName)
    {
        FireOnWorksheetClosedEvent2(documentFullName, documentName);
    }

    private void OnDocumentModified(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument)
    {
        FireOnWorksheetModifiedEvent2(engineeringDocument);
    }

    private void OnDocumentRenamed(string previousFullName, string currentFullName, string previousDocName, string currentDocName)
    {
        FireOnWorksheetRenamedEvent2(previousFullName, currentFullName, previousDocName, currentDocName);
    }

    private void OnDocumentInputsOutputsStatesGeneratedWhenSave(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument, global::Quire.Controls.Core.IORegions.IInputOutputItemsStates inputsOutputsStates, global::Quire.Controls.IO.IInputOutputItemsConflicts conflicts)
    {
        FireOnWorksheetStatesGeneratedEvent2(engineeringDocument, WorksheetOperations.Save, inputsOutputsStates, conflicts);
    }

    private void OnDocumentInputsOutputsStatesGeneratingBeforeSave(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument, global::Quire.Controls.Core.IORegions.IInputOutputItemsStates inputsOutputsStates, global::Quire.Controls.IO.IInputOutputItemsConflicts conflicts)
    {
        FireOnWorksheetStatesGeneratingEvent2(engineeringDocument, WorksheetOperations.Save, inputsOutputsStates, conflicts);
    }

    private void OnRequestToUpdateInputs(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument, global::Quire.Controls.Core.IORegions.IValuesSetter setter)
    {
        FireOnRequestToUpdateInputsEvent2(engineeringDocument, setter);
    }

    public CMathcadPrimeApplication()
    {
        _subscribedEvents2 = new List<MathcadPrimeEvents>();
        _isUiInteractiveModeDisabled = true;
    }

    internal CMathcadPrimeApplication(bool isUiInteractiveModeDisabled)
    {
        if (isUiInteractiveModeDisabled)
        {
            _subscribedEvents2 = new List<MathcadPrimeEvents>();
        }

        _isUiInteractiveModeDisabled = isUiInteractiveModeDisabled;
    }


    public void ReleaseComEvents()
    {
        try
        {
            if (IsEventsInitialized)
            {
                if (Marshal.IsComObject(_events))
                {
                    Marshal.FinalReleaseComObject(_events);
                }

                _events = null;
            }
        }
        catch
        {
        }

        try
        {
            if (IsEventsInitialized2)
            {
                if (Marshal.IsComObject(_events2))
                {
                    Marshal.FinalReleaseComObject(_events2);
                }

                _events2 = null;
            }
        }
        catch
        {
        }

        UnsubscribesApplicationEvents();
        _subscribedEvents2?.Clear();
    }


    public bool Visible
    {
        get
        {
            try
            {
                DelegateFunction0<bool> methodDelegate = DoGetVisible;
                return (bool)MathcadPrimeComServerManager.Instance.InvokeDelegate(methodDelegate, DispatcherPriority.Normal);
            }
            catch
            {
            }

            return false;
        }

        set
        {
            try
            {
                Delegate0 methodDelegate = () =>
                {
                    DoSetVisible(value);
                };
                MathcadPrimeComServerManager.Instance.InvokeDelegate(methodDelegate, DispatcherPriority.Normal);
            }
            catch
            {
            }
        }
    }


    private bool DoGetVisible()
    {
        try
        {
            return MathcadPrimeComServerManager.Instance.PrimeWindow.IsVisible;
        }
        catch
        {
        }

        return false;
    }


    private void DoSetVisible(bool visibleMode)
    {
        try
        {
            if (visibleMode)
            {
                MathcadPrimeComServerManager.Instance.PrimeWindow.Show();
            }
            else
            {
                MathcadPrimeComServerManager.Instance.PrimeWindow.Hide();
            }
        }
        catch
        {
        }
    }


    public void Activate()
    {
        try
        {
            Delegate0 activate = DoActivate;
            MathcadPrimeComServerManager.Instance.InvokeDelegate(activate, DispatcherPriority.Normal);
        }
        catch
        {
        }
    }


    private void DoActivate()
    {
        try
        {
            if (MathcadPrimeComServerManager.Instance.PrimeWindow.WindowState == WindowState.Minimized)
            {
                MathcadPrimeComServerManager.Instance.PrimeWindow.WindowState = WindowState.Normal;
            }

            MathcadPrimeComServerManager.Instance.PrimeWindow.Activate();
            if (!MathcadPrimeComServerManager.Instance.PrimeWindow.Topmost)
            {
                MathcadPrimeComServerManager.Instance.PrimeWindow.Topmost = true;
                MathcadPrimeComServerManager.Instance.PrimeWindow.Topmost = false;
            }
        }
        catch
        {
        }
    }


    public void Quit(global::Quire.Automation.SaveOption saveOptionArg)
    {
        try
        {
            Delegate0 tryToClose = DoTryToCloseMathcadPrime;
            MathcadPrimeComServerManager.Instance.InvokeDelegate(tryToClose, (DispatcherPriority)9);
        }
        catch
        {
        }
    }


    private void DoTryToCloseMathcadPrime()
    {
        if (!MathcadPrimeComServerManager.Instance.PrimeWindow.OpenDocumentsList.Any((IEngineeringDocument engineeringDocument) => !string.IsNullOrEmpty(engineeringDocument.FilePath) || engineeringDocument.IsDirty))
        {
            MathcadPrimeComServerManager.Instance.PrimeWindow.Close();
        }
    }


    public global::Quire.Automation.IMathcadPrimeWorksheet ActiveWorksheet
    {
        get
        {
            try
            {
                DelegateFunction0<IMathcadPrimeWorksheet> getActiveWorksheet = DoGetActiveWorksheet;
                return MathcadPrimeComServerManager.Instance.InvokeDelegate(getActiveWorksheet, DispatcherPriority.Normal) as IMathcadPrimeWorksheet;
            }
            catch
            {
            }

            return null;
        }
    }


    private global::Quire.Automation.IMathcadPrimeWorksheet DoGetActiveWorksheet()
    {
        try
        {
            IEngineeringDocument activeDocument = MathcadPrimeComServerManager.Instance.PrimeWindow.ActiveDocument;
            if (activeDocument != null)
            {
                return new CMathcadPrimeWorksheet(activeDocument, _isUiInteractiveModeDisabled);
            }
        }
        catch
        {
        }

        return null;
    }


    public global::Quire.Automation.IMathcadPrimeWorksheet Open(string documentPathArg)
    {
        try
        {
            if (!MathcadPrimeComServerManager.Instance.GetDialogManager().IsDialogOpen)
            {
                DelegateFunction0<IMathcadPrimeWorksheet> methodDelegate = () => DoOpen(documentPathArg, null);
                return MathcadPrimeComServerManager.Instance.InvokeDelegate(methodDelegate, (DispatcherPriority)9) as IMathcadPrimeWorksheet;
            }
            else
            {
                // The else keeps Mathcad's lambda numbering: DoOpen is <Open>b__0, ShowPopupError is <Open>b__1.
                DelegateFunction0<string> methodDelegate2 = () => ShowPopupError(documentPathArg, null);
                MathcadPrimeComServerManager.Instance.InvokeDelegate(methodDelegate2, (DispatcherPriority)9);
            }
        }
        catch (Exception ex)
        {
            DebugTools.FailAssertion(ex.Message);
        }
        return null;
    }


    private string ShowPopupError(string documentPath, global::Quire.Automation.IMathcadPrimeWorksheetReadonlyOptions readonlyOptions)
    {
        try
        {
            AppCommands.ShowSaveAsError.Execute(true, MathcadPrimeComServerManager.Instance.PrimeWindow);
        }
        catch (Exception ex)
        {
            DebugTools.FailAssertion(ex.Message);
        }

        return null;
    }


    private IMathcadPrimeWorksheet DoOpen(string documentPath, IMathcadPrimeWorksheetReadonlyOptions readonlyOptions)
    {
        try
        {
            MathcadPrimeComServerManager.Instance.DisableMessageBoxManager(_isUiInteractiveModeDisabled);
            DocumentReadonlyOptions documentReadonlyOptions = ((readonlyOptions == null) ? null : ((IConvertableToDocumentReadonlyOptions)readonlyOptions).ConvertToDocumentReadonlyOptions());
            if (string.IsNullOrEmpty(documentPath))
            {
                if (documentReadonlyOptions == null)
                {
                    AppCommands.NewEngineeringDocument.Execute(true, MathcadPrimeComServerManager.Instance.PrimeWindow);
                }
                else
                {
                    AppCommands.NewEngineeringDocument.Execute(documentReadonlyOptions, MathcadPrimeComServerManager.Instance.PrimeWindow);
                }
            }
            else if (documentReadonlyOptions == null)
            {
                AppCommands.OpenEngineeringDocument.Execute(documentPath, MathcadPrimeComServerManager.Instance.PrimeWindow);
            }
            else
            {
                AppCommands.OpenEngineeringDocument.Execute(new OpenEngineeringDocumentParameter
                {
                    ReadonlyOptions = documentReadonlyOptions,
                    FilePath = documentPath
                }, MathcadPrimeComServerManager.Instance.PrimeWindow);
            }
            IEngineeringDocument openedDocument = GetOpenedDocument(documentPath);
            if (openedDocument == null)
            {
                string text = SpiritMainWindow.Addons.CallAddonsToGetResolvedFileNameForOpen(documentPath);
                if (!string.IsNullOrEmpty(text) && !text.Equals(documentPath, StringComparison.OrdinalIgnoreCase))
                {
                    openedDocument = GetOpenedDocument(text);
                }
            }
            if (openedDocument != null)
            {
                return new CMathcadPrimeWorksheet(openedDocument, _isUiInteractiveModeDisabled);
            }
        }
        catch
        {
        }
        finally
        {
            MathcadPrimeComServerManager.Instance.EnableMessageBoxManager(_isUiInteractiveModeDisabled);
        }

        return null;
    }


    private IEngineeringDocument GetOpenedDocument(string documentFullName)
    {
        IEngineeringDocument openedDocument = null;
        IList<IEngineeringDocument> openDocuments = MathcadPrimeComServerManager.Instance.PrimeWindow.OpenDocumentsList;
        for (int i = openDocuments.Count - 1; i > -1; i--)
        {
            IEngineeringDocument document = openDocuments[i];
            if ((string.IsNullOrEmpty(documentFullName) && document.FilePath == null)
                || (document.FilePath != null && document.FilePath.Equals(documentFullName, StringComparison.OrdinalIgnoreCase)))
            {
                openedDocument = document;
                break;
            }
        }

        return openedDocument;
    }


    public int InitializeEvents(global::Quire.Automation.IMathcadPrimeEvents eventsArg)
    {
        try
        {
            SubscribesApplicationEvents();
            _events = eventsArg;
            if (IsEventsInitialized)
            {
                return 0;
            }
        }
        catch
        {
        }

        return 1;
    }


    private void FireOnWorksheetInputsOutputsSelectedEvent(global::System.Collections.Generic.List<string> inputsList, global::System.Collections.Generic.List<string> outputsList)
    {
        try
        {
            if (IsEventsInitialized)
            {
                IMathcadPrimeInputs inputs = new Inputs(new AutomationSpiritInputs(inputsList));
                IMathcadPrimeOutputs outputs = new Outputs(new AutomationSpiritOutputs(outputsList));
                _events.OnSelect(inputs, outputs);
            }
        }
        catch
        {
        }
    }


    private void FireOnWorksheetSavedEvent(string documentName)
    {
        try
        {
            if (IsEventsInitialized)
            {
                _events.OnSave(documentName);
            }
        }
        catch
        {
        }
    }


    private void FireOnExitEvent()
    {
        try
        {
            if (IsEventsInitialized)
            {
                _events.OnExit();
            }
        }
        catch
        {
        }
    }


    public global::Quire.Automation.IMathcadPrimeWorksheets Worksheets
    {
        get
        {
            try
            {
                return _worksheets ??= new CMathcadPrimeWorksheets(_isUiInteractiveModeDisabled);
            }
            catch
            {
            }

            return null;
        }
    }


    public void CloseAll(global::Quire.Automation.SaveOption saveOptionArg)
    {
        try
        {
            Delegate0 methodDelegate = () =>
            {
                DoCloseAll(saveOptionArg);
            };
            MathcadPrimeComServerManager.Instance.InvokeDelegate(methodDelegate, (DispatcherPriority)9);
        }
        catch
        {
        }
    }


    private void DoCloseAll(global::Quire.Automation.SaveOption saveOption)
    {
        try
        {
            if (MathcadPrimeComServerManager.Instance.PrimeWindow.OpenDocumentsList != null)
            {
                for (int i = MathcadPrimeComServerManager.Instance.PrimeWindow.OpenDocumentsList.Count; i > 0; i--)
                {
                    IEngineeringDocument activeDocument = MathcadPrimeComServerManager.Instance.PrimeWindow.ActiveDocument;
                    if (activeDocument != null)
                    {
                        // The original closes the worksheet through IMathcadPrimeWorksheet2.
                        ((IMathcadPrimeWorksheet2)new CMathcadPrimeWorksheet(activeDocument, _isUiInteractiveModeDisabled)).Close(saveOption);
                        if (MathcadPrimeComServerManager.Instance.PrimeWindow.OpenDocumentsList.Contains(activeDocument))
                        {
                            break;
                        }
                    }
                }
            }
        }
        catch
        {
        }
    }


    public string GetVersion()
    {
        try
        {
            return XmlWorksheetData.CurrentAppVersion.ToString();
        }
        catch
        {
        }

        return null;
    }


    public int InitializeEvents2(global::Quire.Automation.IMathcadPrimeEvents2 eventsArg, bool subscribeAllArg)
    {
        try
        {
            SubscribesApplicationEvents();
            _events2 = eventsArg;
            if (IsEventsInitialized2)
            {
                if (subscribeAllArg)
                {
                    foreach (MathcadPrimeEvents primeEvent in Enum.GetValues(typeof(MathcadPrimeEvents)))
                    {
                        if (!_subscribedEvents2.Contains(primeEvent))
                        {
                            _subscribedEvents2.Add(primeEvent);
                        }
                    }
                }

                return 0;
            }
        }
        catch
        {
        }

        return 1;
    }


    public int SubscribeEvent(global::Quire.Automation.MathcadPrimeEvents primeEventArg)
    {
        try
        {
            if (IsEventsInitialized2 && Enum.IsDefined(typeof(MathcadPrimeEvents), primeEventArg))
            {
                if (!_subscribedEvents2.Contains(primeEventArg))
                {
                    _subscribedEvents2.Add(primeEventArg);
                }

                return 0;
            }
        }
        catch
        {
        }

        return 1;
    }


    public int UnsubscribeEvent(global::Quire.Automation.MathcadPrimeEvents primeEventArg)
    {
        try
        {
            if (IsEventsInitialized2 && Enum.IsDefined(typeof(MathcadPrimeEvents), primeEventArg))
            {
                if (_subscribedEvents2.Contains(primeEventArg))
                {
                    _subscribedEvents2.Remove(primeEventArg);
                }

                return 0;
            }
        }
        catch
        {
        }

        return 1;
    }


    private void FireOnWorksheetSavedEvent2(string documentName)
    {
        try
        {
            if (IsEventsInitialized2 && _subscribedEvents2.Contains(MathcadPrimeEvents.OnWorksheetSaved))
            {
                _events2.OnWorksheetSaved(documentName);
            }
        }
        catch
        {
        }
    }


    private void FireOnWorksheetClosedEvent2(string documentPath, string documentName)
    {
        try
        {
            if (IsEventsInitialized2 && _subscribedEvents2.Contains(MathcadPrimeEvents.OnWorksheetClosed))
            {
                _events2.OnWorksheetClosed(documentPath, documentName);
            }
        }
        catch
        {
        }
    }


    private void FireOnWorksheetModifiedEvent2(IEngineeringDocument engineeringDocument)
    {
        try
        {
            if (engineeringDocument == null)
            {
                return;
            }

            if (IsEventsInitialized2 && _subscribedEvents2.Contains(MathcadPrimeEvents.OnWorksheetModified))
            {
                _events2.OnWorksheetModified(engineeringDocument.FilePath, engineeringDocument.DocumentName, engineeringDocument.IsDirty);
            }
        }
        catch
        {
        }
    }


    private void FireOnWorksheetRenamedEvent2(string previousFullName, string currentFullName, string previousDocName, string currentDocName)
    {
        try
        {
            if (IsEventsInitialized2 && _subscribedEvents2.Contains(MathcadPrimeEvents.OnWorksheetRenamed))
            {
                _events2.OnWorksheetRenamed(previousFullName, currentFullName, previousDocName, currentDocName);
            }
        }
        catch
        {
        }
    }


    private void FireOnWorksheetStatesGeneratedEvent2(IEngineeringDocument engineeringDocument, WorksheetOperations operation, IInputOutputItemsStates inputsOutputsStates, IInputOutputItemsConflicts conflicts)
    {
        try
        {
            if (IsEventsInitialized2 && _subscribedEvents2.Contains(MathcadPrimeEvents.OnWorksheetStatesGenerated))
            {
                _events2.OnWorksheetStatesGenerated(engineeringDocument.FilePath, engineeringDocument.DocumentName, operation, new InputsOutputsStates(new AutomationSpiritInputsOutputsStates(inputsOutputsStates)), new InputsOutputsConflicts(new AutomationSpiritInputsOutputsConflicts(conflicts)));
            }
        }
        catch
        {
        }
    }


    private void FireOnWorksheetStatesGeneratingEvent2(IEngineeringDocument engineeringDocument, WorksheetOperations operation, IInputOutputItemsStates inputsOutputsStates, IInputOutputItemsConflicts conflicts)
    {
        try
        {
            if (IsEventsInitialized2 && _subscribedEvents2.Contains(MathcadPrimeEvents.OnWorksheetStatesGenerating))
            {
                _events2.OnWorksheetStatesGenerating(engineeringDocument.FilePath, engineeringDocument.DocumentName, operation, new InputsOutputsStates(new AutomationSpiritInputsOutputsStates(inputsOutputsStates)), new InputsOutputsConflicts(new AutomationSpiritInputsOutputsConflicts(conflicts)));
            }
        }
        catch
        {
        }
    }


    private void FireOnRequestToUpdateInputsEvent2(IEngineeringDocument engineeringDocument, IValuesSetter setter)
    {
        try
        {
            if (IsEventsInitialized2 && _subscribedEvents2.Contains(MathcadPrimeEvents.OnRequestToUpdateInputs))
            {
                _events2.OnWorksheetRequestToUpdateInputs(engineeringDocument.FilePath, engineeringDocument.DocumentName, new ValuesSetter(new AutomationSpiritValuesSetter(setter)));
            }
        }
        catch
        {
        }
    }


    private void FireOnWorksheetInputsOutputsSelectedEvent2(IEngineeringDocument engineeringDocument, List<string> inputsList, List<string> outputsList)
    {
        try
        {
            if (engineeringDocument == null)
            {
                return;
            }

            if (IsEventsInitialized2 && _subscribedEvents2.Contains(MathcadPrimeEvents.OnWorksheetInputsOutputsSelected))
            {
                IMathcadPrimeInputs inputs = new Inputs(new AutomationSpiritInputs(inputsList));
                IMathcadPrimeOutputs outputs = new Outputs(new AutomationSpiritOutputs(outputsList));
                _events2.OnWorksheetInputsOutputsSelected(engineeringDocument.FilePath, engineeringDocument.DocumentName, inputs, outputs);
            }
        }
        catch
        {
        }
    }


    private void FireOnExitEvent2()
    {
        try
        {
            if (IsEventsInitialized2 && _subscribedEvents2.Contains(MathcadPrimeEvents.OnExit))
            {
                _events2.OnExit();
            }
        }
        catch
        {
        }
    }


    public IMathcadPrimeWorksheetReadonlyOptions CreateWorksheetReadonlyOptions()
    {
        try
        {
            return new CMathcadPrimeWorksheetReadonlyOptions();
        }
        catch
        {
        }

        return null;
    }


    public IMathcadPrimeWorksheet3 OpenEx(string documentPathArg, IMathcadPrimeWorksheetReadonlyOptions optionsArg)
    {
        try
        {
            DelegateFunction0<IMathcadPrimeWorksheet> methodDelegate = () => DoOpen(documentPathArg, optionsArg);
            return MathcadPrimeComServerManager.Instance.InvokeDelegate(methodDelegate, (DispatcherPriority)9) as IMathcadPrimeWorksheet3;
        }
        catch
        {
        }

        return null;
    }

}
