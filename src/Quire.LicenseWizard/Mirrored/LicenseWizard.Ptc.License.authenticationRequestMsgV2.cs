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
public partial class authenticationRequestMsgV2 : authenticationRequestMsg
{
    private string passwordField;

    private string currententitlementtypeField;

    private string currententitlementvalueField;

    private string licensetypeField;

    private string upgradeneededField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
    public string password
    {
        get
        {
            return passwordField;
        }
        set
        {
            passwordField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 1)]
    public string currententitlementtype
    {
        get
        {
            return currententitlementtypeField;
        }
        set
        {
            currententitlementtypeField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 2)]
    public string currententitlementvalue
    {
        get
        {
            return currententitlementvalueField;
        }
        set
        {
            currententitlementvalueField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 3)]
    public string licensetype
    {
        get
        {
            return licensetypeField;
        }
        set
        {
            licensetypeField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 4)]
    public string upgradeneeded
    {
        get
        {
            return upgradeneededField;
        }
        set
        {
            upgradeneededField = value;
        }
    }
}
