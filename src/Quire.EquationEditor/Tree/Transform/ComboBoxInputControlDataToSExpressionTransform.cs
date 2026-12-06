#nullable disable
using System.Collections.Generic;
using System.Linq;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree.Transform;

public static partial class ComboBoxInputControlDataToSExpressionTransform
{
    public static string Transform(ComboBoxInputControlData data)
    {
        if (DebugTools.AssertNotNull(data, null).Failed)
        {
            return null;
        }

        string operatorSExpName = DefaultDescriptorTable.Default["ComboBoxControl"].OperatorSExpName;
        string titles = a(data.Titles, true);
        string values = string.Join(" ", data.Values.Select((MathNode node) => node.SExpression));
        string units = string.Join(" ", data.Units.Select((MathNode node) => node.SExpression));
        string titlesExpression = $"({"@titles"} {titles})";
        string unitsExpression = $"({"@units"} {units})";
        string valuesExpression = $"({"@values"} {values})";
        string tableTitle = a(data.TableTitle);
        return $"({operatorSExpName} {data.Rows} {data.Cols} {data.SelectedRowId} {tableTitle} {titlesExpression}{unitsExpression}{valuesExpression})";
    }

    private static string a(IList<string> items, bool quoteEmpty = false)
    {
        if (!items.All((string item) => item.IsNullOrEmpty()))
        {
            return string.Join(" ", items.Select((string text) =>
            {
                if (!quoteEmpty && !text.IsNullOrEmpty())
                {
                    return text;
                }

                return a(text);
            }));
        }

        return string.Empty;
    }

    private static string a(string text)
    {
        return "\"" + (text.IsNotEmpty() ? SExpressionUtility.EscapeStringValue(text) : string.Empty) + "\"";
    }

    partial class a_
    {
        static a_() => a__ = new a_();

        [MirrorVerified("Release IL")]
        public a_() { }

        [MirrorVerified("Release IL")]
        internal string b(MathNode mathNode) => mathNode.SExpression;

        [MirrorVerified("Release IL")]
        internal string a(MathNode mathNode) => mathNode.SExpression;

        [MirrorVerified("Release IL")]
        internal bool a(string text) => EnumerableExtensions.IsNullOrEmpty<char>(text);
    }

    partial class b
    {
        [MirrorVerified("Release IL")]
        public b() { }

        internal string a(string text)
        {
            if (!a_ && !text.IsNullOrEmpty())
            {
                return text;
            }

            return ComboBoxInputControlDataToSExpressionTransform.a(text);
        }
    }
}
