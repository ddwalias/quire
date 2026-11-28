#nullable disable
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Quire.Controls.Core;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree.Transform;

public static partial class ParsedSExpressionToComboBoxInputControlData
{
    public static ComboBoxInputControlData Transform(ParsedSExpression parsed)
    {
        ComboBoxInputControlData data = null;
        if (parsed.SExpList.Count == 8 && parsed.SExpList[0].Value == DefaultDescriptorTable.Default["ComboBoxControl"].OperatorSExpName && a(parsed, 1, out int A_) && a(parsed, 2, out int A_2) && a(parsed, 3, out int A_3) && a(parsed, 4, out string A_4) && a(parsed, 5, "@titles", out List<string> A_5) && a(parsed, 6, "@units", out List<MathNode> A_6) && a(parsed, 7, "@values", out List<MathNode> A_7))
        {
            data = ComboBoxInputControlData.a(A_, A_2, A_3, A_4, A_5, A_6, A_7, A_7: true);
        }
        if (data == null)
        {
            throw new InvalidSExpression("Invalid SExpression for ComboBox control");
        }
        return data;
    }

    public static IInputControlData Transform(string mathNodeName, InputControlTypes inputControlTypes, ParsedSExpression parsed)
    {
        IInputControlData inputControlData = InputControlDataCreator.Create(mathNodeName, inputControlTypes);
        int num = 1;
        foreach (ParsedSExpression sExp in parsed.SExpList)
        {
            if (!sExp.HasList)
            {
                continue;
            }
            if (inputControlData is IInputControlDataWithValues inputControlDataWithValues && sExp.SExpList[0].Value == "@values")
            {
                a(parsed, num, "@values", out List<string> A_);
                if (A_ != null)
                {
                    inputControlDataWithValues.Values = new Collection<string>(A_);
                }
                else if (inputControlData is TextBoxScriptableControlData)
                {
                    inputControlDataWithValues.Values = new Collection<string> { string.Empty };
                }
                else
                {
                    inputControlDataWithValues.Values = new Collection<string>();
                }
            }
            else if (inputControlData is IInputScriptableControlData inputScriptableControlData && sExp.SExpList[0].Value == "@script")
            {
                a(parsed, num, "@script", out List<string> A_2);
                if (A_2 != null)
                {
                    inputScriptableControlData.Script = A_2[0];
                }
                inputScriptableControlData.IsNeedsCalculate = true;
            }
            else if (inputControlData is IInputControlDataCalculatedValue inputControlDataCalculatedValue && sExp.SExpList[0].Value == "@index")
            {
                a(parsed, num, "@index", out List<string> A_3);
                if (A_3 != null)
                {
                    inputControlDataCalculatedValue.SelectedValueIndex = double.Parse(A_3[0], CultureInfo.InvariantCulture);
                }
            }
            else if (inputControlData is IInputControlDataCalculatedValue inputControlDataCalculatedValue2 && sExp.SExpList[0].Value == "@RL")
            {
                a(parsed, num, "@RL", out List<string> A_4);
                if (A_4 != null)
                {
                    inputControlDataCalculatedValue2.RL = Encoding.UTF8.GetString(Convert.FromBase64String(A_4[0]));
                }
            }
            else if (inputControlData is IInputControlDataCalculatedValue inputControlDataCalculatedValue3 && sExp.SExpList[0].Value == "@oSize")
            {
                a(parsed, num, "@oSize", out List<string> A_5);
                if (A_5 != null)
                {
                    inputControlDataCalculatedValue3.OutputFieldSize = new Size(double.Parse(A_5[0].Split(',')[0]), double.Parse(A_5[0].Split(',')[1]));
                }
            }
            else if (inputControlData is IInputResizableControlData inputResizableControlData && sExp.SExpList[0].Value == "@width")
            {
                a(parsed, num, "@width", out List<string> A_6);
                if (A_6 != null)
                {
                    inputResizableControlData.Width = double.Parse(A_6[0], CultureInfo.InvariantCulture);
                }
            }
            else if (inputControlData is IInputResizableControlData inputResizableControlData2 && sExp.SExpList[0].Value == "@height")
            {
                a(parsed, num, "@height", out List<string> A_7);
                if (A_7 != null)
                {
                    inputResizableControlData2.Height = double.Parse(A_7[0], CultureInfo.InvariantCulture);
                }
            }
            else if (inputControlData is IInputScriptableControlData inputScriptableControlData2 && sExp.SExpList[0].Value == "@scriptEngine")
            {
                a(parsed, num, "@scriptEngine", out List<string> A_8);
                if (A_8 != null)
                {
                    inputScriptableControlData2.EngineType = (InputControlEngineTypes)Enum.Parse(typeof(InputControlEngineTypes), A_8[0]);
                }
            }
            else if (inputControlData is IInputScriptableControlDataWithInputs inputScriptableControlDataWithInputs && sExp.SExpList[0].Value == "@inputField")
            {
                a(parsed, num, "@inputField", out List<string> A_9);
                if (A_9 != null && A_9[0] != null)
                {
                    inputScriptableControlDataWithInputs.InputFieldSExpression = "(@ScriptableControl" + A_9[0] + ")";
                }
            }
            else if (inputControlData is IInputScriptableControlDataWithInputs inputScriptableControlDataWithInputs2 && sExp.SExpList[0].Value == "@inputShown")
            {
                a(parsed, num, "@inputShown", out List<string> A_10);
                if (A_10 != null && A_10[0] != string.Empty)
                {
                    inputScriptableControlDataWithInputs2.IsInputsAreaShown = bool.Parse(A_10[0]);
                }
            }
            else if (inputControlData is IInputScriptableControlDataWithInputs inputScriptableControlDataWithInputs3 && sExp.SExpList[0].Value == "@Evaluation")
            {
                a(parsed, num, "@Evaluation", out List<string> A_11);
                if (A_11 != null && A_11[0] != string.Empty)
                {
                    inputScriptableControlDataWithInputs3.IsInputsExists = bool.Parse(A_11[0]);
                }
            }
            else if (inputControlData is ListBoxScriptableControlData listBoxScriptableControlData)
            {
                if (sExp.SExpList[0].Value == "@Sort")
                {
                    a(parsed, num, "@Sort", out List<string> A_12);
                    if (A_12 != null && A_12[0] != string.Empty)
                    {
                        listBoxScriptableControlData.Sort = bool.Parse(A_12[0]);
                    }
                }
                if (sExp.SExpList[0].Value == "@alignment")
                {
                    a(parsed, num, "@alignment", out List<string> A_13);
                    if (A_13 != null && A_13[0] != string.Empty)
                    {
                        listBoxScriptableControlData.FlowDirection = (FlowDirection)Enum.Parse(typeof(FlowDirection), A_13[0]);
                    }
                }
            }
            else if (inputControlData is CheckBoxScriptableControlData checkBoxScriptableControlData)
            {
                if (sExp.SExpList[0].Value == "@alignment")
                {
                    a(parsed, num, "@alignment", out List<string> A_14);
                    if (A_14 != null && A_14[0] != string.Empty)
                    {
                        checkBoxScriptableControlData.FlowDirection = (FlowDirection)Enum.Parse(typeof(FlowDirection), A_14[0]);
                    }
                }
            }
            else if (inputControlData is RadioButtonScriptableControlData radioButtonScriptableControlData)
            {
                if (sExp.SExpList[0].Value == "@alignment")
                {
                    a(parsed, num, "@alignment", out List<string> A_15);
                    if (A_15 != null && A_15[0] != string.Empty)
                    {
                        radioButtonScriptableControlData.FlowDirection = (FlowDirection)Enum.Parse(typeof(FlowDirection), A_15[0]);
                    }
                }
                if (sExp.SExpList[0].Value == "@orientation")
                {
                    a(parsed, num, "@orientation", out List<string> A_16);
                    if (A_16 != null && A_16[0] != string.Empty)
                    {
                        radioButtonScriptableControlData.Orientation = (Orientation)Enum.Parse(typeof(Orientation), A_16[0]);
                    }
                }
            }
            else if (inputControlData is SliderScriptableControlData sliderScriptableControlData)
            {
                if (sExp.SExpList[0].Value == "@tickPlacement")
                {
                    a(parsed, num, "@tickPlacement", out List<string> A_17);
                    if (A_17 != null && A_17[0] != string.Empty)
                    {
                        sliderScriptableControlData.TickPlacement = (TickPlacement)Enum.Parse(typeof(TickPlacement), A_17[0]);
                    }
                }
                else if (sExp.SExpList[0].Value == "@orientation")
                {
                    a(parsed, num, "@orientation", out List<string> A_18);
                    if (A_18 != null && A_18[0] != string.Empty)
                    {
                        sliderScriptableControlData.Orientation = (Orientation)Enum.Parse(typeof(Orientation), A_18[0]);
                    }
                }
                else if (sExp.SExpList[0].Value == "@minimum")
                {
                    a(parsed, num, "@minimum", out List<string> A_19);
                    if (A_19 != null && A_19[0] != string.Empty)
                    {
                        sliderScriptableControlData.Minimum = double.Parse(A_19[0], CultureInfo.InvariantCulture);
                    }
                }
                else if (sExp.SExpList[0].Value == "@maximum")
                {
                    a(parsed, num, "@maximum", out List<string> A_20);
                    if (A_20 != null && A_20[0] != string.Empty)
                    {
                        sliderScriptableControlData.Maximum = double.Parse(A_20[0], CultureInfo.InvariantCulture);
                    }
                }
                else if (sExp.SExpList[0].Value == "@showminmax")
                {
                    a(parsed, num, "@showminmax", out List<string> A_21);
                    if (A_21 != null && A_21[0] != string.Empty)
                    {
                        sliderScriptableControlData.ShowMinMax = bool.Parse(A_21[0]);
                    }
                }
                else if (sExp.SExpList[0].Value == "@invert")
                {
                    a(parsed, num, "@invert", out List<string> A_22);
                    if (A_22 != null && A_22[0] != string.Empty)
                    {
                        sliderScriptableControlData.Invert = bool.Parse(A_22[0]);
                    }
                }
                else if (sExp.SExpList[0].Value == "@largeChange")
                {
                    a(parsed, num, "@largeChange", out List<string> A_23);
                    if (A_23 != null && A_23[0] != string.Empty)
                    {
                        sliderScriptableControlData.LargeChange = double.Parse(A_23[0], CultureInfo.InvariantCulture);
                    }
                }
                else if (sExp.SExpList[0].Value == "@smallChange")
                {
                    a(parsed, num, "@smallChange", out List<string> A_24);
                    if (A_24 != null && A_24[0] != string.Empty)
                    {
                        sliderScriptableControlData.SmallChange = double.Parse(A_24[0], CultureInfo.InvariantCulture);
                    }
                }
                else if (sExp.SExpList[0].Value == "@tickFrequency")
                {
                    a(parsed, num, "@tickFrequency", out List<string> A_25);
                    if (A_25 != null && A_25[0] != string.Empty)
                    {
                        sliderScriptableControlData.TickFrequency = double.Parse(A_25[0], CultureInfo.InvariantCulture);
                    }
                }
                else if (sExp.SExpList[0].Value == "@border")
                {
                    a(parsed, num, "@border", out List<string> A_26);
                    if (A_26 != null && A_26[0] != string.Empty)
                    {
                        sliderScriptableControlData.Border = bool.Parse(A_26[0]);
                    }
                }
            }
            else if (inputControlData is TextBoxScriptableControlData textBoxScriptableControlData)
            {
                if (sExp.SExpList[0].Value == "@alignment")
                {
                    a(parsed, num, "@alignment", out List<string> A_27);
                    if (A_27 != null && A_27[0] != string.Empty)
                    {
                        textBoxScriptableControlData.TextAlignment = (TextAlignment)Enum.Parse(typeof(TextAlignment), A_27[0]);
                    }
                }
                else if (sExp.SExpList[0].Value == "@acceptsReturn")
                {
                    a(parsed, num, "@acceptsReturn", out List<string> A_28);
                    if (A_28 != null && A_28[0] != string.Empty)
                    {
                        textBoxScriptableControlData.AcceptsReturn = bool.Parse(A_28[0]);
                    }
                }
                else if (sExp.SExpList[0].Value == "@readOnly")
                {
                    a(parsed, num, "@readOnly", out List<string> A_29);
                    if (A_29 != null && A_29[0] != string.Empty)
                    {
                        textBoxScriptableControlData.IsReadOnly = bool.Parse(A_29[0]);
                    }
                }
            }
            num++;
        }
        return inputControlData;
    }

    [MirrorStub]
    [MirrorBlocked("Mathcad shares one return false block placed before the body and assigns the item list with stloc and ldloc inside the condition, a layout Roslyn does not emit")]
    private static bool a(ParsedSExpression A_0, int A_1, string A_2, out List<MathNode> A_3) => throw MirrorStub.NotImplemented();

    [MirrorStub]
    [MirrorBlocked("the HasValue lambda is Mathcad's method b inside nested class b, which C# cannot declare because a member cannot share its enclosing type's name")]
    private static bool a(ParsedSExpression A_0, int A_1, string A_2, out List<string> A_3) => throw MirrorStub.NotImplemented();

    private static bool a(ParsedSExpression A_0, int A_1, out string A_2)
    {
        ParsedSExpression item = A_0.SExpList[A_1];
        A_2 = item.Value;
        return item.HasValue;
    }

    private static bool a(ParsedSExpression A_0, int A_1, out int A_2)
    {
        A_2 = 0;
        ParsedSExpression item = A_0.SExpList[A_1];
        if (item.HasValue)
        {
            return int.TryParse(item.Value, out A_2);
        }
        return false;
    }

    private static partial class a_
    {
        public const int a = 0;

        public const int b = 1;

        public const int c = 2;

        public const int d = 3;

        public const int e = 4;

        public const int f = 5;

        public const int g = 6;

        public const int h = 7;
    }

    partial class b
    {
        [MirrorName("a")]
        public static readonly b a_;

        [MirrorName("b")]
        public static Func<ParsedSExpression, bool> b_;

        [MirrorName("c")]
        public static Func<ParsedSExpression, MathNode> c_;

        [MirrorName("d")]
        public static Func<ParsedSExpression, bool> d_;

        public static Func<ParsedSExpression, string> e;

        static b()
        {
            a_ = new b();
        }

        [MirrorVerified("Release IL")]
        public b() { }

        internal bool d(ParsedSExpression A_0)
        {
            return A_0.IsValid;
        }

        internal MathNode c(ParsedSExpression A_0)
        {
            return SExpressionToMathNodeTransform.Default.f(A_0);
        }

        internal string a(ParsedSExpression A_0)
        {
            return A_0.Value;
        }
    }
}
