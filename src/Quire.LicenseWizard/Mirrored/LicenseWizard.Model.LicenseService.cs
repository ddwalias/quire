#nullable disable
#pragma warning disable

using System;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Windows;

namespace Quire.LicenseWizard.Model;

public partial class LicenseService
{
    public LicenseService()
    {
        IsComplete = false;
    }

    public ResourceDictionary Resources { get; set; }

    public string CurrentAction
    {
        get
        {
            return _currentAction;
        }
        set
        {
            _currentAction = value;
            FirePropertyChanged("CurrentAction");
        }
    }

    public int ProgressPercentage
    {
        get
        {
            return _progressPercentage;
        }
        set
        {
            _progressPercentage = value;
            FirePropertyChanged("ProgressPercentage");
        }
    }

    public string LicenseText
    {
        get
        {
            return _licenseText;
        }
        set
        {
            _licenseText = value;
            FirePropertyChanged("LicenseText");
        }
    }

    public bool IsComplete
    {
        get
        {
            return _isComplete;
        }
        set
        {
            _isComplete = value;
            FirePropertyChanged("IsComplete");
        }
    }

    public string ErrorMessage
    {
        get
        {
            return _errorMessage;
        }
        set
        {
            _errorMessage = value;
            FirePropertyChanged("ErrorMessage");
            FirePropertyChanged("HasError");
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool IsBusy
    {
        get
        {
            if (_backgroundWorker == null)
            {
                return false;
            }
            return _backgroundWorker.IsBusy;
        }
    }

    public void BeginGetLicense(CollectedData data)
    {
        StartBackgroundWork(data, GetLicenseWorkerTask);
    }

    private void StartBackgroundWork(CollectedData data, DoWorkEventHandler work)
    {
        ErrorMessage = null;
        IsComplete = false;
        ProgressPercentage = 0;
        CurrentAction = null;
        LicenseText = null;
        _backgroundWorker = new BackgroundWorker();
        _backgroundWorker.DoWork += work;
        _backgroundWorker.ProgressChanged += WorkerProgressChanged;
        _backgroundWorker.RunWorkerCompleted += WorkerTaskCompleted;
        _backgroundWorker.RunWorkerAsync(data);
        FirePropertyChanged("IsBusy");
    }

    public void BeginCheckCredentials(CollectedData data)
    {
        StartBackgroundWork(data, CheckCredentialsWorkerTask);
    }

    public void BeginCreateAccount(CollectedData data)
    {
        StartBackgroundWork(data, CreateAccountWorkerTask);
    }

    public void Cancel()
    {
        _backgroundWorker.CancelAsync();
    }

    public event PropertyChangedEventHandler PropertyChanged;

    private void CreateAccountWorkerTask(object sender, DoWorkEventArgs arguments)
    {
        BackgroundWorker backgroundWorker = sender as BackgroundWorker;
        CollectedData collectedData = arguments.Argument as CollectedData;
        AccountServiceHelper accountServiceHelper = new AccountServiceHelper(Resources);
        backgroundWorker.ReportProgress(-1, Resources["action.create.account"]);
        if (CancelCheck(backgroundWorker, arguments))
        {
            return;
        }
        accountServiceHelper.CreateAccount(new AccountInfo
        {
            FirstName = collectedData.FirstName,
            LastName = collectedData.LastName,
            EMail = collectedData.Username,
            Password = collectedData.Password,
            Title = collectedData.Title,
            Company = collectedData.Company,
            Address = collectedData.Address,
            City = collectedData.City,
            State = collectedData.State,
            ZipCode = collectedData.ZipCode,
            Country = collectedData.Country,
            Phone = collectedData.Phone,
            IsStudent = collectedData.IsStudent
        });
        if (CancelCheck(backgroundWorker, arguments))
        {
            return;
        }
        backgroundWorker.ReportProgress(100, "Done.");
    }

    private const string TRIALCODE = "00000000EXPRESS12TRIAL";

    private void GetLicenseWorkerTask(object sender, DoWorkEventArgs arguments)
    {
        BackgroundWorker backgroundWorker = sender as BackgroundWorker;
        CollectedData collectedData = arguments.Argument as CollectedData;
        LicenseServiceHelper licenseServiceHelper = new LicenseServiceHelper(Resources);
        int progress = 0;
        if (CancelCheck(backgroundWorker, arguments))
        {
            return;
        }
        backgroundWorker.ReportProgress(progress, Resources["action.authenticate"]);
        string products = string.Join(", ", collectedData.InstalledProducts.Select((ProductInfo product) => product.FullName).ToArray());
        try
        {
            if (!collectedData.IsTrialRequest && collectedData.ProductCode.StartsWithX)
            {
                licenseServiceHelper.InitializeParameters(collectedData.Username, collectedData.Password, collectedData.ProductCode.CustomerNumber, collectedData.ProductCode.SON, collectedData.HostId, collectedData.IsHomeUse, singleUserUpgrade: true, "0000000000000000000000", products);
            }
            else
            {
                licenseServiceHelper.InitializeParametersForSpecalEditions(collectedData.Username, collectedData.Password, collectedData.IsTrialRequest ? "00000000EXPRESS12TRIAL" : collectedData.ProductCode.Code, collectedData.HostId, products);
            }
            licenseServiceHelper.Authenticate();
            progress += 25;
            if (CancelCheck(backgroundWorker, arguments))
            {
                return;
            }
            backgroundWorker.ReportProgress(progress, Resources["action.request.license"]);
            string text;
            int expectedSeconds = licenseServiceHelper.RequestLicense();
            int attemptsLeft = 5;
            text = null;
            while (text == null && attemptsLeft > 0)
            {
                for (int tick = 0; tick < expectedSeconds * 2; tick++)
                {
                    if (CancelCheck(backgroundWorker, arguments))
                    {
                        return;
                    }
                    backgroundWorker.ReportProgress(progress, Resources["action.retrieve.license"]);
                    Thread.Sleep(500);
                    if (progress < 85)
                    {
                        progress += 2;
                    }
                }
                text = licenseServiceHelper.GetLicenseFile();
                if (CancelCheck(backgroundWorker, arguments))
                {
                    return;
                }
                backgroundWorker.ReportProgress(progress, Resources["action.retrieve.license"]);
                attemptsLeft--;
            }
            if (text == null)
            {
                throw new LicenseServiceException((string)Resources["error.service.no.response"]);
            }
            progress = 85;
            if (CancelCheck(backgroundWorker, arguments))
            {
                return;
            }
            backgroundWorker.ReportProgress(progress, Resources["action.report.request"]);
            licenseServiceHelper.LogRequest();
            progress = 95;
            if (CancelCheck(backgroundWorker, arguments))
            {
                return;
            }

            backgroundWorker.ReportProgress(progress, Resources["action.close.request"]);
            licenseServiceHelper.CloseRequest();
            progress = 100;
            if (CancelCheck(backgroundWorker, arguments))
            {
                return;
            }

            arguments.Result = text;
            backgroundWorker.ReportProgress(progress, Resources["action.done"]);
        }
        catch (Exception)
        {
            try
            {
                licenseServiceHelper.LogRequest();
                licenseServiceHelper.CloseRequest();
            }
            catch (Exception)
            {
            }
            throw;
        }
    }

    private void CheckCredentialsWorkerTask(object sender, DoWorkEventArgs arguments)
    {
        BackgroundWorker backgroundWorker = sender as BackgroundWorker;
        CollectedData collectedData = arguments.Argument as CollectedData;
        AccountServiceHelper accountServiceHelper = new AccountServiceHelper(Resources);
        backgroundWorker.ReportProgress(-1, Resources["action.authenticate"]);
        if (CancelCheck(backgroundWorker, arguments))
        {
            return;
        }
        if (!accountServiceHelper.VerifyAccount(collectedData.Username, collectedData.Password))
        {
            if (CancelCheck(backgroundWorker, arguments))
            {
                return;
            }
            throw new LicenseServiceException(Resources["error.authentication"] as string);
        }
        if (CancelCheck(backgroundWorker, arguments))
        {
            return;
        }
        backgroundWorker.ReportProgress(100, Resources["action.done"]);
    }

    private void DummyWorkerTask(object sender, DoWorkEventArgs arguments)
    {
        BackgroundWorker backgroundWorker = sender as BackgroundWorker;
        backgroundWorker.ReportProgress(0, "Doing stuff...");
        for (int i = 0; i < 10; i++)
        {
            Thread.Sleep(200);
            backgroundWorker.ReportProgress(10 * i, string.Format("Doing stuff ({0}% complete)...", 10 * i));
            if (CancelCheck(backgroundWorker, arguments))
            {
                return;
            }
        }
        if (random.Next(2) > 0)
        {
            throw new LicenseServiceException("Tough luck!");
        }
        if (CancelCheck(backgroundWorker, arguments))
        {
            return;
        }
        backgroundWorker.ReportProgress(100, "Done.");
    }

    private void WorkerProgressChanged(object sender, ProgressChangedEventArgs arguments)
    {
        CurrentAction = arguments.UserState as string;
        ProgressPercentage = arguments.ProgressPercentage;
    }

    private void WorkerTaskCompleted(object sender, RunWorkerCompletedEventArgs arguments)
    {
        if (arguments.Cancelled)
        {
            string errorMessage = Resources["action.cancelled"] as string;
            CurrentAction = errorMessage;
            ErrorMessage = errorMessage;
        }
        else if (arguments.Error != null)
        {
            CurrentAction = Resources["action.error"] as string;
            ErrorMessage = arguments.Error.Message;
        }
        else
        {
            LicenseText = (string)arguments.Result;
            ErrorMessage = null;
            IsComplete = true;
        }
        FirePropertyChanged("IsBusy");
    }

    private void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    private bool CancelCheck(BackgroundWorker worker, DoWorkEventArgs arguments)
    {
        if (worker.CancellationPending)
        {
            arguments.Cancel = true;
            worker.ReportProgress(0, Resources["action.cancelled"]);
            return true;
        }
        return false;
    }

    private static readonly Random random = new Random();

    private BackgroundWorker _backgroundWorker;

    private string _currentAction;

    private int _progressPercentage;

    private string _licenseText;

    private bool _isComplete;

    private string _errorMessage;

}
