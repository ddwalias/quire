using System.Collections;
using Microsoft.ClearScript;
using Quire.EquationEditor.Tree;
using System.Collections.Generic;
using System.Globalization;
using System;

namespace Quire.Controls.InputControls;

public abstract partial class InputControlEngineVBScript
{
    public const int vbBlack = 0;

    public const int vbRed = 255;

    public const int vbGreen = 65280;

    public const int vbYellow = 65535;

    public const int vbBlue = 16711680;

    public const int vbMagenta = 16711935;

    public const int vbCyan = 16776960;

    public const int vbWhite = 16777215;

    public const string Event_Click = "_Click()\r\n";

    public const string Event_Start = "Event_Start\r\n";

    public const string Event_Stop = "Event_Stop()";

    public const string Event_Exec = "Event_Exec Inputs, Outputs\r\n";

    private const string Default_Input_Init = "Redim Inputs(0)\r\n";

    private const string Default_Output_Init = "Outputs = Array(New DataValue)\r\n";

    private const string WorksheetScriptInternalClassResourceKey = "Ptc.Controls.InputControls.Engine.VbWorksheetInternalClass.vbs";

    private const string FontScriptInternalClassResourceKey = "Ptc.Controls.InputControls.Engine.VbFontClass.vbs";

    private const string DataValueScriptInternalClassResourceKey = "Ptc.Controls.InputControls.Engine.VbDataValueClass.vbs";

    protected string _scriptInternalClass;

    public InputControlEngineVBScript()
    {
        _engineType = InputControlEngineTypes.VBScript;
        _defaultScriptInternalInputsInit = "Redim Inputs(0)\r\n";
        _scriptInternalOutputsInit = "Outputs = Array(New DataValue)\r\n";
        _scriptInternalInputsInit = _defaultScriptInternalInputsInit;
        _scriptDataValueClass = GetResourceScriptDecrypt("Ptc.Controls.InputControls.Engine.VbDataValueClass.vbs");
        _scriptFontClass = GetResourceScriptDecrypt("Ptc.Controls.InputControls.Engine.VbFontClass.vbs");
    }

    protected override void GetExistingEvents(string convertUserScript)
    {
        EventStart = ScriptClassObjectName + "Event_Start\r\n";
        if (!convertUserScript.Contains(EventStart.Split('\r')[0]))
        {
            EventStart = string.Empty;
        }
        EventStop = ScriptClassObjectName + "Event_Stop()";
        if (!convertUserScript.Contains("Event_Stop()".Split('(')[0]))
        {
            EventStop = string.Empty;
        }
        EventExec = ScriptClassObjectName + "Event_Exec Inputs, Outputs\r\n";
        if (!convertUserScript.Contains(EventExec.Split(' ')[0]))
        {
            EventExec = string.Empty;
        }
    }

    public override string ConvertUserScript(string userScript)
    {
        return userScript.Replace("_ExecEx(", "_Exec(").Replace(",Env)", ")").Replace("Option Explicit On", string.Empty)
            .Replace("Option Explicit Off", string.Empty)
            .Replace("Option Explicit", string.Empty);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: natural dynamic foreach uses binder flags 0 instead of Mathcad's 16; an explicit IEnumerable foreach cast fixes flags but puts Cols/Rows locals before the foreach object and numbers dynamic call results/arrays differently; adding an object rawItem alias before a dynamic local is optimized back to the same local ordering and does not change the remaining call-result slots. Mathcad stores the foreach object before Cols/Rows.")]
    protected override void ParseOutputCells(ref List<object> val) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public override IList<object> RunEventStandalone(string eventCommand, out string exception)
    {
        List<object> val = new List<object>();
        try
        {
            if (_scriptEngine != null)
            {
                _scriptEngine.Execute(ScriptClassObjectName + "_" + eventCommand + "()");
                ParseOutputCells(ref val);
            }
            exception = null;
        }
        catch (Exception ex)
        {
            exception = ParseScriptEngineException(ex);
        }
        return val;
    }

    public static string ConvertVbColorToColor(int VBAcolor)
    {
        if (VBAcolor == 255)
        {
            return "#ff0000";
        }
        if (VBAcolor == 0)
        {
            return "#000000";
        }
        if (VBAcolor == 65280)
        {
            return "#00FF00";
        }
        if (VBAcolor == 65535)
        {
            return "#FFFF00";
        }
        if (VBAcolor == 16711680)
        {
            return "#0000FF";
        }
        if (VBAcolor == 16711935)
        {
            return "#FF00FF";
        }
        if (VBAcolor == 16776960)
        {
            return "#00FFFF";
        }
        if (VBAcolor == 16777215)
        {
            return "#FFFFFF";
        }
        return "#" + VBAcolor.ToString("X6");
    }

    public override string AddInternalScripts(string script, string controlObjectName, object[] inputs, IScriptEngineParams engineParams = null)
    {
        base.AddInternalScripts(script, controlObjectName, inputs, engineParams);
        _scriptInternalInit = _scriptDataValueClass + "\r\n" + _scriptFontClass + "\r\nDim {0}\r\nDim Inputs, Outputs\r\n" + _scriptInternalOutputsInit + "Set {0}= New ctrScriptClass\r\nSet {0}.Font = new FontClass\r\n";
        string text = _scriptInternalClass + "\r\n" + _scriptWorkSheetClass + "\r\n" + string.Format(_scriptInternalInit, controlObjectName) + _scriptInternalInputsInit + _scriptInternalClassInit;
        _linesCountErrorCurrection = text.Length - text.Replace(Environment.NewLine, string.Empty).Length;
        return text + script + "\r\n";
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: the existing loop/string body, the decompiled source body, and a split reset guard with an explicit Nullable<int> copy were measured; the final candidate also used short-circuit && for the HasValue test. The explicit-copy forms allocate additional Nullable/int locals after the first String and shift the array-loop locals; short-circuiting emits bne.un/brfalse instead of Mathcad's ceq/and. Mathcad copies the parameter into local 1 only after the reset guard and reuses local 2 for zero and valueOrDefault.")]
    public override bool ScriptInternalInputsInit(object[] inputs, int? currentInputSize, bool reset = false) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public override string ScriptInternalInputOutputsInit(string inOut, int length)
    {
        string text = "New DataValue";
        for (int num = 1; num < length; num++)
        {
            text += ",New DataValue";
        }
        return inOut + " = Array(" + text + ")\r\n";
    }
}
