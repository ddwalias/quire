using Python.Runtime;
using Quire.EquationEditor.Tree;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System;

namespace Quire.Controls.InputControls;

public abstract partial class InputControlEnginePython
{
    private const string Default_Input_Init = "Inputs = None\r\n";

    private const string Default_Output_Init = "Outputs = [{'Value': ''}]\r\n";

    private const string CtrScriptClass = "CtrScriptClass";

    protected const string Event_Click = "_Click";

    protected const string Event_Start = "Event_Start";

    protected const string Event_Stop = "Event_Stop";

    protected const string Event_Exec = "Event_Exec";

    protected string _scriptInternalClass;

    protected PyModule _scope;

    protected dynamic _pyObject;

    protected int _linesCountErrorCurrection;

    private const string StrPyType = "<class 'str'>";

    private const string ListPyType = "<class 'list'>";

    private const string NonePyType = "<class 'NoneType'>";

    public static string PythonDirectoryPath = string.Empty;

    public static bool IsPythonPathSet;

    private static readonly object _engineLifecycleLock = new object();

    private const string PythonRequiredMessageKey = "PythonRequiredMessage";

    protected InputControlEnginePython()
    {
        _engineType = InputControlEngineTypes.Python;
        _scriptInternalOutputsInit = "Outputs = [{'Value': ''}]\r\n";
        _defaultScriptInternalInputsInit = "Inputs = None\r\n";
        _scriptInternalInputsInit = _defaultScriptInternalInputsInit;
        InitializePythonEngine();
    }

    public bool IsPythonList(dynamic pyObj)
    {
        return PyList.IsListType(pyObj);
    }

    public bool IsPythonString(dynamic pyObj)
    {
        return PyString.IsStringType(pyObj);
    }

    public virtual bool IsPythonNumber(dynamic pyObj)
    {
        return PyNumber.IsNumberType(pyObj);
    }

    public virtual bool IsPythonBool(dynamic pyObj)
    {
        return pyObj.GetPythonType().ToString() == "<class 'bool'>";
    }

    public virtual bool IsPythonInt(dynamic pyObj)
    {
        return PyInt.IsIntType(pyObj);
    }

    public int GetPyListRowCount(PyList pyList)
    {
        return pyList.Count();
    }

    public int GetPyListColCount(PyList pyList)
    {
        if (!IsPythonList(pyList.First()))
        {
            return 0;
        }
        return PyList.AsList(pyList.First()).Count();
    }

    private void InitializePythonEngine()
    {
        lock (_engineLifecycleLock)
        {
            try
            {
                if (Runtime.PythonDLL == null)
                {
                    if (string.IsNullOrEmpty(PythonDirectoryPath))
                    {
                        string text = PythonDetector.FindPythonPath();
                        if (!string.IsNullOrEmpty(text))
                        {
                            Runtime.PythonDLL = text;
                            PythonDirectoryPath = Path.GetDirectoryName(text);
                        }
                    }
                    else
                    {
                        SetPythonDllFromCustomPath();
                    }
                }
                else if (PythonEngine.IsInitialized && PythonDirectoryPath != string.Empty && Path.GetDirectoryName(Runtime.PythonDLL) != PythonDirectoryPath)
                {
                    SetPythonDllFromCustomPath();
                }
                if (Runtime.PythonDLL == null)
                {
                    IsPythonPathSet = false;
                    return;
                }
                if (!PythonEngine.IsInitialized)
                {
                    PythonEngine.Initialize();
                    PythonEngine.BeginAllowThreads();
                }
                IsPythonPathSet = PythonEngine.IsInitialized;
            }
            catch (Exception)
            {
                IsPythonPathSet = false;
            }
        }
    }

    public void SetPythonDllFromCustomPath()
    {
        if (PythonDetector.IsValidPythonDirectory(PythonDirectoryPath))
        {
            Runtime.PythonDLL = PythonDetector.FindPythonDllPath(PythonDirectoryPath);
        }
        else
        {
            Runtime.PythonDLL = null;
        }
    }

    public override string AddInternalScripts(string script, string scriptObjectClass, object[] inputs, IScriptEngineParams engineParams = null)
    {
        base.AddInternalScripts(script, scriptObjectClass, inputs, engineParams);
        _scriptInternalInit = "{0} = CtrScriptClass();";
        string text = _scriptInternalClass + "\r\n" + string.Format(_scriptInternalInit, scriptObjectClass) + "\r\n" + _scriptInternalOutputsInit + _scriptInternalInputsInit + _scriptInternalClassInit;
        _linesCountErrorCurrection = text.Split('\n').Length;
        return text + script;
    }

    protected override void RunEvent(string eventName)
    {
        if (!string.IsNullOrEmpty(eventName))
        {
            ((dynamic)_scope?.Get(eventName))();
        }
    }

    protected override void RunEventWithInputsOutputs(string eventName)
    {
        if (!string.IsNullOrEmpty(eventName))
        {
            ((dynamic)_scope.Get(eventName))(_scope.Get("Inputs"), _scope.Get("Outputs"));
        }
    }

    protected override void CreateScriptEngine(ScriptEngines scriptEngine)
    {
        if (!IsPythonPathSet)
        {
            InitializePythonEngine();
        }
        if (IsPythonPathSet)
        {
            using (Py.GIL())
            {
                _scope?.Dispose();
                _scope = Py.CreateScope();
            }
        }
    }

    protected override dynamic ApplyTry(string convertUserScript)
    {
        using (Py.GIL())
        {
            return base.ApplyTry(convertUserScript);
        }
    }

    protected override void GetCalculatedValueTry(bool didWeJustApply, ref List<object> val, ref object value, ref object scriptClassProperties, object[] inputs, IScriptEngineParams engineParams = null)
    {
        using (Py.GIL())
        {
            base.GetCalculatedValueTry(didWeJustApply, ref val, ref value, ref scriptClassProperties, inputs, engineParams);
        }
    }

    protected override bool ExecuteScript(string script)
    {
        _scope.Exec(script);
        _pyObject = _scope.Get(ScriptClassObjectName);
        return true;
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("re-checked with three shapes: the decompiled body and an explicit Nullable<int> copy followed by a bitwise HasValue check were measured, then the same local-copy form used short-circuit &&. Both local-copy variants add Nullable/int locals after the first String instead of reusing Mathcad slots 1-2, and && replaces Mathcad's ceq/and with bne.un/brfalse; the remaining loop local slots also shift. Mathcad copies the parameter after the reset guard and into slot 1 again at the later loop check.")]
    public override bool ScriptInternalInputsInit(object[] inputs, int? currentInputSize, bool reset = false) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public override string ScriptInternalInputOutputsInit(string inOut, int length)
    {
        string text = string.Join(",", Enumerable.Repeat("{'Value': ''}", length));
        return inOut + " = [" + text + "]\r\n";
    }

    protected override void GetExistingEvents(string convertUserScript)
    {
        EventStart = ScriptClassObjectName + "Event_Start";
        if (!convertUserScript.Contains(EventStart.Split('(')[0]))
        {
            EventStart = string.Empty;
        }
        EventStop = ScriptClassObjectName + "Event_Stop";
        if (!convertUserScript.Contains(EventStop.Split('(')[0]))
        {
            EventStop = string.Empty;
        }
        EventExec = ScriptClassObjectName + "Event_Exec";
        if (!convertUserScript.Contains(EventExec.Split('(')[0]))
        {
            EventExec = string.Empty;
        }
    }

    protected override bool CanExecuteScript(out string exception)
    {
        if (!IsPythonPathSet)
        {
            exception = InputControlResources.Instance["PythonRequiredMessage"] as string;
            return false;
        }
        exception = null;
        return true;
    }

    protected override bool ShouldEngineInit()
    {
        return _scope == null || _pyObject == null;
    }

    public override bool CanExecEvent(string eventCommand)
    {
        if (!string.IsNullOrEmpty(Script))
        {
            return Script.Contains(ScriptClassObjectName + "_" + eventCommand);
        }
        return false;
    }

    public override IList<object> RunEventStandalone(string eventCommand, out string exception)
    {
        List<object> val = new List<object>();
        exception = null;
        try
        {
            using (Py.GIL())
            {
                string eventName = ScriptClassObjectName + "_" + eventCommand;
                RunEvent(eventName);
                ParseOutputCells(ref val);
            }
        }
        catch (Exception ex)
        {
            exception = ParseScriptEngineException(ex);
        }
        return val;
    }

    private int FillMatrix(dynamic pyObj, object[,] matrix, int rowIndex = 0)
    {
        if (IsPythonList(pyObj))
        {
            int num = 0;
            // Keep the foreach element in the PyObject local used by Mathcad's dynamic conversion.
            foreach (PyObject pyObject in pyObj)
            {
                if (IsPythonList(pyObject))
                {
                    rowIndex = FillMatrix(pyObject, matrix, rowIndex);
                }
                else if (IsPythonNumber(pyObject))
                {
                    matrix[rowIndex, num++] = double.Parse(pyObject.ToString(), CultureInfo.InvariantCulture);
                }
                else if (IsPythonString(pyObject))
                {
                    matrix[rowIndex, num++] = pyObject.ToString();
                }
            }
            rowIndex++;
        }
        return rowIndex;
    }

    private object[,] ConvertPythonListToMatrix(dynamic pyObj)
    {
        PyList pyList = PyList.AsList(pyObj);
        int pyListRowCount = GetPyListRowCount(pyList);
        int pyListColCount = GetPyListColCount(pyList);
        object[,] array = new object[pyListRowCount, pyListColCount];
        FillMatrix(pyList, array);
        return array;
    }

    protected override string ParseScriptEngineException(Exception ex)
    {
        if (ex is PythonException ex2)
        {
            return ParsePythonScriptEngineException(ex2);
        }
        return ex.Message;
    }

    protected string ParsePythonScriptEngineException(PythonException ex)
    {
        string text = ex.Message;
        if (text.Contains("CtrScriptClass"))
        {
            text = text.Replace("CtrScriptClass", ScriptClassObjectName);
        }
        string pattern = "line (\\d+)";
        text = Regex.Replace(text, pattern, (Match match) =>
        {
            int value = int.Parse(match.Groups[1].Value) - _linesCountErrorCurrection + 1;
            return $"line {value}";
        });
        return text;
    }

    protected override void ParseOutputCells(ref List<object> val)
    {
        dynamic val2 = _scope.Get("Outputs");
        foreach (dynamic item in val2)
        {
            switch (item["Value"].GetPythonType().ToString() as string)
            {
                case null:
                    goto default; // Release IL tests a null type name first and sends it to default before the string compares
                case "<class 'str'>":
                    val.Add(item["Value"].ToString());
                    break;
                case "<class 'list'>":
                    val.Add(ConvertPythonListToMatrix(item["Value"]));
                    break;
                default:
                    val.Add(double.Parse(item["Value"].ToString(), CultureInfo.InvariantCulture));
                    break;
                case "<class 'NoneType'>":
                    break;
            }
        }
    }

    public override void Dispose()
    {
    }
}
