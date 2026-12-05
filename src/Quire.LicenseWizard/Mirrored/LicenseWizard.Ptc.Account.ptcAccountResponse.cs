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
public partial class ptcAccountResponse
{
    private ptcLdapPerson[] accountListField;

    private int returnCodeField;

    private string returnMsgField;

    [XmlElement("accountList", Form = XmlSchemaForm.Unqualified, IsNullable = true, Order = 0)]
    public ptcLdapPerson[] accountList
    {
        get
        {
            return accountListField;
        }
        set
        {
            accountListField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 1)]
    public int returnCode
    {
        get
        {
            return returnCodeField;
        }
        set
        {
            returnCodeField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 2)]
    public string returnMsg
    {
        get
        {
            return returnMsgField;
        }
        set
        {
            returnMsgField = value;
        }
    }
}
