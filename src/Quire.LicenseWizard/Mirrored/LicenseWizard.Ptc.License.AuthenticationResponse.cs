#nullable disable
#pragma warning disable

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Quire.LicenseWizard.Ptc.License;

[DebuggerStepThrough]
[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
[MessageContract(WrapperName = "AuthenticationResponse", WrapperNamespace = "https://apps.ptc.com/appserver/LicenseService", IsWrapped = true)]
public partial class AuthenticationResponse
{
    [MessageBodyMember(Namespace = "https://apps.ptc.com/appserver/LicenseService", Order = 0)]
    [XmlElement(Form = XmlSchemaForm.Unqualified)]
    public authenticationResponseMsgV2 AuthenticationResponseMsg;

    public AuthenticationResponse()
    {
    }

    public AuthenticationResponse(authenticationResponseMsgV2 AuthenticationResponseMsg)
    {
        this.AuthenticationResponseMsg = AuthenticationResponseMsg;
    }
}
