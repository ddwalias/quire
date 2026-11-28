#nullable disable
#pragma warning disable

using System.ComponentModel;
using Quire.License;
using Quire.QualityAgentManager;
using Quire.Services;
using Quire.Properties;

namespace Quire;

public partial class OptOutQualityAgentHandler
{
    private readonly ILicenseManager _licenseManager;

    private readonly Settings _settings;

    private readonly IQualityAgentManager _qualityAgentManager;

    private bool _isReportSendingEnabled = true;

    private bool _disableQualityAgentManager;

    public bool IsReportSendingEnabled
    {
        get
        {
            return _isReportSendingEnabled;
        }
        private set
        {
            _isReportSendingEnabled = value;
            if (!DisableQualityAgentManager)
            {
                _qualityAgentManager.IsReportSendingEnabled = _isReportSendingEnabled;
            }
        }
    }

    public bool DisableQualityAgentManager
    {
        private get
        {
            return _disableQualityAgentManager;
        }
        set
        {
            _disableQualityAgentManager = value;
            if (_disableQualityAgentManager)
            {
                _qualityAgentManager.IsReportSendingEnabled = false;
            }
            else
            {
                _qualityAgentManager.IsReportSendingEnabled = IsReportSendingEnabled;
            }
        }
    }

    public OptOutQualityAgentHandler(IQualityAgentManager qualityAgentManager)
    {
        _licenseManager = Quire.License.LicenseManager.Instance;
        _settings = Settings.Default;
        _qualityAgentManager = qualityAgentManager;
        UpdateIsReportSendingEnabled();
        BindToPropertyChange();
    }

    private void BindToPropertyChange()
    {
        _licenseManager.PropertyChanged += OnPropertyChanged;
        _settings.PropertyChanged += OnPropertyChanged;
    }

    private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if ((sender == _licenseManager && e.PropertyName == "LicenseType") || (sender == _licenseManager && e.PropertyName == "IsEngNbPlus") || (sender == _licenseManager && e.PropertyName == "IsEngNb") || (sender == _settings && e.PropertyName == "OptOutQualityAgent"))
        {
            UpdateIsReportSendingEnabled();
        }
    }

    [global::Quire.Mirror.MirrorStub, global::Quire.Mirror.MirrorBlocked("Mathcad materializes the second licence-type comparison as a bool (ceq/ldc.i4.0/ceq) inside the && chain; Roslyn branches on it")]
    private void UpdateIsReportSendingEnabled() => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
