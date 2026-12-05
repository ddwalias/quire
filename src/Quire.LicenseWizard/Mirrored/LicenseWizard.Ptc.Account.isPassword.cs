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
[MessageContract(WrapperName = "isPassword", WrapperNamespace = "http://webservices.ptc.com/", IsWrapped = true)]
public partial class isPassword
{
    [MessageBodyMember(Namespace = "http://webservices.ptc.com/", Order = 0)]
    [XmlElement(Form = XmlSchemaForm.Unqualified)]
    public string uid;

    [MessageBodyMember(Namespace = "http://webservices.ptc.com/", Order = 1)]
    [XmlElement(Form = XmlSchemaForm.Unqualified)]
    public string pw;

    public isPassword()
    {
    }

    public isPassword(string uid, string pw)
    {
        this.uid = uid;
        this.pw = pw;
    }
}
