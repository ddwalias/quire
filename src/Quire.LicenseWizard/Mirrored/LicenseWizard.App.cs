#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Threading;
using System.Windows;
using Quire.ThirdParty;

namespace Quire.LicenseWizard;

public partial class App
{
    private bool _contentLoaded;

    public string PreferredHostId { get; private set; }

    public string InitialProductCode { get; private set; }

    public string DefaultLicenseType { get; private set; }

    public bool IncludeNoLicenseOption { get; private set; }

    public bool IncludeTrialLicenseOption { get; private set; }

    public App()
    {
    }

    private void LicenseWizardStartup(object sender, StartupEventArgs e)
    {
        string[] args = e.Args;
        LicenseWizardCommandLineArguments arguments = new LicenseWizardCommandLineArguments();
        string errorMessage = "";
        if (!Parser.ParseArgumentsWithUsage(args, arguments, (string error) =>
        {
            errorMessage = errorMessage + error + Environment.NewLine;
        }))
        {
            MessageBox.Show(errorMessage);
            Environment.Exit(0);
        }

        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
        SetupCultureInfo(arguments.Culture);
        PreferredHostId = arguments.HostId;
        InitialProductCode = arguments.ProductCode;
        DefaultLicenseType = arguments.DefaultLicenseType;
        IncludeNoLicenseOption = arguments.IncludeNoLicenseOption;
        IncludeTrialLicenseOption = arguments.IncludeTrialLicenseOption;
    }

    private static void SetupCultureInfo(string culture)
    {
        if (string.IsNullOrEmpty(culture))
        {
            return;
        }

        try
        {
            CultureInfo cultureInfo = new CultureInfo(culture);
            Thread.CurrentThread.CurrentCulture = cultureInfo;
            Thread.CurrentThread.CurrentUICulture = cultureInfo;
        }
        catch (Exception)
        {
            MessageBox.Show("Unsupported culture string. Using default value.");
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
        Startup += LicenseWizardStartup;
        StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
        Uri resourceLocator = new Uri("/Quire.LicenseWizard;component/app.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [STAThread]
    [DebuggerNonUserCode]
    public static void Main()
    {
        App app = new App();
        app.InitializeComponent();
        app.Run();
    }
}
