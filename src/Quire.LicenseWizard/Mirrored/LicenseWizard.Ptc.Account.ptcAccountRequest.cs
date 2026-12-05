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
public partial class ptcAccountRequest
{
    private string accountUidField;

    private ptcAccountRequestEntry[] attributeValuesField;

    private ptcAccountRequestEntry1[] optionsField;

    private string requestMd5Field;

    private string requestTimestampField;

    private string requestorDnField;

    private string requestorIdField;

    private string requestorPwField;

    private string searchFilterField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
    public string accountUid
    {
        get
        {
            return accountUidField;
        }
        set
        {
            accountUidField = value;
        }
    }

    [XmlArray(Form = XmlSchemaForm.Unqualified, Order = 1)]
    [XmlArrayItem("entry", Form = XmlSchemaForm.Unqualified, IsNullable = false)]
    public ptcAccountRequestEntry[] attributeValues
    {
        get
        {
            return attributeValuesField;
        }
        set
        {
            attributeValuesField = value;
        }
    }

    [XmlArray(Form = XmlSchemaForm.Unqualified, Order = 2)]
    [XmlArrayItem("entry", Form = XmlSchemaForm.Unqualified, IsNullable = false)]
    public ptcAccountRequestEntry1[] options
    {
        get
        {
            return optionsField;
        }
        set
        {
            optionsField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 3)]
    public string requestMd5
    {
        get
        {
            return requestMd5Field;
        }
        set
        {
            requestMd5Field = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 4)]
    public string requestTimestamp
    {
        get
        {
            return requestTimestampField;
        }
        set
        {
            requestTimestampField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 5)]
    public string requestorDn
    {
        get
        {
            return requestorDnField;
        }
        set
        {
            requestorDnField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 6)]
    public string requestorId
    {
        get
        {
            return requestorIdField;
        }
        set
        {
            requestorIdField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 7)]
    public string requestorPw
    {
        get
        {
            return requestorPwField;
        }
        set
        {
            requestorPwField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 8)]
    public string searchFilter
    {
        get
        {
            return searchFilterField;
        }
        set
        {
            searchFilterField = value;
        }
    }
}
