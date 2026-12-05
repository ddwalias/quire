#nullable disable
#pragma warning disable

namespace Quire.LicenseWizard.Ptc.Account;

[global::System.Xml.Serialization.XmlType(Namespace = "http://webservices.ptc.com/")]
public partial class ldapAttribute
{
    private string attrNameField;

    private string[] valuesField;

    [global::System.Xml.Serialization.XmlElement(Form = global::System.Xml.Schema.XmlSchemaForm.Unqualified, Order = 0)]
    public string attrName
    {
        get
        {
            return attrNameField;
        }
        set
        {
            attrNameField = value;
        }
    }

    [global::System.Xml.Serialization.XmlElement("values", Form = global::System.Xml.Schema.XmlSchemaForm.Unqualified, IsNullable = true, Order = 1)]
    public string[] values
    {
        get
        {
            return valuesField;
        }
        set
        {
            valuesField = value;
        }
    }

    public ldapAttribute()
    {
    }
}
