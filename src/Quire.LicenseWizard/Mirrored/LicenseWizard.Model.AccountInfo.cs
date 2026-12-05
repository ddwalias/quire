#nullable disable
#pragma warning disable

using System.Security;

namespace Quire.LicenseWizard.Model;

public partial class AccountInfo
{
    public string FirstName;

    public string LastName;

    public string EMail;

    public SecureString Password;

    public string Title;

    public string Company;

    public string Address;

    public string City;

    public string State;

    public string ZipCode;

    public string Country;

    public string Phone;

    public bool IsStudent;
}
