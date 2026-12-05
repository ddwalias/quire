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
public partial class licenseRequestMsgV2 : licenseRequestMsg
{
    private string currententitlementtypeField;

    private string currententitlementvalueField;

    private string licensetypeField;

    private string priorproductcodeField;

    private string productfamilyField;

    private string upgradeflagField;

    private string upgradeneededField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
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

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 1)]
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

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 2)]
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

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 3)]
    public string priorproductcode
    {
        get
        {
            return priorproductcodeField;
        }
        set
        {
            priorproductcodeField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 4)]
    public string productfamily
    {
        get
        {
            return productfamilyField;
        }
        set
        {
            productfamilyField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 5)]
    public string upgradeflag
    {
        get
        {
            return upgradeflagField;
        }
        set
        {
            upgradeflagField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 6)]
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
