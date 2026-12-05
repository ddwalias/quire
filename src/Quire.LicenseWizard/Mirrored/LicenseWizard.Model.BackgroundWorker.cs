#nullable disable
#pragma warning disable

using System.Globalization;
using System.ComponentModel;
using System.Threading;

namespace Quire.LicenseWizard.Model;

internal partial class BackgroundWorker
{
    private readonly CultureInfo _ownerThreadCurrentCulture;

    private readonly CultureInfo _ownerThreadCurrentUICulture;

    public BackgroundWorker()
    {
        WorkerReportsProgress = true;
        WorkerSupportsCancellation = true;
        _ownerThreadCurrentCulture = Thread.CurrentThread.CurrentCulture;
        _ownerThreadCurrentUICulture = Thread.CurrentThread.CurrentUICulture;
    }

    protected override void OnDoWork(DoWorkEventArgs e)
    {
        Thread currentThread = Thread.CurrentThread;
        currentThread.CurrentCulture = _ownerThreadCurrentCulture;
        currentThread.CurrentUICulture = _ownerThreadCurrentUICulture;
        base.OnDoWork(e);
    }
}
