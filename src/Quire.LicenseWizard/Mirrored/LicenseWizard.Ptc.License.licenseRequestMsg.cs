#nullable disable
#pragma warning disable

using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Quire.LicenseWizard.Ptc.License;

[XmlInclude(typeof(licenseRequestMsgV2))]
[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
[DebuggerStepThrough]
[XmlType(Namespace = "https://apps.ptc.com/appserver/LicenseService")]
public partial class licenseRequestMsg
{
    private string requestoridField;

    private string requestsrcField;

    private string versionField;

    private string localeField;

    private string authidField;

    private string hardwaretypeField;

    private string hardwareidField;

    private string usernameField;

    private string sonField;

    private string custnumField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
    public string requestorid
    {
        get
        {
            return requestoridField;
        }
        set
        {
            requestoridField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 1)]
    public string requestsrc
    {
        get
        {
            return requestsrcField;
        }
        set
        {
            requestsrcField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 2)]
    public string version
    {
        get
        {
            return versionField;
        }
        set
        {
            versionField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 3)]
    public string locale
    {
        get
        {
            return localeField;
        }
        set
        {
            localeField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 4)]
    public string authid
    {
        get
        {
            return authidField;
        }
        set
        {
            authidField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 5)]
    public string hardwaretype
    {
        get
        {
            return hardwaretypeField;
        }
        set
        {
            hardwaretypeField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 6)]
    public string hardwareid
    {
        get
        {
            return hardwareidField;
        }
        set
        {
            hardwareidField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 7)]
    public string username
    {
        get
        {
            return usernameField;
        }
        set
        {
            usernameField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 8)]
    public string son
    {
        get
        {
            return sonField;
        }
        set
        {
            sonField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 9)]
    public string custnum
    {
        get
        {
            return custnumField;
        }
        set
        {
            custnumField = value;
        }
    }
}
