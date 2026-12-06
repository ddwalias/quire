#nullable disable
#pragma warning disable

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.Threading.Tasks;
using System.Xml;

namespace Quire.LicenseWizard.Ptc.Account;

[DebuggerStepThrough]
[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
public partial class PtcAccountServiceClient : ClientBase<PtcAccountService>, PtcAccountService
{

    private const string EndpointName = "PtcAccountServicePort";

    private static EndpointAddress GetEndpointAddressFromConfig()
    {
        Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        if (configuration == null || string.IsNullOrEmpty(configuration.FilePath))
        {
            return null;
        }
        try
        {
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(configuration.FilePath);
            new XmlNamespaceManager(xmlDocument.NameTable);
            XmlNode xmlNode = xmlDocument.SelectSingleNode("//configuration/system.serviceModel/client/endpoint[@name='PtcAccountServicePort']");
            if (xmlNode?.Attributes?["address"] != null)
            {
                string value = xmlNode.Attributes["address"].Value;
                if (!string.IsNullOrEmpty(value))
                {
                    return new EndpointAddress(value);
                }
            }
        }
        catch
        {
        }
        return null;
    }

    private static void ConfigureEndpoint(ServiceEndpoint serviceEndpoint, ClientCredentials clientCredentials)
    {
        EndpointAddress endpointAddressFromConfig = GetEndpointAddressFromConfig();
        if (endpointAddressFromConfig != null)
        {
            serviceEndpoint.Address = endpointAddressFromConfig;
        }
    }

    public PtcAccountServiceClient()
        : base(GetDefaultBinding(), GetDefaultEndpointAddress())
    {
        Endpoint.Name = EndpointConfiguration.PtcAccountServicePort.ToString();
        ConfigureEndpoint(Endpoint, ClientCredentials);
    }

    public PtcAccountServiceClient(EndpointConfiguration endpointConfiguration)
        : base(GetBindingForEndpoint(endpointConfiguration), GetEndpointAddress(endpointConfiguration))
    {
        Endpoint.Name = endpointConfiguration.ToString();
        ConfigureEndpoint(Endpoint, ClientCredentials);
    }

    public PtcAccountServiceClient(EndpointConfiguration endpointConfiguration, string remoteAddress)
        : base(GetBindingForEndpoint(endpointConfiguration), new EndpointAddress(remoteAddress))
    {
        Endpoint.Name = endpointConfiguration.ToString();
        ConfigureEndpoint(Endpoint, ClientCredentials);
    }

    public PtcAccountServiceClient(EndpointConfiguration endpointConfiguration, EndpointAddress remoteAddress)
        : base(GetBindingForEndpoint(endpointConfiguration), remoteAddress)
    {
        Endpoint.Name = endpointConfiguration.ToString();
        ConfigureEndpoint(Endpoint, ClientCredentials);
    }

    public PtcAccountServiceClient(Binding binding, EndpointAddress remoteAddress)
        : base(binding, remoteAddress)
    {
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<createAccountResponse> PtcAccountService.createAccountAsync(createAccount request)
    {
        return Channel.createAccountAsync(request);
    }

    public Task<createAccountResponse> createAccountAsync(ptcAccountRequest accountRequest)
    {
        createAccount createAccount2 = new createAccount();
        createAccount2.accountRequest = accountRequest;
        return ((PtcAccountService)this).createAccountAsync(createAccount2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<sendPasswordResetEmailResponse> PtcAccountService.sendPasswordResetEmailAsync(sendPasswordResetEmail request)
    {
        return Channel.sendPasswordResetEmailAsync(request);
    }

    public Task<sendPasswordResetEmailResponse> sendPasswordResetEmailAsync(ptcAccountRequest accountRequest)
    {
        sendPasswordResetEmail sendPasswordResetEmail2 = new sendPasswordResetEmail();
        sendPasswordResetEmail2.accountRequest = accountRequest;
        return ((PtcAccountService)this).sendPasswordResetEmailAsync(sendPasswordResetEmail2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<verifyAuthTokenResponse> PtcAccountService.verifyAuthTokenAsync(verifyAuthToken request)
    {
        return Channel.verifyAuthTokenAsync(request);
    }

    public Task<verifyAuthTokenResponse> verifyAuthTokenAsync(string uid, string token)
    {
        verifyAuthToken verifyAuthToken2 = new verifyAuthToken();
        verifyAuthToken2.uid = uid;
        verifyAuthToken2.token = token;
        return ((PtcAccountService)this).verifyAuthTokenAsync(verifyAuthToken2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<getAccountDataResponse> PtcAccountService.getAccountDataAsync(getAccountData request)
    {
        return Channel.getAccountDataAsync(request);
    }

    public Task<getAccountDataResponse> getAccountDataAsync(ptcAccountRequest accountRequest)
    {
        getAccountData getAccountData2 = new getAccountData();
        getAccountData2.accountRequest = accountRequest;
        return ((PtcAccountService)this).getAccountDataAsync(getAccountData2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<isEmailVerifiedResponse> PtcAccountService.isEmailVerifiedAsync(isEmailVerified request)
    {
        return Channel.isEmailVerifiedAsync(request);
    }

    public Task<isEmailVerifiedResponse> isEmailVerifiedAsync(ptcAccountRequest accountRequest)
    {
        isEmailVerified isEmailVerified2 = new isEmailVerified();
        isEmailVerified2.accountRequest = accountRequest;
        return ((PtcAccountService)this).isEmailVerifiedAsync(isEmailVerified2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<setAsUnverifiedSupportResponse> PtcAccountService.setAsUnverifiedSupportAsync(setAsUnverifiedSupport request)
    {
        return Channel.setAsUnverifiedSupportAsync(request);
    }

    public Task<setAsUnverifiedSupportResponse> setAsUnverifiedSupportAsync(ptcAccountRequest accountRequest)
    {
        setAsUnverifiedSupport setAsUnverifiedSupport2 = new setAsUnverifiedSupport();
        setAsUnverifiedSupport2.accountRequest = accountRequest;
        return ((PtcAccountService)this).setAsUnverifiedSupportAsync(setAsUnverifiedSupport2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<isPasswordResponse> PtcAccountService.isPasswordAsync(isPassword request)
    {
        return Channel.isPasswordAsync(request);
    }

    public Task<isPasswordResponse> isPasswordAsync(string uid, string pw)
    {
        isPassword isPassword2 = new isPassword();
        isPassword2.uid = uid;
        isPassword2.pw = pw;
        return ((PtcAccountService)this).isPasswordAsync(isPassword2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<getAuthTokenResponse> PtcAccountService.getAuthTokenAsync(getAuthToken request)
    {
        return Channel.getAuthTokenAsync(request);
    }

    public Task<getAuthTokenResponse> getAuthTokenAsync(string uid, string pw)
    {
        getAuthToken getAuthToken2 = new getAuthToken();
        getAuthToken2.uid = uid;
        getAuthToken2.pw = pw;
        return ((PtcAccountService)this).getAuthTokenAsync(getAuthToken2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<initiateSendVerificationEmailResponse> PtcAccountService.initiateSendVerificationEmailAsync(initiateSendVerificationEmail request)
    {
        return Channel.initiateSendVerificationEmailAsync(request);
    }

    public Task<initiateSendVerificationEmailResponse> initiateSendVerificationEmailAsync(ptcAccountRequest accountRequest)
    {
        initiateSendVerificationEmail initiateSendVerificationEmail2 = new initiateSendVerificationEmail();
        initiateSendVerificationEmail2.accountRequest = accountRequest;
        return ((PtcAccountService)this).initiateSendVerificationEmailAsync(initiateSendVerificationEmail2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<isCustomerResponse> PtcAccountService.isCustomerAsync(isCustomer request)
    {
        return Channel.isCustomerAsync(request);
    }

    public Task<isCustomerResponse> isCustomerAsync(ptcAccountRequest accountRequest)
    {
        isCustomer isCustomer2 = new isCustomer();
        isCustomer2.accountRequest = accountRequest;
        return ((PtcAccountService)this).isCustomerAsync(isCustomer2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<isPartnerResponse> PtcAccountService.isPartnerAsync(isPartner request)
    {
        return Channel.isPartnerAsync(request);
    }

    public Task<isPartnerResponse> isPartnerAsync(ptcAccountRequest accountRequest)
    {
        isPartner isPartner2 = new isPartner();
        isPartner2.accountRequest = accountRequest;
        return ((PtcAccountService)this).isPartnerAsync(isPartner2);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<modifyAccountResponse> PtcAccountService.modifyAccountAsync(modifyAccount request)
    {
        return Channel.modifyAccountAsync(request);
    }

    public Task<modifyAccountResponse> modifyAccountAsync(ptcAccountRequest accountRequest, attributeModification[] modificationList)
    {
        modifyAccount modifyAccount2 = new modifyAccount();
        modifyAccount2.accountRequest = accountRequest;
        modifyAccount2.modificationList = modificationList;
        return ((PtcAccountService)this).modifyAccountAsync(modifyAccount2);
    }

    public new virtual Task OpenAsync()
    {
        return Task.Factory.FromAsync(((ICommunicationObject)this).BeginOpen((AsyncCallback)null, (object)null), ((ICommunicationObject)this).EndOpen);
    }

    private static Binding GetBindingForEndpoint(EndpointConfiguration endpointConfiguration)
    {
        if (endpointConfiguration == EndpointConfiguration.PtcAccountServicePort)
        {
            return new BasicHttpBinding
            {
                MaxBufferSize = int.MaxValue,
                ReaderQuotas = XmlDictionaryReaderQuotas.Max,
                MaxReceivedMessageSize = 2147483647L,
                AllowCookies = true,
                Security =
                {
                    Mode = BasicHttpSecurityMode.Transport
                }
            };
        }
        // Release IL calls String.Format here; the original was compiled without the interpolated-string handler.
        throw new InvalidOperationException(string.Format("Could not find endpoint with name '{0}'.", endpointConfiguration));
    }

    private static EndpointAddress GetEndpointAddress(EndpointConfiguration endpointConfiguration)
    {
        if (endpointConfiguration == EndpointConfiguration.PtcAccountServicePort)
        {
            return new EndpointAddress("https://apps.ptc.com/accountServices/PtcAccountService");
        }
        // Release IL calls String.Format here; the original was compiled without the interpolated-string handler.
        throw new InvalidOperationException(string.Format("Could not find endpoint with name '{0}'.", endpointConfiguration));
    }

    private static Binding GetDefaultBinding()
    {
        return GetBindingForEndpoint(EndpointConfiguration.PtcAccountServicePort);
    }

    private static EndpointAddress GetDefaultEndpointAddress()
    {
        return GetEndpointAddress(EndpointConfiguration.PtcAccountServicePort);
    }
}
