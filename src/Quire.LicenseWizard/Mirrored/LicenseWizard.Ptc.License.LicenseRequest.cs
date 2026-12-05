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
[MessageContract(WrapperName = "LicenseRequest", WrapperNamespace = "https://apps.ptc.com/appserver/LicenseService", IsWrapped = true)]
public partial class LicenseRequest
{
    [MessageBodyMember(Namespace = "https://apps.ptc.com/appserver/LicenseService", Order = 0)]
    [XmlElement(Form = XmlSchemaForm.Unqualified)]
    public licenseRequestMsgV2 LicenseRequestMsg;

    public LicenseRequest()
    {
    }

    public LicenseRequest(licenseRequestMsgV2 LicenseRequestMsg)
    {
        this.LicenseRequestMsg = LicenseRequestMsg;
    }
}
