#nullable disable
#pragma warning disable

using System.CodeDom.Compiler;
using System.ServiceModel;
using System.Threading.Tasks;

namespace Quire.LicenseWizard.Ptc.Account;

[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
[ServiceContract(Namespace = "http://webservices.ptc.com/", ConfigurationName = "Ptc.Account.PtcAccountService")]
public partial interface PtcAccountService
{
    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<createAccountResponse> createAccountAsync(createAccount request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<sendPasswordResetEmailResponse> sendPasswordResetEmailAsync(sendPasswordResetEmail request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<verifyAuthTokenResponse> verifyAuthTokenAsync(verifyAuthToken request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<getAccountDataResponse> getAccountDataAsync(getAccountData request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<isEmailVerifiedResponse> isEmailVerifiedAsync(isEmailVerified request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<setAsUnverifiedSupportResponse> setAsUnverifiedSupportAsync(setAsUnverifiedSupport request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<isPasswordResponse> isPasswordAsync(isPassword request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<getAuthTokenResponse> getAuthTokenAsync(getAuthToken request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<initiateSendVerificationEmailResponse> initiateSendVerificationEmailAsync(initiateSendVerificationEmail request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<isCustomerResponse> isCustomerAsync(isCustomer request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<isPartnerResponse> isPartnerAsync(isPartner request);

    [OperationContract(Action = "", ReplyAction = "*")]
    [XmlSerializerFormat(SupportFaults = true)]
    [ServiceKnownType(typeof(ldapPerson))]
    Task<modifyAccountResponse> modifyAccountAsync(modifyAccount request);
}
