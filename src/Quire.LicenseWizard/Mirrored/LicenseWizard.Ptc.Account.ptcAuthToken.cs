#nullable disable
#pragma warning disable

using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Quire.LicenseWizard.Ptc.Account;

[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
[DebuggerStepThrough]
[XmlType(Namespace = "http://webservices.ptc.com/")]
public partial class ptcAuthToken
{
    private string authTokenField;

    private bool authenticatedField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
    public string authToken
    {
        get
        {
            return authTokenField;
        }
        set
        {
            authTokenField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 1)]
    public bool authenticated
    {
        get
        {
            return authenticatedField;
        }
        set
        {
            authenticatedField = value;
        }
    }
}
