using Microsoft.ClearScript;
using Quire.EquationEditor.Tree;
using System.Collections.Generic;
using System.Collections;
using System.Globalization;
using System;

namespace Quire.Controls.InputControls;

public abstract partial class InputControlEngineJScript
{
    private const string DataValueScriptInternalClassResourceKey = "Ptc.Controls.InputControls.Engine.JsDataValueClass.js";

    private const string Default_Input_Init = "var Inputs = null;\r\n";

    private const string Default_Output_Init = "var Outputs = [{Value:\"\"}];\r\n";

    public const string Event_Click = "_Click(Inputs, Outputs)\r\n";

    public const string Event_Start = "Event_Start(Inputs, Outputs);\r\n";

    public const string Event_Stop = "Event_Stop(Inputs, Outputs);";

    public const string Event_Exec = "Event_Exec(Inputs, Outputs);\r\n";

    protected string _scriptInternalClass;

    protected InputControlEngineJScript()
    {
        _engineType = InputControlEngineTypes.JScript;
        _scriptInternalOutputsInit = "var Outputs = [{Value:\"\"}];\r\n";
        _defaultScriptInternalInputsInit = "var Inputs = null;\r\n";
        _scriptInternalInputsInit = _defaultScriptInternalInputsInit;
        _scriptDataValueClass = GetResourceScriptDecrypt("Ptc.Controls.InputControls.Engine.JsDataValueClass.js");
    }

    public override string ConvertUserScript(string userScript)
    {
        return userScript.Replace("Event::", "Event_");
    }

    protected override void GetExistingEvents(string convertUserScript)
    {
        EventStart = ScriptClassObjectName + "Event_Start(Inputs, Outputs);\r\n";
        if (!convertUserScript.Contains(EventStart.Split('(')[0]))
        {
            EventStart = string.Empty;
        }
        EventStop = ScriptClassObjectName + "Event_Stop(Inputs, Outputs);";
        if (!convertUserScript.Contains(EventStop.Split('(')[0]))
        {
            EventStop = string.Empty;
        }
        EventExec = ScriptClassObjectName + "Event_Exec(Inputs, Outputs);\r\n";
        if (!convertUserScript.Contains(EventExec.Split('(')[0]))
        {
            EventExec = string.Empty;
        }
    }

    public override IList<object> RunEventStandalone(string eventCommand, out string exception)
    {
        List<object> val = new List<object>();
        try
        {
            if (_scriptEngine != null)
            {
                _scriptEngine.Execute(ScriptClassObjectName + "_" + eventCommand + "(Inputs, Outputs)");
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

    public static string ConvertJsColorToColor(int VBAcolor)
    {
        return "#" + VBAcolor.ToString("X6");
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with an explicit IEnumerable cast in the foreach source: binder flags moved to the Mathcad value, but the first remaining difference is a branch target two instructions later than Mathcad; locals also remain differently ordered. The natural dynamic foreach emits flags 0 instead of Mathcad's 16")]
    protected override void ParseOutputCells(ref List<object> val) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public override string AddInternalScripts(string script, string controlObjectName, object[] inputs, IScriptEngineParams engineParams = null)
    {
        base.AddInternalScripts(script, controlObjectName, inputs, engineParams);
        _scriptInternalInit = "var {0}= new ctrClass();\r\n";
        string text = _scriptInternalClass + "\r\n" + _scriptWorkSheetClass + "\r\n" + _scriptDataValueClass + "\r\n" + string.Format(_scriptInternalInit, controlObjectName) + _scriptInternalOutputsInit + _scriptInternalInputsInit + _scriptInternalClassInit;
        _linesCountErrorCurrection = text.Length - text.Replace(Environment.NewLine, string.Empty).Length;
        return text + script + "\r\n";
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with the source form: the first difference is in the preamble, where Mathcad copies the int? parameter to a temporary (ldarg.2; stloc.1; ldloca.s 1) and Roslyn reads it through ldarga.s, and the == 0 test is lowered as a non-short-circuit and; the same preamble is in the Python member. The locals are numbered differently after it")]
    public override bool ScriptInternalInputsInit(object[] inputs, int? currentInputSize, bool reset = false) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public static string EscapeAndFormatString(string input)
    {
        return "\"" + input.Replace("\\", "\\\\").Replace("\"", "'") + "\"";
    }

    public override string ScriptInternalInputOutputsInit(string inOut, int length)
    {
        string text = "{Value:\"\"}";
        for (int num = 1; num < length; num++)
        {
            text += ",{Value:\"\"}";
        }
        return inOut + " = [" + text + "];\r\n";
    }
}
