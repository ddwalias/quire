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
public partial class attributeModification
{
    private int actionField;

    private string attributeNameField;

    private string[] valuesField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
    public int action
    {
        get
        {
            return actionField;
        }
        set
        {
            actionField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 1)]
    public string attributeName
    {
        get
        {
            return attributeNameField;
        }
        set
        {
            attributeNameField = value;
        }
    }

    [XmlElement("values", Form = XmlSchemaForm.Unqualified, IsNullable = true, Order = 2)]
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
}
