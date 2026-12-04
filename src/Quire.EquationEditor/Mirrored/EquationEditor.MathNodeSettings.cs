using Quire.EquationEditor.Properties;

namespace Quire.EquationEditor;

public partial class MathNodeSettings
{
    public static readonly MathNodeSettings Instance = new MathNodeSettings();

    public bool AutoLabelIds
    {
        get
        {
            return Settings.b().a();
        }
        set
        {
            Settings.b().a(value);
            Settings.b().Save();
        }
    }

    private MathNodeSettings()
    {
    }
}
