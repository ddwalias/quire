#nullable disable
#pragma warning disable

using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Quire.LicenseWizard.Ptc.Account;

[XmlInclude(typeof(ptcLdapPerson))]
[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
[DebuggerStepThrough]
[XmlType(Namespace = "http://webservices.ptc.com/")]
public partial class ldapPerson
{
    private string dnField;

    private ldapAttribute[] ldapAttributesField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
    public string DN
    {
        get
        {
            return dnField;
        }
        set
        {
            dnField = value;
        }
    }

    [XmlElement("ldapAttributes", Form = XmlSchemaForm.Unqualified, Order = 1)]
    public ldapAttribute[] ldapAttributes
    {
        get
        {
            return ldapAttributesField;
        }
        set
        {
            ldapAttributesField = value;
        }
    }
}
