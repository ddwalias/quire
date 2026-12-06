#nullable disable
#pragma warning disable

using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Navigation;
using Quire.LicenseWizard.Model;

namespace Quire.LicenseWizard;

public partial class MainWindow
{
    public static readonly DependencyProperty PageActionHeaderProperty = DependencyProperty.Register("PageActionHeader", typeof(string), typeof(MainWindow));

    private readonly ObservableCollection<Page> _pageSequence = new ObservableCollection<Page>();

    private const int WM_NCLBUTTONDOWN = 161;

    private const int HT_CAPTION = 2;

    private readonly WelcomePage _welcomePage = new WelcomePage();

    private readonly LoginPage _loginPage = new LoginPage();

    private readonly CreatePTCAccountPage _createPtcAccountPage = new CreatePTCAccountPage();

    private readonly ProvideInfoPage _provideInfoPage = new ProvideInfoPage();

    private readonly AcquireLicensePage _acquireLicensePage = new AcquireLicensePage();

    private readonly ConfigureLicensePage _configureLicensePage = new ConfigureLicensePage();

    private readonly DonePage _donePage = new DonePage();

    internal MainWindow _this;

    private bool _contentLoaded;

    public string PageActionHeader
    {
        get
        {
            return (string)GetValue(PageActionHeaderProperty);
        }
        set
        {
            SetValue(PageActionHeaderProperty, value);
        }
    }

    public ObservableCollection<Page> PageSequence => _pageSequence;

    public MainWindow()
    {
        CollectedData userData = new CollectedData
        {
            InstalledProducts = ProductSpy.InstalledProducts
        };
        PageModel welcomeModel = new PageModel(userData);
        PageModel loginModel = new PageModel(userData);
        PageModel createAccountModel = new PageModel(userData);
        PageModel provideInfoModel = new PageModel(userData);
        PageModel acquireModel = new PageModel(userData);
        PageModel configureModel = new PageModel(userData);
        PageModel doneModel = new PageModel(userData);
        SetupConfigureLicenseSequence();
        _welcomePage.DataContext = welcomeModel;
        _welcomePage.SetupOptions((Application.Current as App).IncludeNoLicenseOption, (Application.Current as App).IncludeTrialLicenseOption);
        _welcomePage.PropertyChanged += HandlePagePropertyChanged;
        _welcomePage.TrialLicenseChoice.IsChecked = (Application.Current as App).DefaultLicenseType == "trial";
        _loginPage.DataContext = loginModel;
        _loginPage.PropertyChanged += HandlePagePropertyChanged;
        _createPtcAccountPage.DataContext = createAccountModel;
        _provideInfoPage.DataContext = provideInfoModel;
        _provideInfoPage.SetPreferredHostId((Application.Current as App).PreferredHostId);
        _provideInfoPage.SetProductCode((Application.Current as App).InitialProductCode);
        _acquireLicensePage.DataContext = acquireModel;
        _configureLicensePage.DataContext = configureModel;
        _donePage.DataContext = doneModel;
        InitializeComponent();
        NavigationService.Navigated += NavigationServiceNavigated;
        Navigate(_welcomePage);
    }

    private void HandlePagePropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (sender is WelcomePage && e.PropertyName == "SequenceType")
        {
            switch ((sender as WelcomePage).SequenceType.ToLower())
            {
                case "trial":
                    SetupTrialLicenseSequence();
                    break;
                case "puchased":
                    SetupPurchasedLicenseSequence();
                    break;
                case "free":
                    SetupNoLicenseSequence();
                    break;
                case "configure":
                    SetupConfigureLicenseSequence();
                    break;
            }

            if (!_loginPage.HaveAccount)
            {
                InsertCreateAccountPage();
            }
        }
        else if (sender is LoginPage && e.PropertyName == "HaveAccount")
        {
            if (!(sender as LoginPage).HaveAccount)
            {
                InsertCreateAccountPage();
            }
            else
            {
                RemoveCreateAccountPage();
            }
        }
    }

    private void SetupPurchasedLicenseSequence()
    {
        _welcomePage.NextPage = _loginPage;
        _loginPage.NextPage = _provideInfoPage;
        _provideInfoPage.NextPage = _acquireLicensePage;
        _acquireLicensePage.NextPage = _donePage;
        _pageSequence.Clear();
        _pageSequence.Add(_welcomePage);
        _pageSequence.Add(_loginPage);
        _pageSequence.Add(_provideInfoPage);
        _pageSequence.Add(_acquireLicensePage);
        _pageSequence.Add(_donePage);
    }

    private void SetupTrialLicenseSequence()
    {
        _welcomePage.NextPage = _loginPage;
        _loginPage.NextPage = _acquireLicensePage;
        _acquireLicensePage.NextPage = _donePage;
        _pageSequence.Clear();
        _pageSequence.Add(_welcomePage);
        _pageSequence.Add(_loginPage);
        _pageSequence.Add(_acquireLicensePage);
        _pageSequence.Add(_donePage);
    }

    private void SetupNoLicenseSequence()
    {
        _welcomePage.NextPage = _donePage;
        _pageSequence.Clear();
        _pageSequence.Add(_welcomePage);
        _pageSequence.Add(_donePage);
    }

    private void SetupConfigureLicenseSequence()
    {
        _welcomePage.NextPage = _configureLicensePage;
        _configureLicensePage.NextPage = _donePage;
        _pageSequence.Clear();
        _pageSequence.Add(_welcomePage);
        _pageSequence.Add(_configureLicensePage);
        _pageSequence.Add(_donePage);
    }

    private void InsertCreateAccountPage()
    {
        int pageIndex = GetPageIndex(_loginPage);
        if (pageIndex < 0)
        {
            return;
        }

        Page nextPage = _loginPage.NextPage;
        _loginPage.NextPage = _createPtcAccountPage;
        _createPtcAccountPage.NextPage = nextPage;
        _pageSequence.Insert(pageIndex + 1, _createPtcAccountPage);
    }

    private void RemoveCreateAccountPage()
    {
        Page nextPage = _createPtcAccountPage.NextPage;
        (_pageSequence[GetPageIndex(_createPtcAccountPage) - 1] as BasePage).NextPage = nextPage;
        _pageSequence.Remove(_createPtcAccountPage);
    }

    private int GetPageIndex(Page page)
    {
        int index = -1;
        foreach (Page sequencePage in _pageSequence)
        {
            index++;
            if (sequencePage == page)
            {
                return index;
            }
        }

        return -1;
    }

    private void NavigationServiceNavigated(object sender, NavigationEventArgs e)
    {
        BasePage basePage = NavigationService.Content as BasePage;
        PageActionHeader = basePage != null ? basePage.PageActionHeader : null;
        basePage.OnNavigated();
    }

    private void CloseExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        Close();
    }

    private void NextPageExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        if (NavigationService.Content is BasePage basePage)
        {
            basePage.NextPageExecuted(sender, e);
        }
    }

    private void NextPageCanExecute(object sender, CanExecuteRoutedEventArgs e)
    {
        if (NavigationService.Content is BasePage basePage)
        {
            basePage.NextPageCanExecute(sender, e);
        }
    }

    [DllImport("user32.dll")]
    private static extern int SendMessage(nint hWnd, int Msg, int wParam, int lParam);

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    private void MoveWindow(object sender, MouseButtonEventArgs e)
    {
        ReleaseCapture();
        SendMessage(new WindowInteropHelper(this).Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
    }

    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire.LicenseWizard;component/mainwindow.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [DebuggerNonUserCode]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (MainWindow)target;
                break;
            case 3:
                ((CommandBinding)target).Executed += CloseExecuted;
                break;
            case 4:
                ((CommandBinding)target).Executed += NextPageExecuted;
                ((CommandBinding)target).CanExecute += NextPageCanExecute;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }

    [DebuggerNonUserCode]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IStyleConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 2)
        {
            ((Border)target).MouseDown += MoveWindow;
        }
    }
}
