#nullable disable
#pragma warning disable

using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Quire.LicenseWizard.Ptc.License;

[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
[DebuggerStepThrough]
[XmlType(Namespace = "https://apps.ptc.com/appserver/LicenseService")]
public partial class licenseFileRequestResponseMsgV2 : licenseFileRequestResponseMsg
{
    private string parametersField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
    public string parameters
    {
        get
        {
            return parametersField;
        }
        set
        {
            parametersField = value;
        }
    }
}
