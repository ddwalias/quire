#nullable disable
#pragma warning disable

using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Windows;
using Quire.LicenseWizard.Ptc.License;

namespace Quire.LicenseWizard.Model;

public partial class LicenseServiceHelper
{
    private LicenseServiceClient _licenseServiceclient;

    private static readonly string REQUESTORID = "c69fd823444fd913dd44fb842b7f7795";

    private static readonly string VERSION = "2";

    private static readonly string REQUESTSRC = "MATHCAD";

    private static readonly string REQUESTSRC_PRODUCTCODE = "TRIAL-MATHCAD";

    private string _username;

    private SecureString _password;

    private string _customerNumber;

    private string _son;

    private string _productCode;

    private string _hostId;

    private bool _homeUse;

    private bool _singleUserUpgrade;

    private string _priorProductCode;

    private string _products;

    private string _locale;

    private string _autheticationId;

    private string _requestId;

    private string _status;

    private string _messageCode;

    private string _messageText;

    private string _messageUrl;

    private string _messageParameters;

    private int _pollIntervalSeconds;

    private string _licenseFileText;

    public LicenseServiceHelper(ResourceDictionary resources)
        : this(null, resources)
    {
    }

    public LicenseServiceHelper(string url, ResourceDictionary resources)
    {
        Resources = resources;
        if (url != null)
        {
            BasicHttpBinding binding = new BasicHttpBinding();
            EndpointAddress remoteAddress = new EndpointAddress(url);
            _licenseServiceclient = new LicenseServiceClient(binding, remoteAddress);
        }
        else
        {
            _licenseServiceclient = new LicenseServiceClient(LicenseServiceClient.EndpointConfiguration.LicenseServicePort);
        }
    }

    private ResourceDictionary Resources { get; set; }

    public void InitializeParameters(string username, SecureString password, string customerNumber, string son, string hostId, bool homeUse, bool singleUserUpgrade, string priorProductCode, string products)
    {
        _username = username;
        _password = password;
        _customerNumber = customerNumber;
        _son = son;
        _hostId = hostId;
        _homeUse = homeUse;
        _singleUserUpgrade = singleUserUpgrade;
        _priorProductCode = priorProductCode;
        _products = products;
        _locale = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLower();
        _productCode = null;
    }

    public void InitializeParametersForSpecalEditions(string username, SecureString password, string productCode, string hostId, string products)
    {
        _username = username;
        _password = password;
        _productCode = productCode;
        _hostId = hostId;
        _products = products;
        _locale = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLower();
        _customerNumber = null;
        _son = null;
        _hostId = hostId;
        _homeUse = false;
        _singleUserUpgrade = false;
        _priorProductCode = null;
    }

    public void Authenticate()
    {
        Authentication authentication = new Authentication();
        authenticationRequestMsgV2 authenticationRequest = new authenticationRequestMsgV2();
        if (string.IsNullOrEmpty(_son))
        {
            authenticationRequest.requestorid = REQUESTORID;
            authenticationRequest.requestsrc = REQUESTSRC_PRODUCTCODE;
            authenticationRequest.version = VERSION;
            authenticationRequest.username = _username;
            authenticationRequest.password = ConvertToUnsecureString(_password);
            authenticationRequest.custnum = null;
            authenticationRequest.currententitlementtype = "PRODUCTCODE";
            authenticationRequest.currententitlementvalue = _productCode;
            authenticationRequest.licensetype = "L";
            authenticationRequest.locale = _locale;
            authenticationRequest.upgradeneeded = "N";
        }
        else
        {
            authenticationRequest.requestorid = REQUESTORID;
            authenticationRequest.requestsrc = REQUESTSRC;
            authenticationRequest.version = VERSION;
            authenticationRequest.username = _username;
            authenticationRequest.password = ConvertToUnsecureString(_password);
            authenticationRequest.custnum = _customerNumber;
            authenticationRequest.currententitlementtype = "SON";
            authenticationRequest.currententitlementvalue = _son;
            authenticationRequest.licensetype = (_homeUse ? "H" : "L");
            authenticationRequest.locale = _locale;
            authenticationRequest.upgradeneeded = "Y";
        }

        authentication.AuthenticationRequestMsg = authenticationRequest;
        AuthenticationResponse result = _licenseServiceclient.AuthenticationAsync(authentication.AuthenticationRequestMsg).Result;
        if (result.AuthenticationResponseMsg != null)
        {
            _status = result.AuthenticationResponseMsg.status;
            _messageCode = result.AuthenticationResponseMsg.msgcode;
            _messageText = result.AuthenticationResponseMsg.msgtext;
            _messageUrl = result.AuthenticationResponseMsg.url;
            _autheticationId = result.AuthenticationResponseMsg.authid;
            _messageParameters = result.AuthenticationResponseMsg.parameters;
        }
        else
        {
            ThrowServiceNotAvailable();
        }

        if (_status == "E")
        {
            throw new LicenseServiceException(_messageText);
        }
    }

    public int RequestLicense()
    {
        LicenseRequest licenseRequest = new LicenseRequest();
        licenseRequestMsgV2 licenseRequestMsg = new licenseRequestMsgV2();
        if (string.IsNullOrEmpty(_son))
        {
            licenseRequestMsg.requestorid = REQUESTORID;
            licenseRequestMsg.requestsrc = REQUESTSRC_PRODUCTCODE;
            licenseRequestMsg.version = VERSION;
            licenseRequestMsg.authid = _autheticationId;
            licenseRequestMsg.hardwaretype = "PTC HOST ID";
            licenseRequestMsg.hardwareid = _hostId;
            licenseRequestMsg.username = _username;
            licenseRequestMsg.currententitlementtype = "PRODUCTCODE";
            licenseRequestMsg.currententitlementvalue = _productCode;
            licenseRequestMsg.licensetype = "L";
            licenseRequestMsg.productfamily = "MCP";
            licenseRequestMsg.upgradeflag = "N";
            licenseRequestMsg.priorproductcode = null;
            licenseRequestMsg.locale = _locale;
        }
        else
        {
            licenseRequestMsg.requestorid = REQUESTORID;
            licenseRequestMsg.requestsrc = REQUESTSRC;
            licenseRequestMsg.version = VERSION;
            licenseRequestMsg.authid = _autheticationId;
            licenseRequestMsg.hardwaretype = "PTC HOST ID";
            licenseRequestMsg.hardwareid = _hostId;
            licenseRequestMsg.username = _username;
            licenseRequestMsg.currententitlementtype = "SON";
            licenseRequestMsg.currententitlementvalue = _son;
            licenseRequestMsg.licensetype = (_homeUse ? "H" : "L");
            licenseRequestMsg.productfamily = "MCP";
            licenseRequestMsg.upgradeflag = (_singleUserUpgrade ? "Y" : "N");
            licenseRequestMsg.priorproductcode = (_singleUserUpgrade ? _priorProductCode : null);
            licenseRequestMsg.locale = _locale;
        }

        licenseRequest.LicenseRequestMsg = licenseRequestMsg;
        LicenseRequestResponse result = _licenseServiceclient.LicenseRequestAsync(licenseRequest.LicenseRequestMsg).Result;
        if (result.LicenseRequestResponseMsg != null)
        {
            _status = result.LicenseRequestResponseMsg.status;
            _messageCode = result.LicenseRequestResponseMsg.msgcode;
            _messageText = result.LicenseRequestResponseMsg.msgtext;
            _messageUrl = result.LicenseRequestResponseMsg.url;
            _messageParameters = result.LicenseRequestResponseMsg.parameters;
            _requestId = result.LicenseRequestResponseMsg.requestid;
            try
            {
                _pollIntervalSeconds = int.Parse(result.LicenseRequestResponseMsg.pollinterval);
            }
            catch (Exception)
            {
                _pollIntervalSeconds = 0;
            }
        }
        else
        {
            ThrowServiceNotAvailable();
        }

        if (_status == "E")
        {
            throw new LicenseServiceException(_messageText);
        }

        return _pollIntervalSeconds;
    }

    public string GetLicenseFile()
    {
        LicenseFileRequest licenseFileRequest = new LicenseFileRequest();
        licenseFileRequestMsgV2 fileRequestMsg = new licenseFileRequestMsgV2();
        fileRequestMsg.requestorid = REQUESTORID;
        fileRequestMsg.requestsrc = (string.IsNullOrEmpty(_son) ? REQUESTSRC_PRODUCTCODE : REQUESTSRC);
        fileRequestMsg.version = VERSION;
        fileRequestMsg.authid = _autheticationId;
        fileRequestMsg.requestid = _requestId;
        fileRequestMsg.locale = _locale;
        licenseFileRequest.LicenseFileRequestMsg = fileRequestMsg;
        LicenseFileRequestResponse result = _licenseServiceclient.LicenseFileRequestAsync(licenseFileRequest.LicenseFileRequestMsg).Result;
        if (result.LicenseFileRequestResponseMsg != null)
        {
            _status = result.LicenseFileRequestResponseMsg.status;
            _messageCode = result.LicenseFileRequestResponseMsg.msgcode;
            _messageText = result.LicenseFileRequestResponseMsg.msgtext;
            _messageUrl = result.LicenseFileRequestResponseMsg.url;
            _messageParameters = result.LicenseFileRequestResponseMsg.parameters;
            _licenseFileText = result.LicenseFileRequestResponseMsg.licensefile;
        }
        else
        {
            ThrowServiceNotAvailable();
        }

        if (_status == "E")
        {
            throw new LicenseServiceException(_messageText);
        }

        if (_status == "S")
        {
            return _licenseFileText;
        }

        return null;
    }

    public void CloseRequest()
    {
        TransactionComplete transactionComplete = new TransactionComplete();
        transactionCompleteRequestMsgV2 transactionCompleteMsg = new transactionCompleteRequestMsgV2();
        transactionCompleteMsg.requestorid = REQUESTORID;
        transactionCompleteMsg.requestsrc = (string.IsNullOrEmpty(_son) ? REQUESTSRC_PRODUCTCODE : REQUESTSRC);
        transactionCompleteMsg.version = VERSION;
        transactionCompleteMsg.authid = _autheticationId;
        transactionCompleteMsg.requestid = _requestId;
        transactionComplete.TransactionCompleteRequestMsg = transactionCompleteMsg;
        _licenseServiceclient.TransactionCompleteAsync(transactionComplete.TransactionCompleteRequestMsg);
    }

    public void LogRequest()
    {
        if (_autheticationId != null)
        {
            CustomerLicensingReport customerLicensingReport = new CustomerLicensingReport();
            customerLicensingReportRequestMsgV2 customerLicensingMsg = new customerLicensingReportRequestMsgV2();
            customerLicensingMsg.requestorid = REQUESTORID;
            customerLicensingMsg.requestsrc = (string.IsNullOrEmpty(_son) ? REQUESTSRC_PRODUCTCODE : REQUESTSRC);
            customerLicensingMsg.version = VERSION;
            customerLicensingMsg.authid = _autheticationId;
            customerLicensingMsg.requestid = _requestId;
            customerLicensingMsg.attribute1 = _products;
            customerLicensingReport.CustomerLicensingReportRequestMsg = customerLicensingMsg;
            _licenseServiceclient.CustomerLicensingReportAsync(customerLicensingReport.CustomerLicensingReportRequestMsg);
        }
    }

    private void ThrowServiceNotAvailable()
    {
        _status = "E";
        _messageCode = "error.service.not.available";
        _messageText = Resources[_messageCode] as string;
        _messageUrl = null;
        _messageParameters = null;
        throw new LicenseServiceException(_messageText);
    }

    private static string ConvertToUnsecureString(SecureString securePassword)
    {
        if (securePassword == null)
        {
            throw new ArgumentNullException("securePassword");
        }

        nint unmanagedString = IntPtr.Zero;
        try
        {
            unmanagedString = Marshal.SecureStringToGlobalAllocUnicode(securePassword);
            return Marshal.PtrToStringUni(unmanagedString);
        }
        finally
        {
            Marshal.ZeroFreeGlobalAllocUnicode(unmanagedString);
        }
    }
}
