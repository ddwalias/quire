#nullable disable
#pragma warning disable

using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Quire.LicenseWizard.Ptc.License;

[XmlInclude(typeof(licenseFileRequestResponseMsgV2))]
[GeneratedCode("Microsoft.Tools.ServiceModel.Svcutil", "2.2.0-preview1.23462.5")]
[DebuggerStepThrough]
[XmlType(Namespace = "https://apps.ptc.com/appserver/LicenseService")]
public partial class licenseFileRequestResponseMsg
{
    private string statusField;

    private string msgcodeField;

    private string msgtextField;

    private string urlField;

    private string licensefileField;

    private string pollintervalField;

    private string requestidField;

    private string casenumberField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
    public string status
    {
        get
        {
            return statusField;
        }
        set
        {
            statusField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 1)]
    public string msgcode
    {
        get
        {
            return msgcodeField;
        }
        set
        {
            msgcodeField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 2)]
    public string msgtext
    {
        get
        {
            return msgtextField;
        }
        set
        {
            msgtextField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 3)]
    public string url
    {
        get
        {
            return urlField;
        }
        set
        {
            urlField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 4)]
    public string licensefile
    {
        get
        {
            return licensefileField;
        }
        set
        {
            licensefileField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 5)]
    public string pollinterval
    {
        get
        {
            return pollintervalField;
        }
        set
        {
            pollintervalField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 6)]
    public string requestid
    {
        get
        {
            return requestidField;
        }
        set
        {
            requestidField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 7)]
    public string casenumber
    {
        get
        {
            return casenumberField;
        }
        set
        {
            casenumberField = value;
        }
    }
}
