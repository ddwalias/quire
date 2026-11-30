// Mathcad IL-order whole-class partial of Spirit.CMathcadPrimeWorksheet (MathcadPrime 12.0.1.0).
// Unfinished members are unmarked throw placeholders in Mathcad order.
#nullable disable
#pragma warning disable

using System;
using System.IO;
using System.Runtime.InteropServices;
using Quire.Automation;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Quire.Controls.Core;
using Quire.Controls.Core.IORegions;
using Quire.Controls.IO;
using Quire.Xml;
using System.Windows.Threading;

namespace Quire;

public partial class CMathcadPrimeWorksheet
{
    private readonly bool _isUiInteractiveModeDisabled;


    private partial class WorksheetData
    {
        private string _documentFullName;
        private string _documentName;

        public string DocumentFullName
        {
            get => _documentFullName;
            set => _documentFullName = string.IsNullOrEmpty(value) ? string.Empty : value;
        }

        public string DocumentName => _documentName;

        public WorksheetData(string documentFullName, string documentName)
        {
            UpdateWorksheetData(documentFullName, documentName);
        }

        public void UpdateWorksheetData(string documentFullName, string documentName)
        {
            _documentFullName = documentFullName ?? string.Empty;
            _documentName = documentName ?? string.Empty;
        }
    }

    private WorksheetData worksheetData { get; set; }

    public CMathcadPrimeWorksheet(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument, bool isUiInteractiveModeDisabled)
    {
        try
        {
            if (engineeringDocument == null)
            {
                throw new Exception("The IEngineeringDocument document cannot be null.");
            }

            worksheetData = new WorksheetData(engineeringDocument.FilePath, engineeringDocument.DocumentName);
            _isUiInteractiveModeDisabled = isUiInteractiveModeDisabled;
        }
        catch
        {
            throw new Exception("An unexpected error occurred when creating the CMathcadPrimeWorksheet object.");
        }
    }

    public string Name
    {
        get
        {
            try
            {
                return worksheetData.DocumentName;
            }
            catch
            {
            }

            return string.Empty;
        }
    }

    public string FullName
    {
        get
        {
            try
            {
                return worksheetData.DocumentFullName;
            }
            catch
            {
            }

            return string.Empty;
        }
    }

    public bool IsReadOnly
    {
        get
        {
            try
            {
                DelegateFunction0<bool> getter = DoIsReadOnly;
                return (bool)MathcadPrimeComServerManager.Instance.InvokeDelegate(getter, DispatcherPriority.Normal);
            }
            catch
            {
            }

            return true;
        }
    }


    private bool DoIsReadOnly()
    {
        try
        {
            if (string.IsNullOrEmpty(worksheetData.DocumentFullName))
            {
                return false;
            }

            return DoIsDocumentOpen() ? (File.GetAttributes(worksheetData.DocumentFullName) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly : false;
        }
        catch
        {
        }

        return true;
    }

    public bool Modified
    {
        get
        {
            try
            {
                DelegateFunction0<bool> getter = DoGetModified;
                return (bool)MathcadPrimeComServerManager.Instance.InvokeDelegate(getter, DispatcherPriority.Normal);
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
                Delegate0 setModified = () =>
                {
                    DoSetModified(value);
                };
                MathcadPrimeComServerManager.Instance.InvokeDelegate(setModified, DispatcherPriority.Normal);
            }
            catch
            {
            }
        }
    }


    private bool DoGetModified()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument == null ? false : engineeringDocument.IsDirty;
        }
        catch
        {
        }

        return false;
    }


    private void DoSetModified(bool isModified)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                engineeringDocument.IsDirty = isModified;
            }
        }
        catch
        {
        }
    }


    public void SetTitle(string titleArg)
    {
        try
        {
            Delegate0 setTitle = () =>
            {
                DoSetTitle(titleArg);
            };
            MathcadPrimeComServerManager.Instance.InvokeDelegate(setTitle, DispatcherPriority.Normal);
        }
        catch
        {
        }
    }


    private void DoSetTitle(string title)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                engineeringDocument.CustomizedWindowTitle = title;
            }
        }
        catch
        {
        }
    }


    public string GetTitle()
    {
        try
        {
            DelegateFunction0<string> getTitle = DoGetTitle;
            return MathcadPrimeComServerManager.Instance.InvokeDelegate(getTitle, DispatcherPriority.Normal) as string;
        }
        catch
        {
        }

        return null;
    }


    private string DoGetTitle()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument == null ? null : engineeringDocument.CustomizedWindowTitle;
        }
        catch
        {
        }

        return null;
    }


    public void Save()
    {
        bool isSaved = false;
        try
        {
            DelegateFunction0<bool> save = DoSave;
            isSaved = (bool)MathcadPrimeComServerManager.Instance.InvokeDelegate(save, DispatcherPriority.Normal);
        }
        catch
        {
            isSaved = false;
        }

        if (!isSaved && _isUiInteractiveModeDisabled)
        {
            Marshal.ThrowExceptionForHR(unchecked((int)0x80004004));
        }
    }


    private bool DoSave()
    {
        try
        {
            return DoSave(GetAssociatedEngineeringDocument());
        }
        catch
        {
        }

        return false;
    }


    private bool DoSave(IEngineeringDocument engineeringDocument)
    {
        bool isSaved = false;
        try
        {
            MathcadPrimeComServerManager.Instance.DisableMessageBoxManager(_isUiInteractiveModeDisabled);
            if (engineeringDocument != null && !engineeringDocument.IsNew)
            {
                ActivateWorksheet(engineeringDocument);
                int version = engineeringDocument.MetadataModel.Version;
                MathcadPrimeComServerManager.Instance.PrimeWindow.SaveDocumentWithoutInputsOutputsStates(engineeringDocument);
                isSaved = engineeringDocument.MetadataModel.Version > version;
            }
        }
        finally
        {
            MathcadPrimeComServerManager.Instance.EnableMessageBoxManager(_isUiInteractiveModeDisabled);
        }

        return isSaved;
    }


    public void SaveAs(string fileName)
    {
        bool isSaved = false;
        try
        {
            if (!string.IsNullOrEmpty(fileName))
            {
                DelegateFunction0<bool> saveAs = () => DoSaveAs(fileName);
                isSaved = (bool)MathcadPrimeComServerManager.Instance.InvokeDelegate(saveAs, DispatcherPriority.Normal);
            }
        }
        catch
        {
            isSaved = false;
        }

        if (!isSaved && _isUiInteractiveModeDisabled)
        {
            Marshal.ThrowExceptionForHR(unchecked((int)0x80004004));
        }
    }

    private bool DoSaveAs(string newDocumentPath)
    {
        long? maxUpdateLayoutTimeMsec = null;
        IEngineeringDocument engineeringDocument = null;
        bool isSaved = false;
        try
        {
            MathcadPrimeComServerManager.Instance.DisableMessageBoxManager(_isUiInteractiveModeDisabled);
            engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                ActivateWorksheet(engineeringDocument);
                string extension = Path.GetExtension(newDocumentPath);
                bool isPrimeFormat = FileManager.IsPrimeExtension(extension);
                bool isPdf = string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase);
                bool isSavedToPrimeFile = false;
                maxUpdateLayoutTimeMsec = engineeringDocument.MaxUpdateLayoutTimeMsec;
                engineeringDocument.MaxUpdateLayoutTimeMsec = 600000L;
                if (isPdf)
                {
                    isSavedToPrimeFile = false;
                    isSaved = TrySaveAsPdf(engineeringDocument, newDocumentPath);
                }
                else if (isPrimeFormat)
                {
                    if (TrySaveAsToPtcServer(newDocumentPath))
                    {
                        isSavedToPrimeFile = true;
                        isSaved = true;
                    }
                    else if (TrySaveAsInMathcadPrimeFormatLocally(engineeringDocument, newDocumentPath))
                    {
                        isSavedToPrimeFile = true;
                        isSaved = true;
                    }
                    else
                    {
                        isSavedToPrimeFile = false;
                        isSaved = false;
                    }
                }
                else
                {
                    isSavedToPrimeFile = false;
                    isSaved = TrySaveAsInNonMathcadPrimeFormatLocally(engineeringDocument, newDocumentPath);
                }

                if (isSavedToPrimeFile)
                {
                    IList<IEngineeringDocument> openDocuments = MathcadPrimeComServerManager.Instance.PrimeWindow.OpenDocumentsList;
                    for (int i = openDocuments.Count - 1; i > -1; i--)
                    {
                        IEngineeringDocument openDocument = openDocuments[i];
                        if (openDocument != null && openDocument.FilePath != null && openDocument.FilePath.Equals(newDocumentPath, StringComparison.OrdinalIgnoreCase))
                        {
                            worksheetData.UpdateWorksheetData(openDocument.FilePath, openDocument.DocumentName);
                            break;
                        }
                    }
                }
            }
        }
        catch
        {
            isSaved = false;
        }
        finally
        {
            MathcadPrimeComServerManager.Instance.EnableMessageBoxManager(_isUiInteractiveModeDisabled);
            if (maxUpdateLayoutTimeMsec.HasValue)
            {
                engineeringDocument.MaxUpdateLayoutTimeMsec = maxUpdateLayoutTimeMsec.Value;
            }
        }

        return isSaved;
    }

    private bool TrySaveAsPdf(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument, string newDocumentPath)
    {
        if (SpiritMainWindow.Addons != null && SpiritMainWindow.Addons.CallAddonsToGeneratePdfFile(engineeringDocument, newDocumentPath))
        {
            return true;
        }

        return TrySaveAsInNonMathcadPrimeFormatLocally(engineeringDocument, newDocumentPath);
    }

    private bool TrySaveAsToPtcServer(string newDocumentPath)
    {
        if (SpiritMainWindow.Addons != null)
        {
            return SpiritMainWindow.Addons.CallAddonsSaveToPtcServer(worksheetData.DocumentFullName, newDocumentPath);
        }

        return true;
    }

    private bool TrySaveAsInMathcadPrimeFormatLocally(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument, string newDocumentPath)
    {
        bool isSaved = false;
        if (engineeringDocument != null)
        {
            int version = engineeringDocument.MetadataModel.Version;
            isSaved = MathcadPrimeComServerManager.Instance.PrimeWindow.SaveDocumentWithFilename(engineeringDocument, newDocumentPath);
            int newVersion = engineeringDocument.MetadataModel.Version;
            DebugTools.DevAssert(isSaved == newVersion > version, null);
        }

        return isSaved;
    }

    private bool TrySaveAsInNonMathcadPrimeFormatLocally(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument, string newDocumentPath)
    {
        if (engineeringDocument != null)
        {
            return MathcadPrimeComServerManager.Instance.PrimeWindow.SaveDocumentAsNonPrimeFormat_ForApiOnly(engineeringDocument, newDocumentPath);
        }

        return false;
    }


    public void Synchronize()
    {
        try
        {
            Delegate0 synchronize = DoSynchronize;
            MathcadPrimeComServerManager.Instance.InvokeDelegate(synchronize, (DispatcherPriority)9);
        }
        catch
        {
        }
    }


    private void DoSynchronize()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                engineeringDocument.Recalculate();
            }
        }
        catch
        {
        }
    }


    public void PauseCalculation()
    {
        try
        {
            Delegate0 pauseCalculation = DoPauseCalculation;
            MathcadPrimeComServerManager.Instance.InvokeDelegate(pauseCalculation, (DispatcherPriority)9);
        }
        catch
        {
        }
    }


    public void ResumeCalculation()
    {
        try
        {
            Delegate0 resumeCalculation = DoResumeCalculation;
            MathcadPrimeComServerManager.Instance.InvokeDelegate(resumeCalculation, (DispatcherPriority)9);
        }
        catch
        {
        }
    }


    private void DoPauseCalculation()
    {
        UpdateCalculationStatus(false);
    }


    private void DoResumeCalculation()
    {
        UpdateCalculationStatus(true);
    }


    private void UpdateCalculationStatus(bool status)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                engineeringDocument.IsCalculationsEnabled = status;
                if (status && !engineeringDocument.IsAutoCalcOn)
                {
                    engineeringDocument.IsAutoCalcOn = true;
                }
            }
        }
        catch
        {
        }
    }

    public int SetRealValue(string aliasArg, double valueArg, string unitsArg)
    {
        try
        {
            DelegateFunction0<IOManagerErrorCode> setRealValue = () => DoSetRealValue(aliasArg, valueArg, unitsArg);
            return (int)MathcadPrimeComServerManager.Instance.InvokeDelegate(setRealValue, DispatcherPriority.Normal);
        }
        catch
        {
        }

        return -1;
    }

    private global::Quire.Controls.Core.IORegions.IOManagerErrorCode DoSetRealValue(string alias, double value, string units)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument != null ? engineeringDocument.InputOutputRegionManager.SetValue(alias, value, units) : IOManagerErrorCode.UnknownError;
        }
        catch
        {
        }

        return IOManagerErrorCode.UnknownError;
    }

    public global::Quire.Automation.IMathcadPrimeInputs Inputs
    {
        get
        {
            try
            {
                DelegateFunction0<AutomationSpiritInputs> getter = DoGetInputs;
                return MathcadPrimeComServerManager.Instance.InvokeDelegate(getter, DispatcherPriority.Normal) as IMathcadPrimeInputs;
            }
            catch
            {
            }

            return null;
        }
    }

    private global::Quire.AutomationSpiritInputs DoGetInputs()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                return new AutomationSpiritInputs(engineeringDocument.InputOutputRegionManager.Inputs);
            }
        }
        catch
        {
        }

        return null;
    }

    public global::Quire.Automation.IMathcadPrimeOutputs Outputs
    {
        get
        {
            try
            {
                DelegateFunction0<AutomationSpiritOutputs> getter = DoGetOutputs;
                return MathcadPrimeComServerManager.Instance.InvokeDelegate(getter, DispatcherPriority.Normal) as IMathcadPrimeOutputs;
            }
            catch
            {
            }

            return null;
        }
    }

    private global::Quire.AutomationSpiritOutputs DoGetOutputs()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                return new AutomationSpiritOutputs(engineeringDocument.InputOutputRegionManager.Outputs);
            }
        }
        catch
        {
        }

        return null;
    }

    public global::Quire.Automation.IMathcadPrimeInputResult InputGetRealValue(string aliasArg)
    {
        try
        {
            IScalarItem scalarItem = DoGetRealValue(aliasArg, isInput: true);
            return scalarItem != null ? new AutomationSpiritInputResult(scalarItem.ScalarState) : null;
        }
        catch
        {
        }

        return null;
    }

    public global::Quire.Automation.IMathcadPrimeOutputResult OutputGetRealValue(string aliasArg)
    {
        try
        {
            IScalarItem scalarItem = DoGetRealValue(aliasArg, isInput: false);
            return scalarItem != null ? new AutomationSpiritOutputResult(scalarItem.ScalarState) : null;
        }
        catch
        {
        }

        return null;
    }

    private global::Quire.Controls.Core.IORegions.IScalarItem DoGetRealValue(string alias, bool isInput)
    {
        DelegateFunction0<IScalarItem> getRealValue = () =>
        {
            try
            {
                IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
                return engineeringDocument == null ? null : engineeringDocument.InputOutputRegionManager.InputOutputGetRealValue(alias, isInput);
            }
            catch
            {
            }

            return (IScalarItem)null;
        };
        return (IScalarItem)MathcadPrimeComServerManager.Instance.InvokeDelegate(getRealValue, DispatcherPriority.Normal);
    }

    public global::Quire.Automation.IMathcadPrimeOutputResultAs OutputGetRealValueAs(string aliasArg, string unitsArg)
    {
        try
        {
            IScalarItem scalarItem = DoOutputGetRealValueAs(aliasArg, unitsArg);
            return scalarItem != null ? new AutomationSpiritOutputResultAs(scalarItem.ScalarState) : null;
        }
        catch
        {
        }

        return null;
    }

    private global::Quire.Controls.Core.IORegions.IScalarItem DoOutputGetRealValueAs(string alias, string units)
    {
        DelegateFunction0<IScalarItem> getRealValueAs = () =>
        {
            try
            {
                IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
                return engineeringDocument == null ? null : engineeringDocument.InputOutputRegionManager.InputOutputGetRealValueAs(alias, isInp: false, units);
            }
            catch
            {
            }

            return (IScalarItem)null;
        };
        return (IScalarItem)MathcadPrimeComServerManager.Instance.InvokeDelegate(getRealValueAs, DispatcherPriority.Normal);
    }

    public global::Quire.Automation.IMathcadPrimeMatrix CreateMatrix(int rowsArg, int columnsArg)
    {
        try
        {
            if (rowsArg > 0 && columnsArg > 0)
            {
                return new AutomationSpiritMatrix(rowsArg, columnsArg);
            }
        }
        catch
        {
        }

        return null;
    }

    public int SetMatrixValue(string aliasArg, global::Quire.Automation.IMathcadPrimeMatrix valueArg, string unitsArg)
    {
        try
        {
            DelegateFunction0<IOManagerErrorCode> setMatrixValue = () => DoSetMatrixValue(aliasArg, valueArg, unitsArg);
            return (int)MathcadPrimeComServerManager.Instance.InvokeDelegate(setMatrixValue, DispatcherPriority.Normal);
        }
        catch
        {
        }

        return -1;
    }

    private global::Quire.Controls.Core.IORegions.IOManagerErrorCode DoSetMatrixValue(string alias, global::Quire.Automation.IMathcadPrimeMatrix value, string units)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument != null ? engineeringDocument.InputOutputRegionManager.SetValue(alias, value.Matrix, units) : IOManagerErrorCode.UnknownError;
        }
        catch
        {
        }

        return IOManagerErrorCode.UnknownError;
    }

    public global::Quire.Automation.IMathcadPrimeInputMatrixResult InputGetMatrixValue(string aliasArg)
    {
        try
        {
            IMatrixItem matrixItem = DoGetMatrixValue(aliasArg, isInput: true);
            return matrixItem != null ? new AutomationSpiritInputMatrixResult(matrixItem.MatrixState) : null;
        }
        catch
        {
        }

        return null;
    }

    public global::Quire.Automation.IMathcadPrimeOutputMatrixResult OutputGetMatrixValue(string aliasArg)
    {
        try
        {
            IMatrixItem matrixItem = DoGetMatrixValue(aliasArg, isInput: false);
            return matrixItem != null ? new AutomationSpiritOutputMatrixResult(matrixItem.MatrixState) : null;
        }
        catch
        {
        }

        return null;
    }

    private global::Quire.Controls.Core.IORegions.IMatrixItem DoGetMatrixValue(string alias, bool isInput)
    {
        DelegateFunction0<IMatrixItem> getMatrixValue = () =>
        {
            try
            {
                IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
                return engineeringDocument == null ? null : engineeringDocument.InputOutputRegionManager.InputOutputGetMatrixValue(alias, isInput);
            }
            catch
            {
            }

            return (IMatrixItem)null;
        };
        return (IMatrixItem)MathcadPrimeComServerManager.Instance.InvokeDelegate(getMatrixValue, DispatcherPriority.Normal);
    }

    public global::Quire.Automation.IMathcadPrimeOutputMatrixResultAs OutputGetMatrixValueAs(string aliasArg, string unitsArg)
    {
        try
        {
            IMatrixItem matrixItem = DoOutputGetMatrixValueAs(aliasArg, unitsArg);
            return matrixItem != null ? new AutomationSpiritOutputMatrixResultAs(matrixItem.MatrixState) : null;
        }
        catch
        {
        }

        return null;
    }

    private global::Quire.Controls.Core.IORegions.IMatrixItem DoOutputGetMatrixValueAs(string alias, string units)
    {
        DelegateFunction0<IMatrixItem> getMatrixValueAs = () =>
        {
            try
            {
                IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
                return engineeringDocument == null ? null : engineeringDocument.InputOutputRegionManager.InputOutputGetMatrixValueAs(alias, isInp: false, units);
            }
            catch
            {
            }

            return (IMatrixItem)null;
        };
        return (IMatrixItem)MathcadPrimeComServerManager.Instance.InvokeDelegate(getMatrixValueAs, DispatcherPriority.Normal);
    }

    public bool IsOpen()
    {
        try
        {
            DelegateFunction0<bool> getter = DoIsDocumentOpen;
            return (bool)MathcadPrimeComServerManager.Instance.InvokeDelegate(getter, DispatcherPriority.Normal);
        }
        catch
        {
        }

        return false;
    }

    private bool DoIsDocumentOpen()
    {
        bool isOpen = false;
        try
        {
            isOpen = GetAssociatedEngineeringDocument() != null;
        }
        catch
        {
        }

        return isOpen;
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
            ActivateWorksheet(GetAssociatedEngineeringDocument());
        }
        catch
        {
        }
    }

    private void ActivateWorksheet(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument)
    {
        if (engineeringDocument != null)
        {
            MathcadPrimeComServerManager.Instance.PrimeWindow.ActiveDocument = engineeringDocument;
        }
    }


    public void Close(SaveOption saveOptionArg)
    {
        try
        {
            Delegate0 close = () =>
            {
                DoClose(saveOptionArg);
            };
            MathcadPrimeComServerManager.Instance.InvokeDelegate(close, DispatcherPriority.Normal);
        }
        catch
        {
        }
    }


    private void DoClose(SaveOption saveOption)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                ActivateWorksheet(engineeringDocument);
                switch (saveOption)
                {
                    case SaveOption.spSaveChanges:
                        DoSave(engineeringDocument);
                        break;
                    case SaveOption.spPromptToSaveChanges:
                        // Empty case: the original switch table has an entry for this value, which the compiler emits only with it written out.
                        break;
                    case SaveOption.spDiscardChanges:
                        engineeringDocument.IsDirty = false;
                        break;
                }

                MathcadPrimeComServerManager.Instance.PrimeWindow.HandleCloseEngineeringDocument(engineeringDocument);
            }
        }
        catch
        {
        }
    }

    private global::Quire.Controls.Core.IEngineeringDocument GetAssociatedEngineeringDocument()
    {
        IEngineeringDocument engineeringDocument = null;
        if (MathcadPrimeComServerManager.Instance.PrimeWindow.OpenDocumentsList != null)
        {
            engineeringDocument = MathcadPrimeComServerManager.Instance.PrimeWindow.OpenDocumentsList.FirstOrDefault(IsAssociatedEngineeringDocument);
        }

        return engineeringDocument;
    }

    private bool IsAssociatedEngineeringDocument(global::Quire.Controls.Core.IEngineeringDocument engineeringDocument)
    {
        bool isAssociated = false;
        if (engineeringDocument != null)
        {
            string filePath = engineeringDocument.FilePath;
            string documentName = engineeringDocument.DocumentName;
            if ((filePath == null && string.IsNullOrEmpty(worksheetData.DocumentFullName) && !string.IsNullOrEmpty(documentName) && !string.IsNullOrEmpty(worksheetData.DocumentName) && documentName.Equals(worksheetData.DocumentName, StringComparison.OrdinalIgnoreCase)) || (filePath != null && filePath.Equals(worksheetData.DocumentFullName ?? string.Empty, StringComparison.OrdinalIgnoreCase)))
            {
                isAssociated = true;
            }
        }

        return isAssociated;
    }

    public string WorksheetTabIcon
    {
        get
        {
            try
            {
                DelegateFunction0<string> getter = DoGetWorksheetTabIcon;
                return MathcadPrimeComServerManager.Instance.InvokeDelegate(getter, DispatcherPriority.Normal) as string;
            }
            catch
            {
            }

            return null;
        }
        set
        {
            try
            {
                Delegate0 setTabIcon = () =>
                {
                    DoSetWorksheetTabIcon(value);
                };
                MathcadPrimeComServerManager.Instance.InvokeDelegate(setTabIcon, DispatcherPriority.Normal);
            }
            catch
            {
            }
        }
    }

    private string DoGetWorksheetTabIcon()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument == null ? null : engineeringDocument.DocumentTabIcon;
        }
        catch
        {
        }

        return null;
    }

    private void DoSetWorksheetTabIcon(string iconFullPath)
    {
        try
        {
            if (!string.IsNullOrEmpty(iconFullPath))
            {
                IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
                if (engineeringDocument != null)
                {
                    engineeringDocument.DocumentTabIcon = iconFullPath;
                }
            }
        }
        catch
        {
        }
    }

    public string WorksheetTabName
    {
        get
        {
            try
            {
                DelegateFunction0<string> getter = DoGetWorksheetTabName;
                return MathcadPrimeComServerManager.Instance.InvokeDelegate(getter, DispatcherPriority.Normal) as string;
            }
            catch
            {
            }

            return null;
        }
        set
        {
            try
            {
                Delegate0 setTabName = () =>
                {
                    DoSetWorksheetTabName(value);
                };
                MathcadPrimeComServerManager.Instance.InvokeDelegate(setTabName, DispatcherPriority.Normal);
            }
            catch
            {
            }
        }
    }

    private string DoGetWorksheetTabName()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument == null ? null : engineeringDocument.CustomizedDocumentName;
        }
        catch
        {
        }

        return null;
    }

    private void DoSetWorksheetTabName(string tabName)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                engineeringDocument.CustomizedDocumentName = tabName;
            }
        }
        catch
        {
        }
    }

    public string WorksheetClosingPrompt
    {
        get
        {
            try
            {
                DelegateFunction0<string> getter = DoGetClosingPrompt;
                return MathcadPrimeComServerManager.Instance.InvokeDelegate(getter, DispatcherPriority.Normal) as string;
            }
            catch
            {
            }

            return null;
        }
        set
        {
            try
            {
                Delegate0 setClosingPrompt = () =>
                {
                    DoSetClosingPrompt(value);
                };
                MathcadPrimeComServerManager.Instance.InvokeDelegate(setClosingPrompt, DispatcherPriority.Normal);
            }
            catch
            {
            }
        }
    }

    private string DoGetClosingPrompt()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument == null ? null : engineeringDocument.CustomizedClosePrompt;
        }
        catch
        {
        }

        return null;
    }

    private void DoSetClosingPrompt(string text)
    {
        try
        {
            if (!string.IsNullOrEmpty(text))
            {
                IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
                if (engineeringDocument != null)
                {
                    engineeringDocument.CustomizedClosePrompt = text;
                }
            }
        }
        catch
        {
        }
    }

    public string WorksheetDisplayedFilePath
    {
        get
        {
            try
            {
                DelegateFunction0<string> getDisplayedFilePath = DoGetWorksheetDisplayedFilePath;
                return MathcadPrimeComServerManager.Instance.InvokeDelegate(getDisplayedFilePath, DispatcherPriority.Normal) as string;
            }
            catch
            {
            }

            return null;
        }
        set
        {
            try
            {
                Delegate0 setDisplayedFilePath = () =>
                {
                    DoSetWorksheetDisplayedFilePath(value);
                };
                MathcadPrimeComServerManager.Instance.InvokeDelegate(setDisplayedFilePath, DispatcherPriority.Normal);
            }
            catch
            {
            }
        }
    }

    private string DoGetWorksheetDisplayedFilePath()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument == null ? null : engineeringDocument.CustomizedFilePath;
        }
        catch
        {
        }

        return null;
    }

    private void DoSetWorksheetDisplayedFilePath(string filePath)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                engineeringDocument.CustomizedFilePath = filePath;
            }
        }
        catch
        {
        }
    }

    public string WorksheetWorkingDirectory
    {
        get
        {
            try
            {
                DelegateFunction0<string> getter = DoGetWorksheetWorkingDirectory;
                return MathcadPrimeComServerManager.Instance.InvokeDelegate(getter, DispatcherPriority.Normal) as string;
            }
            catch
            {
            }

            return null;
        }
        set
        {
            try
            {
                Delegate0 setWorkingDirectory = () =>
                {
                    DoSetWorksheetWorkingDirectory(value);
                };
                MathcadPrimeComServerManager.Instance.InvokeDelegate(setWorkingDirectory, DispatcherPriority.Normal);
            }
            catch
            {
            }
        }
    }

    private string DoGetWorksheetWorkingDirectory()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument == null ? null : engineeringDocument.CWD;
        }
        catch
        {
        }

        return null;
    }

    private void DoSetWorksheetWorkingDirectory(string workingDir)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                engineeringDocument.CWD = workingDir;
            }
        }
        catch
        {
        }
    }

    public object GetWorksheetReadOnlyOptionValue(global::Quire.Automation.WorksheetReadonlyOptionNames optionNameArg)
    {
        try
        {
            DelegateFunction0<object> getOptionValue = () => DoGetWorksheetReadOnlyOptionValue(optionNameArg);
            return MathcadPrimeComServerManager.Instance.InvokeDelegate(getOptionValue, DispatcherPriority.Normal);
        }
        catch
        {
        }

        return null;
    }

    private object DoGetWorksheetReadOnlyOptionValue(global::Quire.Automation.WorksheetReadonlyOptionNames optionName)
    {
        try
        {
            object optionValue = null;
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                switch (optionName)
                {
                    case WorksheetReadonlyOptionNames.FileLocationHistoryDisabled:
                        optionValue = !engineeringDocument.ReadonlyOptions.FileLocationHistoryEnabled;
                        break;
                    case WorksheetReadonlyOptionNames.OperationsWithEnabledStateGeneration:
                    {
                        WorksheetOperations operations = WorksheetOperations.None;
                        if (engineeringDocument.ReadonlyOptions.GenerateInputsOutputsStatesOnSave)
                        {
                            operations |= WorksheetOperations.Save;
                        }

                        optionValue = operations;
                        break;
                    }
                    case WorksheetReadonlyOptionNames.RequestToUpdateInputsEnabled:
                        optionValue = engineeringDocument.ReadonlyOptions.RequestToUpdateInputsEnabled;
                        break;
                    case WorksheetReadonlyOptionNames.CaseInsensitiveAliasComparisonEnabled:
                        optionValue = engineeringDocument.ReadonlyOptions.CaseInsensitiveAliasComparisonEnabled;
                        break;
                    default:
                        optionValue = null;
                        break;
                }
            }

            return optionValue;
        }
        catch
        {
        }

        return null;
    }

    public global::Quire.Automation.IMathcadPrimeValuesSetter CreateValuesSetter()
    {
        try
        {
            IValuesSetter valuesSetter = DoCreateScaledValueSettersCollection();
            return valuesSetter != null ? new AutomationSpiritValuesSetter(valuesSetter) : null;
        }
        catch
        {
        }

        return null;
    }

    private global::Quire.Controls.Core.IORegions.IValuesSetter DoCreateScaledValueSettersCollection()
    {
        DelegateFunction0<IValuesSetter> createSetters = () =>
        {
            try
            {
                IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
                return engineeringDocument == null ? null : engineeringDocument.InputOutputRegionManager.CreateScaledValueSettersCollection();
            }
            catch
            {
            }

            return (IValuesSetter)null;
        };
        return (IValuesSetter)MathcadPrimeComServerManager.Instance.InvokeDelegate(createSetters, DispatcherPriority.Normal);
    }

    public int SetStringValue(string aliasArg, string valueArg)
    {
        try
        {
            DelegateFunction0<IOManagerErrorCode> setStringValue = () => DoSetStringValue(aliasArg, valueArg);
            return (int)MathcadPrimeComServerManager.Instance.InvokeDelegate(setStringValue, DispatcherPriority.Normal);
        }
        catch
        {
        }

        return -1;
    }

    private global::Quire.Controls.Core.IORegions.IOManagerErrorCode DoSetStringValue(string alias, string stringValue)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument != null ? engineeringDocument.InputOutputRegionManager.SetStringValue(alias, stringValue) : (IOManagerErrorCode)(-1);
        }
        catch
        {
        }

        return (IOManagerErrorCode)(-1);
    }

    public string InputGetStringValue(string aliasArg)
    {
        try
        {
            return DoGetStringValue(aliasArg, isInput: true);
        }
        catch
        {
        }

        return null;
    }

    public string OutputGetStringValue(string aliasArg)
    {
        try
        {
            return DoGetStringValue(aliasArg, isInput: false);
        }
        catch
        {
        }

        return null;
    }

    private string DoGetStringValue(string alias, bool isInput)
    {
        DelegateFunction0<string> getStringValue = () =>
        {
            try
            {
                IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
                IStringItem stringItem = engineeringDocument == null ? null : engineeringDocument.InputOutputRegionManager.InputOutputGetStringValue(alias, isInput);
                return stringItem != null && stringItem.StringState != null ? stringItem.StringState.Value : null;
            }
            catch
            {
            }

            return (string)null;
        };
        return (string)MathcadPrimeComServerManager.Instance.InvokeDelegate(getStringValue, DispatcherPriority.Normal);
    }

    public int SetSExprValue(string aliasArg, string sexpressionArg)
    {
        try
        {
            DelegateFunction0<IOManagerErrorCode> setSExprValue = () => DoSetSExprValue(aliasArg, sexpressionArg);
            return (int)MathcadPrimeComServerManager.Instance.InvokeDelegate(setSExprValue, DispatcherPriority.Normal);
        }
        catch
        {
        }

        return -1;
    }

    private global::Quire.Controls.Core.IORegions.IOManagerErrorCode DoSetSExprValue(string alias, string sexpression)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument != null ? engineeringDocument.InputOutputRegionManager.SetSExprValue(alias, sexpression) : (IOManagerErrorCode)(-1);
        }
        catch
        {
        }

        return (IOManagerErrorCode)(-1);
    }

    public string InputGetSExprValue(string aliasArg)
    {
        try
        {
            return DoInputGetSExprValue(aliasArg);
        }
        catch
        {
        }

        return null;
    }

    private string DoInputGetSExprValue(string alias)
    {
        DelegateFunction0<string> getSExprValue = () =>
        {
            try
            {
                IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
                return engineeringDocument == null ? null : engineeringDocument.InputOutputRegionManager.InputGetSExprValue(alias);
            }
            catch
            {
            }

            return (string)null;
        };
        return (string)MathcadPrimeComServerManager.Instance.InvokeDelegate(getSExprValue, DispatcherPriority.Normal);
    }

    public global::Quire.Automation.IMathcadPrimeGetValueResult InputGetValue(string aliasArg)
    {
        try
        {
            ICommonValueItem commonValueItem = DoGetCommonValue(aliasArg, isInput: true);
            return commonValueItem != null ? new AutomationGetValueResult(commonValueItem) : null;
        }
        catch
        {
        }

        return null;
    }

    public global::Quire.Automation.IMathcadPrimeGetValueResult OutputGetValue(string aliasArg)
    {
        try
        {
            ICommonValueItem commonValueItem = DoGetCommonValue(aliasArg, isInput: false);
            return commonValueItem != null ? new AutomationGetValueResult(commonValueItem) : null;
        }
        catch
        {
        }

        return null;
    }

    private global::Quire.Controls.Core.IORegions.ICommonValueItem DoGetCommonValue(string alias, bool isInput)
    {
        DelegateFunction0<ICommonValueItem> getCommonValue = () =>
        {
            try
            {
                IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
                return engineeringDocument == null ? null : engineeringDocument.InputOutputRegionManager.InputOutputGetCalculatedValue(alias, isInput);
            }
            catch
            {
            }

            return (ICommonValueItem)null;
        };
        return (ICommonValueItem)MathcadPrimeComServerManager.Instance.InvokeDelegate(getCommonValue, DispatcherPriority.Normal);
    }

    public int DefaultCalculationTimeout
    {
        get
        {
            try
            {
                DelegateFunction0<int> getter = DoGetDefaultCalculationTimeout;
                return (int)MathcadPrimeComServerManager.Instance.InvokeDelegate(getter, DispatcherPriority.Normal);
            }
            catch
            {
            }

            return 0;
        }
        set
        {
            try
            {
                Delegate0 setTimeout = () =>
                {
                    DoSetDefaultCalculationTimeout(value);
                };
                MathcadPrimeComServerManager.Instance.InvokeDelegate(setTimeout, DispatcherPriority.Normal);
            }
            catch
            {
            }
        }
    }

    private int DoGetDefaultCalculationTimeout()
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            return engineeringDocument == null ? 0 : engineeringDocument.InputOutputRegionManager.DefaultCalculationTimeout;
        }
        catch
        {
        }

        return 0;
    }

    private void DoSetDefaultCalculationTimeout(int defaultCalculationTimeout)
    {
        try
        {
            IEngineeringDocument engineeringDocument = GetAssociatedEngineeringDocument();
            if (engineeringDocument != null)
            {
                engineeringDocument.InputOutputRegionManager.DefaultCalculationTimeout = defaultCalculationTimeout;
            }
        }
        catch
        {
        }
    }

}
