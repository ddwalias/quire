#nullable disable
#pragma warning disable

using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Quire.LicenseWizard.Ptc.Account;

[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
[DebuggerStepThrough]
[XmlType(AnonymousType = true, Namespace = "http://webservices.ptc.com/")]
public partial class ptcAccountRequestEntry1
{
    private string keyField;

    private string valueField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
    public string key
    {
        get
        {
            return keyField;
        }
        set
        {
            keyField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 1)]
    public string value
    {
        get
        {
            return valueField;
        }
        set
        {
            valueField = value;
        }
    }
}
