#nullable disable
#pragma warning disable

using System;

namespace Quire.LicenseWizard.Model;

public partial class LicenseServiceException : Exception
{
    public LicenseServiceException(string errorMessage)
        : base(errorMessage)
    {
    }
}
