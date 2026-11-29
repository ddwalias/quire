namespace Quire.Controls.ExcelComponent.Model;

public static partial class OleSiteManager
{
    public static void DisposeOleSiteInstances()
    {
        global::Quire.PtcOleInterop.OleSite.DisposeInstances();
    }
}
