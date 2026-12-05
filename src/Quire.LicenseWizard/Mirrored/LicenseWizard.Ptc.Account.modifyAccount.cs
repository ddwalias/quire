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
[MessageContract(WrapperName = "modifyAccount", WrapperNamespace = "http://webservices.ptc.com/", IsWrapped = true)]
public partial class modifyAccount
{
    [MessageBodyMember(Namespace = "http://webservices.ptc.com/", Order = 0)]
    [XmlElement(Form = XmlSchemaForm.Unqualified)]
    public ptcAccountRequest accountRequest;

    [MessageBodyMember(Namespace = "http://webservices.ptc.com/", Order = 1)]
    [XmlElement("modificationList", Form = XmlSchemaForm.Unqualified)]
    public attributeModification[] modificationList;

    public modifyAccount()
    {
    }

    public modifyAccount(ptcAccountRequest accountRequest, attributeModification[] modificationList)
    {
        this.accountRequest = accountRequest;
        this.modificationList = modificationList;
    }
}
