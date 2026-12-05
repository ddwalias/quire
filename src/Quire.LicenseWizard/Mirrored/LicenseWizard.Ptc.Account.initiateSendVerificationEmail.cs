#nullable disable
#pragma warning disable

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Quire.LicenseWizard.Ptc.Account;

[DebuggerStepThrough]
[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
[MessageContract(WrapperName = "initiateSendVerificationEmail", WrapperNamespace = "http://webservices.ptc.com/", IsWrapped = true)]
public partial class initiateSendVerificationEmail
{
    [MessageBodyMember(Namespace = "http://webservices.ptc.com/", Order = 0)]
    [XmlElement(Form = XmlSchemaForm.Unqualified)]
    public ptcAccountRequest accountRequest;

    public initiateSendVerificationEmail()
    {
    }

    public initiateSendVerificationEmail(ptcAccountRequest accountRequest)
    {
        this.accountRequest = accountRequest;
    }
}
