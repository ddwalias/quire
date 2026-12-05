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
[MessageContract(WrapperName = "LicenseFileRequest", WrapperNamespace = "https://apps.ptc.com/appserver/LicenseService", IsWrapped = true)]
public partial class LicenseFileRequest
{
    [MessageBodyMember(Namespace = "https://apps.ptc.com/appserver/LicenseService", Order = 0)]
    [XmlElement(Form = XmlSchemaForm.Unqualified)]
    public licenseFileRequestMsgV2 LicenseFileRequestMsg;

    public LicenseFileRequest()
    {
    }

    public LicenseFileRequest(licenseFileRequestMsgV2 LicenseFileRequestMsg)
    {
        this.LicenseFileRequestMsg = LicenseFileRequestMsg;
    }
}
