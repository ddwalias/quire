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
[MessageContract(WrapperName = "CustomerLicensingReport", WrapperNamespace = "https://apps.ptc.com/appserver/LicenseService", IsWrapped = true)]
public partial class CustomerLicensingReport
{
    [MessageBodyMember(Namespace = "https://apps.ptc.com/appserver/LicenseService", Order = 0)]
    [XmlElement(Form = XmlSchemaForm.Unqualified)]
    public customerLicensingReportRequestMsgV2 CustomerLicensingReportRequestMsg;

    public CustomerLicensingReport()
    {
    }

    public CustomerLicensingReport(customerLicensingReportRequestMsgV2 CustomerLicensingReportRequestMsg)
    {
        this.CustomerLicensingReportRequestMsg = CustomerLicensingReportRequestMsg;
    }
}
