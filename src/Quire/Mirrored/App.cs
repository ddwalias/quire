using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Quire.Calculation;
using Quire.Controls;
using Quire.Controls.Core;
using Quire.IO;
using Quire.License;
using Quire.MessageBoxes;
using Quire.Properties;
using Quire.Services;
using Quire.ThirdParty;
using Quire.Undo;
using Quire.Wpf;

namespace Quire;

public partial class App
{
    private Mutex _appInstanceMutex;

    private const string openFileName = "OpenFileName";

    private bool _contentLoaded;

    public void InitializeComponent()
    {
        if (_contentLoaded)
            return;
        _contentLoaded = true;
        Startup += PrimeStartup;
        var resourceLocator = new Uri("/Quire;component/app.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [STAThread]
    public static void Main()
    {
        var app = new App();
        app.InitializeComponent();
        app.Run();
    }

    public static string OpenFileName
    {
        get => Application.Current.Properties[openFileName] as string;
        set => Application.Current.Properties[openFileName] = value;
    }

    private void PrimeStartup(object sender, StartupEventArgs e)
    {
        RemoveDuplicatedEnvironmentVariables();
        LoadAppConfigurations();
        SpiritMainWindow.EnsureLicenseManagerInstance();
        LicenseManager.Instance.InitLicense();
        SetupServiceProviders();
        string[] args = e.Args;
        PrimeCommandLineArguments primeCommandLineArguments = new PrimeCommandLineArguments();
        string errorMessage = string.Empty;
        if (!Parser.ParseArgumentsWithUsage(args, primeCommandLineArguments, (string error) =>
        {
            errorMessage = errorMessage + error + Environment.NewLine;
        }))
        {
            MessageBox.Show(errorMessage);
            Environment.Exit(0);
        }

        if ((ApplicationVariant.IsEngNb == true || ApplicationVariant.IsEngNbPlus == true) && !primeCommandLineArguments.Embedding)
        {
            Environment.Exit(0);
        }

        if ((ApplicationVariant.IsEngNb == true && ApplicationVariant.IsEngNbPlus == true) || ApplicationVariant.IsEngNb != primeCommandLineArguments.EmbeddingEngNote || ApplicationVariant.IsEngNbPlus != primeCommandLineArguments.EmbeddingEngNotePlus)
        {
            Environment.Exit(0);
        }

        SetupCultureInfo(primeCommandLineArguments.Culture);
        LanguageUtils.SetChartAppL10N();
        if (primeCommandLineArguments.SourcePaths.IsNotEmpty())
        {
            OpenFileName = primeCommandLineArguments.SourcePaths.First();
        }

        ConnectToExistingAppOrInitializeNewWithMutex(primeCommandLineArguments.Embedding, primeCommandLineArguments.EmbeddingObsolete, ApplicationVariant.IsEngNb == true, ApplicationVariant.IsEngNbPlus == true, out var shouldExit);
        if (shouldExit)
        {
            Environment.Exit(0);
        }
    }

    private void ConnectToExistingAppOrInitializeNewWithMutex(bool isEmbedding, bool isEmbeddingObsolete, bool isEmbeddingEngNote, bool isEmbeddingEngNotePlus, out bool shouldExit)
    {
        bool flag = false;
        try
        {
            _appInstanceMutex = new Mutex(initiallyOwned: true, isEmbeddingObsolete ? "A3E4E622-5CFF-4973-96EB-1E3EAB5151C8" : "A00E8B95-D415-433F-A04E-D298A54A7BB7", out var createdNew);
            flag = createdNew || _appInstanceMutex.WaitOne();
            shouldExit = !createdNew && OpenFileName.IsNotEmpty() && AttemptOpeningFileInAnotherAppInstance();
            if (!shouldExit)
            {
                shouldExit = ShowWindowAndInitializeComServer(isEmbedding, isEmbeddingObsolete, isEmbeddingEngNote, isEmbeddingEngNotePlus);
            }
        }
        catch (Exception ex)
        {
            shouldExit = true;
            DebugTools.FailAssertion(ex);
        }
        finally
        {
            if (flag)
            {
                _appInstanceMutex.ReleaseMutex();
            }
        }
    }

    private static bool AttemptOpeningFileInAnotherAppInstance()
    {
        if (DebugTools.DevAssert(OpenFileName.IsNotEmpty(), null).Failed)
        {
            return false;
        }

        bool result = false;
        global::Quire.Automation.IMathcadPrimeApplication3 mathcadPrimeApplication = null;
        try
        {
            mathcadPrimeApplication = (global::Quire.Automation.ApplicationCreator)new global::Quire.Automation.ApplicationCreatorClass();
            if (DebugTools.AssertNotNull(mathcadPrimeApplication, null).Passed)
            {
                mathcadPrimeApplication.Visible = true;
                mathcadPrimeApplication.Activate();
                mathcadPrimeApplication.Open(OpenFileName);
                result = true;
            }
        }
        catch (Exception ex)
        {
            DebugTools.FailAssertion(ex.Message);
        }
        finally
        {
            if (mathcadPrimeApplication != null && Marshal.IsComObject(mathcadPrimeApplication))
            {
                Marshal.FinalReleaseComObject(mathcadPrimeApplication);
            }
        }

        return result;
    }

    private bool ShowWindowAndInitializeComServer(bool isEmbedding, bool isEmbeddingObsolete, bool isEmbeddingEngNote, bool isEmbeddingEngNotePlus)
    {
        if (!(isEmbedding | isEmbeddingEngNote | isEmbeddingEngNotePlus))
        {
            // Release IL formats the image name with string.Format; an interpolated string compiles to Concat.
            string imagename = string.Format("images/mathcad_prime_splashscreen_{0}.png", SpiritMainWindow.GetCultureForDefaultTemplatesAndSplashScreen());
            ShowSplashScreen(imagename);
        }

        MathcadPrimeComServerManager.Instance.Initialize(isComServer: true, isEmbeddingObsolete, isEmbeddingEngNote, isEmbeddingEngNotePlus);
        bool handleExceptions = !System.Diagnostics.Debugger.IsAttached;
        SpiritMainWindow spiritMainWindow = new SpiritMainWindow(isEmbedding, handleExceptions)
        {
            IsComInstance = true
        };
        spiritMainWindow.Closed += (object sender, EventArgs args) =>
        {
            LicenseManager.Instance.ReleaseLicense(isClosingWindow: true);
        };
        MainWindow = spiritMainWindow;
        if (ApplicationVariant.IsEngNbPlus == true && !LicenseManager.Instance.HasValidLicense)
        {
            MessageBox.Show((string)TryFindResource("Application.EngineeringNotebookOpenError"), WpfUtils.ApplicationFullName, MessageBoxButton.OK, MessageBoxImage.Hand, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            return true;
        }

        MainWindow.Show();
        spiritMainWindow.OpenStartPage();
        CommandBuffer.Clear();
        if (isEmbedding)
        {
            MainWindow.Hide();
        }

        MathcadPrimeComServerManager.Instance.SetComServerReady();
        return false;
    }

    private static void RemoveDuplicatedEnvironmentVariables()
    {
        new global::Quire.Xml.XmlSerializerCreationWrapper();
    }

    private static void SetupServiceProviders()
    {
        MessageBoxManager messageManager = new MessageBoxManager();
        messageManager.ShowExceptionMessage = (string msg) =>
        {
            messageManager.ShowError(msg, null);
        };
        messageManager.ShowCriticalErrorMessage = messageManager.ShowError;
        messageManager.ShowCriticalWarningMessage = messageManager.ShowWarning;
        messageManager.ShowCriticalQuestionMessage = messageManager.ShowQuestion;
        ApplicationBehaviorOptions service = new ApplicationBehaviorOptions
        {
            CollectInputOutputStatesTimeout = -1,
            DelayRecalculationInMsecAfterCloseExcel = Settings.Default.DelayRecalculationInMsecAfterCloseExcel
        };
        AppServiceRegistry.AddService<IMessageBoxManager>(messageManager);
        AppServiceRegistry.AddService<IDialogManager>(new DialogManager());
        AppServiceRegistry.AddService<IFileOperationsProvider>(new FileOperationsProvider());
        AppServiceRegistry.AddService<IApplicationLogger>(new ApplicationLogger());
        AppServiceRegistry.AddService<IExceptionLogger>(new ExceptionLogger());
        AppServiceRegistry.AddService<IPrimeExceptionLogger>(new PrimeExceptionLogger());
        AppServiceRegistry.AddService<IMouseFacade>(new MouseFacade());
        AppServiceRegistry.AddService<IFrameworkElementFacade>(new FrameworkElementFacade());
        AppServiceRegistry.AddService<IApplicationBehaviorOptions>(service);
        AppServiceRegistry.AddService<IRegionCollectionWithPropertyCreator>(new RegionCollectionWithPropertyCreator());
        AppServiceRegistry.AddService<IHashAlgorithmProvider>(new HashAlgorithmProvider());
        AppServiceRegistry.AddService<IResourceProviderService>(new ResourceProviderService());
    }

    private void ShowSplashScreenOnDispatcherThread(string imagename)
    {
        SplashScreen screen = new SplashScreen(imagename);
        screen.Show(false);
        Delegate0 close = () =>
        {
            try
            {
                screen.Close(TimeSpan.FromSeconds(0.3));
            }
            catch
            {
                try
                {
                    screen.Close(TimeSpan.Zero);
                }
                catch
                {
                }
            }
        };
        Dispatcher.BeginInvoke((DispatcherPriority)2, (Delegate)close);
    }

    private void ShowSplashScreen(string imagename)
    {
        try
        {
            ShowSplashScreenOnDispatcherThread(imagename);
        }
        catch
        {
            ShowSplashScreenOnDispatcherThread("images/mathcad_prime_splashscreen_en-US.png");
        }
    }

    private static void SetupCultureInfo(string culture)
    {
        if (Environment.GetEnvironmentVariable("PTC_WGM_UIRUNMODE") == "744")
        {
            culture = "hr-HR";
        }

        if (string.IsNullOrEmpty(culture))
        {
            return;
        }

        try
        {
            System.Globalization.CultureInfo cultureInfo = new System.Globalization.CultureInfo(culture);
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfo;
            System.Threading.Thread.CurrentThread.CurrentUICulture = cultureInfo;
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
            System.Collections.Generic.IList<Uri> resources = new System.Collections.Generic.List<Uri>();
            Application.Current.Resources.MergedDictionaries.Each((ResourceDictionary resourceDictionary) =>
            {
                resources.Add(resourceDictionary.Source);
            });
            Application.Current.Resources.MergedDictionaries.Clear();
            resources.Each((Uri source) =>
            {
                Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
                {
                    Source = source
                });
            });
        }
        catch
        {
            MessageBox.Show("Unsupported culture string. Using default value.");
        }

        ThreadExtensions.CaptureUiThreadCulture();
    }

    private void LoadAppConfigurations()
    {
        Properties["ShowPrintInProgressDialog"] = true;
        Properties["CancelPrintInProgress"] = false;
    }

    public App() { }
}
