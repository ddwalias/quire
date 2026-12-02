using Quire.Calculation.Core;
using Quire.Controls.Core;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Xml.Serialization;
using System;
using System.Windows.Threading;
using Quire.EquationEditor.Tree;

namespace Quire.Controls.InputControls;

public partial class InputScriptableControlModelWithInputs
{
    public IInputScriptableControlDataWithInputs Data => (IInputScriptableControlDataWithInputs)_data;

    public Dispatcher Dispatcher => _dispatcher;

    public string InputFieldSExpression
    {
        get => Data.InputFieldSExpression;
        set => Data.InputFieldSExpression = value;
    }

    public int? InputFieldSize
    {
        get => Data.InputFieldSize;
        set => Data.InputFieldSize = value;
    }

    public bool ShouldCommitAtLeastOnce { get; }

    public bool IsBlockRunningScript { get; set; }

    public bool ShouldCommitIfDirty => true;

    private string _lazyMatrixSimpleResultNodeXml;

    protected readonly Dispatcher _dispatcher;

    public const string SexpressionTagInputs = "(@ScriptableControl ";

    private const string splitRL = "(unboxed 1) (unboxed 2)";

    public IResultNode EngineResultForSerialization => new EagerMatrixSimpleResultNode(2, 1)
    {
        [0, 0] = ResultConverter.ConvertToIResultNode(Data.InputsResultValue, isFlatMatrix: true),
        [1, 0] = ResultConverter.ConvertToIResultNode(Data.HasCalculatedValue ? Data.SelectedCalculatedValue.ToArray() : null)
    };

    public event Action CommitNeeded;

    public InputScriptableControlModelWithInputs(IInputControlEngineFactory factory, IInputControlDataCalculatedValue data)
        : base(factory, data)
    {
        _dispatcher = Dispatcher.CurrentDispatcher;
        CreateEngine(Data.EngineType);
        if (Data.Script == null)
        {
            Apply(scriptableEngine.Script, out var _, out var _, Data.InputsResultValue);
        }
        else if (Data.RL != null && Data.SelectedCalculatedValue == null)
        {
            Data.SelectedCalculatedValue = MapResultToOutputSize(ParsePrimeEngineResult(Data.RL), Data.OutputFieldSize);
        }
    }

    ~InputScriptableControlModelWithInputs()
    {
        Dispose();
    }

    private string GetInputFieldSExpression(string sExpression)
    {
        int num = sExpression.IndexOf("ScriptableControl") - 2;
        if (num < 0)
        {
            return null;
        }
        if (sExpression.IndexOf('(', num + 1) < 0)
        {
            return null;
        }
        sExpression = sExpression.Substring(num, sExpression.IndexOf('(', num + 1) - num) + ")";
        if (!Data.IsInputsExists)
        {
            return null;
        }
        return sExpression;
    }

    protected virtual bool HandleInputFieldResultChanged(object args)
    {
        InputsInit(args);
        return scriptableEngine.ScriptInternalInputsInit(Data.InputsResultValue, Data.InputFieldSize, !Data.IsInputsExists);
    }

    protected void InputsInit(object args)
    {
        object[] array = new object[1];
        if (args is object[,] array2)
        {
            array = new object[array2.GetLength(1)];
            for (int num = 0; num < array.Length; num++)
            {
                array[num] = array2[0, num];
            }
        }
        else
        {
            array[0] = args;
        }
        Data.InputsResultValue = array;
    }

    public void HandleSExpressionChanged(IEquationControl eq)
    {
        InputFieldSExpression = GetInputFieldSExpression(eq.EquationSExpression);
        HandleInputFieldSExpressionChanged(InputFieldSExpression, "(@ScriptableControl ");
        OutputFieldSize = GetFieldSizeFormSExpression(eq.EquationSExpression, "(:= (@MATRIX ");
    }

    public void HandleInputFieldSExpressionChanged(string inputFieldSExpression, string sexpressionTagInputs)
    {
        Size fieldSizeFormSExpression = GetFieldSizeFormSExpression(InputFieldSExpression, "(@ScriptableControl ");
        object[] array = new object[(int)fieldSizeFormSExpression.Width];
        Data.InputFieldSize = array.Length;
        if (Data.InputsResultValue != null || array.Length != 0)
        {
            if (Data.InputsResultValue == null && array.Length != 0)
            {
                Data.InputsResultValue = array;
            }
            else if (array.Length >= Data.InputsResultValue.Length)
            {
                Array.Copy(Data.InputsResultValue, array, Data.InputsResultValue.Length);
                Data.InputsResultValue = array;
            }
            else if (array.Length < Data.InputsResultValue.Length)
            {
                Data.IsNewInputResults = true;
            }
        }
    }

    public virtual void HandelValueIndexChangedAndCommit(object valueIndex)
    {
        HandelValueIndexChanged(valueIndex);
        HandelCommit();
    }

    public virtual void HandelValueIndexChanged(object valueIndex)
    {
        if (Data.SelectedValueIndex != (double)valueIndex)
        {
            Data.SelectedValueIndex = (double)valueIndex;
            OnPropertyChanged("SelectedIndex");
        }
    }

    public virtual void HandelCommit()
    {
        IsDirty = true;
        CommitNeeded?.Invoke();
    }

    protected object ParsePrimeEngineResult(string resultValue)
    {
        resultValue = resultValue.Replace("(list", "");
        MatchCollection matchCollection = Regex.Matches(resultValue, "(?<resultId>(?(\\()(?:\\((?:(?:[^()]*(?<open>\\())+(?:[^()]*(?<close-open>\\)))+)*[^()]*\\)(?(open)(?!)))|[^\\s()]+(?#endof-argmatch))(?#endof-resultId))", RegexOptions.IgnoreCase);
        if (matchCollection.Count == 0)
        {
            return 0.0;
        }
        Match match = matchCollection[0];
        if (match.Groups.Count == 0)
        {
            return 0.0;
        }
        Group obj = match.Groups[0];
        if (obj.Value.StartsWith("(number"))
        {
            MatchCollection matchCollection2 = Regex.Matches(obj.Value, "number (?<value>[0-9E\\-\\.\\+]+):0x[0-9a-fA-F]{8}", RegexOptions.IgnoreCase);
            if (matchCollection2.Count == 0)
            {
                return 0.0;
            }
            if (!double.TryParse(matchCollection2[0].Groups["value"].ToString(), out var result))
            {
                return 0.0;
            }
            return result;
        }
        if (obj.Value.StartsWith("(string"))
        {
            MatchCollection matchCollection3 = Regex.Matches(obj.Value, "string \"(?<value>[\\S\\s]*)\":0x[0-9a-fA-F]{8}", RegexOptions.IgnoreCase);
            if (matchCollection3.Count == 0)
            {
                return string.Empty;
            }
            return matchCollection3[0].Groups["value"].ToString();
        }
        if (obj.Value.StartsWith("(op_matrix"))
        {
            MatchCollection matchCollection4 = Regex.Matches(obj.Value, "\\((.*?)\\)", RegexOptions.IgnoreCase);
            if (matchCollection4.Count < 2)
            {
                return 0.0;
            }
            MatchCollection matchCollection5 = Regex.Matches(matchCollection4[0].Value, "\\(unboxed (.*?)\\)", RegexOptions.IgnoreCase);
            if (matchCollection5.Count == 0 || matchCollection5[0].Groups.Count < 2)
            {
                return 0.0;
            }
            int columnCount = int.Parse(matchCollection5[0].Groups[1].Value);
            MatchCollection matchCollection6 = Regex.Matches(matchCollection4[1].Value, "\\(unboxed (.*?)\\)", RegexOptions.IgnoreCase);
            if (matchCollection6.Count == 0 || matchCollection6[0].Groups.Count < 2)
            {
                return 0.0;
            }
            int rowCount = int.Parse(matchCollection6[0].Groups[1].Value);
            object[,] array = new object[columnCount, rowCount];
            for (int row = 0; row < rowCount; row++)
            {
                for (int column = 0; column < columnCount; column++)
                {
                    if (matchCollection4.Count > row * columnCount + column + 2)
                    {
                        array[column, row] = ParsePrimeEngineResult(matchCollection4[row * columnCount + column + 2].Value);
                    }
                }
            }
            return array;
        }
        if (obj.Value.StartsWith("(subscript:") && obj.Value.Contains("ui_result1{*}:"))
        {
            string resultValue2 = obj.Value.Substring(obj.Value.IndexOf("(unboxed 1) (unboxed 2)", StringComparison.Ordinal) + "(unboxed 1) (unboxed 2)".Length + 1);
            return ParsePrimeEngineResult(resultValue2);
        }
        return 0.0;
    }

    protected IList<object> MapResultToOutputSize(object result, Size outputSize)
    {
        if (outputSize.Height <= 1.0 && outputSize.Width == 0.0)
        {
            return new List<object> { result };
        }
        if (result is object[,] array && (double)array.GetLength(0) == outputSize.Height)
        {
            List<object> list = new List<object>(array.GetLength(0));
            for (int num = 0; num < array.GetLength(0); num++)
            {
                list.Add(array[num, 0]);
            }
            return list;
        }
        return null;
    }

    public bool Lock(bool wait)
    {
        return true;
    }

    public void Unlock()
    {
    }

    public bool ShouldSkipUnchangedValueMultiThreaded(string id)
    {
        return true;
    }

    public void Commit()
    {
    }

    public void PushResult(IResultNode resultNode, bool isRunScript = false)
    {
        object obj = null;
        if (resultNode is EagerMatrixSimpleResultNode eagerMatrixSimpleResultNode)
        {
            if (eagerMatrixSimpleResultNode.Rows == 1)
            {
                obj = ResultConverter.ConvertFromIResultNode(eagerMatrixSimpleResultNode);
            }
            else
            {
                obj = ResultConverter.ConvertFromIResultNode(eagerMatrixSimpleResultNode[0, 0]);
                Data.SelectedCalculatedValue = new List<object> { ResultConverter.ConvertFromIResultNode(eagerMatrixSimpleResultNode[1, 0]) };
            }
        }
        else if (resultNode is EmptySimpleResultNode && Data.RL != null)
        {
            Data.SelectedCalculatedValue = MapResultToOutputSize(ParsePrimeEngineResult(Data.RL), Data.OutputFieldSize);
        }
        if (obj != null)
        {
            HandleInputFieldResultChanged(obj);
        }
        if (isRunScript)
        {
            RunScript();
            HandelCommit();
        }
    }

    public void SetState(CalculatableState newState, bool isAutoCalc = false)
    {
        if (State == CalculatableState.Pasting)
        {
            if (!isAutoCalc)
            {
                State = newState;
            }
        }
        else if (State != newState)
        {
            State = newState;
        }
    }

    public void SetValue(string id, object inputs, bool isAutoCalc)
    {
        Data.IsNewInputResults = HandleInputFieldResultChanged(inputs);
        if (Data.IsNewInputResults)
        {
            SetState(CalculatableState.Calculate, isAutoCalc);
        }
    }

    public object GetValue(string id, bool isRunScriptingOnRecalculate, bool isAutoCalc)
    {
        if (State == CalculatableState.Calculate)
        {
            RunScript();
        }
        else if (IsRunScriptNeeded(isRunScriptingOnRecalculate))
        {
            RunScript(isRecalculate: true);
        }
        SetState(CalculatableState.Commit);
        if (!Data.HasCalculatedValue)
        {
            return null;
        }
        return Data.SelectedCalculatedValue;
    }

    private bool IsRunScriptNeeded(bool isRunScript)
    {
        if ((State != CalculatableState.Pasting) & isRunScript)
        {
            return true;
        }
        return false;
    }

    protected virtual void RunScript(bool isRecalculate = false)
    {
        object value = Data.SelectedValueIndex;
        RunScriptInternal(ref value, isRecalculate);
    }

    protected void RunScriptInternal(ref object value, bool isRecalculate = false)
    {
        if (IsEnabled && IsFunctionalityEnabled && !IsBlockRunningScript)
        {
            string exception;
            object scriptControlObject;
            _data.SelectedCalculatedValue = scriptableEngine.GetCalculatedValue(Script, ref value, out scriptControlObject, out exception, Data.InputsResultValue, new ScriptEngineParams(Data)
            {
                IsRecalculate = isRecalculate
            });
            HandlePostInputFieldResultChanged(ref value, scriptControlObject, exception, isRecalculate);
            HandlePostError(exception);
            HandelValueIndexChanged(value);
        }
    }
}
