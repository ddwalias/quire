#nullable disable
#pragma warning disable

using System.ComponentModel;

namespace Quire.LicenseWizard.Model;

public partial class PageModel
{
    private readonly CollectedData _userData;

    public PageModel(CollectedData userData)
    {
        IsComplete = false;
        _userData = userData;
    }

    public bool IsComplete { get; set; }

    public CollectedData UserData => _userData;

    public event PropertyChangedEventHandler PropertyChanged;

    protected void FirePropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
