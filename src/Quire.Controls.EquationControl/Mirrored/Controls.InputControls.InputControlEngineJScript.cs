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
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: natural dynamic foreach, explicit IEnumerable cast in the foreach source, and an upfront IEnumerable local assigned from the dynamic Outputs member. The natural binder flags are 0 rather than Mathcad's 16; the foreach cast corrects flags but branches two instructions later and has different local order; the upfront local removes the dynamic Outputs binder setup from the method preamble but still reorders the enumerator, KeyValuePair and list/array locals (308 vs 310 instructions).")]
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
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: the decompiled body and a split reset guard with an explicit Nullable<int> copy and bitwise HasValue test were measured, then the same local-copy form used short-circuit &&. The local-copy forms put the Nullable and zero locals after the method's first String local instead of reusing Mathcad slots 1-2; && also replaces Mathcad's ceq/and with bne.un/brfalse. Mathcad copies the argument into slot 1 after the reset guard, reuses slot 2 for zero/valueOrDefault, and uses a non-short-circuit and for HasValue.")]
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
