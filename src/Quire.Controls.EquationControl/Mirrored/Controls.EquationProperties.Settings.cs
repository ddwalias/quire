using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using Quire;

namespace Quire.Controls.EquationProperties;

[global::Quire.Mirror.MirrorOf("Ptc.Controls.EquationProperties.Settings, Ptc.Controls.EquationControl")]
[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "18.6.2")]
internal sealed partial class Settings : global::Quire.ApplicationSettingsSafe
{
    private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());

    public static Settings Default => defaultInstance;

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("0, 128, 255")]
    public Color CaretColor
    {
        get
        {
            return ((Color?)this["CaretColor"]).GetValueOrDefault();
        }
        set
        {
            this["CaretColor"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("DarkGray")]
    public Color OperandHighlightColor
    {
        get
        {
            return ((Color?)this["OperandHighlightColor"]).GetValueOrDefault();
        }
        set
        {
            this["OperandHighlightColor"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("DarkGray")]
    public Color ScopeColor
    {
        get
        {
            return ((Color?)this["ScopeColor"]).GetValueOrDefault();
        }
        set
        {
            this["ScopeColor"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("0.25")]
    public double ScopeOpacity
    {
        get
        {
            return ((double?)this["ScopeOpacity"]).GetValueOrDefault();
        }
        set
        {
            this["ScopeOpacity"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("800")]
    public int CaretBlinkPeriod
    {
        get
        {
            return ((int?)this["CaretBlinkPeriod"]).GetValueOrDefault();
        }
        set
        {
            this["CaretBlinkPeriod"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("Red")]
    public Color CaretHighlightColor
    {
        get
        {
            return ((Color?)this["CaretHighlightColor"]).GetValueOrDefault();
        }
        set
        {
            this["CaretHighlightColor"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("0.25")]
    public double CaretHighlightOpacity
    {
        get
        {
            return ((double?)this["CaretHighlightOpacity"]).GetValueOrDefault();
        }
        set
        {
            this["CaretHighlightOpacity"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("True")]
    public bool CaretBlink
    {
        get
        {
            return (bool?)this["CaretBlink"] == true;
        }
        set
        {
            this["CaretBlink"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("2")]
    public double FractionBarVerticalMargin
    {
        get
        {
            return ((double?)this["FractionBarVerticalMargin"]).GetValueOrDefault();
        }
        set
        {
            this["FractionBarVerticalMargin"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("True")]
    public bool HighlightOperands
    {
        get
        {
            return (bool?)this["HighlightOperands"] == true;
        }
        set
        {
            this["HighlightOperands"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("True")]
    public bool ParenthesizeOperands
    {
        get
        {
            return (bool?)this["ParenthesizeOperands"] == true;
        }
        set
        {
            this["ParenthesizeOperands"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("DarkGray")]
    public Color NearestNeighborColor
    {
        get
        {
            return ((Color?)this["NearestNeighborColor"]).GetValueOrDefault();
        }
        set
        {
            this["NearestNeighborColor"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("0.25")]
    public double NearestNeighborOpacity
    {
        get
        {
            return ((double?)this["NearestNeighborOpacity"]).GetValueOrDefault();
        }
        set
        {
            this["NearestNeighborOpacity"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("Red")]
    public Color TypeoverColor
    {
        get
        {
            return ((Color?)this["TypeoverColor"]).GetValueOrDefault();
        }
        set
        {
            this["TypeoverColor"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("?")]
    public string EvalPlaceholder
    {
        get
        {
            return ((string)this["EvalPlaceholder"]) ?? null;
        }
        set
        {
            this["EvalPlaceholder"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("3")]
    public double LineWrappingSignOffset
    {
        get
        {
            return ((double?)this["LineWrappingSignOffset"]).GetValueOrDefault();
        }
        set
        {
            this["LineWrappingSignOffset"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("80")]
    public int FractionBarRemoveDuration
    {
        get
        {
            return ((int?)this["FractionBarRemoveDuration"]).GetValueOrDefault();
        }
        set
        {
            this["FractionBarRemoveDuration"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("80")]
    public int FractionBarRefuseDuration
    {
        get
        {
            return ((int?)this["FractionBarRefuseDuration"]).GetValueOrDefault();
        }
        set
        {
            this["FractionBarRefuseDuration"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("80")]
    public int LinearRemoveDuration
    {
        get
        {
            return ((int?)this["LinearRemoveDuration"]).GetValueOrDefault();
        }
        set
        {
            this["LinearRemoveDuration"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("80")]
    public int LinearRefuseDuration
    {
        get
        {
            return ((int?)this["LinearRefuseDuration"]).GetValueOrDefault();
        }
        set
        {
            this["LinearRefuseDuration"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("12,12")]
    public TableSize ResultMatrixMaxDisplaySize
    {
        get
        {
            return ((TableSize?)this["ResultMatrixMaxDisplaySize"]).GetValueOrDefault();
        }
        set
        {
            this["ResultMatrixMaxDisplaySize"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("Gray")]
    public Color ReadOnlyCaretColor
    {
        get
        {
            return ((Color?)this["ReadOnlyCaretColor"]).GetValueOrDefault();
        }
        set
        {
            this["ReadOnlyCaretColor"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("False")]
    public bool ShowResultMatrixFormatIndices
    {
        get
        {
            return (bool?)this["ShowResultMatrixFormatIndices"] == true;
        }
        set
        {
            this["ShowResultMatrixFormatIndices"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue(" ↲")]
    public string LineWrappingSign
    {
        get
        {
            return ((string)this["LineWrappingSign"]) ?? null;
        }
        set
        {
            this["LineWrappingSign"] = value;
        }
    }

    [UserScopedSetting]
    [DebuggerNonUserCode]
    [DefaultSettingValue("Transparent")]
    public Color ComboBoxColor
    {
        get
        {
            return ((Color?)this["ComboBoxColor"]).GetValueOrDefault();
        }
        set
        {
            this["ComboBoxColor"] = value;
        }
    }

    public Settings()
    {
    }
}
