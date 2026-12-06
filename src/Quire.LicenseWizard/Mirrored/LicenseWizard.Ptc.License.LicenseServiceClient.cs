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

namespace Quire.LicenseWizard.Ptc.License;

[DebuggerStepThrough]
[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
public partial class LicenseServiceClient : ClientBase<LicenseService>, LicenseService
{

    private const string EndpointName = "LicenseServicePort";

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
            XmlNode xmlNode = xmlDocument.SelectSingleNode("//configuration/system.serviceModel/client/endpoint[@name='LicenseServicePort']");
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

    public LicenseServiceClient()
        : base(GetDefaultBinding(), GetDefaultEndpointAddress())
    {
        Endpoint.Name = EndpointConfiguration.LicenseServicePort.ToString();
        ConfigureEndpoint(Endpoint, ClientCredentials);
    }

    public LicenseServiceClient(EndpointConfiguration endpointConfiguration)
        : base(GetBindingForEndpoint(endpointConfiguration), GetEndpointAddress(endpointConfiguration))
    {
        Endpoint.Name = endpointConfiguration.ToString();
        ConfigureEndpoint(Endpoint, ClientCredentials);
    }

    public LicenseServiceClient(EndpointConfiguration endpointConfiguration, string remoteAddress)
        : base(GetBindingForEndpoint(endpointConfiguration), new EndpointAddress(remoteAddress))
    {
        Endpoint.Name = endpointConfiguration.ToString();
        ConfigureEndpoint(Endpoint, ClientCredentials);
    }

    public LicenseServiceClient(EndpointConfiguration endpointConfiguration, EndpointAddress remoteAddress)
        : base(GetBindingForEndpoint(endpointConfiguration), remoteAddress)
    {
        Endpoint.Name = endpointConfiguration.ToString();
        ConfigureEndpoint(Endpoint, ClientCredentials);
    }

    public LicenseServiceClient(Binding binding, EndpointAddress remoteAddress)
        : base(binding, remoteAddress)
    {
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task LicenseService.CustomerLicensingReportAsync(CustomerLicensingReport request)
    {
        return Channel.CustomerLicensingReportAsync(request);
    }

    public Task CustomerLicensingReportAsync(customerLicensingReportRequestMsgV2 CustomerLicensingReportRequestMsg)
    {
        CustomerLicensingReport customerLicensingReport = new CustomerLicensingReport();
        customerLicensingReport.CustomerLicensingReportRequestMsg = CustomerLicensingReportRequestMsg;
        return ((LicenseService)this).CustomerLicensingReportAsync(customerLicensingReport);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task LicenseService.TransactionCompleteAsync(TransactionComplete request)
    {
        return Channel.TransactionCompleteAsync(request);
    }

    public Task TransactionCompleteAsync(transactionCompleteRequestMsgV2 TransactionCompleteRequestMsg)
    {
        TransactionComplete transactionComplete = new TransactionComplete();
        transactionComplete.TransactionCompleteRequestMsg = TransactionCompleteRequestMsg;
        return ((LicenseService)this).TransactionCompleteAsync(transactionComplete);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<AuthenticationResponse> LicenseService.AuthenticationAsync(Authentication request)
    {
        return Channel.AuthenticationAsync(request);
    }

    public Task<AuthenticationResponse> AuthenticationAsync(authenticationRequestMsgV2 AuthenticationRequestMsg)
    {
        Authentication authentication = new Authentication();
        authentication.AuthenticationRequestMsg = AuthenticationRequestMsg;
        return ((LicenseService)this).AuthenticationAsync(authentication);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<LicenseFileRequestResponse> LicenseService.LicenseFileRequestAsync(LicenseFileRequest request)
    {
        return Channel.LicenseFileRequestAsync(request);
    }

    public Task<LicenseFileRequestResponse> LicenseFileRequestAsync(licenseFileRequestMsgV2 LicenseFileRequestMsg)
    {
        LicenseFileRequest licenseFileRequest = new LicenseFileRequest();
        licenseFileRequest.LicenseFileRequestMsg = LicenseFileRequestMsg;
        return ((LicenseService)this).LicenseFileRequestAsync(licenseFileRequest);
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    Task<LicenseRequestResponse> LicenseService.LicenseRequestAsync(LicenseRequest request)
    {
        return Channel.LicenseRequestAsync(request);
    }

    public Task<LicenseRequestResponse> LicenseRequestAsync(licenseRequestMsgV2 LicenseRequestMsg)
    {
        LicenseRequest licenseRequest = new LicenseRequest();
        licenseRequest.LicenseRequestMsg = LicenseRequestMsg;
        return ((LicenseService)this).LicenseRequestAsync(licenseRequest);
    }

    public new virtual Task OpenAsync()
    {
        return Task.Factory.FromAsync(((ICommunicationObject)this).BeginOpen((AsyncCallback)null, (object)null), ((ICommunicationObject)this).EndOpen);
    }

    private static Binding GetBindingForEndpoint(EndpointConfiguration endpointConfiguration)
    {
        if (endpointConfiguration == EndpointConfiguration.LicenseServicePort)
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
        if (endpointConfiguration == EndpointConfiguration.LicenseServicePort)
        {
            return new EndpointAddress("https://apps.ptc.com/external/LicenseService");
        }
        // Release IL calls String.Format here; the original was compiled without the interpolated-string handler.
        throw new InvalidOperationException(string.Format("Could not find endpoint with name '{0}'.", endpointConfiguration));
    }

    private static Binding GetDefaultBinding()
    {
        return GetBindingForEndpoint(EndpointConfiguration.LicenseServicePort);
    }

    private static EndpointAddress GetDefaultEndpointAddress()
    {
        return GetEndpointAddress(EndpointConfiguration.LicenseServicePort);
    }
}
