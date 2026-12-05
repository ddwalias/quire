using Quire.EquationEditor.Tree;
using System.Collections.Generic;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows;
using System;

namespace Quire.Controls.InputControls;

public abstract partial class InputControlScriptingEngine
{
    protected string _currentUserScript;

    protected string _scriptInternalInputsInit;

    protected string _defaultScriptInternalInputsInit;

    protected string _scriptInternalClassInit;

    protected string _scriptInternalOutputsInit;

    protected string _scriptWorkSheetClass;

    protected string _scriptDataValueClass;

    protected string _scriptFontClass;

    protected string _scriptInternalInit;

    protected string _lookFor = "Event_Exec(";

    private const string LookForSub = " ";

    private const string DefaultScript = "Not Supported";

    protected InputControlScriptingEngine()
    {
    }

    protected virtual string EventStart { get; set; }

    protected virtual string EventStop { get; set; }

    protected virtual string EventExec { get; set; }

    protected virtual string EventClick { get; set; }

    public virtual string Script
    {
        get
        {
            return _currentUserScript ?? "Not Supported";
        }
        protected set
        {
            _currentUserScript = value;
        }
    }

    public string ScriptClassObjectName { get; set; }

    public string ScriptInternalInputs => _scriptInternalInputsInit;

    public string GetResourceScriptDecrypt(string resourceName)
    {
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        using StreamReader streamReader = new StreamReader(stream);
        return streamReader.ReadToEnd();
    }

    public static bool IsNumeric(object expression)
    {
        if (expression == null)
        {
            return false;
        }
        double result;
        return double.TryParse(Convert.ToString(expression, CultureInfo.InvariantCulture), NumberStyles.Any, NumberFormatInfo.InvariantInfo, out result);
    }

    public string[] GetLabelsFromSExpresstion(string SExpresstion)
    {
        if (SExpresstion.IsNullOrEmpty())
        {
            return Array.Empty<string>();
        }
        string[] array = SExpresstion.Substring(0, SExpresstion.Length - 1).Split(' ');
        string[] array2 = new string[array.Length - 4];
        Array.Copy(array, 3, array2, 0, array2.Length);
        return array2;
    }

    public abstract bool ScriptInternalInputsInit(object[] inputs, int? currentInputSize, bool reset = false);

    public abstract string ScriptInternalInputOutputsInit(string inOut, int length);

    public virtual string ScriptInternalClassInit(string controlObjectName, IScriptEngineParams engineParams = null)
    {
        return string.Empty;
    }

    protected abstract void CreateScriptEngine(ScriptEngines engineType);

    protected abstract bool ExecuteScript(string script);

    protected abstract string ParseScriptEngineException(Exception ex);

    protected abstract bool ShouldEngineInit();

    protected abstract bool CanExecuteScript(out string exception);

    protected virtual object GetScriptClassProperties(object scriptClassProperties = null)
    {
        if (scriptClassProperties != null)
        {
            return scriptClassProperties;
        }
        return new Hashtable();
    }

    protected virtual dynamic ApplyTry(string convertUserScript)
    {
        CreateScriptEngine((ScriptEngines)_engineType);
        ExecuteScript(convertUserScript);
        RunEvent(EventStart);
        return GetScriptClassProperties();
    }

    public virtual bool Apply(string userScript, out dynamic scriptClassProperties, out string exception, object[] inputs, IScriptEngineParams engineParams = null)
    {
        scriptClassProperties = null;
        if (!CanExecuteScript(out exception))
        {
            return false;
        }
        string text = ConvertUserScript(userScript);
        ScriptClassObjectName = GetUserScriptObjectName(text, engineParams);
        GetExistingEvents(text);
        text = AddInternalScripts(text, ScriptClassObjectName, inputs, engineParams);
        try
        {
            scriptClassProperties = ApplyTry(text);
            exception = null;
            engineParams.Data.ErrorType = ScriptErrorType.None;
        }
        catch (Exception ex)
        {
            exception = ParseScriptEngineException(ex);
            engineParams.Data.ErrorType = ScriptErrorType.Apply;
            return false;
        }
        return true;
    }

    protected abstract void UpdateScriptableClassValues(ref object value, object scriptClassProperties, IScriptEngineParams engineParams = null);

    protected abstract void ParseOutputCells(ref List<object> val);

    protected virtual void GetCalculatedValueTry(bool didWeJustApply, ref List<object> val, ref object value, ref object scriptClassProperties, object[] inputs, IScriptEngineParams engineParams = null)
    {
        if (!didWeJustApply && engineParams.IsNewInputResults)
        {
            ExecuteScript(_scriptInternalInputsInit);
            RunEvent(EventStart);
            scriptClassProperties = GetScriptClassProperties(scriptClassProperties);
            engineParams.IsNewInputResults = false;
        }
        if (!didWeJustApply)
        {
            if (engineParams.IsOutputsChanged || engineParams.Data.OutputFieldSize.Height > 1.0)
            {
                _scriptInternalOutputsInit = ScriptInternalInputOutputsInit("Outputs", (int)engineParams.Data.OutputFieldSize.Height);
                ExecuteScript(_scriptInternalOutputsInit);
            }
        }
        if (engineParams.IsRecalculate && !didWeJustApply)
        {
            RunEvent(EventStart);
            scriptClassProperties = GetScriptClassProperties(scriptClassProperties);
        }
        UpdateScriptableClassValues(ref value, scriptClassProperties, engineParams);
        if (engineParams.IsInteractChanged && EventClick.IsNotEmpty())
        {
            RunEvent(EventClick);
        }
        RunEventWithInputsOutputs(EventExec);
        RunEvent(EventStop);
        ParseOutputCells(ref val);
        scriptClassProperties = GetScriptClassProperties(scriptClassProperties);
    }

    public virtual IList<object> GetCalculatedValue(string userScript, ref object value, out dynamic scriptClassProperties, out string exception, object[] inputs, IScriptEngineParams engineParams = null)
    {
        exception = null;
        scriptClassProperties = null;
        List<object> val = new List<object>();
        bool didWeJustApply = engineParams.IsApply;
        if (ShouldEngineInit() || engineParams.Data.ErrorType == ScriptErrorType.Apply)
        {
            CreateScriptEngine((ScriptEngines)_engineType);
            Apply(userScript, out scriptClassProperties, out exception, inputs, engineParams);
            didWeJustApply = true;
        }
        if (exception == null)
        {
            try
            {
                GetCalculatedValueTry(didWeJustApply, ref val, ref value, ref scriptClassProperties, inputs, engineParams);
                exception = null;
                engineParams.Data.ErrorType = ScriptErrorType.None;
            }
            catch (Exception ex)
            {
                exception = ParseScriptEngineException(ex);
                engineParams.Data.ErrorType = ScriptErrorType.Interact;
            }
        }
        return val;
    }

    public abstract bool CanExecEvent(string eventCommand);

    public virtual string ConvertUserScript(string userScript)
    {
        return userScript;
    }

    public virtual string GetUserScriptObjectName(string convertUserScript, IScriptEngineParams engineParams = null)
    {
        string text = null;
        if (engineParams != null && engineParams.Data.ScriptObjectControlName.IsNotEmpty())
        {
            text = engineParams.Data.ScriptObjectControlName;
        }
        int scriptStart = convertUserScript.IndexOf(_lookFor);
        int nameStart = -1;
        if (scriptStart > -1)
        {
            nameStart = convertUserScript.Substring(0, scriptStart).LastIndexOf(" ");
        }
        if (nameStart > -1 && scriptStart > -1)
        {
            nameStart += " ".Length;
            if (text == null)
            {
                text = convertUserScript.Substring(nameStart, scriptStart - nameStart);
            }
        }
        return text;
    }

    public abstract IList<object> RunEventStandalone(string eventCommand, out string exception);

    protected abstract void RunEvent(string eventName);

    protected abstract void RunEventWithInputsOutputs(string eventName);

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: the natural source form and a named selected-value local differ in the OutputFieldSize reloads, selected Count test, and return/branch shape; repeating OutputFieldSize property reads and testing SelectedCalculatedValue directly restores the target local count (118 vs 118 instructions) but still differs in control flow/evaluation order. Mathcad reads OutputFieldSize into its Size local before each of three tests, shares one return, and loads the Outputs string before the final field read; Roslyn's source order still reads the field first. The remaining mismatch is in source lowering, not a missing member.")]
    public virtual string AddInternalScripts(string script, string scriptObjectClass, object[] inputs, IScriptEngineParams engineParams = null) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    protected abstract void GetExistingEvents(string convertUserScript);
}
