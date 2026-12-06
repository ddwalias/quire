#nullable disable
#pragma warning disable

using System.CodeDom.Compiler;
using System.ServiceModel;
using System.Threading.Tasks;

namespace Quire.LicenseWizard.Ptc.License;

[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
[ServiceContract(Namespace = "https://apps.ptc.com/appserver/LicenseService", ConfigurationName = "Ptc.License.LicenseService")]
public partial interface LicenseService
{
    [OperationContract(IsOneWay = true, Action = "")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(licenseRequestResponseMsg))]
    [ServiceKnownType(typeof(licenseRequestMsg))]
    [ServiceKnownType(typeof(licenseFileRequestResponseMsg))]
    [ServiceKnownType(typeof(licenseFileRequestMsg))]
    [ServiceKnownType(typeof(authenticationResponseMsg))]
    [ServiceKnownType(typeof(authenticationRequestMsg))]
    [ServiceKnownType(typeof(transactionCompleteRequestMsg))]
    Task CustomerLicensingReportAsync(CustomerLicensingReport request);

    [OperationContract(IsOneWay = true, Action = "")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(licenseRequestResponseMsg))]
    [ServiceKnownType(typeof(licenseRequestMsg))]
    [ServiceKnownType(typeof(licenseFileRequestResponseMsg))]
    [ServiceKnownType(typeof(licenseFileRequestMsg))]
    [ServiceKnownType(typeof(authenticationResponseMsg))]
    [ServiceKnownType(typeof(authenticationRequestMsg))]
    [ServiceKnownType(typeof(transactionCompleteRequestMsg))]
    Task TransactionCompleteAsync(TransactionComplete request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(licenseRequestResponseMsg))]
    [ServiceKnownType(typeof(licenseRequestMsg))]
    [ServiceKnownType(typeof(licenseFileRequestResponseMsg))]
    [ServiceKnownType(typeof(licenseFileRequestMsg))]
    [ServiceKnownType(typeof(authenticationResponseMsg))]
    [ServiceKnownType(typeof(authenticationRequestMsg))]
    [ServiceKnownType(typeof(transactionCompleteRequestMsg))]
    Task<AuthenticationResponse> AuthenticationAsync(Authentication request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(licenseRequestResponseMsg))]
    [ServiceKnownType(typeof(licenseRequestMsg))]
    [ServiceKnownType(typeof(licenseFileRequestResponseMsg))]
    [ServiceKnownType(typeof(licenseFileRequestMsg))]
    [ServiceKnownType(typeof(authenticationResponseMsg))]
    [ServiceKnownType(typeof(authenticationRequestMsg))]
    [ServiceKnownType(typeof(transactionCompleteRequestMsg))]
    Task<LicenseFileRequestResponse> LicenseFileRequestAsync(LicenseFileRequest request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(licenseRequestResponseMsg))]
    [ServiceKnownType(typeof(licenseRequestMsg))]
    [ServiceKnownType(typeof(licenseFileRequestResponseMsg))]
    [ServiceKnownType(typeof(licenseFileRequestMsg))]
    [ServiceKnownType(typeof(authenticationResponseMsg))]
    [ServiceKnownType(typeof(authenticationRequestMsg))]
    [ServiceKnownType(typeof(transactionCompleteRequestMsg))]
    Task<LicenseRequestResponse> LicenseRequestAsync(LicenseRequest request);
}
