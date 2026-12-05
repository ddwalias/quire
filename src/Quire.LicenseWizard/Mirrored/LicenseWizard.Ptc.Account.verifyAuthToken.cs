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
[MessageContract(WrapperName = "verifyAuthToken", WrapperNamespace = "http://webservices.ptc.com/", IsWrapped = true)]
public partial class verifyAuthToken
{
    [MessageBodyMember(Namespace = "http://webservices.ptc.com/", Order = 0)]
    [XmlElement(Form = XmlSchemaForm.Unqualified)]
    public string uid;

    [MessageBodyMember(Namespace = "http://webservices.ptc.com/", Order = 1)]
    [XmlElement(Form = XmlSchemaForm.Unqualified)]
    public string token;

    public verifyAuthToken()
    {
    }

    public verifyAuthToken(string uid, string token)
    {
        this.uid = uid;
        this.token = token;
    }
}
