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
public partial class ptcLdapPerson : ldapPerson
{
    private string baseDnField;

    private string codeField;

    private string hostField;

    private string langField;

    private string scriptField;

    private long sizeLimitField;

    private int sleepTimeField;

    private int timeLimitField;

    private string userField;

    private string userDnField;

    private string userPwdField;

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 0)]
    public string baseDn
    {
        get
        {
            return baseDnField;
        }
        set
        {
            baseDnField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 1)]
    public string code
    {
        get
        {
            return codeField;
        }
        set
        {
            codeField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 2)]
    public string host
    {
        get
        {
            return hostField;
        }
        set
        {
            hostField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 3)]
    public string lang
    {
        get
        {
            return langField;
        }
        set
        {
            langField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 4)]
    public string script
    {
        get
        {
            return scriptField;
        }
        set
        {
            scriptField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 5)]
    public long sizeLimit
    {
        get
        {
            return sizeLimitField;
        }
        set
        {
            sizeLimitField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 6)]
    public int sleepTime
    {
        get
        {
            return sleepTimeField;
        }
        set
        {
            sleepTimeField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 7)]
    public int timeLimit
    {
        get
        {
            return timeLimitField;
        }
        set
        {
            timeLimitField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 8)]
    public string user
    {
        get
        {
            return userField;
        }
        set
        {
            userField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 9)]
    public string userDn
    {
        get
        {
            return userDnField;
        }
        set
        {
            userDnField = value;
        }
    }

    [XmlElement(Form = XmlSchemaForm.Unqualified, Order = 10)]
    public string userPwd
    {
        get
        {
            return userPwdField;
        }
        set
        {
            userPwdField = value;
        }
    }
}
