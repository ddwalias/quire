#nullable disable

using Quire.MessageBoxes;
using Quire.Controls.Core;
using Quire.Wpf;
using System;
using System.Reflection;
using Microsoft.Win32;
using Quire.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Quire.Controls;
using Quire.Freemium;
using Quire.FunctionalitiesLimitation;
using Quire.Services;

namespace Quire;

public partial class SpiritMainWindow
{
    public const string FileTypeNotSupportedKey = "Application.FileTypeNotSupported";
    public const string FileNotCompatibleKey = "Application.FileNotCompatibleKey";
    public const string LogFileIsLocatedAtKey = "Application.LogFileIsLocatedAt";
    public const string MathcadPrimeWorksheetSaveFilterKey = "Application.QuireWorksheetSaveFilter";
    public const string MathcadPrimeTemplateSaveFilterKey = "Application.QuireTemplateSaveFilter";
    public const string XPSDocumentSaveFilterKey = "Application.XPSDocumentSaveFilter";
    public const string RtfDocumentSaveFilterKey = "Application.RtfDocumentSaveFilter";
    public const string PdfDocumentSaveFilterKey = "Application.PdfDocumentSaveFilter";
    public const string MathcadPrimeWorksheetsOpenFilterKey = "Application.QuireWorksheetsOpenFilter";
    public const string MathcadPrimeTemplatesOpenFilterKey = "Application.QuireTemplatesOpenFilter";
    public const string AllMathcadPrimeFilesOpenFilterKey = "Application.AllQuireFilesOpenFilter";
    public const string TabPrefixForTemplateFile = "Application.TabPrefixForTemplateFile";
    public const string FileOpenDialogForTemplatesTitleKey = "Application.FileOpenDialogForTemplatesTitle";
    public const string FileOpenDialogForOpenTemplatesTitleKey = "Application.FileOpenDialogForOpenTemplatesTitle";
    public const string UserTemplatesDefaultLocationKey = "Application.UserTemplatesDefaultLocation";
    public const string SharedTemplatesDefaultLocationKey = "Application.SharedTemplatesDefaultLocation";
    public const string BuiltInTemplatesDefaultLocationKey = "Application.BuiltInTemplatesDefaultLocation";
    public const string UserDefinedDefaultTemplateDoesNotExists = "Application.UserDefinedDefaultTemplateDoesNotExists";
    public const string DefaultTemplateFileOpenTitle = "Application.DefaultTemplateFileOpenTitle";
    public const string ApplicationSaveChangesRequestKey = "Application.DoYouWantToSaveTheChanges";
    public const string ApplicationSynchronizationEnabledKey = "Application.SynchronizationEnabled";
    public const string ApplicationCalculationProgressKey = "Application.CalculationProgress";
    public const string ApplicationWaitForCalculationFinishedKey = "Application.WaitForCalculationFinished";
    public const string ApplicationValuesCouldNotBeSyncKey = "Application.ValuesCouldNotBeSync";
    public const string ApplicationSyncingInputOutputKey = "Application.SyncingInputOutput";
    public const string ApplicationInputsDoNotMatchKey = "Application.InputsDoNotMatch";
    public const string ApplicationInputAliasDuplicatedKey = "Application.InputAliasDuplicated";
    public const string ApplicationOutputAliasDuplicatedKey = "Application.OutputAliasDuplicated";
    public const string ApplicationSaveAndSyncCompletedKey = "Application.SaveAndSyncCompleted";
    public const string ApplicationSaveAndSyncCompletedWithConflictsKey = "Application.SaveAndSyncCompletedWithConflicts";
    public const string ApplicationSavedWithoutSyncKey = "Application.SavedWithoutSync";
    public const string ApplicationSaveAndSyncAbortedKey = "Application.SaveAndSyncAborted";
    public const string ApplicationSaveFailedButSyncComplete = "Application.SaveFailedButSyncComplete";
    public const global::Quire.IO.NavigateUrlErrorWarningKeys ApplicationFailedToOpenUrl = (global::Quire.IO.NavigateUrlErrorWarningKeys)(0);
    public const global::Quire.IO.NavigateUrlErrorWarningKeys ApplicationDontOpenWhileSaveAs = (global::Quire.IO.NavigateUrlErrorWarningKeys)(6);
    public const string EngineeringNotebookOpenError = "Application.EngineeringNotebookOpenError";
    public const string TemplateFileVersionNotCompatible = "Application.TemplateFileVersionNotCompatible";
    private const string DefaultTemplateName = "Default.mctx";
    private const string DefaultCulture = "en-US";
    private const string DefaultCultureTwoLetters = "en";
    public static global::Quire.AddonsCollection Addons;
    public readonly global::Quire.QualityAgentManager.IQualityAgentManager QualityAgentManagerInstance;
    public readonly global::Quire.OptOutQualityAgentHandler OptOutQualityAgentHandler;
    private readonly global::System.Collections.Generic.Dictionary<global::System.Windows.Window, global::System.Windows.Visibility> _visibilityDictionary = new global::System.Collections.Generic.Dictionary<global::System.Windows.Window, global::System.Windows.Visibility>();
    private bool _handlingException;
    private global::System.Nullable<global::System.Windows.Thickness> _lastCustomMarginValueSetting;
    private readonly global::Quire.Controls.Help.HelpManager _helpManager;
    private bool _anyDocumentRequestToUpdateInputsEnabled;
    private string _defaultQuickAccessToolbarLayoutValue;
    [global::Quire.Mirror.MirrorStub]

    private static readonly global::System.Type TypeOfThis;
    [global::Quire.Mirror.MirrorStub]

    public static global::System.Windows.DependencyProperty ActiveDocumentProperty;
    [global::Quire.Mirror.MirrorStub]

    public static readonly global::System.Windows.DependencyProperty PageMarginSelectorTypeProperty;
    [global::Quire.Mirror.MirrorStub]

    public static readonly global::System.Windows.DependencyProperty ShowLicenseErrorProperty;
    [global::Quire.Mirror.MirrorStub]

    // The first four Mathcad events precede the closure-bearing methods.
    public event global::System.Action<string, string, string, string> DocumentRenamed = delegate
    {
    };
    public event global::System.Action<string, string> DocumentClosed = delegate
    {
    };
    public event global::System.Action<global::Quire.Controls.Core.IEngineeringDocument> DocumentSaved = delegate
    {
    };
    public event global::System.Action<global::Quire.Controls.Core.IEngineeringDocument> DocumentModified = delegate
    {
    };
    public event global::System.Action<global::Quire.Controls.Core.IEngineeringDocument, global::System.Collections.Generic.List<string>, global::System.Collections.Generic.List<string>> DocumentInputsOutputsSelected = delegate
    {
    };
    public event global::System.Action<global::Quire.Controls.Core.IEngineeringDocument, global::Quire.Controls.Core.IORegions.IInputOutputItemsStates, global::Quire.Controls.IO.IInputOutputItemsConflicts> DocumentInputsOutputsStatesGeneratedWhenSave = delegate
    {
    };
    public event global::System.Action<global::Quire.Controls.Core.IEngineeringDocument, global::Quire.Controls.Core.IORegions.IInputOutputItemsStates, global::Quire.Controls.IO.IInputOutputItemsConflicts> DocumentInputsOutputsStatesGeneratingBeforeSave = delegate
    {
    };
    public event global::System.Action<global::Quire.Controls.Core.IEngineeringDocument, global::Quire.Controls.Core.IORegions.IValuesSetter> RequestToUpdateInputs;
    public global::Quire.IntegrationCommands IntegrationCommands { get; set; }
    public bool IsComInstance { get; set; }
    public static bool IsFeLinesInstance { get; set; }
    public global::System.Collections.Generic.Dictionary<string, string> TemplatesFolderLocations { get; private set; }
    public event global::System.Action OptionsAboutDialogOpening = () =>
    {
    };
    private readonly global::Quire.Wpf.ObservableRangeCollection<global::Quire.Controls.Core.IEngineeringDocument> _openDocumentsList = new global::Quire.Wpf.ObservableRangeCollection<global::Quire.Controls.Core.IEngineeringDocument>();
    public global::Quire.PageMarginSelectorType PageMarginSelectorType

    {

        get => (global::Quire.PageMarginSelectorType)GetValue(PageMarginSelectorTypeProperty);

        set => SetValue(PageMarginSelectorTypeProperty, value);

    }
    public global::System.Action<string, global::System.Exception> OpenFileExceptionHandler { private get; set; }
    public global::System.Action<global::Quire.Controls.Core.IEngineeringDocument, string, global::System.Exception, global::Quire.Controls.Core.IDocumentSaveOptions> SaveFileExceptionHandler { private get; set; }
    public global::Quire.Wpf.IMessageBoxManager MessageBoxManager =>

        global::Quire.Services.AppServiceRegistry.GetService<global::Quire.Wpf.IMessageBoxManager>();
    protected global::Quire.Wpf.IDialogManager DialogManager =>

        global::Quire.Services.AppServiceRegistry.GetService<global::Quire.Wpf.IDialogManager>();
    public global::System.Windows.Input.CommandBinding HelpCommandBinding { get; private set; }
    private static global::Quire.Services.IExceptionLogger ExLogger =>

        global::Quire.Services.AppServiceRegistry.GetService<global::Quire.Controls.Core.IPrimeExceptionLogger>();
    private void HandlePrepareSnapshotStart(global::Quire.Controls.EngineeringDocument _)

    {

        global::System.Windows.Input.Mouse.OverrideCursor = global::System.Windows.Input.Cursors.Wait;

    }
    private void HandlePrepareSnapshotEnd(global::Quire.Controls.EngineeringDocument _)

    {

        global::System.Windows.Input.Mouse.OverrideCursor = null;

    }
    private T ShowMessage<T>(global::System.Func<global::System.Windows.Window, string, T> messageDisplayDelegate)

    {

        if (!MessageBoxManager.IsDisabled)

        {

            Activate();

        }

        return messageDisplayDelegate(this, global::Quire.Wpf.WpfUtils.ApplicationFullName);

    }
    public global::System.Collections.Generic.IList<global::Quire.Controls.Core.IEngineeringDocument> OpenDocumentsList =>

        _openDocumentsList;
    public global::System.Nullable<global::System.Windows.Thickness> LastCustomMarginValueSetting
    {
        get => _lastCustomMarginValueSetting;
        set => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }
    public static bool IsWorksheetConverterInstalled { get; }
    // Compile-order member; a real initializer is required for type loading.
    static SpiritMainWindow()
    {
        TypeOfThis = typeof(SpiritMainWindow);
        ActiveDocumentProperty = global::System.Windows.DependencyProperty.Register(
            "ActiveDocument",
            typeof(global::Quire.Controls.Core.IEngineeringDocument),
            TypeOfThis,
            new global::System.Windows.FrameworkPropertyMetadata((global::System.Windows.PropertyChangedCallback)OnActiveDocumentChanged));
        PageMarginSelectorTypeProperty = global::System.Windows.DependencyProperty.Register(
            "PageMarginSelectorType",
            typeof(global::Quire.PageMarginSelectorType),
            TypeOfThis);
        ShowLicenseErrorProperty = global::System.Windows.DependencyProperty.Register(
            "ShowLicenseError",
            typeof(bool),
            TypeOfThis);
        if (global::Quire.DebugTools.IsDebug)
        {
            string assemblyName = global::System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
            global::Quire.DebugTools.DevAssert(assemblyName == "MathcadPrime", null);
        }
        try
        {
            string installDirectory = GetMathcadPrimeInstallDirectoryLocalPath();
            IsWorksheetConverterInstalled = global::System.IO.File.Exists(
                global::System.IO.Path.Combine(installDirectory ?? string.Empty, "WorksheetConverter.exe"));
        }
        catch (global::System.Exception exception)
        {
            global::Quire.DebugTools.FailAssertion(exception.Message);
        }
    }
    public SpiritMainWindow(bool isEmbedding = false, bool handleExceptions = false)
    {
        global::System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(defaultValue: true);
        global::Quire.Services.AppServiceRegistry.GetService<global::Quire.Controls.Core.IPrimeExceptionLogger>().OpenFilesListGetter = GetOpenFilesList;
        if (handleExceptions)
        {
            global::System.AppDomain.CurrentDomain.UnhandledException += UnhandledExceptionHandler;
            ((global::System.Windows.Threading.DispatcherObject)global::System.Windows.Application.Current).Dispatcher.UnhandledException += UnhandledDispatcherExceptionHandler;
        }
        InitializeSettings();
        SetupWindowDimensions();
        global::Quire.SpiritOptions.Instance.EnableGettingStartedTab = global::Quire.Properties.Settings.Default.EnableGettingstartedTab;
        EnsureLicenseManagerInstance();
        InitializeComponent();
        IntegrationCommands = global::Quire.IntegrationCommands.Instance;
        HelpCommandBinding = new global::System.Windows.Input.CommandBinding(global::Quire.AppCommands.DisplayHelp, DisplayHelp);
        BindCommands();
        _openDocumentsList.RangeChanged += OpenDocumentsListChanged;
        global::Quire.ExtendedCommands extendedCommands = new global::Quire.ExtendedCommands();
        extendedCommands.RegisterCommands();
        global::System.Windows.EventManager.RegisterClassHandler(typeof(global::System.Windows.Controls.ToolTip), global::System.Windows.Controls.ToolTip.OpenedEvent, new global::System.Windows.RoutedEventHandler(ToolTipOpened));
        Loaded += (object sender, global::System.Windows.RoutedEventArgs args) =>
        {
            HandleWindowLoaded(isEmbedding);
        };
        Unloaded += (object sender, global::System.Windows.RoutedEventArgs args) =>
        {
            HandleWindowUnloaded();
        };
        ((global::Quire.DevComponents.WpfRibbon.ApplicationMenu)RibbonControl.ApplicationMenu).PopupOpened += MruFileManager.Menu_Opened;
        Addons = new global::Quire.AddonsCollection(this);
        ((global::Quire.DevComponents.WpfRibbon.ApplicationMenu)RibbonControl.ApplicationMenu).PopupOpened += Addons.UpdateRibbonMenuItems;
        RibbonControl.ContextMenuOpening += ContextMenuOpeningEventHandler;
        IsVisibleChanged += IsVisibleChangedEventHandler;
        global::Quire.SpiritOptions.Instance.PropertyChanged += SpiritOptionPropertyChanged;
        OpenFileExceptionHandler = HandleOpenFileFailure;
        SaveFileExceptionHandler = HandleSaveFileFailure;
        QualityAgentManagerInstance = new global::Quire.QualityAgentManager.QualityAgentManager(GetMathcadPrimeInstallDirectoryLocalPath());
        OptOutQualityAgentHandler = new global::Quire.OptOutQualityAgentHandler(QualityAgentManagerInstance);
        DefaultMyTemplatesLocation = GetFullPathForTemplatesLocationByKey("Application.UserTemplatesDefaultLocation");
        DefaultSharedTemplatesLocation = GetFullPathForTemplatesLocationByKey("Application.SharedTemplatesDefaultLocation");
        DefaultBuiltInTemplatesLocation = GetDefaultTemplatesLocation();
        DefaultPathToDefaultTemplateForNewDocument = global::System.IO.Path.Combine(GetDefaultTemplatesLocation(), "Default.mctx");
        _helpManager = new global::Quire.Controls.Help.HelpManager(global::Quire.Services.ApplicationVariant.CurrentApplicationType, global::Quire.Properties.Settings.Default, global::Quire.Services.ApplicationVariant.CurrentApplicationType == global::Quire.Services.ApplicationVariant.ApplicationType.EngNB ? GetEngNbInstallDirectoryLocalPath() : GetMathcadPrimeInstallDirectoryLocalPath());
        _helpManager.PropertyChanged += HelpManagerPropertyChanged;
        if (global::Quire.License.LicenseManager.Instance != null)
        {
            global::Quire.License.LicenseManager.Instance.EngNotebookConnectionStatusChanged += OnEngNotebookConnectionStatusChanged;
        }
    }

    private void OnEngNotebookConnectionStatusChanged()

    {

        global::Quire.AppCommands.Exit.Execute(null, this);

    }
    internal static void EnsureLicenseManagerInstance() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    public bool AnyDocumentRequestToUpdateInputsEnabled

    {

        get => _anyDocumentRequestToUpdateInputsEnabled;

        private set

        {

            if (_anyDocumentRequestToUpdateInputsEnabled == value)

            {

                return;

            }

            _anyDocumentRequestToUpdateInputsEnabled = value;

            FirePropertyChanged("AnyDocumentRequestToUpdateInputsEnabled");

        }

    }
    public void OpenStartPage()

    {

        if (global::Quire.License.LicenseManager.Instance.LicenseType == global::Quire.License.LicenseType.NoLicense)

        {

            string cultureLanguage = global::Quire.Controls.LanguageUtils.GetCultureLanguage(replaceHypenByUnderscore: false);

            // Mathcad's Release IL uses String.Format's composite-format overload for this URL.

            string url = string.Format("www.ptc.com/{0}/mathcad/start-page", cultureLanguage);

            OpenUrl(url, useBrowser: true);

        }

    }
    private void AnyDocumentRequestToUpdateInputsEnabledCheck()
    {
        AnyDocumentRequestToUpdateInputsEnabled = OpenDocumentsList.Any(engineeringDocument => engineeringDocument.ReadonlyOptions.RequestToUpdateInputsEnabled);
    }
    private void OpenDocumentsListChanged(object sender, global::System.Collections.Specialized.NotifyCollectionChangedEventArgs eventArgs)

    {

        if (eventArgs.Action == global::System.Collections.Specialized.NotifyCollectionChangedAction.Move)

        {

            return;

        }

        if (eventArgs.OldItems != null)

        {

            foreach (global::Quire.Controls.Core.IEngineeringDocument oldItem in eventArgs.OldItems)

            {

                oldItem.PropertyChanged -= DocumentPropertyChanged;

            }

        }

        if (eventArgs.NewItems != null)

        {

            foreach (global::Quire.Controls.Core.IEngineeringDocument newItem in eventArgs.NewItems)

            {

                newItem.PropertyChanged += DocumentPropertyChanged;

            }

        }

        AnyDocumentRequestToUpdateInputsEnabledCheck();

        global::Quire.DebugTools.DevAssert(eventArgs.OldItems != null || eventArgs.NewItems != null, null);

    }
    private void DocumentPropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs eventArgs)

    {

        if (eventArgs.PropertyName == "ReadonlyOptions")

        {

            AnyDocumentRequestToUpdateInputsEnabledCheck();

        }

    }
    public string DefaultPathToDefaultTemplateForNewDocument { get; private set; }
    public string GetPathToDefaultTemplateForNewDocument()

    {

        return global::Quire.Properties.Settings.Default.PathToDefaultTemplateForNewDocument;

    }
    public void SetPathToDefaultTemplateForNewDocument(string filePath)

    {

        global::Quire.Properties.Settings.Default.PathToDefaultTemplateForNewDocument = filePath;

        global::Quire.Properties.Settings.Default.Save();

    }
    public string GetDefaultTemplatesLocation()

    {

        return System.IO.Path.GetFullPath(System.IO.Path.Combine(GetMathcadPrimeInstallDirectoryLocalPath(), (string)TryFindResource("Application.BuiltInTemplatesDefaultLocation"), GetCultureForDefaultTemplatesAndSplashScreen()));

    }
    public bool GetEnableCustomPathToDefaultTemplate()

    {

        return global::Quire.Properties.Settings.Default.EnableCustomPathToDefaultTemplate;

    }
    public string DefaultMyTemplatesLocation { get; private set; }
    public string DefaultSharedTemplatesLocation { get; private set; }
    public string DefaultBuiltInTemplatesLocation { get; private set; }
    private bool IsDefaultTemplateNewDocExists =>

        global::System.IO.File.Exists(GetPathToDefaultTemplateForNewDocument());
    public string GetDefaultBuiltInTemplatesLocation()

    {

        return DefaultBuiltInTemplatesLocation;

    }
    public string GetMyTemplatesLocation()

    {

        return global::Quire.Properties.Settings.Default.MyTemplatesLocation;

    }
    public void SetMyTemplatesLocation(string folderPath)

    {

        UpdateTemplatesFolderLocationForKey("Application.UserTemplatesDefaultLocation", GetMyTemplatesLocation());

        if (string.Equals(GetMyTemplatesLocation(), folderPath, StringComparison.OrdinalIgnoreCase))

        {

            return;

        }



        global::Quire.Properties.Settings.Default.MyTemplatesLocation = folderPath;

        global::Quire.Properties.Settings.Default.Save();

    }
    public string GetSharedTemplatesLocation()

    {

        return global::Quire.Properties.Settings.Default.SharedTemplatesLocation;

    }
    public void SetSharedTemplatesLocation(string folderPath)

    {

        UpdateTemplatesFolderLocationForKey("Application.SharedTemplatesDefaultLocation", GetSharedTemplatesLocation());

        if (string.Equals(GetSharedTemplatesLocation(), folderPath, StringComparison.OrdinalIgnoreCase))

        {

            return;

        }



        global::Quire.Properties.Settings.Default.SharedTemplatesLocation = folderPath;

        global::Quire.Properties.Settings.Default.Save();

    }
    private string GetFullPathForTemplatesLocationByKey(string templateKey)

    {

        string pathToTemplatesFolderByKey = GetPathToTemplatesFolderByKey(templateKey);

        string path = TryFindResource(templateKey) as string;

        return System.IO.Path.GetFullPath(System.IO.Path.Combine(pathToTemplatesFolderByKey, path));

    }
    private string GetPathToTemplatesFolderByKey(string templateKey)

    {

        if (!IsGivenKeyMyTemplatesKey(templateKey))

        {

            return FileUtils.GetCommonConfigFolderPath();

        }



        return FileUtils.GetLocalApplicationDataPath();

    }
    private void UpdateTemplatesFolderLocationForKey(string userTemplatesDefaultLocationKey, string templatesLocation)

    {

        if ((string)TryFindResource(userTemplatesDefaultLocationKey) != null)

        {

            TemplatesFolderLocations[(string)TryFindResource(userTemplatesDefaultLocationKey)] = templatesLocation;

        }

    }
    public bool IsGivenKeyMyTemplatesKey(string templateKey)

    {

        return string.Equals("Application.UserTemplatesDefaultLocation", templateKey);

    }
    public void SetPythonDirectoryPath(string pythonDirectoryPath)

    {

        global::Quire.Properties.Settings.Default.PythonDirectoryPath = pythonDirectoryPath;

        global::Quire.Properties.Settings.Default.Save();

    }
    private void InitializeTemplatesLocations()

    {

        TemplatesFolderLocations = new global::System.Collections.Generic.Dictionary<string, string>();

        if (string.Equals(GetMyTemplatesLocation(), "DEFAULT"))

        {

            SetMyTemplatesLocation(DefaultMyTemplatesLocation);

        }

        if (string.Equals(GetSharedTemplatesLocation(), "DEFAULT"))

        {

            SetSharedTemplatesLocation(DefaultSharedTemplatesLocation);

        }

        if (global::Quire.UserSettingsProvider.IsConfigCopiedForMOR && !IsDefaultTemplateNewDocExists)

        {

            global::Quire.Properties.Settings.Default.EnableCustomPathToDefaultTemplate = false;

        }

        if (!GetEnableCustomPathToDefaultTemplate() || string.Equals(GetPathToDefaultTemplateForNewDocument(), "DEFAULT"))

        {

            SetPathToDefaultTemplateForNewDocument(DefaultPathToDefaultTemplateForNewDocument);

        }

        UpdateTemplatesFolderLocationForKey("Application.UserTemplatesDefaultLocation", GetMyTemplatesLocation());

        UpdateTemplatesFolderLocationForKey("Application.SharedTemplatesDefaultLocation", GetSharedTemplatesLocation());

        UpdateTemplatesFolderLocationForKey("Application.BuiltInTemplatesDefaultLocation", GetDefaultBuiltInTemplatesLocation());

    }
    internal static string GetCultureForDefaultTemplatesAndSplashScreen()

    {

        string cultureLanguage = LanguageUtils.GetCultureLanguage(replaceHypenByUnderscore: false);

        if (cultureLanguage.Equals("en"))

        {

            return "en-US";

        }



        return cultureLanguage;

    }
    private void SetupWindowDimensions()

    {

        SetupMainWindowDimensions(this);

    }
    internal static void SetupMainWindowDimensions(global::System.Windows.Window window)

    {

        global::Quire.Properties.Settings settings = global::Quire.Properties.Settings.Default;

        if (settings.WinHeight.IsValid())

        {

            window.Height = settings.WinHeight;

        }



        if (settings.WinWidth.IsValid())

        {

            window.Width = settings.WinWidth;

        }



        if (settings.WinLeft.IsValid() && settings.WinLeft + window.Width > 10.0)

        {

            window.Left = settings.WinLeft;

            if (window.Left > global::System.Windows.SystemParameters.VirtualScreenWidth)

            {

                window.WindowStartupLocation = global::System.Windows.WindowStartupLocation.CenterScreen;

            }

        }



        if (settings.WinTop.IsValid() && settings.WinTop + window.Height > 10.0)

        {

            window.Top = settings.WinTop;

        }



        if (settings.WinMaximized)

        {

            window.WindowState = global::System.Windows.WindowState.Maximized;

        }

    }
    private global::System.Collections.Generic.IEnumerable<string> GetOpenFilesList()
    {
        return OpenDocumentsList.Select(item => item.FilePath);
    }
    private void UnhandledDispatcherExceptionHandler(

        object sender,

        global::System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)

    {

        if (_handlingException)

        {

            e.Handled = true;

            return;

        }



        _handlingException = true;

        string[] message =

        [

            "An Unhandled exception occurred on the dispatcher thread. See",

            "{0}",

            "for more information. Prime will attempt to save any modified files and close.",

            "Please restart the application."

        ];

        if (!e.Handled)

        {

            try

            {

                HandleException(e.Exception, string.Join(global::System.Environment.NewLine, message));

                global::Quire.Controls.Core.IEngineeringDocument activeDocument = ActiveDocument;

                if (AttemptToSaveWorksheetCopy(activeDocument))

                {

                    CloseDocument(activeDocument, forceClose: true);

                }

            }

            catch (global::System.Exception exception)

            {

                global::Quire.DebugTools.FailAssertion(exception.Message);

            }

        }



        e.Handled = true;

        Close();

        _handlingException = false;

    }
    private void HandleException(Exception exception, string message)

    {

        if (exception != null)

        {

            string logFile = global::Quire.Services.AppServiceRegistry.GetService<global::Quire.Controls.Core.IPrimeExceptionLogger>().LogException(exception);

            try

            {

                global::Quire.Wpf.WpfUtils.DoEvents();

            }

            catch (Exception ex)

            {

                global::Quire.DebugTools.FailAssertion(ex.Message);

            }

            MessageBoxManager.ShowExceptionMessage(string.Format(message, logFile));

        }

    }
    private bool AttemptToSaveWorksheetCopy(global::Quire.Controls.Core.IEngineeringDocument doc)
    {
        if (doc.IsNew || !doc.IsDirty)
        {
            return false;
        }
        string fileName = doc.FilePath;
        string path = global::System.IO.Path.GetDirectoryName(fileName) ?? string.Empty;
        string fileNameWithoutExtension = global::System.IO.Path.GetFileNameWithoutExtension(fileName);
        string extension = global::System.IO.Path.GetExtension(fileName);
        string arg = global::System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
        fileName = global::System.IO.Path.Combine(path, string.Format("{0}-{1}{2}", fileNameWithoutExtension, arg, extension));
        if (TrySaveFile(doc, fileName, global::Quire.Controls.DetachedCopyOptions.HandlingException))
        {
            ShowMessage((global::System.Windows.Window window, string title) => MessageBoxManager.ShowInfo(window, string.Format((string)TryFindResource("Application.OnSaveSuccess"), fileName), title));
            return true;
        }
        return false;
    }
    private void UnhandledExceptionHandler(object sender, global::System.UnhandledExceptionEventArgs args)

    {

        if (_handlingException)

        {

            return;

        }



        _handlingException = true;

        string[] message =

        [

            "An Unhandled exception occurred. See",

            "{0}",

            "for more information. Prime will attempt to save any modified files and close.",

            "Please restart the application."

        ];

        global::System.Exception exception = args.ExceptionObject as global::System.Exception;

        HandleException(exception, string.Join(global::System.Environment.NewLine, message));

        if (((global::System.Windows.Threading.DispatcherObject)this).Dispatcher.CheckAccess())

        {

            Close();

        }

        else

        {

            ((global::System.Windows.Threading.DispatcherObject)this).Dispatcher.BeginInvoke(

                (global::System.Delegate)new global::System.Action(Close),

                (global::System.Windows.Threading.DispatcherPriority)10,

                global::System.Array.Empty<object>());

        }



        _handlingException = false;

    }
    private static void SpiritOptionPropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs e)

    {

        if (e.PropertyName.Equals("EnableGettingStartedTab"))

        {

            global::Quire.Properties.Settings.Default.EnableGettingstartedTab = global::Quire.SpiritOptions.Instance.EnableGettingStartedTab;

        }

        global::Quire.Properties.Settings.Default.Save();

    }
    private void HelpManagerPropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs args)

    {

        if (args.PropertyName == "HelpServerPath")

        {

            foreach (global::Quire.Controls.Core.IEngineeringDocument openDocument in OpenDocumentsList)

            {

                openDocument.HelpServerPath = _helpManager.HelpServerPath;

            }

        }

    }
    private void IsVisibleChangedEventHandler(

        object sender,

        global::System.Windows.DependencyPropertyChangedEventArgs e)

    {

        if ((bool)e.NewValue)

        {

            foreach (global::System.Collections.Generic.KeyValuePair<

                         global::System.Windows.Window,

                         global::System.Windows.Visibility> item in _visibilityDictionary)

            {

                item.Key.Visibility = item.Value;

            }

        }

        else

        {

            _visibilityDictionary.Clear();

            foreach (global::System.Windows.Window ownedWindow in OwnedWindows)

            {

                _visibilityDictionary[ownedWindow] = ownedWindow.Visibility;

                ownedWindow.Visibility = global::System.Windows.Visibility.Hidden;

            }

        }

    }
    private void ContextMenuOpeningEventHandler(object sender, global::System.Windows.Controls.ContextMenuEventArgs e)

    {

        global::System.Windows.FrameworkElement source = e.Source as global::System.Windows.FrameworkElement;

        if (source == null)

        {

            return;

        }

        global::System.Windows.Controls.ContextMenu contextMenu = source.ContextMenu;

        if (contextMenu != null && contextMenu.Name == "SystemQatCustomizeContextMenu")

        {

            for (int i = 0; i < contextMenu.Items.Count; i++)

            {

                global::System.Windows.Controls.MenuItem menuItem = contextMenu.Items.GetItemAt(i) as global::System.Windows.Controls.MenuItem;

                if (menuItem != null && menuItem.Name == "SystemCustomizeQatMenuItem")

                {

                    contextMenu.Items.RemoveAt(i);

                    ContextMenuOpening -= ContextMenuOpeningEventHandler;

                    break;

                }

            }

        }

    }
    private void HookupLicense(bool isEmbedding)

    {

        global::Quire.License.LicenseManager.Instance.LicenseTypeChanged += OnLicenseStatusChanged;

        global::Quire.License.LicenseManager.Instance.PropertyChanged += OnLicensePropertyChanged;

        if (!isEmbedding)

        {

            global::Quire.License.LicenseManager.Instance.LaunchLicenseWizardAtStartupIfNeeded();

        }

        UpdateShowLicenseErrorProperty();

    }
    private void UnhookLicense()

    {

        global::Quire.License.LicenseManager.Instance.LicenseTypeChanged -= OnLicenseStatusChanged;

        global::Quire.License.LicenseManager.Instance.PropertyChanged -= OnLicensePropertyChanged;

    }
    private void OnLicensePropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs args)

    {

        if (args.PropertyName == "DaysLeft")

        {

            UpdateShowLicenseErrorProperty();

        }

    }
    public bool ShowLicenseError

    {

        get => (bool)GetValue(ShowLicenseErrorProperty);

        set => SetValue(ShowLicenseErrorProperty, value);

    }
    private void OnLicenseStatusChanged(object sender, global::System.EventArgs eventArgs)

    {

        UpdateShowLicenseErrorProperty();

    }
    private void UpdateShowLicenseErrorProperty()

    {

        global::Quire.License.LicenseType licenseType = global::Quire.License.LicenseManager.Instance.LicenseType;

        int daysLeft = global::Quire.License.LicenseManager.Instance.DaysLeft ?? -1;

        ((global::System.Windows.DependencyObject)this).SetValue(

            ShowLicenseErrorProperty,

            licenseType == global::Quire.License.LicenseType.NoLicense ||

            licenseType == global::Quire.License.LicenseType.Trial ||

            (daysLeft >= 0 && daysLeft < 30));

    }
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: structure matches Mathcad; the open-file branch body is one byte longer than Mathcad's, before the Equals call, and the cause is not located")]
    private void HandleWindowLoaded(bool isEmbedding)
    {
        HookupLicense(isEmbedding);
        InitializeTemplatesLocations();
        global::Quire.Controls.Core.IEngineeringDocument engineeringDocument = string.IsNullOrEmpty(App.OpenFileName) ? NewDocument() : NewDocument(incrementCounter: false, null, System.IO.Path.GetExtension(App.OpenFileName).Equals(".mctx", StringComparison.OrdinalIgnoreCase));
        MainDockWindowGroup.SelectionChanged += ActiveTabChanged;
        global::Quire.EnumHelper.EnumHelperSettings settings = new global::Quire.EnumHelper.EnumHelperSettings
        {
            IgnoreCase = true,
            AssertOnParseFailure = true
        };
        global::Quire.EnumHelper.TryParse<WarningsTypesToShow>(global::Quire.Properties.Settings.Default.DisplayWarningsFilter, out var enumValue, settings);
        DisplayWarningsFilter = enumValue;
        IsShowWarningsEnabled = FunctionalityService.Instance.IsFunctionalityEnabled(EnumFunctionalityKey.ToggleRedefinitionWarningsCommand) && global::Quire.Properties.Settings.Default.IsShowWarningsEnabled;
        if (global::Quire.Properties.Settings.Default.CWD == "DEFAULT")
        {
            string text = Microsoft.Win32.Registry.GetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Shell Folders", "Personal", null) as string;
            global::Quire.Properties.Settings.Default.CWD = text;
            global::Quire.Properties.Settings.Default.Save();
            engineeringDocument.DocCalculationVariables.CurrentWorkingDirectory = text;
        }

        string openFileName = App.OpenFileName;
        if (!string.IsNullOrEmpty(openFileName))
        {
            openFileName = Addons.CallAddonsToGetResolvedFileNameForOpen(openFileName);
            if (!string.IsNullOrEmpty(openFileName))
            {
                if (System.IO.File.Exists(openFileName))
                {
                    TryOpenFileInDocument(engineeringDocument, openFileName);
                }
                else
                {
                    OpenFileExceptionHandler(openFileName, new System.IO.FileNotFoundException(string.Empty, openFileName));
                }
            }
        }

        try
        {
            _defaultQuickAccessToolbarLayoutValue = RibbonControl.QuickAccessToolbarLayout;
            RibbonControl.QuickAccessToolbarLayout = global::Quire.Properties.Settings.Default.QuickAccessToolbarLayout;
        }
        catch (SystemException)
        {
        }

        RibbonControl.BeforeAddToQat += OnRibbonControlBeforeAddToQat;
        FunctionalityServiceWrapper.Instance.FunctionalityServiceLicenseTypeChanged += OnFunctionalityServiceLicenseTypeChanged;
        if (OpenDocumentsList.Contains(engineeringDocument))
        {
            engineeringDocument.IsDirty = false;
        }

        HookupWndProc();
        OnFunctionalityServiceLicenseTypeChanged();
    }
    public const string InUseByAnotherResourceKey = "Application.InUseByAnother";
    public const string FileIsReadonlyResourceKey = "Application.FileIsReadOnly";
    private void OnFunctionalityServiceLicenseTypeChanged()

    {

        OnFunctionalityServiceLicenseTypeChanged(null, global::System.EventArgs.Empty);

    }
    // compile-order placeholder; replaced when DevComponents.WpfDock lands
    private static void OnRibbonControlBeforeAddToQat(object sender, global::Quire.DevComponents.WpfRibbon.QatOperationAddEventArgs args)
    {
        if (args.ItemCopy is global::Quire.DevComponents.WpfRibbon.ButtonDropDown buttonDropDown && buttonDropDown.Command is global::Quire.FunctionalitiesLimitation.UIFunctionalityCommandWrapper)
        {
            buttonDropDown.Command = new global::Quire.FunctionalitiesLimitation.UIFunctionalityCommandWrapper((global::Quire.FunctionalitiesLimitation.UIFunctionalityCommandWrapper)buttonDropDown.Command, buttonDropDown);
        }
    }
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: lambda is <OnFunctionalityServiceLicenseTypeChanged>b__201_0 or b__195_0 depending on the ShowLicenseError placement; Mathcad is b__197_0. Mathcad's ShowLicenseError property (before AttemptToSave) and the early field/property placements leave no placement that gives 197")]
    private void OnFunctionalityServiceLicenseTypeChanged(object sender, global::System.EventArgs e) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private void HandleWindowUnloaded()

    {

        UnhookWndProc();

    }
    private void HookupWndProc()

    {

        global::System.Windows.Interop.HwndSource hwndSource = global::System.Windows.Interop.HwndSource.FromHwnd(new global::System.Windows.Interop.WindowInteropHelper(this).Handle);

        if (hwndSource != null)

        {

            hwndSource.AddHook(WndProc);

        }

    }
    private void UnhookWndProc()

    {

        nint handle = new global::System.Windows.Interop.WindowInteropHelper(this).Handle;

        if (handle != global::System.IntPtr.Zero)

        {

            global::System.Windows.Interop.HwndSource hwndSource = global::System.Windows.Interop.HwndSource.FromHwnd(handle);

            if (hwndSource != null)

            {

                hwndSource.RemoveHook(WndProc);

            }

        }

    }
    private nint WndProc(nint hwnd, int msg, nint wparam, nint lparam, ref bool handled)

    {

        if ((long)msg == 271)

        {

            global::System.Windows.IInputElement focusedElementInSameScope =

                global::Quire.Wpf.WpfUtils.GetFocusedElementInSameScope(this);

            global::Quire.Controls.Core.IImeClient imeClient =

                global::Quire.Wpf.WpfUtils.TryFindAncestorIncludingSelf<global::Quire.Controls.Core.IImeClient>(

                    focusedElementInSameScope as global::System.Windows.DependencyObject,

                    includeLogical: false);

            if (imeClient != null)

            {

                global::Quire.Controls.Core.ImeHandler.PositioningIme(imeClient);

            }

        }



        return global::System.IntPtr.Zero;

    }
    private static void InitializeSettings()

    {

        global::System.Version version = global::System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;

        if (version == null)

        {

            return;

        }

        global::System.Version version2 = new global::System.Version(version.Major, 0, 0, 0);

        global::Quire.Properties.Settings.Default.Reload();

        if (!IsFeLinesInstance && version > version2)

        {

            global::Quire.UserSettingsProvider.CopyPrevUserConfig(version);

        }

        if (global::Quire.Properties.Settings.Default.UpgradeSettings)

        {

            global::Quire.Properties.Settings.Default.Upgrade();

            global::Quire.Properties.Settings.Default.UpgradeSettings = false;

            global::Quire.Properties.Settings.Default.Save();

        }

    }
    public object GetXamlObject(string fileName)

    {

        object result;

        try

        {

            global::System.Xml.XmlReader reader = global::System.Xml.XmlReader.Create(fileName);

            try

            {

                result = global::System.Windows.Markup.XamlReader.Load(reader);

            }

            finally

            {

                if (reader != null)

                {

                    ((global::System.IDisposable)reader).Dispose();

                }

            }

        }

        catch (global::System.Exception)

        {

            result = null;

        }



        return result;

    }
    private bool HandleMissingWriteRightsOnSaveException(

        global::Quire.Controls.Core.IEngineeringDocument doc,

        global::System.Exception exception,

        string fileName,

        global::Quire.Controls.Core.IDocumentSaveOptions options)

    {

        bool handled = ClassifyWriteFailure(exception, fileName, out string displayedMessage);

        if (handled)

        {

            DisplayWarning(displayedMessage);

            SaveDocumentWithFilenameAndExtension(doc, null, global::System.IO.Path.GetExtension(fileName), options);

        }

        return handled;

    }
    private bool ClassifyWriteFailure(

        global::System.Exception exception,

        string fileName,

        out string displayedMessage)

    {

        displayedMessage = null;

        bool handled;

        global::System.Exception exceptionCopy = exception;

        switch (exceptionCopy)

        {

            case global::Quire.IO.FileIsUsedByAnotherProcessException:

            {

                displayedMessage = exception.InnerException?.Message;

                if (displayedMessage.IsNullOrEmpty())

                {

                    displayedMessage = TryFindResource("Application.InUseByAnother") as string;

                }



                handled = true;

                break;

            }

            case global::System.UnauthorizedAccessException:

            {

                global::System.Nullable<bool> isReadonly = IsReadonly(fileName);

                if (isReadonly.GetValueOrDefault())

                {

                    displayedMessage = TryFindResource("Application.FileIsReadOnly") as string;

                    handled = true;

                }

                else

                {

                    // Mathcad sends a false nullable result through the shared default assignment.
                    // lint-ok: Mathcad Release IL shares this branch with the switch's default assignment.
                    goto default;

                }



                break;

            }

            default:

                handled = false;

                break;

        }



        return handled;

    }
    private void DisplayWarning(string displayedMessage)
    {
        ShowMessage((global::System.Windows.Window window, string title) => MessageBoxManager.ShowOkDialog(window, displayedMessage, title, global::System.Windows.MessageBoxImage.Exclamation));
    }
    private void DisplayCriticalWarning(string displayedMessage)
    {
        ShowMessage((global::System.Windows.Window window, string title) => MessageBoxManager.ShowCriticalWarningMessage(window, displayedMessage, title));
    }
    public global::Quire.Controls.Core.IEngineeringDocument ActiveDocument

    {

        get => (global::Quire.Controls.Core.IEngineeringDocument)GetValue(ActiveDocumentProperty);

        set => SetValue(ActiveDocumentProperty, value);

    }
    private global::Quire.Controls.EngineeringDocument ActiveEngineeringDoc =>

        ActiveDocument as global::Quire.Controls.EngineeringDocument;
    public global::Quire.MruFiles.MruFileManager MruFileManager { get; } = new global::Quire.MruFiles.MruFileManager();
    internal global::Quire.Zoom ZoomControl => _zoomControl;
    private global::Quire.FunctionBrowserWindow _functionBrowserWindow;
    [global::Quire.Mirror.MirrorStub]
    private void BindCommands()
    {
        CommandBindings.Add(HelpCommandBinding);
        CommandBindings.Add(new CommandBinding(AppCommands.DisplayTutorial, DisplayTutorial));
        CommandBindings.Add(new CommandBinding(AppCommands.DisplayAbout, DisplayAboutDialog));
        CommandBindings.Add(new CommandBinding(AppCommands.DisplayOptions, DisplayOptionsDialog));
        CommandBindings.Add(new CommandBinding(AppCommands.DisplayHyperlink, DisplayHyperlink));
        CommandBindings.Add(new CommandBinding(AppCommands.NewEngineeringDocument, HandleNewDocument));
        CommandBindings.Add(new CommandBinding(AppCommands.OpenEngineeringDocument, HandleOpenDocument));
        CommandBindings.Add(new CommandBinding(global::Quire.Controls.Text.RichTextWithEmbeddedItem.OpenFileCommand, HandleOpenDocument));
        CommandBindings.Add(new CommandBinding(global::Quire.Controls.Include.IncludeWorksheetControl.OpenFileCommand, HandleOpenDocument));
        CommandBindings.Add(new CommandBinding(ControlsWindow.DisplayHelpCommand, DisplayHelp));
        CommandBindings.Add(new CommandBinding(AppCommands.Exit, ExitApplication));
        CommandBindings.Add(new CommandBinding(AppCommands.DisplayFreemiumAboutBox, DisplayFreemiumAboutBox));
        CommandBindings.Add(new CommandBinding(AppCommands.NewEngineeringDocumentFromExisting, HandleNewDocumentFromExisting));
        CommandBindings.Add(new CommandBinding(AppCommands.OpenTemplateDocument, HandleOpenTemplateDocument));
        CommandBindings.Add(new CommandBinding(AppCommands.MruOpenEngineeringDocWithoutCommandExtender, HandleOpenDocument));
        CommandBindings.Add(new CommandBinding(AppCommands.MruNewEngineeringDocWithoutCommandExtender, HandleNewDocumentFromExisting));
        CommandBindings.Add(new CommandBinding(AppCommands.SaveEngineeringDocumentWithoutInputsOutputs, HandleSaveDocumentWithoutInputsOutputsStates));
        CommandBindings.Add(new CommandBinding(AppCommands.SaveEngineeringDocumentWithInputsOutputs, HandleSaveDocumentWithInputsOutputsStates));
        CommandBindings.Add(new CommandBinding(AppCommands.SaveEngineeringDocumentAs, HandleSaveDocumentAs));
        CommandBindings.Add(new CommandBinding(AppCommands.SaveEngineeringDocumentCopy, HandleSaveDocumentCopy));
        CommandBindings.Add(new CommandBinding(AppCommands.SaveEngineeringDocumentAsXPS, (object obj, global::System.Windows.Input.ExecutedRoutedEventArgs e2) =>
        {
            HandleSaveDocumentWithExtension(".xps");
        }));
        CommandBindings.Add(new CommandBinding(AppCommands.SaveEngineeringDocumentAsRtf, (object obj, global::System.Windows.Input.ExecutedRoutedEventArgs e2) =>
        {
            HandleSaveDocumentWithExtension(".rtf");
        }));
        CommandBindings.Add(new CommandBinding(AppCommands.SaveEngineeringDocumentAsMCDX, (object obj, global::System.Windows.Input.ExecutedRoutedEventArgs e2) =>
        {
            HandleSaveDocumentWithExtension(".mcdx");
        }));
        CommandBindings.Add(new CommandBinding(AppCommands.SaveEngineeringDocumentAsMCTX, (object obj, global::System.Windows.Input.ExecutedRoutedEventArgs e2) =>
        {
            HandleSaveDocumentWithExtension(".mctx");
        }));
        CommandBindings.Add(new CommandBinding(AppCommands.SaveEngineeringDocumentAsPdf, (object obj, global::System.Windows.Input.ExecutedRoutedEventArgs e2) =>
        {
            HandleSaveDocumentWithExtension(".pdf");
        }));
        CommandBindings.Add(new CommandBinding(AppCommands.PrintEngineeringDocument, HandlePrintDocument));
        CommandBindings.Add(new CommandBinding(EquationCommands.ShowDebugPropertyWindow, HandleShowPropertyGrid));
        CommandBindings.Add(new CommandBinding(AppCommands.FindNext, HandleFindNext, CanFind));
        CommandBindings.Add(new CommandBinding(AppCommands.FindPrevious, HandleFindPrev, CanFind));
        CommandBindings.Add(new CommandBinding(AppCommands.ReplaceAndFindNext, HandleReplaceAndFindNext, CanReplaceAndFindNext));
        CommandBindings.Add(new CommandBinding(AppCommands.GoToFind, HandleGoToFind));
        CommandBindings.Add(new CommandBinding(AppCommands.GoToPage, HandleGoToPage));
        CommandBindings.Add(new CommandBinding(AppCommands.ImportExcel, LaunchImportExcel, CanImportExcel));
        CommandBindings.Add(new CommandBinding(AppCommands.OpenInputOutputDesignationWindow, HandleOpenInputOutputDesignationWindow));
        CommandBindings.Add(new CommandBinding(AppCommands.CloseEngineeringDocument, HandleCloseEngineeringDocument));
        CommandBindings.Add(new CommandBinding(AppCommands.CloseTabsCommand, HandleCloseTabs));
        CommandBindings.Add(new CommandBinding(AppCommands.MoveTabCommand, HandleMoveTab, CanExecuteMoveTabCommand));
        CommandBindings.Add(new CommandBinding(EngineeringDocCommands.ZoomIn, HandleDocumentZoomIn));
        CommandBindings.Add(new CommandBinding(AppCommands.ShowSaveAsError, HandleShowSaveAsError));
        CommandBindings.Add(new CommandBinding(AppCommands.OpenFunctionBrowser, HandleOpenFuncitonBrowser));
        CommandBindings.Add(new CommandBinding(IntegrationCommands.OpenFromWC, HandleOpenDocument));
        CommandBindings.Add(new CommandBinding(AppCommands.LaunchConverter, HandleLaunchConverter, CanLaunchConverter));
        CommandBindings.Add(new CommandBinding(global::Quire.Controls.Worksheet.WorksheetCommands.ToggleMultithreadingCalculationOptionCommand, HandleToggleMultithreadingCalculationOption));
        CommandBindings.Add(new CommandBinding(global::Quire.Controls.Worksheet.WorksheetCommands.UpdateWarningsDisplayFilterCommand, UpdateWarningsDisplayFilterHandler));
        CommandBindings.Add(new CommandBinding(global::Quire.Controls.Worksheet.WorksheetCommands.ToggleRedefinitionWarningsCommand, ToggleShowWarningsHandler));
        CommandBindings.Add(new CommandBinding(global::Quire.Controls.Core.IORegions.IORegionCommands.UpdateInputs, UpdateInputs, CanUpdateInputs));
        CommandBindings.Add(new CommandBinding(global::Quire.Controls.Worksheet.WorksheetCommands.LaunchCustomMarginsDialogCommand, LaunchCustomMarginsDialog));
        CommandBindings.Add(new CommandBinding(global::Quire.Controls.Worksheet.WorksheetCommands.LaunchSystemUnitDialogCommand, LaunchSystemUnitDialog));
    }
    private void HandleDocumentZoomIn(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        int steps = (int)e.Parameter;

        ZoomControl.ChangeZoomBySteps(steps);

    }
    private void CanImportExcel(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e)

    {

        e.CanExecute = global::Quire.Controls.EquationCommands.InsertFunction.CanExecute(null, global::Quire.Wpf.WpfUtils.GetFocusedElementInSameScope(this));

    }
    private void DisplayTutorial(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        OpenUrl(_helpManager.GetTutorialPath(), useBrowser: true);

    }
    private void CanUpdateInputs(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e)

    {

        if (ActiveDocument != null)

        {

            e.CanExecute = ActiveDocument.ReadonlyOptions.RequestToUpdateInputsEnabled;

        }

    }
    private bool AreAliasesValidForUpdateInputs(global::Quire.Controls.Core.IEngineeringDocument doc, global::System.Collections.Generic.IEnumerable<string> aliases)
    {
        return aliases.Select(alias => doc.InputOutputRegionManager.Inputs.GetItem(alias, doc.ReadonlyOptions.CaseInsensitiveAliasComparisonEnabled)).All(ioItem => ioItem != null);
    }
    internal void UpdateInputsEngNote(object sender)

    {

        UpdateInputs(sender, null);

    }
    private void UpdateInputs(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        if (global::Quire.DebugTools.AssertNotNull(RequestToUpdateInputs, null).Failed)
        {
            return;
        }
        global::Quire.Controls.Core.IEngineeringDocument activeDocument = ActiveDocument;
        global::Quire.Controls.Core.IORegions.IValuesSetter valuesSetter = activeDocument.InputOutputRegionManager.CreateScaledValueSettersCollection();
        RequestToUpdateInputs(activeDocument, valuesSetter);
        if (AreAliasesValidForUpdateInputs(activeDocument, valuesSetter.Aliases))
        {
            global::Quire.DebugTools.DevAssert(!valuesSetter.SetValues(0).AllResults.Contains(global::Quire.Controls.Core.IORegions.IOManagerErrorCode.AliasNotFound), null);
            return;
        }
        string msg = (string)TryFindResource("Application.InputsDoNotMatch");
        ShowMessage((global::System.Windows.Window window, string title) => MessageBoxManager.ShowError(window, msg, title));
    }
    internal void SetContextDataEngNote(string[] contextData)

    {

        global::Quire.Controls.Help.EngNoteContextData.Parse(contextData);

        _helpManager.EngNbLocalHelpEnvironmentVariableName = global::Quire.Controls.Help.EngNoteContextData.HelpEnvVarName;

    }
    private global::System.Diagnostics.Process _converterProcess;
    [global::Quire.Mirror.MirrorStub]
    private void HandleOpenFuncitonBrowser(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        SetDockControlSizeBeforeDocking(null, null);

        static void SetDockControlSizeBeforeDocking(
            object _,
            global::Quire.DevComponents.WpfDock.BeforeDockedRoutedEventArgs args)
        {
            if (args?.DockControl is global::Quire.DevComponents.WpfDock.DockWindowGroup element)
            {
                global::Quire.DevComponents.WpfDock.DockSite.SetDockSize(element, 260.0);
            }
            else
            {
                global::Quire.DebugTools.FailAssertion(args?.DockControl?.GetType().Name ?? "");
            }
        }
    }
    [global::System.Runtime.InteropServices.DllImport("user32.dll")]

    private static extern bool SetForegroundWindow(nint hWnd);
    private bool _isShowWarningsEnabled;
    private void HandleLaunchConverter(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        global::System.Windows.Input.Cursor cursor = Cursor;
        try
        {
            Cursor = global::System.Windows.Input.Cursors.Wait;
            if (_converterProcess == null)
            {
                _converterProcess = new global::System.Diagnostics.Process();
                _converterProcess.StartInfo.FileName = global::System.IO.Path.Combine(GetMathcadPrimeInstallDirectoryLocalPath() ?? string.Empty, "WorksheetConverter.exe");
                // Release IL formats this argument with String.Format; String.Concat differs.
                _converterProcess.StartInfo.Arguments = string.Format("/culture:{0}", global::System.Globalization.CultureInfo.CurrentUICulture.Name);
                _converterProcess.Start();
                _converterProcess.WaitForInputIdle();
            }
            else if (_converterProcess.HasExited)
            {
                _converterProcess.Start();
                _converterProcess.WaitForInputIdle();
            }
            else
            {
                SetForegroundWindow(_converterProcess.MainWindowHandle);
            }
        }
        catch (global::System.Exception)
        {
            Cursor = cursor;
            ShowMessage((global::System.Windows.Window window, string title) => MessageBoxManager.ShowError(window, TryFindResource("Application.Error.CannotStartConverterApp") as string, title));
            _converterProcess = null;
        }
        finally
        {
            Cursor = cursor;
        }
    }
    private static void CanLaunchConverter(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e)

    {

        e.CanExecute = IsWorksheetConverterInstalled;

    }
    private void HandleCloseEngineeringDocument(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        global::Quire.Controls.Core.IEngineeringDocument engineeringDocument = e.Parameter as global::Quire.Controls.Core.IEngineeringDocument;

        if (engineeringDocument == null)

        {

            engineeringDocument = ActiveDocument;

        }

        HandleCloseEngineeringDocument(engineeringDocument);

    }
    private void HandleCloseTabs(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        if (!(e.Parameter is global::Quire.CloseTabCommandEnum commandEnum))
        {
            return;
        }
        global::System.Predicate<global::Quire.Controls.Core.IEngineeringDocument> closeTabsFilter = GetFilterForCloseTabsEnum(commandEnum);
        global::System.Collections.Generic.IEnumerable<global::Quire.Controls.Core.IEngineeringDocument> enumerable = MainDockWindowGroup.WindowItems.Select((global::Quire.DevComponents.WpfDock.DockWindow window) => window.DataContext).OfType<global::Quire.Controls.Core.IEngineeringDocument>();
        if (enumerable.IsNotEmpty() && closeTabsFilter != null)
        {
            enumerable.Where((global::Quire.Controls.Core.IEngineeringDocument doc) => closeTabsFilter(doc)).ToList().Each((global::Quire.Controls.Core.IEngineeringDocument doc) =>
            {
                HandleCloseEngineeringDocument(doc);
            });
        }
    }
    private global::System.Predicate<global::Quire.Controls.Core.IEngineeringDocument> GetFilterForCloseTabsEnum(global::Quire.CloseTabCommandEnum commandEnum)
    {
        global::System.Predicate<global::Quire.Controls.Core.IEngineeringDocument> result = null;
        switch (commandEnum)
        {
            case global::Quire.CloseTabCommandEnum.CloseAll:
                result = (global::Quire.Controls.Core.IEngineeringDocument doc) => true;
                break;
            case global::Quire.CloseTabCommandEnum.CloseOther:
                result = (global::Quire.Controls.Core.IEngineeringDocument doc) => doc != ActiveDocument;
                break;
            case global::Quire.CloseTabCommandEnum.CloseToTheRight:
                result = (global::Quire.Controls.Core.IEngineeringDocument doc) => GetIndexOfTabForDocument(doc) > GetIndexOfTabForDocument(ActiveDocument);
                break;
            case global::Quire.CloseTabCommandEnum.CloseToTheLeft:
                result = (global::Quire.Controls.Core.IEngineeringDocument doc) => GetIndexOfTabForDocument(doc) < GetIndexOfTabForDocument(ActiveDocument);
                break;
            case global::Quire.CloseTabCommandEnum.CloseUnchanged:
                result = (global::Quire.Controls.Core.IEngineeringDocument doc) => !doc.IsDirty;
                break;
            default:
                global::Quire.DebugTools.FailAssertion(null, global::System.Array.Empty<object>());
                break;
        }
        return result;
    }
    private void HandleMoveTab(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        global::Quire.Direction direction;
        object parameter = e.Parameter;
        if (parameter is global::Quire.Direction)
        {
            direction = (global::Quire.Direction)parameter;
            if ((uint)direction <= 1u)
            {
                global::Quire.DevComponents.WpfDock.DockWindow tabForDocument = GetTabForDocument(ActiveDocument);
                int index = direction == global::Quire.Direction.Left ? 0 : MainDockWindowGroup.WindowsCount - 1;
                global::Quire.Controls.Core.IEngineeringDocument documentForTab = GetDocumentForTab(tabForDocument);
                if (global::Quire.DebugTools.DevAssert(tabForDocument != null && index >= 0 && documentForTab != null, null).Failed)
                {
                    return;
                }

                MainDockWindowGroup.MoveCurrentTabToIndex(index);
                global::Quire.DebugTools.DevAssert(OpenDocumentsList.Remove(documentForTab), null);
                OpenDocumentsList.Insert(index, documentForTab);
            }
            else
            {
                global::Quire.DebugTools.FailAssertion(null, global::System.Array.Empty<object>());
            }
        }
    }
    // compile-order placeholder; replaced when DevComponents.WpfDock lands
    private global::Quire.DevComponents.WpfDock.IDockWindowGroup MainDockWindowGroup => _mainDockWindowGroup;
    private void CanExecuteMoveTabCommand(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = MainDockWindowGroup.WindowsCount > 1;
    }
    internal bool HandleCloseEngineeringDocument(global::Quire.Controls.Core.IEngineeringDocument doc)

    {

        return CloseDocument(doc);

    }
    private void LaunchImportExcel(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        global::Quire.ImportExcel importExcel = new global::Quire.ImportExcel

        {

            Owner = this

        };

        bool? result = importExcel.ShowDialog();

        if (result.HasValue && result.Value)

        {

            InsertReadExcel(

                ActiveDocument,

                importExcel.FileName,

                importExcel.SelectedRange,

                e.OriginalSource as global::System.Windows.IInputElement);

        }

    }
    public global::Quire.InputOutputDesignationWindow WorksheetInputOutputWindow { get; set; }
    private static void HandleOpenInputOutputDesignationWindow(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args)

    {

        if (sender is SpiritMainWindow)

        {

            (sender as SpiritMainWindow).OpenWorksheetInputOutputWindow();

        }

    }
    private void OpenWorksheetInputOutputWindow()
    {
        if (WorksheetInputOutputWindow == null)
        {
            WorksheetInputOutputWindow = new global::Quire.InputOutputDesignationWindow();
            SetBindingForWorksheetInputOutputWindowProperties();
            AddHandlersForWorksheetInputOutputWindowEvents();
        }

        if (WorksheetInputOutputWindow.IsAutoHide)
        {
            if (!WorksheetInputOutputWindow.AutoHideOpen)
            {
                WorksheetInputOutputWindow.AutoHideOpen = true;
            }
        }
        else if (!WorksheetInputOutputWindow.IsLoaded)
        {
            appDock.FloatWindow(WorksheetInputOutputWindow);
            WorksheetInputOutputWindow.OpenWindow(HelpCommandBinding);
        }
        else if (!WorksheetInputOutputWindow.IsFocused)
        {
            WorksheetInputOutputWindow.SetFocus();
        }
    }

    private void HandleDockWindowClosedEvent(object sender, global::System.EventArgs args)
    {
        if (sender is global::Quire.DevComponents.WpfDock.DockWindow)
        {
            appDock.Detach((global::Quire.DevComponents.WpfDock.DockWindow)sender);
        }
    }

    private void AddHandlersForWorksheetInputOutputWindowEvents()
    {
        WorksheetInputOutputWindow.Closed += HandleDockWindowClosedEvent;
        appDock.AfterDocked += WorksheetInputOutputWindow.HandleAfterDockedEvent;
    }
    private void SetBindingForWorksheetInputOutputWindowProperties()

    {

        global::System.Windows.Data.BindingOperations.SetBinding(

            (global::System.Windows.DependencyObject)WorksheetInputOutputWindow,

            InputOutputDesignationWindow.EngineeringDocumentProperty,

            new global::System.Windows.Data.Binding

            {

                Source = this,

                Path = new global::System.Windows.PropertyPath(ActiveDocumentProperty)

            });

    }
    private static void InsertReadExcel(

        global::Quire.Controls.Core.IEngineeringDocument document,

        string fileName,

        string range,

        global::System.Windows.IInputElement originalSource)

    {

        string path = FileUtils.EvaluateRelativePath(

            document.DocCalculationVariables.CurrentWorkingDirectory,

            fileName,

            stripSingleLeadingDot: false);

        string[] args = new string[2] { path, range };

        global::Quire.Controls.EquationCommands.InsertFunction.Execute(

            new global::Quire.Controls.InsertFunctionCommandParameter("READEXCEL", args),

            originalSource);

    }
    private void DisplayHelp(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs args)

    {

        string stringParameter = GetStringParameter(args);

        global::System.Windows.UIElement sourceElement = args.Source as global::System.Windows.UIElement;

        global::Quire.Controls.Core.IWhiteboardItem activeItem = ActiveEngineeringDoc.Worksheet.ActiveItem;

        string url = _helpManager.ConstructTopicPath(stringParameter, activeItem, sourceElement);

        OpenUrl(url, useBrowser: true);

    }
    private void ToolTipOpened(object sender, global::System.Windows.RoutedEventArgs e)

    {

        global::System.Windows.Controls.ToolTip toolTip = e.Source as global::System.Windows.Controls.ToolTip;

        if (global::Quire.DebugTools.AssertNotNull(toolTip, null).Failed)

        {

            return;

        }

        _helpManager.ActiveToolTipUid = toolTip.Uid;

        global::Quire.Wpf.DependencyPropertyChangeManager.AddPropertyChangedHandler(

            global::System.Windows.UIElement.IsVisibleProperty,

            (global::System.Windows.DependencyObject)toolTip,

            HandleTooltipIsVisibleChanged);

    }
    private void HandleTooltipIsVisibleChanged(object obj, global::System.Windows.DependencyPropertyChangedEventArgs args)

    {

        global::System.Windows.Controls.ToolTip toolTip = obj as global::System.Windows.Controls.ToolTip;

        if (global::Quire.DebugTools.AssertNotNull(toolTip, null).Failed)

        {

            return;

        }

        if (_helpManager.ActiveToolTipUid == toolTip.Uid)

        {

            _helpManager.ActiveToolTipUid = null;

        }

        global::Quire.Wpf.DependencyPropertyChangeManager.RemovePropertyChangedHandler(

            global::System.Windows.UIElement.IsVisibleProperty,

            toolTip,

            HandleTooltipIsVisibleChanged);

    }
    private static void HandleShowPropertyGrid(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        global::Quire.DebugPropertyWindow debugPropertyWindow = new global::Quire.DebugPropertyWindow();
        debugPropertyWindow.Show();
    }
    private void HandleShowSaveAsError(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)
    {
        ShowMessage((global::System.Windows.Window window, string title) => MessageBoxManager.ShowError(window, string.Format((string)TryFindResource(global::Quire.IO.NavigateUrlErrorWarningKeys.DontOpenWhileSaveAs), default(global::System.ReadOnlySpan<object>)), title));
    }
    private bool CloseDocument(global::Quire.Controls.Core.IEngineeringDocument doc, bool forceClose = false)
    {
        if (forceClose || AskToSaveDocument(doc))
        {
            string filePath = doc.FilePath;
            string documentName = doc.DocumentName;
            Addons.CallAddonsWhenDocumentClosing(filePath);
            global::Quire.DevComponents.WpfDock.DockWindow tabForDocument = GetTabForDocument(doc);
            if (OpenDocumentsList.Count > 1)
            {
                if (tabForDocument == MainDockWindowGroup.SelectedWindow)
                {
                    MainDockWindowGroup.SelectDifferentTab();
                }
            }
            else
            {
                NewDocument();
            }
            if (UseDocumentTabs)
            {
                RemoveTabAndDocument(tabForDocument);
            }
            DocumentClosed(filePath, documentName);
            return true;
        }
        return false;
    }
    private void RemoveTabAndDocument(global::Quire.DevComponents.WpfDock.DockWindow dockWindow)
    {
        if (dockWindow.Content is global::Quire.Controls.ScrollViewerGrid scrollViewerGrid)
        {
            scrollViewerGrid.StopUpdates();
        }
        else
        {
            global::Quire.DebugTools.FailAssertion("ScrollViewerGrid is null.");
        }

        global::Quire.Controls.Core.IEngineeringDocument documentForTab = GetDocumentForTab(dockWindow);
        documentForTab.Dispose();
        MainDockWindowGroup.RemoveDockWindow(dockWindow);
        global::Quire.DebugTools.DevAssert(OpenDocumentsList.Remove(documentForTab), null);
    }
    // compile-order placeholder; replaced when DevComponents.WpfDock lands
    [global::Quire.Mirror.MirrorStub]
    private void HandleNewDocument(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        global::Quire.Controls.Core.DocumentReadonlyOptions readonlyOptions =

            e.Parameter as global::Quire.Controls.Core.DocumentReadonlyOptions;

        NewDocument(readonlyOptions);

    }
    private bool SaveDocumentWithFilenameAndExtension(

        global::Quire.Controls.Core.IEngineeringDocument document,

        string fileName,

        string extension,

        global::Quire.Controls.Core.IDocumentSaveOptions options)

    {

        if (!options.IsHandlingException)

        {

            Addons.CallAddonsWhenDocumentSaving(document.FilePath);

        }

        else

        {

            global::Quire.DebugTools.DevAssert(fileName.IsNotEmpty(), null);

        }



        if (string.IsNullOrEmpty(fileName))

        {

            fileName = AskForSaveDefaultFileName(document, extension);

        }



        extension = global::System.IO.Path.GetExtension(fileName) ?? extension ?? ".mcdx";

        document.IsDocumentATemplate = extension.Equals(

            ".mctx",

            global::System.StringComparison.OrdinalIgnoreCase);

        return TrySaveFile(document, fileName, options);

    }
    private void HandleSaveDocumentWithExtension(string extension)

    {

        global::Quire.Controls.Core.IEngineeringDocument activeDocument = ActiveDocument;

        if (activeDocument.IsPrinting && !AskCancelPrintInProgressDialog())

        {

            return;

        }



        SaveDocumentWithFilenameAndExtension(

            activeDocument,

            null,

            extension,

            global::Quire.Controls.RegularSaveOptions.Empty);

    }
    private void HandleSaveDocumentAs(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        SaveDocumentWithFilename(ActiveDocument, e.Parameter as string);

    }
    internal bool SaveDocumentWithFilename(

        global::Quire.Controls.Core.IEngineeringDocument document,

        string fileName)

    {

        return SaveDocumentWithFilenameAndExtension(

            document,

            fileName,

            null,

            global::Quire.Controls.RegularSaveOptions.Empty);

    }
    internal bool SaveDocumentAsNonPrimeFormat_ForApiOnly(

        global::Quire.Controls.Core.IEngineeringDocument document,

        string fileName)

    {

        return SaveDocumentWithFilenameAndExtension(

            document,

            fileName,

            null,

            global::Quire.Controls.RegularSaveOptions.NonPrimeFormatForApi);

    }
    private void HandleSaveDocumentCopy(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        SaveDocumentWithFilenameAndExtension(

            ActiveDocument,

            e.Parameter as string,

            null,

            global::Quire.Controls.DetachedCopyOptions.Empty);

    }
    private int ShouldPromptForFileNameOnSave(global::Quire.Controls.Core.IEngineeringDocument doc)
    {
        int result = doc.IsNew ? 1 : 0;
        if (result == 0 && !doc.IsNetworkDriveDisconnected && !doc.CanBeSavedWithOriginalName)
        {
            result = 1;
            if (ShowMessage((global::System.Windows.Window window, string title) => MessageBoxManager.ShowQuestion(window, (string)TryFindResource("Application.FileIsReadOnly"), title, global::System.Windows.MessageBoxButton.OKCancel)) != global::System.Windows.MessageBoxResult.OK)
            {
                result = -1;
            }
        }
        return result;
    }
    public bool SaveDocumentAsPdf_ForApiOnly(

        global::Quire.Controls.Core.IEngineeringDocument document,

        string pdfFileName)

    {

        return document.SaveAsPdf_ForApiOnly(pdfFileName);

    }
    internal bool SaveAndPushEngNote(

        global::Quire.Controls.Core.IEngineeringDocument engineeringDocument)

    {

        return SaveDocument(

            engineeringDocument,

            global::Quire.Controls.RegularSaveOptions.WithStatesGeneration);

    }
    private bool SaveDocument(

        global::Quire.Controls.Core.IEngineeringDocument document,

        global::Quire.Controls.RegularSaveOptions options)

    {

        bool result = false;

        string fileName = document.FilePath;

        if (global::Quire.DebugTools.DevAssert(!options.IsHandlingException, null).Passed)

        {

            Addons.CallAddonsWhenDocumentSaving(fileName);

        }



        int promptForFileName = ShouldPromptForFileNameOnSave(document);

        if (promptForFileName != -1)

        {

            if (promptForFileName == 1 && !document.IsNetworkDriveDisconnected)

            {

                fileName = AskForSaveDefaultFileName(document, null);

            }



            if (!string.IsNullOrEmpty(fileName))

            {

                result = TrySaveFile(document, fileName, options);

            }

        }



        return result;

    }
    private void HandleSaveDocumentWithInputsOutputsStates(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs eventArgs)

    {

        SaveDocument(ActiveDocument, global::Quire.Controls.RegularSaveOptions.WithStatesGeneration);

    }
    private void HandleSaveDocumentWithoutInputsOutputsStates(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs eventArgs)

    {

        SaveDocumentWithoutInputsOutputsStates(ActiveDocument);

    }
    internal bool SaveDocumentWithoutInputsOutputsStates(

        global::Quire.Controls.Core.IEngineeringDocument document)

    {

        return SaveDocument(document, global::Quire.Controls.RegularSaveOptions.Empty);

    }
    private string AskForSaveDefaultFileName(

        global::Quire.Controls.Core.IEngineeringDocument document,

        string defaultFileExtensionForDialog)

    {

        if (defaultFileExtensionForDialog == null)

        {

            defaultFileExtensionForDialog = ".mcdx";

            if (!string.IsNullOrEmpty(document.FileName))

            {

                string extension = global::System.IO.Path.GetExtension(document.FileName);

                if (!string.IsNullOrEmpty(extension) && extension.Equals(

                        ".mctx",

                        global::System.StringComparison.OrdinalIgnoreCase))

                {

                    defaultFileExtensionForDialog = ".mctx";

                }

            }

        }



        return AskForSaveFileName(

            document,

            GetFileSaveOpenFilters(null, save: true),

            defaultFileExtensionForDialog);

    }
    internal global::System.Collections.Generic.IList<global::Quire.Controls.Core.FileDialogFilterPair>

        GetFileSaveOpenFilters(string extension, bool save)

    {

        return GetFileSaveOpenFilters(

            extension,

            TryFindResource,

            global::Quire.Services.FunctionalityService.Instance,

            global::Quire.Properties.Settings.Default.DocOptionsEnabled,

            save);

    }
    internal static global::System.Collections.Generic.IList<global::Quire.Controls.Core.FileDialogFilterPair>

        GetFileSaveOpenFilters(

            string extension,

            global::System.Func<object, object> tryFindResource,

            global::Quire.Services.IFunctionalityService functionalityService,

            bool docOptionsEnabled,

            bool save)

    {

        global::System.Collections.Generic.List<global::Quire.Controls.Core.FileDialogFilterPair> filters =

            new global::System.Collections.Generic.List<global::Quire.Controls.Core.FileDialogFilterPair>();

        if (extension == ".mcdx" || extension == null)

        {

            filters.Add(new global::Quire.Controls.Core.FileDialogFilterPair

            {

                FilterString = string.Format(

                    "{0} (*{1})|*{1}",

                    tryFindResource(save

                        ? "Application.MathcadPrimeWorksheetSaveFilter"

                        : "Application.MathcadPrimeWorksheetsOpenFilter"),

                    ".mcdx"),

                Extension = ".mcdx"

            });

        }



        if (save)

        {

            if (extension == ".mctx" ||

                (extension == null && functionalityService.IsFunctionalityEnabled(

                    global::Quire.FunctionalitiesLimitation.EnumFunctionalityKey.SaveEngineeringDocumentAsMCTXCommand)))

            {

                filters.Add(new global::Quire.Controls.Core.FileDialogFilterPair

                {

                    FilterString = string.Format(

                        "{0} (*{1})|*{1}",

                        tryFindResource("Application.MathcadPrimeTemplateSaveFilter"),

                        ".mctx"),

                    Extension = ".mctx"

                });

            }



            if (extension == ".rtf" ||

                (extension == null && functionalityService.IsFunctionalityEnabled(

                    global::Quire.FunctionalitiesLimitation.EnumFunctionalityKey.SaveEngineeringDocumentAsRtfCommand)))

            {

                filters.Add(new global::Quire.Controls.Core.FileDialogFilterPair

                {

                    FilterString = string.Format(

                        "{0} (*{1})|*{1}",

                        tryFindResource("Application.RtfDocumentSaveFilter"),

                        ".rtf"),

                    Extension = ".rtf"

                });

            }



            if (extension == ".pdf" ||

                (extension == null && functionalityService.IsFunctionalityEnabled(

                    global::Quire.FunctionalitiesLimitation.EnumFunctionalityKey.SaveEngineeringDocumentAsPdfCommand)))

            {

                filters.Add(new global::Quire.Controls.Core.FileDialogFilterPair

                {

                    FilterString = string.Format(

                        "{0} (*{1})|*{1}",

                        tryFindResource("Application.PdfDocumentSaveFilter"),

                        ".pdf"),

                    Extension = ".pdf"

                });

            }



            if (extension == ".xps" || extension == null)

            {

                filters.Add(new global::Quire.Controls.Core.FileDialogFilterPair

                {

                    FilterString = string.Format(

                        "{0} (*{1})|*{1}",

                        tryFindResource("Application.XPSDocumentSaveFilter"),

                        ".xps"),

                    Extension = ".xps"

                });

            }



            if (extension == ".dita" || ((extension == null) & docOptionsEnabled))

            {

                filters.Add(new global::Quire.Controls.Core.FileDialogFilterPair

                {

                    FilterString = string.Format("{0} (*{1})|*{1}", "Dita files", ".dita"),

                    Extension = ".dita"

                });

            }

        }

        else if (extension == ".mctx" ||

                 (extension == null && functionalityService.IsFunctionalityEnabled(

                     global::Quire.FunctionalitiesLimitation.EnumFunctionalityKey.OpenTemplateDocumentCommand)))

        {

            filters.Add(new global::Quire.Controls.Core.FileDialogFilterPair

            {

                FilterString = string.Format(

                    "{0} (*{1})|*{1}",

                    tryFindResource("Application.MathcadPrimeTemplatesOpenFilter"),

                    ".mctx"),

                Extension = ".mctx"

            });

            if (extension == null)

            {

                filters.Add(new global::Quire.Controls.Core.FileDialogFilterPair

                {

                    FilterString = string.Format(

                        "{0} (*{1};*{2})|*{1};*{2}",

                        tryFindResource("Application.AllMathcadPrimeFilesOpenFilter"),

                        ".mcdx",

                        ".mctx"),

                    Extension = ".*"

                });

            }

        }



        return filters;

    }
    private int GetFilterIdxForExtensionOrDefault(

        global::System.Collections.Generic.IList<global::Quire.Controls.Core.FileDialogFilterPair> filterArray,

        string fileExtension)

    {

        int index = -1;

        int defaultIndex = -1;

        for (int i = 0; i < filterArray.Count; i++)

        {

            if (filterArray[i].Extension == fileExtension)

            {

                index = i;

                break;

            }

            if (filterArray[i].Extension == ".mcdx")

            {

                defaultIndex = i;

            }

        }

        if (index >= 0)

        {

            return index + 1;

        }

        return defaultIndex + 1;

    }
    private string AskForSaveFileName(

        global::Quire.Controls.Core.IEngineeringDocument doc,

        global::System.Collections.Generic.IList<global::Quire.Controls.Core.FileDialogFilterPair> filterList,

        string defaultFileExtension)

    {

        if (MessageBoxManager.IsDisabled)

        {

            return null;

        }



        global::System.Windows.Forms.SaveFileDialog sfd = new global::System.Windows.Forms.SaveFileDialog();

        if (defaultFileExtension.Equals(".mctx", global::System.StringComparison.OrdinalIgnoreCase))

        {

            string myTemplatesLocation = GetMyTemplatesLocation();

            if (!global::System.IO.Directory.Exists(myTemplatesLocation))

            {

                if (!IsDirectoryOneOfDefaultTemplateLocations(myTemplatesLocation))

                {

                    SetAndDisplayWarning(TryFindResource("Application.DirectoryDoesNotExist") as string, myTemplatesLocation);

                    return null;

                }



                if (global::Quire.Services.AppServiceRegistry.GetService<global::Quire.IO.IFileOperationsProvider>().CreateDirectory(myTemplatesLocation) != null)

                {

                    SetAndDisplayWarning(TryFindResource("Application.UnableCreateDirectory") as string, myTemplatesLocation);

                    return null;

                }

            }



            sfd.InitialDirectory = myTemplatesLocation;

        }

        else if (global::System.IO.Directory.Exists(doc.CWD))

        {

            sfd.InitialDirectory = doc.CWD;

        }

        else if (global::System.IO.Directory.Exists(global::Quire.Properties.Settings.Default.CWD))

        {

            sfd.InitialDirectory = global::Quire.Properties.Settings.Default.CWD;

        }



        Addons.CallAddonsOnSaveDialogOpening(ref sfd);

        if (filterList == null)

        {

            return null;

        }



        sfd.Filter = filterList.ToFilterString();

        sfd.FilterIndex = GetFilterIdxForExtensionOrDefault(filterList, defaultFileExtension);

        sfd.FileName = FilePathToNameConverter.Convert(doc.DisplayFilePath, doc.DocumentName);

        try

        {

            if (DialogManager.ShowDialog(sfd) == global::System.Windows.Forms.DialogResult.OK)

            {

                return ReviseFileExtension(sfd.FileName, filterList[sfd.FilterIndex - 1].Extension);

            }

        }

        catch (global::System.IO.PathTooLongException ex)

        {

            global::System.Windows.MessageBox.Show(

                this,

                ex.Message,

                ex.Source,

                global::System.Windows.MessageBoxButton.OK,

                global::System.Windows.MessageBoxImage.Exclamation,

                global::System.Windows.MessageBoxResult.OK,

                global::System.Windows.MessageBoxOptions.None);

        }



        return null;

    }
    public static string ReviseFileExtension(string fileName, string extension)

    {

        string currentExtension = System.IO.Path.GetExtension(fileName);

        if (!string.IsNullOrEmpty(currentExtension) && currentExtension.ToLower() == extension)

        {

            return fileName;

        }



        return System.IO.Path.ChangeExtension(fileName, currentExtension + extension);

    }
    private static global::System.Collections.Generic.IList<T> ExtractCaseInsensitiveDuplicates<T>(global::System.Collections.Generic.IEnumerable<T> allItems, out global::System.Collections.Generic.IList<string> duplicates) where T : global::Quire.Controls.Core.IORegions.IItemAlias
    {
        global::Quire.Controls.IO.IOManager.ItemAliasComparer comparer = new global::Quire.Controls.IO.IOManager.ItemAliasComparer(caseInsensitiveAliasComparisonEnabled: true);
        global::System.Collections.Generic.IEnumerable<global::System.Linq.IGrouping<global::Quire.Controls.Core.IORegions.IItemAlias, T>> enumerable = allItems.GroupBy((T item) => item, comparer);
        duplicates = new global::System.Collections.Generic.List<string>();
        global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>();
        foreach (global::System.Linq.IGrouping<global::Quire.Controls.Core.IORegions.IItemAlias, T> item in enumerable)
        {
            if (item.Count() > 1)
            {
                duplicates.Add(item.Key.Alias.ToUpperInvariant());
            }
            else
            {
                list.Add(item.First());
            }
        }
        return list;
    }
    private int _nextUntitledIndex;
    private global::Quire.Controls.Core.IORegions.IInputOutputItemsStates GenerateInputOutputStatesOnSave(global::Quire.Controls.Core.IEngineeringDocument doc, string dlgTitle, out bool cancelSave, out SaveAndSyncFinalMessage needsFinalMessage)
    {
        global::Quire.Controls.Core.Dialogs.SaveAndSyncDialogResult saveAndSyncDialogResult = global::Quire.Controls.Core.Dialogs.SaveAndSyncDialogResult.SaveAndSync;
        needsFinalMessage = (doc.InputOutputRegionManager.Inputs.Any() || doc.InputOutputRegionManager.Outputs.Any()) ? SaveAndSyncFinalMessage.InfoMessage : SaveAndSyncFinalMessage.NoMessage;
        global::Quire.Controls.Core.IORegions.IInputOutputItemsStates inputOutputItemsStates;
        if (doc.IsAutoCalcOn)
        {
            string waitForCalculationFinishedPrompt = (string)TryFindResource("Application.WaitForCalculationFinished");
            string progressFormat = (string)TryFindResource("Application.CalculationProgress");
            Func<INotifyProgress, bool> waitForCalculationStopped = (INotifyProgress notifier) =>
            {
                notifier.StartProgressTracking();
                bool isIdle;
                try
                {
                    doc.FireWaitForCalculationIdle(1, global::Quire.Calculation.Core.CalcResultsProcessingPriorities.ShadowResultsProcessingPriority_Send);
                    if (notifier.IsTrackingInProgress)
                    {
                        isIdle = false;
                        DebugTools.FailAssertion("Tracking hasn't finished!");
                    }
                    else
                    {
                        isIdle = true;
                    }
                }
                catch (Exception ex)
                {
                    isIdle = false;
                    DebugTools.DevAssert(ex is TimeoutException, ex.Message);
                }

                if (!isIdle)
                {
                    saveAndSyncDialogResult = MessageDialogWithProgressBar.Show(this, waitForCalculationFinishedPrompt, dlgTitle, new ProgressBarData(progressFormat, notifier));
                    isIdle = saveAndSyncDialogResult == global::Quire.Controls.Core.Dialogs.SaveAndSyncDialogResult.SaveAndSync;
                }

                return isIdle;
            };
            inputOutputItemsStates = doc.InputOutputRegionManager.CollectScalarInputsOutputsStates(global::Quire.Controls.Core.IORegions.GetInputValueTypes.OverriddenValues, global::Quire.Controls.Core.IORegions.GetOutputValueTypes.OverriddenValues, waitForCalculationStopped);
            DebugTools.DevAssert(inputOutputItemsStates != null == (saveAndSyncDialogResult == global::Quire.Controls.Core.Dialogs.SaveAndSyncDialogResult.SaveAndSync), null);
            if (inputOutputItemsStates != null)
            {
                global::Quire.Controls.Core.IORegions.IInputOutputItemsStates arg = inputOutputItemsStates;
                global::Quire.Controls.IO.InputOutputItemsConflicts conflicts = new global::Quire.Controls.IO.InputOutputItemsConflicts();
                if (doc.ReadonlyOptions.CaseInsensitiveAliasComparisonEnabled)
                {
                    arg = new global::Quire.Controls.IO.IOManager.InputOutputItemsStates(ExtractCaseInsensitiveDuplicates(inputOutputItemsStates.InputItems, out var duplicates), ExtractCaseInsensitiveDuplicates(inputOutputItemsStates.OutputItems, out var duplicates2));
                    if (duplicates.Any() || duplicates2.Any())
                    {
                        string inputMessage = (string)TryFindResource("Application.InputAliasDuplicated");
                        string outputMessage = (string)TryFindResource("Application.OutputAliasDuplicated");
                        duplicates.Each((string duplicate) =>
                        {
                            conflicts.AddItemError(duplicate, inputMessage);
                        });
                        duplicates2.Each((string duplicate) =>
                        {
                            conflicts.AddItemError(duplicate, outputMessage);
                        });
                    }
                }

                if (conflicts.ItemErrors.IsNullOrEmpty())
                {
                    DocumentInputsOutputsStatesGeneratingBeforeSave(doc, arg, conflicts);
                }

                bool hasErrors = conflicts.GeneralErrors.Any() || conflicts.ItemErrors.Any();
                bool hasWarnings = conflicts.GeneralWarnings.Any() || conflicts.ItemWarnings.Any();
                if (hasErrors | hasWarnings)
                {
                    List<ErrorWarningTabData> dialogData = new List<ErrorWarningTabData>();
                    if (hasErrors)
                    {
                        dialogData.Add(new ErrorWarningTabData(isError: true, conflicts.GeneralErrors, conflicts.ItemErrors));
                    }

                    if (hasWarnings)
                    {
                        dialogData.Add(new ErrorWarningTabData(isError: false, conflicts.GeneralWarnings, conflicts.ItemWarnings));
                    }

                    saveAndSyncDialogResult = ShowMessage((System.Windows.Window window, string title) => SaveAndSyncErrorWarningDialog.Show(this, dlgTitle, dialogData));
                    needsFinalMessage = SaveAndSyncFinalMessage.NoMessage;
                    if (saveAndSyncDialogResult != global::Quire.Controls.Core.Dialogs.SaveAndSyncDialogResult.SaveAndSync)
                    {
                        inputOutputItemsStates = null;
                    }
                    else
                    {
                        DebugTools.DevAssert(!hasErrors, null);
                    }
                }
            }
        }
        else
        {
            string valuesCouldNotBeSent = (string)TryFindResource("Application.ValuesCouldNotBeSync");
            saveAndSyncDialogResult = ShowMessage((System.Windows.Window window, string title) => MessageDialogWithProgressBar.Show(this, valuesCouldNotBeSent, dlgTitle, null));
            inputOutputItemsStates = null;
            DebugTools.DevAssert(saveAndSyncDialogResult != global::Quire.Controls.Core.Dialogs.SaveAndSyncDialogResult.SaveAndSync, null);
            needsFinalMessage = SaveAndSyncFinalMessage.NoMessage;
        }

        cancelSave = saveAndSyncDialogResult == global::Quire.Controls.Core.Dialogs.SaveAndSyncDialogResult.Cancel;
        return inputOutputItemsStates;
    }
    private bool _useDocumentTabs = true;
    private bool TrySaveFile(global::Quire.Controls.Core.IEngineeringDocument doc, string fileName, global::Quire.Controls.Core.IDocumentSaveOptions options) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    private static void OnCWDChanged(string directory)

    {

        if (Addons?.CallAddonsToCheckIfCwdShouldBeUpdated(directory) ?? true)

        {

            global::Quire.Properties.Settings.Default.CWD = directory;

            global::Quire.Properties.Settings.Default.Save();

        }

    }
    private static void OnZoomChanged(double zoom)

    {

        global::Quire.Properties.Settings.Default.Zoom = zoom;

        global::Quire.Properties.Settings.Default.Save();

    }
    private void OnDocumentModified(IEngineeringDocument engineeringDocument)

    {

        if (Addons != null && engineeringDocument.IsDirty && !string.IsNullOrEmpty(engineeringDocument.FileName))

        {

            Addons.CallAddonsOnDocumentModified(engineeringDocument.FilePath);

        }



        DocumentModified(engineeringDocument);

    }
    private static bool? IsReadonly(string fileName)

    {

        try

        {

            return (global::System.IO.File.GetAttributes(fileName) & global::System.IO.FileAttributes.ReadOnly) != 0;

        }

        catch

        {

            return null;

        }

    }
    private void HandleOpenDocument(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs args)

    {

        string fileName;

        string tag = string.Empty;

        global::Quire.Controls.Core.DocumentReadonlyOptions readonlyOptions = null;

        if (args.Parameter is global::Quire.OpenEngineeringDocumentParameter documentParameter)

        {

            fileName = documentParameter.FilePath;

            readonlyOptions = documentParameter.ReadonlyOptions;

        }

        else

        {

            fileName = args.Parameter as string;

        }



        if (UrlUtils.HasTag(fileName, out string pathWithoutTag, out string tagName))

        {

            tag = tagName;

            fileName = pathWithoutTag;

        }



        if (!UseDocumentTabs && !AskToSaveDocument(ActiveDocument))

        {

            return;

        }



        if (string.IsNullOrEmpty(fileName))

        {

            fileName = LaunchOpenFileDialogAndGetFileName(((global::System.Windows.Input.RoutedCommand)args.Command).Name);

            Addons.CallAddonsOnOpenDialogClosing();

        }



        fileName = Addons.CallAddonsToGetResolvedFileNameForOpen(fileName);

        if (!string.IsNullOrEmpty(fileName))

        {

            if (!global::System.IO.File.Exists(fileName))

            {

                OpenFileExceptionHandler(fileName, new global::System.IO.FileNotFoundException(string.Empty, fileName));

            }

            else

            {

                OpenFile(fileName, readonlyOptions, tag);

            }

        }

    }
    private void HandleNewDocumentFromExisting(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs args)

    {

        string templateFileName = GetTemplateFileName(args, isNewFromTemplate: true);

        if (string.IsNullOrEmpty(templateFileName))

        {

            return;

        }



        global::Quire.Controls.Core.IEngineeringDocument document;

        if (!global::System.IO.File.Exists(templateFileName))

        {

            OpenFileExceptionHandler(

                templateFileName,

                new global::System.IO.FileNotFoundException(string.Empty, templateFileName));

        }

        else if (HandleClonningAndOpenningWorksheetInNewDocument(templateFileName, null, out document) &&

                 document.ReadonlyOptions.FileLocationHistoryEnabled)

        {

            MruFileManager.AddMRUFileItemIfNeeded(templateFileName);

        }

    }
    private bool HandleClonningAndOpenningWorksheetInNewDocument(

        string fileName,

        global::Quire.Controls.Core.DocumentReadonlyOptions readonlyOptions,

        out global::Quire.Controls.Core.IEngineeringDocument document)

    {

        bool result = true;

        document = NewDocument(incrementCounter: true, readonlyOptions, isTemplate: false);

        global::System.Exception exception = CloneWorksheetAndOpenInDocument(document, fileName);

        if (exception != null)

        {

            CloseDocument(document);

            result = false;

            OpenFileExceptionHandler(fileName, exception);

        }



        return result;

    }
    private string GetTemplateFileName(

        global::System.Windows.Input.ExecutedRoutedEventArgs args,

        bool isNewFromTemplate = false)

    {

        string parameter = args.Parameter as string;

        string fileName = string.Empty;

        if (!string.IsNullOrEmpty(parameter))

        {

            fileName = TemplatesFolderLocations.ContainsKey(parameter)

                ? LaunchOpenFileDialogAndGetFileNameForTemplates(

                    TemplatesFolderLocations[parameter],

                    isNewFromTemplate)

                : parameter;

        }



        return fileName;

    }
    private void HandleOpenTemplateDocument(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs args)

    {

        if (!UseDocumentTabs && !AskToSaveDocument(ActiveDocument))

        {

            return;

        }



        string templateFileName = GetTemplateFileName(args);

        if (string.IsNullOrEmpty(templateFileName))

        {

            return;

        }



        if (!string.IsNullOrEmpty(templateFileName))

        {

            if (!global::System.IO.File.Exists(templateFileName))

            {

                OpenFileExceptionHandler(

                    templateFileName,

                    new global::System.IO.FileNotFoundException(string.Empty, templateFileName));

            }

            else

            {

                OpenFile(templateFileName, null);

            }

        }

    }
    private bool IsDirectoryOneOfDefaultTemplateLocations(string location)

    {

        if (!string.Equals(location, DefaultMyTemplatesLocation, global::System.StringComparison.OrdinalIgnoreCase))

        {

            return string.Equals(location, DefaultSharedTemplatesLocation, global::System.StringComparison.OrdinalIgnoreCase);

        }

        return true;

    }
    public string LaunchOpenFileDialogAndGetFileNameForTemplates(

        string templatesFolderLocation,

        bool overrideDialogTitle,

        string title = null)

    {

        string result = string.Empty;

        string dialogTitle = title ?? (overrideDialogTitle

            ? TryFindResource("Application.FileOpenDialogForTemplatesTitle") as string

            : TryFindResource("Application.FileOpenDialogForOpenTemplatesTitle") as string);

        string filterString = GetFileSaveOpenFilters(".mctx", save: false)[0].FilterString;

        if (!global::System.IO.Directory.Exists(templatesFolderLocation))

        {

            if (!IsDirectoryOneOfDefaultTemplateLocations(templatesFolderLocation))

            {

                SetAndDisplayWarning(

                    TryFindResource("Application.DirectoryDoesNotExist") as string,

                    templatesFolderLocation);

                return null;

            }



            if (global::Quire.Services.AppServiceRegistry

                    .GetService<global::Quire.IO.IFileOperationsProvider>()

                    .CreateDirectory(templatesFolderLocation) != null)

            {

                SetAndDisplayWarning(

                    TryFindResource("Application.UnableCreateDirectory") as string,

                    templatesFolderLocation);

                return null;

            }

        }



        if (global::Quire.SystemInfo.OsBeforeXp())

        {

            var openFileDialog = new global::Microsoft.Win32.OpenFileDialog

            {

                Filter = filterString,

                Title = dialogTitle,

                InitialDirectory = templatesFolderLocation

            };

            if (DialogManager.ShowDialog(openFileDialog) == true)

            {

                result = openFileDialog.FileName;

            }

        }

        else

        {

            var openFileDialog = new global::System.Windows.Forms.OpenFileDialog

            {

                Filter = filterString,

                Title = dialogTitle,

                InitialDirectory = templatesFolderLocation,

                RestoreDirectory = true

            };

            if (DialogManager.ShowDialog(openFileDialog) ==

                global::System.Windows.Forms.DialogResult.OK)

            {

                result = openFileDialog.FileName;

            }

        }



        return result;

    }
    private void SetAndDisplayWarning(string warningMessage, string problematicEntity)

    {

        string displayedMessage = string.Format("{0}{1}{2}", warningMessage, Environment.NewLine, problematicEntity);

        DisplayWarning(displayedMessage);

    }
    private global::System.Exception CloneWorksheetAndOpenInDocument(

        global::Quire.Controls.Core.IEngineeringDocument document,

        string fileName)

    {

        global::Quire.Controls.Core.FileLoadResult fileLoadResult;

        try

        {

            global::System.Windows.Input.Mouse.OverrideCursor = global::System.Windows.Input.Cursors.Wait;

            document.IsCalculationsEnabled = false;

            document.IsAutoCalcOn = false;

            fileLoadResult = document.NewFromDocument(fileName);

            document.IsCalculationsEnabled = true;

            document.IsAutoCalcOn = document.DocCalculationOptions.IsAutoCalcOn;

            if (fileLoadResult.ErrorsOccurredWhenLoadingRegions)

            {

                string logFile = ExLogger.LogExceptions(fileLoadResult.DeserializationExceptions);

                DisplayCriticalWarningWithLogFile(

                    (string)TryFindResource("Application.SomeRegionsCorrupted"),

                    logFile);

            }

        }

        finally

        {

            global::System.Windows.Input.Mouse.OverrideCursor = null;

        }



        return fileLoadResult.LoadException;

    }
    private string LaunchOpenFileDialogAndGetFileName(string commandName)

    {

        if (commandName.Equals("OpenFromWC"))

        {

            return Addons.CallAddonsToOpenFromWindchill();

        }



        string fileName = string.Empty;

        string filter = GetFileSaveOpenFilters(null, save: false).ToFilterString();

        global::System.Windows.Forms.OpenFileDialog dialog = new global::System.Windows.Forms.OpenFileDialog();

        Addons.CallAddonsOnOpenDialogOpening(ref dialog);

        dialog.Filter = filter;

        if (DialogManager.ShowDialog(dialog) == global::System.Windows.Forms.DialogResult.OK)

        {

            fileName = dialog.FileName;

        }



        return fileName;

    }
    protected override void OnDrop(global::System.Windows.DragEventArgs e)

    {

        if (e.Data.GetDataPresent(global::System.Windows.DataFormats.FileDrop))

        {

            if (e.Data.GetData(global::System.Windows.DataFormats.FileDrop) is string[] files && files.Length == 1)

            {

                AppCommands.OpenEngineeringDocument.Execute(files[0], ActiveDocument as global::System.Windows.IInputElement);

            }

        }

        else

        {

            base.OnDrop(e);

        }

    }
    private void OpenFile(

        string fileName,

        global::Quire.Controls.Core.DocumentReadonlyOptions readonlyOptions,

        string tag = "")

    {

        string extension = global::System.IO.Path.GetExtension(fileName);

        if (UseDocumentTabs)

        {

            foreach (global::Quire.Controls.Core.IEngineeringDocument openDocument in OpenDocumentsList)

            {

                if (openDocument.FilePath != null &&

                    global::System.IO.Path.GetFullPath(openDocument.FilePath).Equals(

                        global::System.IO.Path.GetFullPath(fileName),

                        global::System.StringComparison.InvariantCultureIgnoreCase))

                {

                    ActiveDocument = openDocument;

                    ScrollToTagInDoc(openDocument, tag);

                    return;

                }

            }

        }



        global::Quire.Controls.Core.IEngineeringDocument document =

            NewDocument(

                incrementCounter: false,

                readonlyOptions,

                string.Equals(extension, ".mctx", global::System.StringComparison.OrdinalIgnoreCase));

        TryOpenFileInDocument(document, fileName, tag);

    }
    private void ScrollToTagInDoc(global::Quire.Controls.Core.IEngineeringDocument document, string tag)

    {

        if (tag.IsNotEmpty())

        {

            (document.Worksheet as global::Quire.Controls.Worksheet.WorksheetControl)?.BringFirstTagItemIntoView(tag);

        }

    }
    private bool TryOpenFileInDocument(

        global::Quire.Controls.Core.IEngineeringDocument document,

        string fileName,

        string tag = "")

    {

        global::System.Exception exception = OpenFileInDocument(document, fileName, tag);

        if (exception != null)

        {

            CloseDocument(document);

            OpenFileExceptionHandler(fileName, exception);

            return false;

        }



        return true;

    }
    private void HandleOpenFileFailure(string fileName, global::System.Exception result)

    {

        bool logException = false;

        string displayedMessage;

        if (result is global::System.IO.FileNotFoundException)

        {

            displayedMessage = (string)TryFindResource("Application.FileDoesNotExist") + "\n" + fileName;

        }

        else if (result is global::System.FormatException)

        {

            logException = true;

            displayedMessage = (string)TryFindResource("Application.FileTypeNotSupported");

        }

        else if (result is global::Quire.Core.Serialization.IncompatibleFormatWorksheetException)

        {

            displayedMessage =

                (TryFindResource("Application.FileNotCompatibleKey") as string) ?? result.Message;

        }

        else if (result is global::Quire.Controls.PreviousVersionWorksheetException)

        {

            displayedMessage = (string)TryFindResource("Application.OpenPreviousVersionWorksheet");

        }

        else

        {

            logException = true;

            displayedMessage = (string)TryFindResource("Application.FileTypeNotSupported");

        }



        if (logException)

        {

            result.Data.Add("File being opened", fileName);

            string logFile = ExLogger.LogException(result);

            DisplayCriticalWarningWithLogFile(displayedMessage, logFile);

        }

        else

        {

            DisplayWarning(displayedMessage);

        }

    }
    private void HandleSaveFileFailure(

        global::Quire.Controls.Core.IEngineeringDocument document,

        string fileName,

        global::System.Exception result,

        global::Quire.Controls.Core.IDocumentSaveOptions options)

    {

        if (MessageBoxManager.IsDisabled)

        {

            return;

        }



        if (HandleMissingWriteRightsOnSaveException(document, result, fileName, options))

        {

            return;

        }



        if (result is global::Quire.IO.PrintToFileException printToFileException)

        {

            string message;

            if (printToFileException.ErrorCode == global::Quire.IO.PrintFileErrorCode.TakeInnerExceptionByOS)

            {

                message = printToFileException.InnerException?.Message;

            }

            else

            {

                message = TryFindResource(printToFileException.ErrorCode) as string;

                if (message.IsNotEmpty())

                {

                    string formattedMessage = null;

                    try

                    {

                        formattedMessage = string.Format(message, printToFileException.MessageArgs);

                    }

                    catch

                    {

                        global::Quire.DebugTools.FailAssertion(null, global::System.Array.Empty<object>());

                    }



                    message = formattedMessage ?? message;

                }

            }



            DisplayWarning(

                global::Quire.DebugTools.DevAssert(message.IsNotEmpty(), null).Passed

                    ? message

                    : (result.Message ?? string.Empty));

        }

        else if (result is global::Quire.IO.FileFormatBlockedByFreemiumException)

        {

            if (!MessageBoxManager.IsDisabled)

            {

                global::Quire.DebugTools.FailAssertionDoNotThrow(null, global::System.Array.Empty<object>());

            }

        }

        else if (result is global::System.ApplicationException)

        {

            DisplayWarning(result.Message);

        }

        else

        {

            result.Data.Add("File being saved", fileName);

            string logFile = ExLogger.LogException(result);

            DisplayCriticalWarningWithLogFile(

                (string)TryFindResource("Application.FileTypeNotSupported"),

                logFile);

        }

    }
    private void DisplayCriticalWarningWithLogFile(string displayedMessage, string logFile)

    {

        DisplayCriticalWarning(string.Format(

            "{0}{1}{2}{1}{3}",

            displayedMessage,

            Environment.NewLine,

            (string)FindResource("Application.LogFileIsLocatedAt"),

            logFile));

    }
    private global::System.Exception OpenFileInDocument(

        global::Quire.Controls.Core.IEngineeringDocument document,

        string fileName,

        string tag)

    {

        global::Quire.Controls.Core.FileLoadResult fileLoadResult;

        try

        {

            global::System.Windows.Input.Mouse.OverrideCursor = global::System.Windows.Input.Cursors.Wait;

            document.IsCalculationsEnabled = false;

            document.IsAutoCalcOn = false;

            fileLoadResult = document.OpenFileAndUpdateCWDState(fileName);

            if (fileLoadResult.LoadException == null)

            {

                if (document.ReadonlyOptions.FileLocationHistoryEnabled)

                {

                    MruFileManager.AddMRUFileItemIfNeeded(fileName);

                }



                Addons.CallAddonsWhenDocumentOpened(document, fileName);

            }



            document.IsAutoCalcOn = document.DocCalculationOptions.IsAutoCalcOn;

            document.IsCalculationsEnabled = true;

            document.IsDirty = false;

            if (fileLoadResult.ErrorsOccurredWhenLoadingRegions)

            {

                string logFile = ExLogger.LogExceptions(fileLoadResult.DeserializationExceptions);

                DisplayCriticalWarningWithLogFile(

                    (string)TryFindResource("Application.SomeRegionsCorrupted"),

                    logFile);

            }

        }

        finally

        {

            global::System.Windows.Input.Mouse.OverrideCursor = null;

            ScrollToTagInDoc(document, tag);

        }



        return fileLoadResult.LoadException;

    }
    internal void ResetUntitledIndex()

    {

        _nextUntitledIndex = 0;

    }
    internal bool UseDocumentTabs

    {

        get => _useDocumentTabs;

        set => _useDocumentTabs = value;

    }
    private void UpdateCurrentShowWarningsFilter()

    {

        CurrentShowWarningsFilter = IsShowWarningsEnabled ? DisplayWarningsFilter : WarningsTypesToShow.None;

    }
    internal global::Quire.Controls.Core.WarningsTypesToShow CurrentShowWarningsFilter

    {

        get => global::Quire.Controls.Core.AttachedProperties.GetWarningDisplayFilter((global::System.Windows.DependencyObject)this);

        set

        {

            if (CurrentShowWarningsFilter == value)

            {

                return;

            }

            global::Quire.Controls.Core.AttachedProperties.SetWarningDisplayFilter((global::System.Windows.DependencyObject)this, value);

        }

    }
    public bool IsShowWarningsEnabled

    {

        get => _isShowWarningsEnabled;

        private set

        {

            if (IsShowWarningsEnabled == value)

            {

                return;

            }

            _isShowWarningsEnabled = value;

            global::Quire.Properties.Settings.Default.IsShowWarningsEnabled = value;

            global::Quire.Properties.Settings.Default.Save();

            FirePropertyChanged("IsShowWarningsEnabled");

            UpdateCurrentShowWarningsFilter();

        }

    }
    public global::Quire.Controls.Core.WarningsTypesToShow DisplayWarningsFilter

    {

        get => _displayWarningsFilter;

        private set

        {

            if (DisplayWarningsFilter == value)

            {

                return;

            }

            _displayWarningsFilter = value;

            global::Quire.Properties.Settings.Default.DisplayWarningsFilter = value.ToString();

            global::Quire.Properties.Settings.Default.Save();

            FirePropertyChanged("DisplayWarningsFilter");

            UpdateCurrentShowWarningsFilter();

        }

    }
    private global::Quire.Controls.Core.IEngineeringDocument NewDocument(global::Quire.Controls.Core.DocumentReadonlyOptions readonlyOptions = null)
    {
        string text = ChooseDefaultTemplateIfAnyForNewDocument();
        global::Quire.Controls.Core.IEngineeringDocument document;
        if (string.IsNullOrEmpty(text))
        {
            document = NewDocument(incrementCounter: true, readonlyOptions, isTemplate: false);
        }
        else
        {
            HandleClonningAndOpenningWorksheetInNewDocument(text, readonlyOptions, out document);
        }
        return document;
    }
    private bool CanGetDefaultBuiltInTemplateIfPossible(ref string templateName, out bool isTemplateIncompatible)

    {

        templateName = GetPathToDefaultTemplateForNewDocument();

        return CanUseTemplateForNewDocument(templateName, out isTemplateIncompatible);

    }
    private bool CanGetDefaultBuildInTemplateFromDefaultLocationIfPossible(ref string templateName)

    {

        templateName = DefaultPathToDefaultTemplateForNewDocument;

        return DoesTemplateFileExists(templateName);

    }
    private bool DoesTemplateFileExists(string templateName)

    {

        if (!string.IsNullOrEmpty(templateName))

        {

            return global::Quire.Services.AppServiceRegistry.GetService<global::Quire.IO.IFileOperationsProvider>().FileExists(templateName);

        }

        return false;

    }
    private bool CanUseTemplateForNewDocument(string templateName, out bool isTemplateIncompatible)

    {

        isTemplateIncompatible = false;

        if (!DoesTemplateFileExists(templateName))

        {

            return false;

        }



        if (!global::Quire.Core.Serialization.ApplicationPropertiesXmlSerializable.TryGetFormatVersionFromFile(

                templateName,

                out global::System.Version formatVersion))

        {

            return false;

        }



        isTemplateIncompatible = !global::Quire.Core.Serialization.ApplicationPropertiesXmlSerializable

            .IsFormatVersionCompatible(formatVersion);

        return !isTemplateIncompatible;

    }
    private string ChooseDefaultTemplateIfAnyForNewDocument()

    {

        string templateName = string.Empty;

        if (CanGetDefaultBuiltInTemplateIfPossible(ref templateName, out bool isTemplateIncompatible))

        {

            return templateName;

        }



        if (!string.IsNullOrEmpty(templateName) &&

            !templateName.Equals(DefaultPathToDefaultTemplateForNewDocument))

        {

            if (isTemplateIncompatible)

            {

                SetAndDisplayWarning(

                    TryFindResource("Application.TemplateFileVersionNotCompatible") as string,

                    templateName);

            }

            else

            {

                SetAndDisplayWarning(

                    TryFindResource("Application.UserDefinedDefaultTemplateDoesNotExists") as string,

                    templateName);

            }

        }



        if (CanGetDefaultBuildInTemplateFromDefaultLocationIfPossible(ref templateName))

        {

            return templateName;

        }



        return null;

    }
    private global::Quire.Controls.Core.IEngineeringDocument NewDocument(bool incrementCounter, global::Quire.Controls.Core.DocumentReadonlyOptions readonlyOptions, bool isTemplate)
    {
        global::Quire.Controls.EngineeringDocument document = new global::Quire.Controls.EngineeringDocument(readonlyOptions)
        {
            Zoom = global::Quire.Properties.Settings.Default.Zoom,
            IsDocumentATemplate = isTemplate
        };
        document.HelpServerPath = _helpManager.HelpServerPath;
        if (MainDockWindowGroup.WindowsCount == 0 || UseDocumentTabs)
        {
            CreateNewTabWithDocument(document, incrementCounter);
        }
        else
        {
            ReplaceActiveTabWithDocument(document, incrementCounter);
        }

        OpenDocumentsList.Add(document);
        ActiveDocument = document;
        InitializeDocument(document);
        document.IsDirty = false;
        return document;
    }

    private void ReplaceActiveTabWithDocument(global::Quire.Controls.EngineeringDocument newDoc, bool incrementCounter)
    {
        global::Quire.Controls.Core.IEngineeringDocument activeDocument = ActiveDocument;
        global::Quire.DebugTools.DevAssert(OpenDocumentsList.Remove(activeDocument), null);
        try
        {
            activeDocument.Dispose();
            global::Quire.DevComponents.WpfDock.DockWindow selectedWindow = MainDockWindowGroup.SelectedWindow;
            (selectedWindow.Content as global::Quire.Controls.ScrollViewerGrid).UpdateEngineeringDocument(newDoc);
            SetTabHeaderBindingForNewDocument(selectedWindow, newDoc, incrementCounter);
        }
        catch (global::System.Exception exception)
        {
            global::Quire.DebugTools.DevAssert(false, exception.Message);
        }
    }

    private void ActiveTabChanged(object sender, global::System.Windows.Controls.SelectionChangedEventArgs args)
    {
        if (args.OriginalSource != MainDockWindowGroup)
        {
            return;
        }

        {
            global::Quire.DebugTools.DevAssert(args.RemovedItems.Count == 1, null);
            global::Quire.DebugTools.DevAssert(args.AddedItems.Count == 1, null);
            global::Quire.DevComponents.WpfDock.DockWindow dockWindow = args.RemovedItems[0] as global::Quire.DevComponents.WpfDock.DockWindow;
            global::Quire.DebugTools.DevAssert(dockWindow != null, null);
            global::Quire.Controls.Core.IEngineeringDocument documentForTab = GetDocumentForTab(args.AddedItems[0] as global::Quire.DevComponents.WpfDock.DockWindow);
            global::Quire.DebugTools.DevAssert(documentForTab != null, null);
            if (ActiveDocument != documentForTab)
            {
                global::Quire.DebugTools.DevAssert(GetDocumentForTab(dockWindow).Equals(ActiveDocument), null);
                global::Quire.DebugTools.DevAssert(OpenDocumentsList.Contains(documentForTab), null);
                ActiveDocument = documentForTab;
            }

            bool binOctHexMode = ActiveDocument.DocCalculationOptions.BinOctHexMode;
            global::Quire.EquationEditor.Tree.DefaultDescriptorTable.Default["NUMERIC"].BinOctHexModeOn = binOctHexMode;
        }
    }

    internal int GetIndexOfTabForDocument(global::Quire.Controls.Core.IEngineeringDocument doc)
    {
        return MainDockWindowGroup.GetTabIndexForWindow(GetTabForDocument(doc));
    }
    // compile-order placeholder; replaced when DevComponents.WpfDock lands
    internal static global::Quire.DevComponents.WpfDock.DockWindow GetTabForDocument(

        global::Quire.Controls.Core.IEngineeringDocument document)

    {

        return global::Quire.Wpf.WpfUtils.FindLogicalAncestor<global::Quire.DevComponents.WpfDock.DockWindow>(

            (global::System.Windows.DependencyObject)(document is global::System.Windows.DependencyObject

                ? document

                : null));

    }
    // compile-order placeholder; replaced when DevComponents.WpfDock lands
    public static global::Quire.Controls.Core.IEngineeringDocument GetDocumentForTab(global::Quire.DevComponents.WpfDock.DockWindow dockWindow)
    {
        if (dockWindow != null && dockWindow.Content is global::Quire.Controls.ScrollViewerGrid scrollViewerGrid)
        {
            return scrollViewerGrid.EngineeringDocumentInstance;
        }

        return null;
    }
    // compile-order placeholder; replaced when DevComponents.WpfDock lands
    public static string GetApplicationFullWindowTitle(global::Quire.License.LicenseType licenseType, global::System.Windows.FrameworkElement resourcesElement, string titleText)
    {
        string applicationFullName = global::Quire.Wpf.WpfUtils.GetApplicationFullName(licenseType, resourcesElement);
        if (string.IsNullOrEmpty(applicationFullName))
        {
            return null;
        }
        if (!string.IsNullOrEmpty(titleText))
        {
            // Release IL uses String.Format for this two-hole string; String.Concat differs.
            return string.Format("{0} - {1}", applicationFullName, titleText);
        }
        return applicationFullName;
    }
    private void CreateNewTabWithDocument(global::Quire.Controls.EngineeringDocument content, bool incrementCounter)
    {
        global::Quire.Controls.ScrollViewerGrid content2 = new global::Quire.Controls.ScrollViewerGrid(content);
        global::Quire.DevComponents.WpfDock.DockWindow dockWindow = new global::Quire.DevComponents.WpfDock.DockWindow
        {
            Content = content2,
            CanDockAsDocument = true,
            CanFloat = false,
            CanTearOff = false
        };
        dockWindow.SetResourceReference(global::System.Windows.FrameworkElement.StyleProperty, "DockWindowStyle");
        SetTabHeaderBindingForNewDocument(dockWindow, content, incrementCounter);
        if (!content.DocumentTabIcon.IsNullOrEmpty())
        {
            dockWindow.ImageSource = content.DocumentTabIcon;
        }

        MainDockWindowGroup.AddDockWindow(dockWindow);
    }
    private void LaunchCustomMarginsDialog(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs args)

    {

        if (DebugTools.DevAssert(args.Parameter is global::System.Windows.FrameworkElement, null).Failed)

        {

            return;

        }



        CustomMarginsDialog.ShowDialog(

            this,

            (global::System.Windows.FrameworkElement)args.Parameter,

            ActiveEngineeringDoc.Worksheet.PageLayout);

    }
    private void LaunchSystemUnitDialog(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs args)

    {

        SystemUnitEditDialog.ShowDialog(

            this,

            args.Parameter as global::System.ComponentModel.ICollectionView,

            global::Quire.Controls.VisualCGSUnitDescriptorTable.Instance,

            global::Quire.Calculation.Core.DefaultUnitDescriptorTable.Instance);

    }
    private void HandleWorksheetControlDebuggerModeChange(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

    }
    private void SetTabHeaderBindingForNewDocument(global::Quire.DevComponents.WpfDock.DockWindow dockWin, global::Quire.Controls.Core.IEngineeringDocument newDoc, bool incrementCounter)
    {
        newDoc.DocumentName = GetUntitledHeader(incrementCounter);
        global::System.Windows.Data.Binding binding = new global::System.Windows.Data.Binding
        {
            Source = newDoc,
            Mode = global::System.Windows.Data.BindingMode.OneWay,
            Path = new global::System.Windows.PropertyPath("DisplayDocumentName"),
            Converter = new global::Quire.DocNameToTabHeaderConverter(),
            ConverterParameter = newDoc
        };
        global::System.Windows.Data.BindingOperations.SetBinding(
            (global::System.Windows.DependencyObject)dockWin,
            global::System.Windows.Controls.HeaderedContentControl.HeaderProperty,
            binding);
        dockWin.DataContext = newDoc;
    }
    // compile-order placeholder; replaced when DevComponents.WpfDock lands
    [global::Quire.Mirror.MirrorStub]
    private string GetUntitledHeader(bool incrementIndex)

    {

        int index = UseDocumentTabs ? _nextUntitledIndex : 0;

        if (incrementIndex)

        {

            if (UseDocumentTabs || _nextUntitledIndex == 0)

            {

                _nextUntitledIndex++;

            }

            global::Quire.DebugTools.DevAssert(_nextUntitledIndex > -1, null);

        }

        if (index == 0)

        {

            return (string)TryFindResource("Application.Untitled");

        }

        return string.Format((string)TryFindResource("Application.UntitledWithIndex"), index);

    }
    private global::Quire.Controls.Core.WarningsTypesToShow _displayWarningsFilter;
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: delegate cache field is <6>__OnCWDChanged in Mathcad; the cache slot ordinal differs (cache 0 is in the unimplemented constructor, cache 1 in HandleWindowLoaded)")]
    private void InitializeDocument(global::Quire.Controls.EngineeringDocument document)
    {
        document.OnPrepareSnapshotStart += HandlePrepareSnapshotStart;
        document.OnPrepareSnapshotEnd += HandlePrepareSnapshotEnd;
        document.FileOpsProvider = new FileOperationsProvider();
        document.PackageOpsProvider = PackageOperationsProvider.Instance;
        document.MetadataModel = new global::Quire.Controls.Core.Serialization.MetadataModel();
        global::System.Windows.Data.BindingOperations.SetBinding((global::System.Windows.DependencyObject)(object)document.DocCalculationOptions, global::Quire.Controls.CalculationOptions.NumberOfWorkerThreadsProperty, new global::System.Windows.Data.Binding
        {
            Source = global::Quire.Properties.Settings.Default,
            Path = new global::System.Windows.PropertyPath("NumberOfThreads"),
            Mode = global::System.Windows.Data.BindingMode.OneWay
        });
        global::System.Windows.Data.BindingOperations.SetBinding((global::System.Windows.DependencyObject)(object)document.DocCalculationOptions, global::Quire.Controls.CalculationOptions.SymbolicResultMaximumSizeProperty, new global::System.Windows.Data.Binding
        {
            Source = global::Quire.Properties.Settings.Default,
            Path = new global::System.Windows.PropertyPath("SymbolicResultMaximumSize"),
            Mode = global::System.Windows.Data.BindingMode.OneWay
        });
        global::System.Windows.Data.BindingOperations.SetBinding((global::System.Windows.DependencyObject)(object)(global::Quire.Controls.Worksheet.WorksheetControl)document.Worksheet, global::Quire.Controls.Worksheet.WorksheetControl.ShowScriptableControlsWarningDialogProperty, new global::System.Windows.Data.Binding
        {
            Source = global::Quire.Properties.Settings.Default,
            Path = new global::System.Windows.PropertyPath("ShowScriptableControlsWarningDialog")
        });
        global::System.Windows.Data.BindingOperations.SetBinding((global::System.Windows.DependencyObject)(object)(global::Quire.Controls.Worksheet.WorksheetControl)document.Worksheet, global::Quire.Controls.Worksheet.WorksheetControl.DisableScriptableControlsProperty, new global::System.Windows.Data.Binding
        {
            Source = global::Quire.Properties.Settings.Default,
            Path = new global::System.Windows.PropertyPath("DisableScriptableControls")
        });
        global::System.Windows.Data.BindingOperations.SetBinding((global::System.Windows.DependencyObject)(object)(global::Quire.Controls.Worksheet.WorksheetControl)document.Worksheet, global::Quire.Controls.Worksheet.WorksheetControl.IsScriptingRunWorksheetOpenProperty, new global::System.Windows.Data.Binding
        {
            Source = global::Quire.Properties.Settings.Default,
            Path = new global::System.Windows.PropertyPath("IsScriptingRunWorksheetOpen")
        });
        global::System.Windows.Data.BindingOperations.SetBinding((global::System.Windows.DependencyObject)(object)(global::Quire.Controls.Worksheet.WorksheetControl)document.Worksheet, global::Quire.Controls.Worksheet.WorksheetControl.IsScriptingRunWorksheetRecalculateProperty, new global::System.Windows.Data.Binding
        {
            Source = global::Quire.Properties.Settings.Default,
            Path = new global::System.Windows.PropertyPath("IsScriptingRunWorksheetRecalculate")
        });
        global::System.Windows.Data.BindingOperations.SetBinding((global::System.Windows.DependencyObject)(object)(global::Quire.Controls.Worksheet.WorksheetControl)document.Worksheet, global::Quire.Controls.Worksheet.WorksheetControl.CustomPathToPythonDirProperty, new global::System.Windows.Data.Binding
        {
            Source = global::Quire.Properties.Settings.Default,
            Path = new global::System.Windows.PropertyPath("PythonDirectoryPath")
        });
        document.CWD = global::Quire.Properties.Settings.Default.CWD;
        AppServiceRegistry.GetService<global::Quire.Controls.Core.IFrameworkElementFacade>().ExecuteOnLoad(document, () =>
        {
            OnDocumentLoaded(document);
        });
        document.PropertyChanged += HandleDocumentPropertyChanged;
        document.FilePathChanged += OnDocumentFilePathChanged;
        document.CwdUpdated += OnCWDChanged;
        document.InputOutputRegionManager.IORegionsSelected += HandleDocumentInputsOutputsSelected;
        document.ActivateWorksheet();
        document.OnDispose += UnhookFromDocument;
    }
    private void OnDocumentLoaded(global::Quire.Controls.Core.IEngineeringDocument document)

    {

        if (global::Quire.DebugTools.AssertNotNull(document, null).Failed)

        {

            return;

        }

        if (document.IsDirty)

        {

            OnDocumentModified(document);

        }

        document.IsDirtyChanged += OnDocumentModified;

    }
    private void HandleDocumentPropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs e)

    {

        if (!(sender is global::Quire.Controls.Core.IEngineeringDocument engineeringDocument))

        {

            return;

        }

        string propertyName = e.PropertyName;

        switch (propertyName)

        {

            case "DocumentTabIcon":

                OnDocumentTabIconChanged(engineeringDocument);

                break;

            case "Zoom":

                OnZoomChanged(engineeringDocument.Zoom);

                break;

        }

    }
    private void HandleDocumentInputsOutputsSelected(

        global::Quire.Controls.Core.IEngineeringDocument doc,

        global::System.Collections.Generic.List<string> selectedInputs,

        global::System.Collections.Generic.List<string> selectedOutputs)

    {

        DocumentInputsOutputsSelected(doc, selectedInputs, selectedOutputs);

    }
    private static void OnDocumentTabIconChanged(global::Quire.Controls.Core.IEngineeringDocument document)
    {
        global::Quire.DevComponents.WpfDock.DockWindow tabForDocument = GetTabForDocument(document);
        global::System.Windows.Controls.Image image = null;
        if (document.DocumentTabIcon.IsNotEmpty())
        {
            try
            {
                global::System.Windows.Media.Imaging.BitmapImage bitmapImage = new global::System.Windows.Media.Imaging.BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.UriSource = new global::System.Uri(document.DocumentTabIcon);
                bitmapImage.EndInit();
                ((global::System.Windows.Freezable)bitmapImage).Freeze();
                image = new global::System.Windows.Controls.Image
                {
                    Source = bitmapImage,
                    Width = 16.0,
                    Height = 16.0,
                    Stretch = global::System.Windows.Media.Stretch.Uniform
                };
            }
            catch (global::System.Exception ex)
            {
                global::Quire.DebugTools.FailAssertion(ex.Message);
            }
        }
        tabForDocument.Image = image;
    }
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: delegate cache field is <6>__OnCWDChanged in Mathcad; the cache slot ordinal differs")]
    private void UnhookFromDocument(global::Quire.Controls.EngineeringDocument document)
    {
        document.OnPrepareSnapshotStart -= HandlePrepareSnapshotStart;
        document.OnPrepareSnapshotEnd -= HandlePrepareSnapshotEnd;
        document.IsDirtyChanged -= OnDocumentModified;
        document.PropertyChanged -= HandleDocumentPropertyChanged;
        document.FilePathChanged -= OnDocumentFilePathChanged;
        document.CwdUpdated -= OnCWDChanged;
        document.InputOutputRegionManager.IORegionsSelected -= HandleDocumentInputsOutputsSelected;
        document.OnDispose -= UnhookFromDocument;
    }
    private void OnDocumentFilePathChanged(global::Quire.Controls.Core.IEngineeringDocument doc)

    {

        if (Addons != null)

        {

            string filePath = doc.FilePath;

            string displayNameForDocName = Addons.GetDisplayNameForDocName(filePath);

            if (displayNameForDocName.IsNotEmpty())

            {

                doc.CustomizedDocumentName = displayNameForDocName;

            }

            string displayTitle = Addons.GetDisplayTitle(filePath);

            if (displayTitle.IsNotEmpty())

            {

                doc.CustomizedWindowTitle = displayTitle;

            }

        }

    }
    private void ExitApplication(object sender, ExecutedRoutedEventArgs e)

    {

        Close();

    }
    private void DisplayAboutDialog(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        OptionsAboutDialogOpening();

        AboutWindow aboutWindow = new AboutWindow(this);

        aboutWindow.CommandBindings.Add(HelpCommandBinding);

        aboutWindow.ShowDialog();

    }
    private void DisplayOptionsDialog(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        OptionsAboutDialogOpening();

        OptionsWindow optionsWindow = new OptionsWindow(this);

        optionsWindow.CommandBindings.Add(HelpCommandBinding);

        optionsWindow.ShowDialog(global::Quire.License.LicenseManager.Instance.HasValidLicense

            ? OptionsWindow.DialogTabIndex.OptionsTab

            : OptionsWindow.DialogTabIndex.LicenseStatusTab);

        UpdateTemplateLocationsIfNeeded();

    }
    internal void UpdateTemplateLocationsIfNeeded()

    {

        SetMyTemplatesLocation(global::Quire.Properties.Settings.Default.MyTemplatesLocation);

        SetSharedTemplatesLocation(global::Quire.Properties.Settings.Default.SharedTemplatesLocation);

    }
    private void DisplayHyperlink(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        global::System.Uri absoluteUri;

        string stringParameter = GetStringParameter(e);

        if (stringParameter != null && global::Quire.IO.UrlUtils.TryCreateAbsoluteUri(GetMathcadPrimeInstallDirectoryLocalPath(), stringParameter, out absoluteUri))

        {

            OpenUrl(absoluteUri.AbsoluteUri, useBrowser: false);

        }

        else

        {

            global::Quire.DebugTools.FailAssertion(null, global::System.Array.Empty<object>());

        }

    }
    private void OpenUrl(string url, bool useBrowser)

    {

        if (!UrlUtils.TryOpenUrl(url, useBrowser))

        {

            ShowFailedToOpenUrlMessage(url);

        }

    }
    private global::Quire.Zoom _zoomControl;
    private readonly global::Quire.FindUserProperties _findProperties = new global::Quire.FindUserProperties();
    internal global::System.Windows.Shapes.Ellipse CalcIndicator;
    private void ShowFailedToOpenUrlMessage(string url)
    {
        ShowMessage((global::System.Windows.Window window, string title) => MessageBoxManager.ShowError(window, string.Format((string)TryFindResource(global::Quire.IO.NavigateUrlErrorWarningKeys.FailedToOpenUrl), url), title));
    }
    private void DisplayFreemiumAboutBox(object sender, ExecutedRoutedEventArgs e)

    {

        FreemiumAboutBox.Instance.Show(e.Parameter, this);

    }
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: Mathcad compares the nullable DialogResult with false (ldc.i4.0; cgt.un) before storing; C# folds != false and the shape is not reachable from source")]
    private bool AskCancelPrintInProgressDialog()
    {
        if (!(bool)System.Windows.Application.Current.Properties["ShowPrintInProgressDialog"])
        {
            return (bool)System.Windows.Application.Current.Properties["CancelPrintInProgress"];
        }

        PrintInProgressDialog printInProgressDialog = new PrintInProgressDialog
        {
            Owner = this
        };
        printInProgressDialog.ShowDialog();
        bool cancelPrint = printInProgressDialog.DialogResult == true;
        if (printInProgressDialog.DontBotherMeAgain)
        {
            System.Windows.Application.Current.Properties["ShowPrintInProgressDialog"] = !printInProgressDialog.DontBotherMeAgain;
            System.Windows.Application.Current.Properties["CancelPrintInProgress"] = cancelPrint;
        }

        return cancelPrint;
    }
    private static void HandleToggleMultithreadingCalculationOption(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs args)

    {

        global::Quire.Properties.Settings.Default.NumberOfThreads =

            BooleanToMultiThreadingValueConverter.Convert(

                !MultiThreadingValueToBooleanConverter.Convert(global::Quire.Properties.Settings.Default.NumberOfThreads));

        global::Quire.Properties.Settings.Default.Save();

    }
    private void UpdateWarningsDisplayFilterHandler(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs args)

    {

        if (args.Parameter is global::Quire.Controls.Core.WarningsTypesToShow displayWarningsFilter)

        {

            DisplayWarningsFilter = displayWarningsFilter;

        }

        else

        {

            global::Quire.DebugTools.FailAssertion(null, global::System.Array.Empty<object>());

        }

    }
    private void ToggleShowWarningsHandler(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs args)

    {

        IsShowWarningsEnabled = !IsShowWarningsEnabled;

    }
    protected override global::System.Windows.Automation.Peers.AutomationPeer OnCreateAutomationPeer()

    {

        return new global::Quire.Automation.SpiritMainWindowAutomationPeer(this);

    }
    protected override void OnClosing(global::System.ComponentModel.CancelEventArgs e) => base.OnClosing(e);
    private void SaveWindowState()
    {
        global::Quire.Properties.Settings settings = global::Quire.Properties.Settings.Default;
        try
        {
            global::System.Windows.Rect bounds = (WindowState == global::System.Windows.WindowState.Normal) ? new global::System.Windows.Rect(Left, Top, Width, Height) : RestoreBounds;
            settings.WinTop = bounds.Top;
            settings.WinLeft = bounds.Left;
            settings.WinHeight = bounds.Height;
            settings.WinWidth = bounds.Width;
            settings.WinMaximized = WindowState == global::System.Windows.WindowState.Maximized;
            settings.QuickAccessToolbarLayout = RibbonControl.QuickAccessToolbarLayout;
            settings.Save();
        }
        catch (global::System.SystemException)
        {
        }
    }
    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: structure matches the Mathcad body but the branch offset before the key switch differs by one byte and the switch temp local is one slot lower (Mathcad has an extra local); body kept at the scratch file")]
    private bool AskToSaveDocument(global::Quire.Controls.Core.IEngineeringDocument doc)
    {
        if (doc == null)
        {
            return true;
        }

        if (doc.IsPrinting && !AskCancelPrintInProgressDialog())
        {
            return false;
        }

        if (!doc.IsDirty)
        {
            return true;
        }

        string displayDocumentName = doc.DisplayDocumentName;
        string prompt = !doc.CustomizedClosePrompt.IsNullOrEmpty() ? doc.CustomizedClosePrompt : string.Format((string)TryFindResource("Application.DoYouWantToSaveTheChanges"), displayDocumentName);
        bool hasInputsOrOutputs = doc.InputOutputRegionManager.Inputs.Any() || doc.InputOutputRegionManager.Outputs.Any();
        CheckBoxData[] checkBoxesData = (!hasInputsOrOutputs || !doc.ReadonlyOptions.GenerateInputsOutputsStatesOnSave) ? null : new CheckBoxData[1]
        {
            new CheckBoxData((string)TryFindResource("Application.SynchronizationEnabled"), isChecked: false)
        };
        bool isEngNbPlus = ApplicationVariant.IsEngNbPlus == true;
        bool isEngNb = ApplicationVariant.IsEngNb == true;
        string cancelButtonKey = (isEngNbPlus | isEngNb) ? null : "Cancel";
        string[] keys = !(isEngNbPlus | isEngNb) ? new string[3] { "Save", "DoNotSave", "Cancel" } : new string[2] { "Save", "DoNotSave" };
        int choice = ShowMessage((System.Windows.Window window, string title) => MessageBoxManager.ShowQuestionWithOptions(window, prompt, title, System.Windows.MessageBoxImage.Exclamation, checkBoxesData, keys, "Save", cancelButtonKey));
        if (choice >= 0 && choice < keys.Length)
        {
            switch (keys[choice])
            {
                case "Save":
                {
                    CheckBoxData[] array = checkBoxesData;
                    bool withStates = array != null && array[0].IsChecked;
                    return SaveDocument(doc, withStates ? RegularSaveOptions.WithStatesGeneration : RegularSaveOptions.Empty);
                }
                case "DoNotSave":
                    return true;
                case "Cancel":
                    return false;
                default:
                    DebugTools.FailAssertion(null, Array.Empty<object>());
                    return true;
            }
        }

        if (choice == -1)
        {
            return true;
        }

        DebugTools.FailAssertion(null, Array.Empty<object>());
        return true;
    }
    public global::Quire.FindUserProperties FindProperties => _findProperties;
    private bool HandleFindNext()

    {

        return Find(global::System.Windows.Documents.LogicalDirection.Forward);

    }
    private void HandleFindNext(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        HandleFindNext();

    }
    private void HandleFindPrev(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        Find(global::System.Windows.Documents.LogicalDirection.Backward);

    }
    private bool FindIsNotAllowedInFreemiumMode()

    {

        if (FindProperties.FindTextSubscriptPositions.IsNotEmpty())

        {

            return !FunctionalityService.Instance.IsFunctionalityEnabled(EnumFunctionalityKey.ToggleSubscript);

        }



        return false;

    }
    private void CanFind(object sender, global::System.Windows.Input.CanExecuteRoutedEventArgs e)

    {

        e.CanExecute = !FindIsNotAllowedInFreemiumMode()

            && !global::Quire.EnumerableExtensions.IsNullOrEmpty<char>(FindProperties.FindText);

    }
    private void HandleReplaceAndFindNext(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        var findReplaceQuery = new global::Quire.Controls.Core.FindReplaceQuery(

            FindProperties.FindText,

            FindProperties.ReplaceText,

            FindProperties.Options,

            FindProperties.FindTextSubscriptPositions,

            FindProperties.ReplaceTextSubscriptPositions)

        {

            Status = null

        };

        global::Quire.Controls.Core.RegionCommands.Replace.Execute(findReplaceQuery, null);

        global::Quire.DebugTools.DevAssert(

            findReplaceQuery.Status.GetValueOrDefault(out var result),

            null);

        if (!global::Quire.Controls.Core.FindReplaceStatusExtensions.IsAtDocumentBoundary(FindProperties.Status) ||

            !global::Quire.Controls.Core.FindReplaceStatusExtensions.IsEmpty(result))

        {

            FindProperties.Status = result;

        }



        bool foundNext = false;

        if (global::Quire.Controls.Core.FindReplaceStatusExtensions.IsEmpty(result) && e.Parameter as bool? != false)

        {

            foundNext = HandleFindNext();

        }



        findReplaceQuery.PostReplaceAndFindNext?.Invoke(foundNext);

    }
    private bool ReplaceIsNotAllowedInFreemiumMode()

    {

        if (FindProperties.FindTextSubscriptPositions.IsNotEmpty() || FindProperties.ReplaceTextSubscriptPositions.IsNotEmpty())

        {

            return !FunctionalityService.Instance.IsFunctionalityEnabled(EnumFunctionalityKey.ToggleSubscript);

        }



        return false;

    }
    private void CanReplaceAndFindNext(

        object sender,

        global::System.Windows.Input.CanExecuteRoutedEventArgs e)

    {

        var findReplaceQuery = new global::Quire.Controls.Core.FindReplaceQuery(

            FindProperties.FindText,

            FindProperties.ReplaceText,

            FindProperties.Options)

        {

            Status = null

        };

        e.CanExecute = !ReplaceIsNotAllowedInFreemiumMode() &&

                       global::Quire.Controls.Core.RegionCommands.Replace.CanExecute(findReplaceQuery, null);

        if (findReplaceQuery.Status.HasValue)

        {

            global::System.Windows.Controls.ToolTipService.SetShowOnDisabled(

                (global::System.Windows.DependencyObject)FindBar.ReplaceButton,

                !global::Quire.Controls.Core.FindReplaceStatusExtensions.IsEmpty(findReplaceQuery.Status));

            FindBar.ReplaceButtonTooltipTextBlock.Tag = findReplaceQuery.Status;

        }

    }
    private bool Find(global::System.Windows.Documents.LogicalDirection direction)

    {

        global::Quire.Controls.Core.FindReplaceStatus status = FindProperties.Status;

        FindProperties.Status = global::Quire.Controls.Core.FindReplaceStatus.Empty;

        bool found = false;

        if (!string.IsNullOrEmpty(FindProperties.FindText))

        {

            bool canContinue =

                (direction == global::System.Windows.Documents.LogicalDirection.Forward &&

                 status != global::Quire.Controls.Core.FindReplaceStatus.EndOfDocument) ||

                (direction == global::System.Windows.Documents.LogicalDirection.Backward &&

                 status != global::Quire.Controls.Core.FindReplaceStatus.BeginningOfDocument);

            found = ActiveDocument.Find(

                FindProperties.FindText,

                direction,

                canContinue,

                FindProperties.Options,

                FindProperties.FindTextSubscriptPositions);

            if (!found)

            {

                FindProperties.Status = canContinue

                    // Mathcad loads the Forward constant before direction for this comparison.

                    ? global::System.Windows.Documents.LogicalDirection.Forward == direction

                        ? global::Quire.Controls.Core.FindReplaceStatus.EndOfDocument

                        : global::Quire.Controls.Core.FindReplaceStatus.BeginningOfDocument

                    : global::Quire.Controls.Core.FindReplaceStatus.NotFound;

            }

        }



        return found;

    }
    private void HandleGoToFind(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        global::Quire.Wpf.WpfUtils.TryFindVisualAncestor<SpiritMainWindow>(

            ActiveDocument as global::System.Windows.DependencyObject)?.FindBar.FindRichBox.Focus();

    }
    private void HandleGoToPage(

        object sender,

        global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        global::Quire.Controls.Core.IEngineeringDocument activeDocument = ActiveDocument;

        var spiritMainWindow = global::Quire.Wpf.WpfUtils.TryFindVisualAncestor<SpiritMainWindow>(

            activeDocument as global::System.Windows.DependencyObject);

        new global::Quire.FunctionalitiesLimitation.InputBindingFunctionalityCommandWrapper(

                global::Quire.Controls.Worksheet.WorksheetCommands.EditCurrentGotoPage)

            .Execute(null, (global::Quire.Controls.Worksheet.WorksheetControl)spiritMainWindow.ActiveDocument.Worksheet);

    }
    internal global::Quire.SpiritMainWindow _this;
    [global::Quire.Mirror.MirrorStub]
    private void OnDictionaryUpdated()
    {
        _openDocumentsList.Each((global::Quire.Controls.Core.IEngineeringDocument doc) =>
        {
            doc.NeedsDictionaryRefresh = doc != ActiveDocument;
        });
    }
    private void WorksheetPropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs e)

    {

        if (e.PropertyName == "IsHeaderActive" || e.PropertyName == "IsFooterActive")

        {

            FindProperties.Status = global::Quire.Controls.Core.FindReplaceStatus.Empty;

        }

    }
    private void OnActiveDocumentChanged(global::System.Windows.DependencyPropertyChangedEventArgs args)
    {
        FindProperties.Status = global::Quire.Controls.Core.FindReplaceStatus.Empty;
        if (args.OldValue is global::Quire.Controls.EngineeringDocument engineeringDocument)
        {
            engineeringDocument.Worksheet.PropertyChanged -= WorksheetPropertyChanged;
            engineeringDocument.Worksheet.DictionaryUpdated -= OnDictionaryUpdated;
            engineeringDocument.CloseOpenedComboBoxEditingMode();
        }
        if (args.NewValue is global::Quire.Controls.EngineeringDocument engineeringDocument2)
        {
            engineeringDocument2.Worksheet.PropertyChanged += WorksheetPropertyChanged;
            engineeringDocument2.Worksheet.DictionaryUpdated += OnDictionaryUpdated;
            MainDockWindowGroup.SelectedWindow = GetTabForDocument(engineeringDocument2);
            global::Quire.Undo.CommandBuffer.SwitchBuffer(engineeringDocument2);
            if (engineeringDocument2.NeedsDictionaryRefresh)
            {
                engineeringDocument2.NeedsDictionaryRefresh = false;
                engineeringDocument2.Worksheet.RefreshDictionary();
            }
        }
    }
    private static void OnActiveDocumentChanged(

        global::System.Windows.DependencyObject dependencyObject,

        global::System.Windows.DependencyPropertyChangedEventArgs e)

    {

        SpiritMainWindow window = dependencyObject as SpiritMainWindow;

        DebugTools.DevAssert(window != null, null);

        window.OnActiveDocumentChanged(e);

    }
    private static string GetStringParameter(global::System.Windows.Input.ExecutedRoutedEventArgs args)
    {
        string text = null;
        if (args != null)
        {
            text = args.Parameter as string;
            if (text == null && args.Parameter is global::Quire.Wpf.ResourceString resourceString)
            {
                text = resourceString.Value;
            }
        }
        if (text == null)
        {
            DebugTools.DevAssert(args != null && (args.Parameter == null || args.Parameter is global::Quire.DevComponents.WpfRibbon.IButtonCommandParameter), null);
        }
        return text;
    }
    protected override void OnIsKeyboardFocusWithinChanged(global::System.Windows.DependencyPropertyChangedEventArgs e) => base.OnIsKeyboardFocusWithinChanged(e);
    private void HandlePrintDocument(object sender, global::System.Windows.Input.ExecutedRoutedEventArgs e)

    {

        ActiveEngineeringDoc.Print(AskCancelPrintInProgressDialog);

    }
    public string GetEngineVersion()

    {

        if (ActiveDocument != null)

        {

            return ActiveDocument.GetEngineVersion();

        }



        return string.Empty;

    }
    private void PrimeActivated(object sender, global::System.EventArgs e)

    {

        if (ActiveEngineeringDoc != null)

        {

            global::Quire.Controls.Core.DocumentAttachedProperties.SetDocumentIsActive(ActiveEngineeringDoc, activeState: true);

        }

    }
    private void PrimeDeactivated(object sender, global::System.EventArgs e)

    {

        if (ActiveEngineeringDoc != null)

        {

            global::Quire.Controls.Core.DocumentAttachedProperties.SetDocumentIsActive(ActiveEngineeringDoc, activeState: false);

        }

    }
    private static string GetMathcadPrimeInstallDirectoryLocalPath()

    {

        return FileUtils.GetAssemblyFolder(Assembly.GetExecutingAssembly());

    }
    private static string GetEngNbInstallDirectoryLocalPath()

    {

        try

        {

            string version = Assembly.GetExecutingAssembly().GetName().Version?.ToString();

            if (string.IsNullOrEmpty(version))

            {

                return string.Empty;

            }



            string keyName = "SOFTWARE\\PTC\\EngineeringNotebookHelp\\" + version;

            using RegistryKey key = Registry.LocalMachine.OpenSubKey(keyName);

            string installLocation = key?.GetValue("InstallLocation") as string;

            return string.IsNullOrEmpty(installLocation) ? string.Empty : installLocation;

        }

        catch (Exception)

        {

            return string.Empty;

        }

    }
    private void HideEngineNotification(object sender, global::System.Windows.RoutedEventArgs e)

    {

        ActiveDocument.ShowEngineChangesBanner = false;

    }
    private void SymbolicEngineChangeslinkClick(object sender, global::System.Windows.RoutedEventArgs e)

    {

        AppCommands.DisplayHelp.Execute("Ribbon.SymbolicEngineChangesBar.HyperlinkEngineChanges", this);

    }
    public event global::System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
    private void FirePropertyChanged(string propertyName)

    {

        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    }
    [global::System.Diagnostics.DebuggerNonUserCode]

    [global::System.CodeDom.Compiler.GeneratedCode("PresentationBuildTasks", "10.0.11.0")]

    public void InitializeComponent()

    {

        if (_contentLoaded)

        {

            return;

        }

        _contentLoaded = true;

        // Release IL uses the self-assembly pack URI spelling for this XAML resource locator.

        global::System.Uri resourceLocator = new global::System.Uri("/<self>;component/spiritmainwindow.xaml", global::System.UriKind.Relative);

        global::System.Windows.Application.LoadComponent(this, resourceLocator);

    }
    [global::System.Diagnostics.DebuggerNonUserCode]

    [global::System.CodeDom.Compiler.GeneratedCode("PresentationBuildTasks", "10.0.11.0")]

    internal global::System.Delegate _CreateDelegate(global::System.Type delegateType, string handler)

    {

        return global::System.Delegate.CreateDelegate(delegateType, this, handler);

    }
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (global::Quire.SpiritMainWindow)target;
                _this.Activated += PrimeActivated;
                _this.Deactivated += PrimeDeactivated;
                break;
            case 2:
                CalcIndicator = (global::System.Windows.Shapes.Ellipse)target;
                break;
            case 3:
                AutoCalcIndicator = (global::System.Windows.Controls.TextBlock)target;
                break;
            case 4:
                FindBar = (global::Quire.FindControl)target;
                break;
            case 5:
                _pageModeCheckButton = (global::Quire.DevComponents.WpfRibbon.ButtonDropDown)target;
                break;
            case 6:
                _draftModeCheckButton = (global::Quire.DevComponents.WpfRibbon.ButtonDropDown)target;
                break;
            case 7:
                _zoomControl = (global::Quire.Zoom)target;
                break;
            case 8:
                EngineNotificationBar = (global::System.Windows.Controls.DockPanel)target;
                break;
            case 9:
                ((global::System.Windows.Controls.Button)target).Click += HideEngineNotification;
                break;
            case 10:
                ((global::System.Windows.Documents.Hyperlink)target).Click += SymbolicEngineChangeslinkClick;
                break;
            case 11:
                appDock = (global::Quire.DevComponents.WpfDock.DockSite)target;
                break;
            case 12:
                _mainDockWindowGroup = (global::Quire.DevComponents.WpfDock.DockWindowGroup)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
    internal global::System.Windows.Controls.TextBlock AutoCalcIndicator;
    internal global::Quire.FindControl FindBar;
    internal global::Quire.DevComponents.WpfRibbon.ButtonDropDown _pageModeCheckButton;
    internal global::Quire.DevComponents.WpfRibbon.ButtonDropDown _draftModeCheckButton;
    internal global::System.Windows.Controls.DockPanel EngineNotificationBar;
    internal global::Quire.DevComponents.WpfDock.DockSite appDock;
    private global::Quire.DevComponents.WpfDock.DockWindowGroup _mainDockWindowGroup;
    private bool _contentLoaded;
    // Nested types follow the other members in the Mathcad member table.
    [global::Quire.Mirror.MirrorOf("Spirit.SpiritMainWindow+PropertyNames, MathcadPrime")]

    public static partial class PropertyNames

    {

        public const string AnyDocumentRequestToUpdateInputsEnabled = "AnyDocumentRequestToUpdateInputsEnabled";

    }
    [global::Quire.Mirror.MirrorOf("Spirit.SpiritMainWindow+SaveAndSyncFinalMessage, MathcadPrime")]

    private enum SaveAndSyncFinalMessage

    {

        NoMessage = 0,

        InfoMessage = 1,

        WarningMessage = 2,

    }
    [global::Quire.Mirror.MirrorOf("Spirit.SpiritMainWindow+SaveStatus, MathcadPrime")]

    private partial struct SaveStatus

    {

        public global::System.Exception Exception;

        public bool CancelSave;

        public bool OK
        {
            get
            {
                if (Exception == null)
                {
                    return !CancelSave;
                }

                return false;
            }
        }

    }
}

