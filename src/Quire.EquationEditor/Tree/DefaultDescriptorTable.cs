#nullable disable
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Quire.Controls.Core;
using Quire.EquationEditor.Tree.Parsing;
using Quire.EquationEditor.Tree.Parsing.Panceaux;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;

namespace Quire.EquationEditor.Tree;

public partial class DefaultDescriptorTable
{
    private static partial class a_
    {
        public const int a = 10;
        public const int b = 10;
        public const int c = 11;
        public const int d = 20;
        public const int e = 20;
        public const int f = 21;
        public const int g = 30;
        public const int h = 40;
        public const int i = 41;
        public const int j = 50;
        public const int k = 51;
        public const int l = 70;
        public const int m = 71;
        public const int n = 72;
        private const int o = 80;
        public const int p = 80;
        public const int q = 80;
        public const int r = 80;
        public const int s = 80;
        public const int t = 80;
        public const int u = 80;
        public const int v = 81;
        public const int w = 90;
        public const int x = 90;
        public const int y = 100;
        public const int z = 100;
        public const int aa = 110;
        public const int ab = 110;
        public const int ac = 110;
        public const int ad = 110;
        public const int ae = 110;
        public const int af = 120;
        public const int ag = 120;
        public const int ah = 130;
        public const int ai = 130;
        public const int aj = 140;
        public const int ak = 140;
        public const int al = 141;
        public const int am = 142;
        public const int an = 143;
        public const int ao = 150;
        public const int ap = 150;
        public const int aq = 160;
        public const int ar = 160;
        public const int @as = 160;
        public const int at = 160;
        public const int au = 170;
        public const int av = 170;
        public const int aw = 180;
        public const int ax = 180;
        public const int ay = 180;
        public const int az = 180;
        public const int a0 = 180;
        public const int a1 = 190;
        public const int a2 = 190;
        public const int a3 = 200;
        public const int a4 = 200;
        public const int a5 = 200;
        public const int a6 = 200;
        public const int a7 = 200;
        public const int a8 = 290;
        public const int a9 = 290;
        public const int ba = 290;
        public const int bb = 290;
        public const int bc = 290;
        public const int bd = 290;
        public const int be = 299;
        public const int bf = 300;
        public const int bg = 300;
        public const int bh = 2147483647;
        public const int bi = 2147483647;
        public const int bj = 2147483647;
        public const int bk = 2147483647;
        public const int bl = 2147483647;
        public const int bm = 2147483647;
        public const int bn = 2147483647;
        public const int bo = 2147483647;
        public const int bp = 2147483647;
        public const int bq = 2147483647;
        public const int br = 2147483647;
        public const int bs = 2147483647;
        public const int bt = 2147483647;
        public const int bu = 2147483647;
        public const int bv = 2147483647;
    }

    private static partial class b_
    {
        public static System.Func<Quire.Native.PtcEquationEditor.r, Quire.EquationEditor.Tree.INodeInfo, Quire.EquationEditor.Tree.MathNode[], Quire.EquationEditor.Tree.MathNode> a;
        public static System.Func<Quire.Native.PtcEquationEditor.r, Quire.EquationEditor.Tree.INodeInfo, Quire.EquationEditor.Tree.MathNode[], Quire.EquationEditor.Tree.MathNode> b;
        public static System.Func<Quire.Native.PtcEquationEditor.r, Quire.EquationEditor.Tree.INodeInfo, Quire.EquationEditor.Tree.MathNode[], Quire.EquationEditor.Tree.MathNode> c;
    }


    [MirrorVerified("Release IL")]
    private void f()
    {
        List<Delegate0> delegates = new List<Delegate0>();
        MathNodeDescriptor placeholder = new MathNodeDescriptor("PLACEHOLDER");
        placeholder.Precedence = int.MaxValue;
        placeholder.IsScopable = false;
        placeholder.IsPlaceholder = true;
        placeholder.AllowCaretOnLeft = true;
        placeholder.AllowCaretOnRight = true;
        placeholder.RLFormat = "-PLACEHOLDER:0x{1:x8}";
        placeholder.OperatorVisualRepresentation = "\u2592";
        placeholder.XMLFormat = "placeholder";
        placeholder.OperatorSExpName = "@PLACEHOLDER";
        Add(placeholder);
        MathNodeDescriptor result = new MathNodeDescriptor("RESULT");
        result.Precedence = int.MaxValue;
        result.IsPlaceholder = true;
        result.OperatorSExpName = "@RESULT";
        result.RestrictAncestor(new Rule(0, new string[] { "RSCALE" }), new TransformTo("PLACEHOLDER"));
        result.RestrictAncestor(new Rule(2, new string[] { "SYMBOLIC_EVALUATION" }), new TransformTo("PLACEHOLDER"));
        Add(result);
        MathNodeDescriptor emptyFunctionName = new MathNodeDescriptor("EMPTY_FUNCTION_NAME");
        emptyFunctionName.RLFormat = "-PLACEHOLDER:0x{1:x8}";
        emptyFunctionName.OperatorSExpName = "@EMPTY";
        emptyFunctionName.Precedence = int.MaxValue;
        emptyFunctionName.IsPlaceholder = true;
        emptyFunctionName.AlsoRemoveParent = true;
        emptyFunctionName.DeleteParentInsteadOfNode = true;
        emptyFunctionName.IsScopable = false;
        emptyFunctionName.OperatorVisualRepresentation = "\u2592";
        emptyFunctionName.RestrictParent(new Rule(new string[] { "APPLY", "FUNCTION_DEFINITION", "GRADIENT" }), new TransformTo("PLACEHOLDER"));
        Add(emptyFunctionName);
        MathNodeDescriptor comboboxcontrol = new MathNodeDescriptor("ComboBoxControl");
        comboboxcontrol.Precedence = int.MaxValue;
        comboboxcontrol.OperatorSExpName = "@ComboBoxControl";
        comboboxcontrol.AllowCaretOnLeft = true;
        comboboxcontrol.AllowCaretOnRight = true;
        comboboxcontrol.DistinctNodeEdges = true;
        comboboxcontrol.HasCaretPositions = false;
        comboboxcontrol.ValueType = NodeValueType.Other;
        comboboxcontrol.IsLiteral = true;
        comboboxcontrol.ExplicitValue = true;
        comboboxcontrol.InfoType = typeof(ComboBoxControlNodeInfo);
        Add(comboboxcontrol);
        e();
        MathNodeDescriptor numeric = new MathNodeDescriptor("NUMERIC");
        numeric.RLFormat = "(number {0}:0x{1:x8})";
        numeric.Precedence = int.MaxValue;
        numeric.ValueType = NodeValueType.SupportString;
        numeric.HasCaretPositions = true;
        numeric.InfoType = typeof(StringValueNodeInfo);
        numeric.IsLiteral = true;
        numeric.AllowCaretOnLeft = true;
        numeric.AllowCaretOnRight = true;
        string suffix = "(E[+-][0-9]+)?[ijbBoOhH]?$";
        string pattern = string.Format("^[0-9]+(\\.[0-9]*)?{0}|^\\.[0-9]+{1}|^[0-9]+[0-9A-Fa-f]*[hH]$|^[0-9]+[0-9A-Fa-f]*\\.[0-9A-Fa-f]+[hH]$|^\\.[0-9A-Fa-f]+[hH]$", suffix, suffix);
        numeric.MatchRegex = new Regex(pattern);
        numeric.ValidValueRegex = new Regex("^[0-9]+(\\.[0-9]*)?(E[+-][0-9]+)?[ijbBoOhH]?$|^0(\\.[0-9]*)?(E[+-][0-9]+)?[ijbBoOhH]?$|^(\\.[0-9]+)(E[+-][0-9]+)?[ijbBoOhH]?$|^[0-9]+[0-9A-Fa-f]*[hH]$|^[0-9]+[0-9A-Fa-f]*\\.[0-9A-Fa-f]+[hH]$|^\\.[0-9A-Fa-f]+[hH]$", RegexOptions.Singleline);
        Add(numeric);
        MathNodeDescriptor identifier = new MathNodeDescriptor("IDENTIFIER");
        identifier.RLFormat = "mc_{0}:0x{1:x8}";
        identifier.XMLFormat = "id";
        identifier.Precedence = int.MaxValue;
        identifier.ValueType = NodeValueType.SupportString;
        identifier.HasCaretPositions = true;
        identifier.InfoType = typeof(IdentifierNodeInfo);
        identifier.ValidValueRegex = new Regex("^([^0-9\\.\\s\\p{C}]|[\\u0086\\u0087])([^\\s\\p{C}]|[\\u0086\\u0087])*$|^(\\.([0-9]*([^0-9\\s\\p{C}]|[\\u0086\\u0087])[0-9]*)*)$", RegexOptions.Singleline);
        identifier.AllowCaretOnLeft = true;
        identifier.AllowCaretOnRight = true;
        Add(identifier);
        MathNodeDescriptor stringDesc = new MathNodeDescriptor("STRING");
        stringDesc.SExpFormat = "\"{1}\"{2}";
        stringDesc.RLFormat = "(string \"{0}\"{{}}:0x{1:x8})";
        stringDesc.Precedence = int.MaxValue;
        stringDesc.ValueType = NodeValueType.SupportString;
        stringDesc.ExplicitValue = true;
        stringDesc.HasCaretPositions = true;
        stringDesc.InfoType = typeof(StringValueNodeInfo);
        stringDesc.IsLiteral = true;
        stringDesc.ValidValueRegex = new Regex("^\\P{C}*\\z", RegexOptions.Singleline);
        stringDesc.DistinctNodeEdges = true;
        stringDesc.AllowCaretOnLeft = true;
        stringDesc.AllowCaretOnRight = true;
        Add(stringDesc);
        MathNodeDescriptor collapsedMatrix = new MathNodeDescriptor("COLLAPSED_MATRIX");
        collapsedMatrix.SExpFormat = "({0}{2} \"{1}\")";
        collapsedMatrix.OperatorSExpName = "@COLLAPSED_MATRIX";
        collapsedMatrix.Precedence = int.MaxValue;
        collapsedMatrix.InfoType = typeof(StringValueNodeInfo);
        collapsedMatrix.az = b_.a ??= new(r.a);
        collapsedMatrix.RestrictParent(new Rule("MATRIX", Array.Empty<int>()), new ReplaceWith("MATRIX"));
        collapsedMatrix.RestrictParent(new Rule(0, new string[] { "SCALE" }), new ReplaceWith("MATRIX"));
        collapsedMatrix.RestrictAncestor(new Rule(0, new string[] { "RSCALE" }), new ReplaceWith("MATRIX"));
        Add(collapsedMatrix);
        MathNodeDescriptor evaluationResult = new MathNodeDescriptor("EVALUATION_RESULT");
        evaluationResult.Precedence = int.MaxValue;
        evaluationResult.RLFormat = " ";
        evaluationResult.ValueType = NodeValueType.SupportString;
        evaluationResult.HasCaretPositions = true;
        evaluationResult.AllowCaretOnLeft = true;
        evaluationResult.AllowCaretOnRight = true;
        evaluationResult.InfoType = typeof(StringValueNodeInfo);
        evaluationResult.ValidValueRegex = new Regex(".+");
        evaluationResult.MatchRegex = null;
        evaluationResult.RestrictParent(new Rule(0, new string[] { "RSCALE" }));
        evaluationResult.OperatorVisualRepresentation = "?";
        Add(evaluationResult);
        MathNodeDescriptor limitSide = new MathNodeDescriptor("LIMIT_SIDE");
        limitSide.Precedence = int.MaxValue;
        limitSide.ValueType = NodeValueType.Other;
        limitSide.ExplicitValue = true;
        limitSide.InfoType = typeof(LimitSideNodeInfo);
        limitSide.AllowCaretOnLeft = false;
        limitSide.AllowCaretOnRight = false;
        limitSide.HasCaretPositions = false;
        limitSide.MustScopeParent = true;
        limitSide.IsScopable = false;
        limitSide.RestrictParent(new Rule(2, new string[] { "LIMIT" }));
        Add(limitSide);
        MathNodeDescriptor addition = new MathNodeDescriptor("ADDITION");
        addition.RLFormat = "(op_add:0x{1:x8} {2} {3})";
        addition.XMLFormat = "plus";
        addition.SplitOposite = "LB_ADDITION";
        addition.OperatorSymbol = '\u002B';
        addition.OperatorSymbolMargin = 2;
        addition.OperatorSExpName = "+";
        addition.ChildCount = 2;
        addition.Fixity = Fixity.Infix;
        addition.LineSpan = LineSpan.VariantLine;
        addition.Associativity = Associativity.None;
        addition.NavigablePartCount = 1;
        addition.SetNavigablePartPositions(new int[] { 1 });
        addition.Precedence = 100;
        addition.OperatorVisualRepresentation = "+";
        Add(addition);
        MathNodeDescriptor subtraction = new MathNodeDescriptor("SUBTRACTION");
        subtraction.RLFormat = "(op_sub:0x{1:x8} {2} {3})";
        subtraction.XMLFormat = "minus";
        subtraction.SplitOposite = "LB_SUBTRACTION";
        subtraction.OperatorSymbol = '\u002D';
        subtraction.OperatorSymbolMargin = 2;
        subtraction.OperatorSExpName = "-";
        subtraction.ChildCount = 2;
        subtraction.Fixity = Fixity.Infix;
        subtraction.LineSpan = LineSpan.VariantLine;
        subtraction.Associativity = Associativity.Left;
        subtraction.NavigablePartCount = 1;
        subtraction.SetNavigablePartPositions(new int[] { 1 });
        subtraction.Precedence = 100;
        subtraction.SetAlternates(new string[] { "NEGATION" });
        subtraction.OperatorVisualRepresentation = "-";
        subtraction.Family = OperatorFamily.Minus;
        Add(subtraction);
        MathNodeDescriptor multiplication = new MathNodeDescriptor("MULTIPLICATION");
        multiplication.RLFormat = "(op_mult:0x{1:x8} {2} {3})";
        multiplication.XMLFormat = "mult";
        multiplication.SplitOposite = "LB_MULTIPLICATION";
        multiplication.OperatorSymbol = '\u22C5';
        multiplication.OperatorSymbolMargin = 2;
        multiplication.OperatorSExpName = "*";
        multiplication.ChildCount = 2;
        multiplication.Fixity = Fixity.Infix;
        multiplication.LineSpan = LineSpan.VariantLine;
        multiplication.Associativity = Associativity.None;
        multiplication.NavigablePartCount = 1;
        multiplication.SetNavigablePartPositions(new int[] { 1 });
        multiplication.Precedence = 140;
        multiplication.OperatorVisualRepresentation = "*";
        Add(multiplication);
        MathNodeDescriptor crossproduct = new MathNodeDescriptor("CROSSPRODUCT");
        crossproduct.RLFormat = "(op_cross:0x{1:x8} {2} {3})";
        crossproduct.XMLFormat = "crossProduct";
        crossproduct.OperatorSymbol = '\u2A2F';
        crossproduct.OperatorSymbolMargin = 2;
        crossproduct.OperatorSExpName = "@CROSS";
        crossproduct.ChildCount = 2;
        crossproduct.Fixity = Fixity.Infix;
        crossproduct.LineSpan = LineSpan.VariantLine;
        crossproduct.Associativity = Associativity.Right;
        crossproduct.NavigablePartCount = 1;
        crossproduct.SetNavigablePartPositions(new int[] { 1 });
        crossproduct.Precedence = 120;
        crossproduct.OperatorVisualRepresentation = '\u2A2F'.ToString();
        Add(crossproduct);
        MathNodeDescriptor convolution = new MathNodeDescriptor("CONVOLUTION");
        convolution.RLFormat = "(op_apply:0x{1:x8} mc_convolve {2} {3})";
        convolution.XMLFormat = "convolution";
        convolution.OperatorSymbol = '\u2217';
        convolution.OperatorSymbolMargin = 2;
        convolution.OperatorSExpName = "@CONVOLVE";
        convolution.ChildCount = 2;
        convolution.Fixity = Fixity.Infix;
        convolution.LineSpan = LineSpan.VariantLine;
        convolution.Associativity = Associativity.Right;
        convolution.NavigablePartCount = 1;
        convolution.SetNavigablePartPositions(new int[] { 1 });
        convolution.Precedence = 90;
        convolution.OperatorVisualRepresentation = '\u2217'.ToString();
        Add(convolution);
        MathNodeDescriptor circconvolution = new MathNodeDescriptor("CIRCCONVOLUTION");
        circconvolution.RLFormat = "(op_apply:0x{1:x8} mc_convolve {2} {3} (number 1))";
        circconvolution.XMLFormat = "circconvolution";
        circconvolution.OperatorSymbol = '\u229B';
        circconvolution.OperatorSymbolMargin = 2;
        circconvolution.OperatorSExpName = "@CCONVOLVE";
        circconvolution.ChildCount = 2;
        circconvolution.Fixity = Fixity.Infix;
        circconvolution.LineSpan = LineSpan.VariantLine;
        circconvolution.Associativity = Associativity.Right;
        circconvolution.NavigablePartCount = 1;
        circconvolution.SetNavigablePartPositions(new int[] { 1 });
        circconvolution.Precedence = 90;
        circconvolution.OperatorVisualRepresentation = '\u229B'.ToString();
        Add(circconvolution);
        MathNodeDescriptor inlineDivision = new MathNodeDescriptor("INLINE_DIVISION");
        inlineDivision.RLFormat = "(op_div:0x{1:x8} {2} {3})";
        inlineDivision.SplitOposite = "LB_INLINE_DIVISION";
        inlineDivision.OperatorSExpName = "\u00F7";
        inlineDivision.OperatorSymbol = '\u00F7';
        inlineDivision.OperatorSymbolMargin = 2;
        inlineDivision.ChildCount = 2;
        inlineDivision.Fixity = Fixity.Infix;
        inlineDivision.LineSpan = LineSpan.VariantLine;
        inlineDivision.Associativity = Associativity.Left;
        inlineDivision.NavigablePartCount = 1;
        inlineDivision.SetNavigablePartPositions(new int[] { 1 });
        inlineDivision.Precedence = 140;
        inlineDivision.OperatorVisualRepresentation = "\u00F7";
        Add(inlineDivision);
        MathNodeDescriptor division = new MathNodeDescriptor("DIVISION");
        division.RLFormat = "(op_div:0x{1:x8} {2} {3})";
        division.XMLFormat = "div";
        division.OperatorSExpName = "/";
        division.ChildCount = 2;
        division.Fixity = Fixity.Infix;
        division.LineSpan = LineSpan.None;
        division.Associativity = Associativity.Left;
        division.NavigablePartCount = 1;
        division.SetNavigablePartPositions(new int[] { 1 });
        division.Precedence = 143;
        division.SetContainerSlots(new int[] { 0, 1 });
        division.AllowCaretOnLeft = true;
        division.AllowCaretOnRight = true;
        division.OperatorVisualRepresentation = "/";
        Add(division);
        MathNodeDescriptor scale = new MathNodeDescriptor("SCALE");
        scale.RLFormat = "(op_scale:0x{1:x8} {2} {3})";
        scale.XMLFormat = "scale";
        scale.OperatorSymbol = '\u2218';
        scale.OperatorSymbolMargin = -1;
        scale.OperatorSExpName = "@SCALE";
        scale.ChildCount = 2;
        scale.Fixity = Fixity.Infix;
        scale.LineSpan = LineSpan.VariantLine;
        scale.Associativity = Associativity.None;
        scale.NavigablePartCount = 1;
        scale.SetNavigablePartPositions(new int[] { 1 });
        scale.Precedence = 142;
        scale.OperatorVisualRepresentation = "**";
        scale.ShowOnlyWhenFocused = true;
        scale.IsImplicit = true;
        scale.ProhibitChild(new Rule(1, new string[] { "NEGATION" }), new ReparentChild("GROUPING", 1, 0));
        Add(scale);
        MathNodeDescriptor polar = new MathNodeDescriptor("POLAR");
        polar.RLFormat = "(op_polar:0x{1:x8} {2} {3})";
        polar.XMLFormat = "polar";
        polar.OperatorSExpName = "@POLAR";
        polar.OperatorSymbol = '\u2220';
        polar.OperatorSymbolMargin = 1;
        polar.ChildCount = 2;
        polar.Fixity = Fixity.Infix;
        polar.LineSpan = LineSpan.VariantLine;
        polar.Associativity = Associativity.Left;
        polar.NavigablePartCount = 1;
        polar.SetNavigablePartPositions(new int[] { 1 });
        polar.Precedence = 120;
        polar.OperatorVisualRepresentation = '\u2220'.ToString();
        Add(polar);
        MathNodeDescriptor exponentiation = new MathNodeDescriptor("EXPONENTIATION");
        exponentiation.RLFormat = "(op_power:0x{1:x8} {2} {3})";
        exponentiation.XMLFormat = "pow";
        exponentiation.OperatorSExpName = "^";
        exponentiation.ChildCount = 2;
        exponentiation.Fixity = Fixity.Infix;
        exponentiation.LineSpan = LineSpan.None;
        exponentiation.Associativity = Associativity.Right;
        exponentiation.NavigablePartCount = 1;
        exponentiation.SetNavigablePartPositions(new int[] { 1 });
        exponentiation.Precedence = 160;
        exponentiation.SetContainerSlots(new int[] { 1 });
        exponentiation.AllowCaretOnRight = true;
        exponentiation.ProhibitChild(new Rule(0, new string[] { "EXPONENTIATION", "DIVISION" }), new ReparentChild("GROUPING", 0, 0));
        exponentiation.OperatorVisualRepresentation = "^";
        exponentiation.ShowOnlyWhenFocused = true;
        Add(exponentiation);
        MathNodeDescriptor matrixIndex = new MathNodeDescriptor("MATRIX_INDEX");
        matrixIndex.XMLFormat = "indexer";
        matrixIndex.OperatorSExpName = "@INDEX";
        matrixIndex.ChildCount = 2;
        matrixIndex.Fixity = Fixity.Infix;
        matrixIndex.LineSpan = LineSpan.None;
        matrixIndex.Associativity = Associativity.Left;
        matrixIndex.NavigablePartCount = 1;
        matrixIndex.SetNavigablePartPositions(new int[] { 1 });
        matrixIndex.Precedence = 170;
        matrixIndex.SetContainerSlots(new int[] { 1 });
        matrixIndex.AllowCaretOnRight = true;
        matrixIndex.OperatorSymbol = '\u005B';
        matrixIndex.OperatorSymbolMargin = 2;
        matrixIndex.OperatorVisualRepresentation = "[";
        matrixIndex.ShowOnlyWhenFocused = true;
        matrixIndex.SetProhibitedAutoLabelIdDescendants(new int[] { 1 });
        matrixIndex.ProhibitChild(new Rule(0, new string[] { "ARGUMENT_SEPARATOR" }));
        matrixIndex.ProhibitChild(new Rule(0, new string[] { "MATRIX_INDEX", "MATRIX_TRANSPOSE", "MATRIX_ROW", "MATRIX_COLUMN", "DIVISION", "EXPONENTIATION" }), new ReparentChild("GROUPING", 0, 0));
        Add(matrixIndex);
        MathNodeDescriptor matrixTranspose = new MathNodeDescriptor("MATRIX_TRANSPOSE");
        matrixTranspose.RLFormat = "(op_transpose:0x{1:x8} {2})";
        matrixTranspose.XMLFormat = "transpose";
        matrixTranspose.OperatorSExpName = "@TRANSPOSE";
        matrixTranspose.ChildCount = 1;
        matrixTranspose.Fixity = Fixity.Suffix;
        matrixTranspose.NavigablePartCount = 1;
        matrixTranspose.SetNavigablePartPositions(new int[] { 1 });
        matrixTranspose.Precedence = 160;
        matrixTranspose.AllowCaretOnRight = true;
        matrixTranspose.OperatorVisualRepresentation = "T";
        matrixTranspose.ProhibitChild(new Rule(0, new string[] { "MATRIX_ROW", "MATRIX_COLUMN" }), new ReparentChild("GROUPING", 0, 0));
        Add(matrixTranspose);
        MathNodeDescriptor matrixRow = new MathNodeDescriptor("MATRIX_ROW");
        matrixRow.XMLFormat = "matrow";
        matrixRow.OperatorSExpName = "@ROW";
        matrixRow.ChildCount = 2;
        matrixRow.Fixity = Fixity.Infix;
        matrixRow.LineSpan = LineSpan.MonoLine;
        matrixRow.Associativity = Associativity.Left;
        matrixRow.Precedence = 160;
        matrixRow.AllowCaretOnRight = true;
        matrixRow.HasVisualRepresentation = false;
        matrixRow.RestrictFromNavigation = true;
        matrixRow.SetContainerSlots(new int[] { 1 });
        matrixRow.SetProhibitedAutoLabelIdDescendants(new int[] { 1 });
        matrixRow.RestrictChild(new Rule(1, new string[] { "MATRIX_ROW_CONTENT" }), new ReparentChild("MATRIX_ROW_CONTENT", 1, 0));
        matrixRow.ProhibitChild(new Rule(0, new string[] { "MATRIX_TRANSPOSE", "MATRIX_ROW", "MATRIX_COLUMN" }), new ReparentChild("GROUPING", 0, 0));
        Add(matrixRow);
        MathNodeDescriptor matrixColumn = new MathNodeDescriptor("MATRIX_COLUMN");
        matrixColumn.XMLFormat = "matcol";
        matrixColumn.OperatorSExpName = "@COL";
        matrixColumn.ChildCount = 2;
        matrixColumn.Fixity = Fixity.Infix;
        matrixColumn.LineSpan = LineSpan.None;
        matrixColumn.Associativity = Associativity.Left;
        matrixColumn.Precedence = 160;
        matrixColumn.AllowCaretOnRight = true;
        matrixColumn.HasVisualRepresentation = false;
        matrixColumn.RestrictFromNavigation = true;
        matrixColumn.SetContainerSlots(new int[] { 1 });
        matrixColumn.SetProhibitedAutoLabelIdDescendants(new int[] { 1 });
        matrixColumn.RestrictChild(new Rule(1, new string[] { "MATRIX_COLUMN_CONTENT" }), new ReparentChild("MATRIX_COLUMN_CONTENT", 1, 0));
        matrixColumn.ProhibitChild(new Rule(0, new string[] { "MATRIX_TRANSPOSE", "MATRIX_ROW", "MATRIX_COLUMN" }), new ReparentChild("GROUPING", 0, 0));
        Add(matrixColumn);
        MathNodeDescriptor matrixRowContent = new MathNodeDescriptor("MATRIX_ROW_CONTENT");
        matrixRowContent.RLFormat = "{2}";
        matrixRowContent.ChildCount = 1;
        matrixRowContent.Fixity = Fixity.Outfix;
        matrixRowContent.NavigablePartCount = 2;
        matrixRowContent.SetNavigablePartPositions(new int[] { 0, 1 });
        matrixRowContent.Precedence = 200;
        matrixRowContent.SetContainerSlots(new int[] { 0 });
        matrixRowContent.AlsoRemoveParent = true;
        matrixRowContent.MustScopeParent = true;
        matrixRowContent.IsScopable = false;
        matrixRowContent.NoLogicOnlyVisual = true;
        matrixRowContent.PostFenceNavigatable = false;
        matrixRowContent.RestrictParent(new Rule("MATRIX_ROW", Array.Empty<int>()), new ReplaceWithChild());
        Add(matrixRowContent);
        MathNodeDescriptor matrixColumnContent = new MathNodeDescriptor("MATRIX_COLUMN_CONTENT");
        matrixColumnContent.RLFormat = "{2}";
        matrixColumnContent.ChildCount = 1;
        matrixColumnContent.Fixity = Fixity.Outfix;
        matrixColumnContent.NavigablePartCount = 2;
        matrixColumnContent.SetNavigablePartPositions(new int[] { 0, 1 });
        matrixColumnContent.Precedence = 200;
        matrixColumnContent.SetContainerSlots(new int[] { 0 });
        matrixColumnContent.AlsoRemoveParent = true;
        matrixColumnContent.MustScopeParent = true;
        matrixColumnContent.IsScopable = false;
        matrixColumnContent.NoLogicOnlyVisual = true;
        matrixColumnContent.PostFenceNavigatable = false;
        matrixColumnContent.RestrictParent(new Rule("MATRIX_COLUMN", Array.Empty<int>()), new ReplaceWithChild());
        Add(matrixColumnContent);
        MathNodeDescriptor greaterThan = new MathNodeDescriptor("GREATER_THAN");
        greaterThan.OperatorSymbol = '\u003E';
        greaterThan.XMLFormat = "greaterThan";
        greaterThan.OperatorSymbolMargin = 2;
        greaterThan.RLFormat = "op_gt:0x{1:x8}";
        greaterThan.OperatorSExpName = ">";
        greaterThan.ChildCount = 2;
        greaterThan.Fixity = Fixity.Infix;
        greaterThan.Associativity = Associativity.None;
        greaterThan.NavigablePartCount = 1;
        greaterThan.SetNavigablePartPositions(new int[] { 1 });
        greaterThan.Precedence = 80;
        greaterThan.OperatorVisualRepresentation = ">";
        greaterThan.Group = 0;
        greaterThan.LineSpan = LineSpan.MonoLine;
        Add(greaterThan);
        MathNodeDescriptor lessThan = new MathNodeDescriptor("LESS_THAN");
        lessThan.OperatorSymbol = '\u003C';
        lessThan.XMLFormat = "lessThan";
        lessThan.OperatorSymbolMargin = 2;
        lessThan.RLFormat = "op_lt:0x{1:x8}";
        lessThan.OperatorSExpName = "<";
        lessThan.ChildCount = 2;
        lessThan.Fixity = Fixity.Infix;
        lessThan.Associativity = Associativity.None;
        lessThan.NavigablePartCount = 1;
        lessThan.SetNavigablePartPositions(new int[] { 1 });
        lessThan.Precedence = 80;
        lessThan.OperatorVisualRepresentation = "<";
        lessThan.Group = 0;
        lessThan.LineSpan = LineSpan.MonoLine;
        Add(lessThan);
        MathNodeDescriptor greaterThanOrEqualTo = new MathNodeDescriptor("GREATER_THAN_OR_EQUAL_TO");
        greaterThanOrEqualTo.OperatorSymbol = '\u2265';
        greaterThanOrEqualTo.XMLFormat = "greaterOrEqual";
        greaterThanOrEqualTo.OperatorSymbolMargin = 2;
        greaterThanOrEqualTo.RLFormat = "op_geq:0x{1:x8}";
        greaterThanOrEqualTo.OperatorSExpName = "@GEQ";
        greaterThanOrEqualTo.ChildCount = 2;
        greaterThanOrEqualTo.Fixity = Fixity.Infix;
        greaterThanOrEqualTo.Associativity = Associativity.None;
        greaterThanOrEqualTo.NavigablePartCount = 1;
        greaterThanOrEqualTo.SetNavigablePartPositions(new int[] { 1 });
        greaterThanOrEqualTo.Precedence = 80;
        greaterThanOrEqualTo.OperatorVisualRepresentation = '\u2265'.ToString();
        greaterThanOrEqualTo.Group = 0;
        greaterThanOrEqualTo.LineSpan = LineSpan.MonoLine;
        Add(greaterThanOrEqualTo);
        MathNodeDescriptor lessThanOrEqualTo = new MathNodeDescriptor("LESS_THAN_OR_EQUAL_TO");
        lessThanOrEqualTo.OperatorSymbol = '\u2264';
        lessThanOrEqualTo.XMLFormat = "lessOrEqual";
        lessThanOrEqualTo.OperatorSymbolMargin = 2;
        lessThanOrEqualTo.RLFormat = "op_leq:0x{1:x8}";
        lessThanOrEqualTo.OperatorSExpName = "@LEQ";
        lessThanOrEqualTo.ChildCount = 2;
        lessThanOrEqualTo.Fixity = Fixity.Infix;
        lessThanOrEqualTo.Associativity = Associativity.None;
        lessThanOrEqualTo.NavigablePartCount = 1;
        lessThanOrEqualTo.SetNavigablePartPositions(new int[] { 1 });
        lessThanOrEqualTo.Precedence = 80;
        lessThanOrEqualTo.OperatorVisualRepresentation = '\u2264'.ToString();
        lessThanOrEqualTo.Group = 0;
        lessThanOrEqualTo.LineSpan = LineSpan.MonoLine;
        Add(lessThanOrEqualTo);
        MathNodeDescriptor equalTo = new MathNodeDescriptor("EQUAL_TO");
        equalTo.OperatorSymbol = '\uFF1D';
        equalTo.XMLFormat = "equal";
        equalTo.OperatorSymbolMargin = 1;
        equalTo.RLFormat = "op_eq:0x{1:x8}";
        equalTo.OperatorSExpName = "@EQ";
        equalTo.ChildCount = 2;
        equalTo.Fixity = Fixity.Infix;
        equalTo.Associativity = Associativity.None;
        equalTo.NavigablePartCount = 1;
        equalTo.SetNavigablePartPositions(new int[] { 1 });
        equalTo.Precedence = 80;
        equalTo.OperatorVisualRepresentation = '\uFF1D'.ToString();
        equalTo.Group = 0;
        equalTo.LineSpan = LineSpan.MonoLine;
        Add(equalTo);
        MathNodeDescriptor notEqualTo = new MathNodeDescriptor("NOT_EQUAL_TO");
        notEqualTo.OperatorSymbol = '\u2260';
        notEqualTo.XMLFormat = "notEqual";
        notEqualTo.OperatorSymbolMargin = 1;
        notEqualTo.RLFormat = "op_neq:0x{1:x8}";
        notEqualTo.OperatorSExpName = "@NEQ";
        notEqualTo.ChildCount = 2;
        notEqualTo.Fixity = Fixity.Infix;
        notEqualTo.Associativity = Associativity.None;
        notEqualTo.NavigablePartCount = 1;
        notEqualTo.SetNavigablePartPositions(new int[] { 1 });
        notEqualTo.Precedence = 80;
        notEqualTo.OperatorVisualRepresentation = '\u2260'.ToString();
        notEqualTo.Group = 0;
        notEqualTo.LineSpan = LineSpan.MonoLine;
        Add(notEqualTo);
        MathNodeDescriptor logicalAnd = new MathNodeDescriptor("LOGICAL_AND");
        logicalAnd.OperatorSymbol = '\u2227';
        logicalAnd.XMLFormat = "and";
        logicalAnd.OperatorSymbolMargin = 1;
        logicalAnd.RLFormat = "(op_and:0x{1:x8} {2} {3})";
        logicalAnd.OperatorSExpName = "@AND";
        logicalAnd.ChildCount = 2;
        logicalAnd.Fixity = Fixity.Infix;
        logicalAnd.LineSpan = LineSpan.VariantLine;
        logicalAnd.Associativity = Associativity.Left;
        logicalAnd.NavigablePartCount = 1;
        logicalAnd.SetNavigablePartPositions(new int[] { 1 });
        logicalAnd.Precedence = 72;
        logicalAnd.OperatorVisualRepresentation = '\u2227'.ToString();
        logicalAnd.LineSpan = LineSpan.MonoLine;
        Add(logicalAnd);
        MathNodeDescriptor logicalOr = new MathNodeDescriptor("LOGICAL_OR");
        logicalOr.OperatorSymbol = '\u2228';
        logicalOr.XMLFormat = "or";
        logicalOr.OperatorSymbolMargin = 1;
        logicalOr.RLFormat = "(op_or:0x{1:x8} {2} {3})";
        logicalOr.OperatorSExpName = "@OR";
        logicalOr.ChildCount = 2;
        logicalOr.Fixity = Fixity.Infix;
        logicalOr.LineSpan = LineSpan.VariantLine;
        logicalOr.Associativity = Associativity.Left;
        logicalOr.NavigablePartCount = 1;
        logicalOr.SetNavigablePartPositions(new int[] { 1 });
        logicalOr.Precedence = 70;
        logicalOr.OperatorVisualRepresentation = '\u2228'.ToString();
        logicalOr.LineSpan = LineSpan.MonoLine;
        Add(logicalOr);
        MathNodeDescriptor exclusiveOr = new MathNodeDescriptor("EXCLUSIVE_OR");
        exclusiveOr.OperatorSymbol = '\u2295';
        exclusiveOr.XMLFormat = "xor";
        exclusiveOr.OperatorSymbolMargin = 1;
        exclusiveOr.RLFormat = "(op_xor:0x{1:x8} {2} {3})";
        exclusiveOr.OperatorSExpName = "@XOR";
        exclusiveOr.ChildCount = 2;
        exclusiveOr.Fixity = Fixity.Infix;
        exclusiveOr.LineSpan = LineSpan.VariantLine;
        exclusiveOr.Associativity = Associativity.Left;
        exclusiveOr.NavigablePartCount = 1;
        exclusiveOr.SetNavigablePartPositions(new int[] { 1 });
        exclusiveOr.Precedence = 71;
        exclusiveOr.OperatorVisualRepresentation = '\u2295'.ToString();
        exclusiveOr.LineSpan = LineSpan.MonoLine;
        Add(exclusiveOr);
        MathNodeDescriptor definition = new MathNodeDescriptor("DEFINITION");
        definition.OperatorSymbol = '\u2254';
        definition.OperatorSymbolMargin = 2;
        definition.XMLFormat = "define";
        definition.OperatorSExpName = ":=";
        definition.IsEvaluatable = true;
        definition.ChildCount = 2;
        definition.Fixity = Fixity.Infix;
        definition.LineSpan = LineSpan.MonoLine;
        definition.Associativity = Associativity.Right;
        definition.NavigablePartCount = 1;
        definition.SetNavigablePartPositions(new int[] { 1 });
        definition.Precedence = 10;
        definition.ProhibitChild(new Rule(0, new string[] { "APPLY" }), new ReplaceChildDescriptor(0, "FUNCTION_DEFINITION"));
        definition.ProhibitChild(new Rule(0, new string[] { "GROUPING" }), new ReparentChild("FUNCTION_DEFINITION", 0, 1));
        definition.RestrictChild(new Rule(0, new string[] { "PLACEHOLDER", "IDENTIFIER", "FUNCTION_DEFINITION", "OP_PLACEHOLDER", "MATRIX", "MATRIX_INDEX", "MATRIX_ROW", "MATRIX_COLUMN" }));
        definition.RestrictParent(new Rule("ROOT", Array.Empty<int>()));
        definition.ProhibitNonLabeledIdChild(new Rule(0, Array.Empty<string>()), new AutoLabelIdChild(0));
        definition.ProhibitNonLabeledIdDescendant(new Rule(0, Array.Empty<string>()), new AutoLabelIdDescendant(IdLabels.Variable, 0));
        definition.OperatorVisualRepresentation = ":=";
        definition.IgnoreOperandsOnOvertype = true;
        Add(definition);
        MathNodeDescriptor globalDefinition = new MathNodeDescriptor("GLOBAL_DEFINITION");
        globalDefinition.OperatorSymbol = '\u2261';
        globalDefinition.OperatorSymbolMargin = 2;
        globalDefinition.XMLFormat = "globalDefine";
        globalDefinition.OperatorSExpName = "@GLOBAL_DEF";
        globalDefinition.IsEvaluatable = true;
        globalDefinition.ChildCount = 2;
        globalDefinition.Fixity = Fixity.Infix;
        globalDefinition.LineSpan = LineSpan.VariantLine;
        globalDefinition.Associativity = Associativity.Right;
        globalDefinition.NavigablePartCount = 1;
        globalDefinition.SetNavigablePartPositions(new int[] { 1 });
        globalDefinition.Precedence = 10;
        globalDefinition.LineSpan = LineSpan.MonoLine;
        globalDefinition.ProhibitChild(new Rule(0, new string[] { "APPLY" }), new ReplaceChildDescriptor(0, "FUNCTION_DEFINITION"));
        globalDefinition.ProhibitChild(new Rule(0, new string[] { "GROUPING" }), new ReparentChild("FUNCTION_DEFINITION", 0, 1));
        globalDefinition.RestrictChild(new Rule(0, new string[] { "PLACEHOLDER", "IDENTIFIER", "FUNCTION_DEFINITION", "OP_PLACEHOLDER", "MATRIX", "MATRIX_INDEX", "MATRIX_ROW", "MATRIX_COLUMN" }));
        globalDefinition.RestrictParent(new Rule("ROOT", Array.Empty<int>()));
        globalDefinition.ProhibitNonLabeledIdChild(new Rule(0, Array.Empty<string>()), new AutoLabelIdChild(0));
        globalDefinition.ProhibitNonLabeledIdDescendant(new Rule(0, Array.Empty<string>()), new AutoLabelIdDescendant(IdLabels.Variable, 0));
        globalDefinition.OperatorVisualRepresentation = globalDefinition.OperatorSymbol.ToString();
        globalDefinition.IgnoreOperandsOnOvertype = true;
        Add(globalDefinition);
        MathNodeDescriptor localAssignment = new MathNodeDescriptor("LOCAL_ASSIGNMENT");
        localAssignment.OperatorSymbol = '\u2190';
        localAssignment.OperatorSymbolMargin = 2;
        localAssignment.XMLFormat = "localDefine";
        localAssignment.OperatorSExpName = "@ASSIGN";
        localAssignment.ChildCount = 2;
        localAssignment.Fixity = Fixity.Infix;
        localAssignment.LineSpan = LineSpan.VariantLine;
        localAssignment.Associativity = Associativity.Right;
        localAssignment.NavigablePartCount = 1;
        localAssignment.SetNavigablePartPositions(new int[] { 1 });
        localAssignment.Precedence = 41;
        localAssignment.OperatorVisualRepresentation = localAssignment.OperatorSymbol.ToString();
        localAssignment.LineSpan = LineSpan.MonoLine;
        localAssignment.ProhibitChild(new Rule(0, new string[] { "APPLY" }), new ReplaceChildDescriptor(0, "FUNCTION_DEFINITION"));
        localAssignment.ProhibitChild(new Rule(0, new string[] { "GROUPING" }), new ReparentChild("FUNCTION_DEFINITION", 0, 1));
        localAssignment.RestrictChild(new Rule(0, new string[] { "PLACEHOLDER", "IDENTIFIER", "FUNCTION_DEFINITION", "OP_PLACEHOLDER", "MATRIX", "MATRIX_INDEX", "MATRIX_ROW", "MATRIX_COLUMN" }), new PullOutAdjacentDescendantFromChild(0));
        localAssignment.ProhibitNonLabeledIdDescendant(new Rule(0, Array.Empty<string>()), new AutoLabelIdDescendant(IdLabels.Variable, 0));
        Add(localAssignment);
        MathNodeDescriptor rscale = new MathNodeDescriptor("RSCALE");
        rscale.OperatorSymbolMargin = -1;
        rscale.OperatorSExpName = "@RSCALE";
        rscale.ChildCount = 2;
        rscale.Fixity = Fixity.Infix;
        rscale.LineSpan = LineSpan.MonoLine;
        rscale.Associativity = Associativity.None;
        rscale.NavigablePartCount = 1;
        rscale.SetNavigablePartPositions(new int[] { 1 });
        rscale.Precedence = 21;
        rscale.OperatorVisualRepresentation = "***";
        rscale.OperatorSymbol = '\u2218';
        rscale.OperatorSymbolMargin = -1;
        rscale.ShowOnlyWhenFocused = true;
        rscale.SetReadonlySlots(new int[] { 0 });
        rscale.AddDefaultNodeOverride(0, "RESULT");
        rscale.AddDefaultNodeOverride(1, "RPLACEHOLDER");
        rscale.RestrictParent(new Rule("EVALUATION", Array.Empty<int>()));
        rscale.ProhibitChild(new Rule(0, new string[] { "PLACEHOLDER" }), new ReplaceChildDescriptor(0, "RESULT"));
        rscale.ProhibitChild(new Rule(0, new string[] { "NUMERIC" }), new ReplaceChildDescriptor(0, "EVALUATION_RESULT"));
        rscale.ProhibitChild(new Rule(1, new string[] { "NEGATION" }), new ReparentChild("GROUPING", 1, 0));
        delegates.Add(new Delegate0(a));
        rscale.ProhibitChild(new Rule(1, new string[] { "PLACEHOLDER" }), new ReplaceChildDescriptor(1, "RPLACEHOLDER"));
        Add(rscale);
        MathNodeDescriptor rplaceholder = new MathNodeDescriptor("RPLACEHOLDER");
        rplaceholder.RLFormat = " ";
        rplaceholder.OperatorSExpName = "@RPLACEHOLDER";
        rplaceholder.Precedence = int.MaxValue;
        rplaceholder.IsScopable = false;
        rplaceholder.IsPlaceholder = true;
        rplaceholder.AllowCaretOnLeft = true;
        rplaceholder.AllowCaretOnRight = true;
        rplaceholder.ShowOnlyWhenFocused = true;
        rplaceholder.OperatorVisualRepresentation = "\u2592";
        rplaceholder.XMLFormat = "resultPlaceholder";
        Add(rplaceholder);
        MathNodeDescriptor evaluation = new MathNodeDescriptor("EVALUATION");
        evaluation.RLFormat = "(eval:0x{1:x8} (numeric {2}) {3})";
        evaluation.XMLFormat = "eval";
        evaluation.OperatorSymbol = '\u003D';
        evaluation.OperatorSymbolMargin = 2;
        evaluation.OperatorSExpName = "=";
        evaluation.IsEvaluatable = true;
        evaluation.IsEvaluation = true;
        evaluation.ChildCount = 2;
        evaluation.Fixity = Fixity.Infix;
        evaluation.LineSpan = LineSpan.MonoLine;
        evaluation.Associativity = Associativity.Left;
        evaluation.NavigablePartCount = 1;
        evaluation.SetNavigablePartPositions(new int[] { 1 });
        evaluation.Precedence = 20;
        evaluation.Family = OperatorFamily.Equals;
        evaluation.AddDefaultNodeOverride(1, "RSCALE");
        evaluation.OperatorVisualRepresentation = "=";
        evaluation.ReplaceWithChildOnDelete = 0;
        evaluation.SetChildrenToRemoveOnDelete(new int[] { 1 });
        evaluation.RestrictParent(new Rule("ROOT", Array.Empty<int>()));
        evaluation.RestrictParent(new Rule(1, new string[] { "DEFINITION", "GLOBAL_DEFINITION" }));
        evaluation.RestrictChild(new Rule(1, new string[] { "RSCALE" }));
        evaluation.ProhibitChild(new Rule(1, new string[] { "RESULT" }), new ReplaceWithDefaultNode(1));
        evaluation.ProhibitChild(new Rule(1, new string[] { "PLACEHOLDER" }), new ReplaceWithDefaultNode(1));
        evaluation.ProhibitNonLabeledIdDescendant(new Rule(1, Array.Empty<string>()), new AutoLabelIdDescendant(IdLabels.Unit, 1));
        Add(evaluation);
        MathNodeDescriptor symbolicEvaluation = new MathNodeDescriptor("SYMBOLIC_EVALUATION");
        symbolicEvaluation.OperatorSExpName = "@SYM_EVAL";
        symbolicEvaluation.RLFormat = "(eval:0x{1:x8} (symeval:0x{1:x8} (symbolic:0x{1:x8} {3} {2})))";
        symbolicEvaluation.XMLFormat = "symEval";
        symbolicEvaluation.OperatorSymbol = '\u2192';
        symbolicEvaluation.OperatorSymbolMargin = 5;
        symbolicEvaluation.IsEvaluatable = true;
        symbolicEvaluation.IsEvaluation = true;
        symbolicEvaluation.ChildCount = 3;
        symbolicEvaluation.Fixity = Fixity.Special;
        symbolicEvaluation.Associativity = Associativity.None;
        symbolicEvaluation.NavigablePartCount = 1;
        symbolicEvaluation.SetNavigablePartPositions(new int[] { 2 });
        symbolicEvaluation.SetContainerSlots(new int[] { 1 });
        symbolicEvaluation.SetReadonlySlots(new int[] { 2 });
        symbolicEvaluation.Precedence = 20;
        symbolicEvaluation.Family = OperatorFamily.Equals;
        symbolicEvaluation.LineSpan = LineSpan.MonoLine;
        symbolicEvaluation.AddDefaultNodeOverride(1, "SYMBOLIC_KEYWORD_STACK");
        symbolicEvaluation.AddDefaultNodeOverride(2, "RESULT");
        symbolicEvaluation.OperatorVisualRepresentation = '\u2192'.ToString();
        symbolicEvaluation.ReplaceWithChildOnDelete = 0;
        symbolicEvaluation.SetChildrenToRemoveOnDelete(new int[] { 1, 2 });
        symbolicEvaluation.RestrictParent(new Rule("ROOT", Array.Empty<int>()));
        symbolicEvaluation.RestrictParent(new Rule(1, new string[] { "DEFINITION", "GLOBAL_DEFINITION" }));
        symbolicEvaluation.RestrictParent(new Rule(0, new string[] { "SYMBOLIC_EVALUATION", "EVALUATION" }));
        symbolicEvaluation.ProhibitChild(new Rule(2, new string[] { "PLACEHOLDER" }), new ReplaceWithDefaultNode(2));
        symbolicEvaluation.RestrictChild(new Rule(1, new string[] { "SYMBOLIC_KEYWORD_STACK" }), new ReparentChild("SYMBOLIC_KEYWORD_STACK", 1));
        Add(symbolicEvaluation);
        MathNodeDescriptor symbolicKeywordStack = new MathNodeDescriptor("SYMBOLIC_KEYWORD_STACK");
        symbolicKeywordStack.OperatorSExpName = "@KW_STACK";
        symbolicKeywordStack.Fixity = Fixity.Special;
        symbolicKeywordStack.IsNary = true;
        symbolicKeywordStack.IsLinearNary = true;
        symbolicKeywordStack.ChildCount = 1;
        symbolicKeywordStack.NavigablePartCount = 0;
        symbolicKeywordStack.AllowCaretOnLeft = false;
        symbolicKeywordStack.AllowCaretOnRight = false;
        symbolicKeywordStack.Precedence = int.MaxValue;
        symbolicKeywordStack.AllChildSlotsAreContainerSlots = true;
        symbolicKeywordStack.AllowVerticalNavigation = true;
        symbolicKeywordStack.HasVisualRepresentation = false;
        symbolicKeywordStack.RestrictFromNavigation = true;
        symbolicKeywordStack.RestrictParent(new Rule(1, new string[] { "SYMBOLIC_EVALUATION" }));
        symbolicKeywordStack.RestrictParent(new Rule("SYMBOLIC_KEYWORD_STACK", Array.Empty<int>()));
        symbolicKeywordStack.ProhibitParent(new Rule("SYMBOLIC_KEYWORD_STACK", Array.Empty<int>()), new InsertChildrenIntoParent());
        symbolicKeywordStack.ProhibitDescendant(new Rule("STEPRANGE", Array.Empty<int>()));
        symbolicKeywordStack.ProhibitDescendant(new Rule("RANGE", Array.Empty<int>()));
        Add(symbolicKeywordStack);
        MathNodeDescriptor elementOf = new MathNodeDescriptor("ELEMENT_OF");
        elementOf.OperatorSExpName = "@ELEMENT_OF";
        elementOf.RLFormat = "(op_element_of:0x{1:x8} {2} {3})";
        elementOf.XMLFormat = "elementOf";
        elementOf.OperatorSymbol = '\u2208';
        elementOf.OperatorSymbolMargin = 2;
        elementOf.ChildCount = 2;
        elementOf.Fixity = Fixity.Infix;
        elementOf.LineSpan = LineSpan.VariantLine;
        elementOf.Associativity = Associativity.Left;
        elementOf.NavigablePartCount = 1;
        elementOf.SetNavigablePartPositions(new int[] { 1 });
        elementOf.Precedence = 81;
        elementOf.OperatorVisualRepresentation = '\u2208'.ToString();
        elementOf.LineSpan = LineSpan.MonoLine;
        Add(elementOf);
        MathNodeDescriptor negation = new MathNodeDescriptor("NEGATION");
        negation.RLFormat = "(op_negate:0x{1:x8} {2})";
        negation.XMLFormat = "neg";
        negation.OperatorSymbol = '\u002D';
        negation.OperatorSExpName = "@NEG";
        negation.ChildCount = 1;
        negation.Fixity = Fixity.Prefix;
        negation.NavigablePartCount = 1;
        negation.SetNavigablePartPositions(new int[] { 0 });
        negation.Precedence = 150;
        negation.AllowCaretOnLeft = true;
        negation.SetAlternates(new string[] { "SUBTRACTION" });
        negation.OperatorVisualRepresentation = "-";
        negation.Family = OperatorFamily.Minus;
        Add(negation);
        MathNodeDescriptor logicalNot = new MathNodeDescriptor("LOGICAL_NOT");
        logicalNot.RLFormat = "(op_not:0x{1:x8} {2})";
        logicalNot.XMLFormat = "not";
        logicalNot.OperatorSymbol = '\u00AC';
        logicalNot.OperatorSExpName = "@NOT";
        logicalNot.ChildCount = 1;
        logicalNot.Fixity = Fixity.Prefix;
        logicalNot.NavigablePartCount = 1;
        logicalNot.SetNavigablePartPositions(new int[] { 0 });
        logicalNot.Precedence = 150;
        logicalNot.AllowCaretOnLeft = true;
        logicalNot.OperatorVisualRepresentation = '\u00AC'.ToString();
        Add(logicalNot);
        MathNodeDescriptor localRangeVarDef = new MathNodeDescriptor("LOCAL_RANGE_VAR_DEF");
        localRangeVarDef.OperatorSymbol = '\u003D';
        localRangeVarDef.OperatorSExpName = "@IS";
        localRangeVarDef.ChildCount = 2;
        localRangeVarDef.Fixity = Fixity.Infix;
        localRangeVarDef.LineSpan = LineSpan.MonoLine;
        localRangeVarDef.NavigablePartCount = 1;
        localRangeVarDef.SetNavigablePartPositions(new int[] { 1 });
        localRangeVarDef.Precedence = 11;
        localRangeVarDef.Family = OperatorFamily.Equals;
        localRangeVarDef.OperatorVisualRepresentation = '\u003D'.ToString();
        localRangeVarDef.RestrictParent(new Rule(new string[] { "SUMMATION", "PRODUCT" }));
        Add(localRangeVarDef);
        MathNodeDescriptor summation = new MathNodeDescriptor("SUMMATION");
        summation.XMLFormat = "summation";
        summation.OperatorSymbol = '\u2211';
        summation.OperatorSExpName = "@SUM";
        summation.ChildCount = 3;
        summation.Fixity = Fixity.Special;
        summation.LineSpan = LineSpan.Container;
        summation.NavigablePartCount = 1;
        summation.SetNavigablePartPositions(new int[] { 1 });
        summation.Precedence = 110;
        summation.SetContainerSlots(new int[] { 0, 1 });
        summation.AllowCaretOnLeft = true;
        summation.OperatorVisualRepresentation = '\u2211'.ToString();
        summation.ProhibitChild(new Rule(1, new string[] { "LOCAL_RANGE_VAR_DEF" }));
        summation.ProhibitChild(new Rule(0, new string[] { "NUMERIC" }), new ReparentChild("LOCAL_RANGE_VAR_DEF", 0, 1));
        summation.RestrictChild(new Rule(0, new string[] { "PLACEHOLDER", "IDENTIFIER", "LOCAL_RANGE_VAR_DEF" }));
        Add(summation);
        MathNodeDescriptor product = new MathNodeDescriptor("PRODUCT");
        product.XMLFormat = "product";
        product.OperatorSymbol = '\u220F';
        product.OperatorSExpName = "@PRODUCT";
        product.ChildCount = 3;
        product.Fixity = Fixity.Special;
        product.NavigablePartCount = 1;
        product.SetNavigablePartPositions(new int[] { 1 });
        product.Precedence = 141;
        product.SetContainerSlots(new int[] { 0, 1 });
        product.AllowCaretOnLeft = true;
        product.OperatorVisualRepresentation = '\u220F'.ToString();
        product.ProhibitChild(new Rule(1, new string[] { "LOCAL_RANGE_VAR_DEF" }));
        product.ProhibitChild(new Rule(0, new string[] { "NUMERIC" }), new ReparentChild("LOCAL_RANGE_VAR_DEF", 0, 1));
        product.RestrictChild(new Rule(0, new string[] { "PLACEHOLDER", "IDENTIFIER", "LOCAL_RANGE_VAR_DEF" }));
        Add(product);
        MathNodeDescriptor gradient = new MathNodeDescriptor("GRADIENT");
        gradient.XMLFormat = "gradient";
        gradient.OperatorSymbol = '\u2207';
        gradient.OperatorSExpName = "@GRAD";
        gradient.ChildCount = 2;
        gradient.Fixity = Fixity.Special;
        gradient.LineSpan = LineSpan.Container;
        gradient.NavigablePartCount = 1;
        gradient.SetNavigablePartPositions(new int[] { 0 });
        gradient.Precedence = 110;
        gradient.AllowCaretOnLeft = true;
        gradient.OperatorVisualRepresentation = '\u2207'.ToString();
        gradient.SetContainerSlots(new int[] { 0 });
        gradient.ProhibitChild(new Rule(1, new string[] { "PLACEHOLDER" }), new ReplaceChildDescriptor(1, "EMPTY_FUNCTION_NAME"));
        gradient.ProhibitChild(new Rule(1, new string[] { "FUNCTION_DEFINITION" }), new ReplaceChildDescriptor(1, "APPLY"));
        gradient.RestrictDescendant(new Rule(0, new string[] { "PLACEHOLDER", "IDENTIFIER", "ARGUMENT_SEPARATOR" }));
        gradient.XMLFormat = "gradient";
        Add(gradient);
        MathNodeDescriptor nthroot = new MathNodeDescriptor("NTHROOT");
        nthroot.XMLFormat = "nthRoot";
        nthroot.OperatorSymbol = '\u221A';
        nthroot.OperatorSExpName = "@NTHROOT";
        nthroot.ChildCount = 2;
        nthroot.PrimalChildPosition = 1;
        nthroot.Fixity = Fixity.Infix;
        nthroot.LineSpan = LineSpan.None;
        nthroot.NavigablePartCount = 1;
        nthroot.SetNavigablePartPositions(new int[] { 0 });
        nthroot.SetContainerSlots(new int[] { 0, 1 });
        nthroot.Precedence = 180;
        nthroot.AllowCaretOnLeft = true;
        nthroot.AllowCaretOnRight = true;
        nthroot.InitialChildPosition = 1;
        nthroot.OperatorVisualRepresentation = '\u221A'.ToString();
        nthroot.SetPrimalChildTypeoverExtendDirections(new Direction[] { Direction.Right, Direction.Down });
        Add(nthroot);
        MathNodeDescriptor vectorization = new MathNodeDescriptor("VECTORIZATION");
        vectorization.RLFormat = "(vectorize:0x{1:x8} {2})";
        vectorization.XMLFormat = "vectorize";
        vectorization.OperatorSymbol = '\u2192';
        vectorization.OperatorSExpName = "@VECTORIZE";
        vectorization.ChildCount = 1;
        vectorization.Fixity = Fixity.Prefix;
        vectorization.NavigablePartCount = 1;
        vectorization.SetNavigablePartPositions(new int[] { 0 });
        vectorization.SetContainerSlots(new int[] { 0 });
        vectorization.Precedence = 130;
        vectorization.AllowCaretOnLeft = true;
        vectorization.AllowCaretOnRight = true;
        vectorization.OperatorVisualRepresentation = '\u2192'.ToString();
        Add(vectorization);
        MathNodeDescriptor conjugate = new MathNodeDescriptor("CONJUGATE");
        conjugate.RLFormat = "(op_conjugate:0x{1:x8} {2})";
        conjugate.XMLFormat = "conjugate";
        conjugate.OperatorSymbol = '\u203E';
        conjugate.OperatorSExpName = "@CONJUGATE";
        conjugate.ChildCount = 1;
        conjugate.Fixity = Fixity.Prefix;
        conjugate.NavigablePartCount = 1;
        conjugate.SetNavigablePartPositions(new int[] { 0 });
        conjugate.SetContainerSlots(new int[] { 0 });
        conjugate.Precedence = 130;
        conjugate.AllowCaretOnLeft = true;
        conjugate.AllowCaretOnRight = true;
        conjugate.OperatorVisualRepresentation = '\u203E'.ToString();
        Add(conjugate);
        MathNodeDescriptor factorial = new MathNodeDescriptor("FACTORIAL");
        factorial.RLFormat = "(op_factorial:0x{1:x8} {2})";
        factorial.XMLFormat = "factorial";
        factorial.OperatorSymbol = '\u0021';
        factorial.OperatorSExpName = "!";
        factorial.ChildCount = 1;
        factorial.Fixity = Fixity.Suffix;
        factorial.NavigablePartCount = 1;
        factorial.SetNavigablePartPositions(new int[] { 1 });
        factorial.AllowCaretOnRight = true;
        factorial.Precedence = 180;
        factorial.OperatorVisualRepresentation = "!";
        factorial.ProhibitChild(new Rule(0, new string[] { "EXPONENTIATION", "DIVISION", "NTHROOT" }), new ReparentChild("GROUPING", 0, 0));
        Add(factorial);
        MathNodeDescriptor percent = new MathNodeDescriptor("PERCENT");
        percent.RLFormat = "(op_percent:0x{1:x8} {2})";
        percent.OperatorSymbol = '\u0025';
        percent.OperatorSExpName = "%";
        percent.ChildCount = 1;
        percent.Fixity = Fixity.Suffix;
        percent.NavigablePartCount = 1;
        percent.SetNavigablePartPositions(new int[] { 1 });
        percent.AllowCaretOnRight = true;
        percent.Precedence = 180;
        percent.OperatorVisualRepresentation = "%";
        percent.ProhibitChild(new Rule(0, new string[] { "EXPONENTIATION", "NTHROOT" }), new ReparentChild("GROUPING", 0, 0));
        percent.XMLFormat = "percent";
        Add(percent);
        MathNodeDescriptor degree = new MathNodeDescriptor("DEGREE");
        degree.RLFormat = "(op_mult:0x{1:x8} {2} mc_deg)";
        degree.XMLFormat = "degree_op";
        degree.OperatorSymbol = '\u00B0';
        degree.OperatorSExpName = "@DEG";
        degree.ChildCount = 1;
        degree.Fixity = Fixity.Suffix;
        degree.NavigablePartCount = 1;
        degree.SetNavigablePartPositions(new int[] { 1 });
        degree.AllowCaretOnRight = true;
        degree.Precedence = 180;
        degree.OperatorVisualRepresentation = "\u00B0";
        Add(degree);
        MathNodeDescriptor grouping = new MathNodeDescriptor("GROUPING");
        grouping.RLFormat = "{2}";
        grouping.XMLFormat = "parens";
        grouping.OperatorSExpName = "@PARENS";
        grouping.ChildCount = 1;
        grouping.Fixity = Fixity.Outfix;
        grouping.NavigablePartCount = 2;
        grouping.SetNavigablePartPositions(new int[] { 0, 1 });
        grouping.AllowCaretOnLeft = true;
        grouping.AllowCaretOnRight = true;
        grouping.Precedence = 299;
        grouping.SetContainerSlots(new int[] { 0 });
        grouping.OperatorVisualRepresentation = "()";
        grouping.Family = OperatorFamily.Paren;
        grouping.ProhibitParent(new Rule(0, new string[] { "SPEC_TABLE_HEADER" }), new ReparentNode("FUNCTION_DEFINITION", 1));
        grouping.ProhibitChild(new Rule(0, new string[] { "RPLACEHOLDER" }), new ReplaceChildDescriptor(0, "PLACEHOLDER"));
        Add(grouping);
        MathNodeDescriptor absolutevalue = new MathNodeDescriptor("ABSOLUTEVALUE");
        absolutevalue.RLFormat = "(op_abs:0x{1:x8} {2})";
        absolutevalue.XMLFormat = "absval";
        absolutevalue.OperatorSExpName = "@ABS";
        absolutevalue.ChildCount = 1;
        absolutevalue.Fixity = Fixity.Outfix;
        absolutevalue.NavigablePartCount = 2;
        absolutevalue.SetNavigablePartPositions(new int[] { 0, 1 });
        absolutevalue.AllowCaretOnLeft = true;
        absolutevalue.AllowCaretOnRight = true;
        absolutevalue.Precedence = 190;
        absolutevalue.SetContainerSlots(new int[] { 0 });
        absolutevalue.OperatorVisualRepresentation = "||";
        Add(absolutevalue);
        MathNodeDescriptor determinant = new MathNodeDescriptor("DETERMINANT");
        determinant.RLFormat = "(op_det:0x{1:x8} {2})";
        determinant.XMLFormat = "determinant";
        determinant.OperatorSExpName = "@DET";
        determinant.ChildCount = 1;
        determinant.Fixity = Fixity.Outfix;
        determinant.NavigablePartCount = 2;
        determinant.SetNavigablePartPositions(new int[] { 0, 1 });
        determinant.AllowCaretOnLeft = true;
        determinant.AllowCaretOnRight = true;
        determinant.Precedence = 190;
        determinant.SetContainerSlots(new int[] { 0 });
        determinant.OperatorVisualRepresentation = "||";
        Add(determinant);
        MathNodeDescriptor apply = new MathNodeDescriptor("APPLY");
        apply.XMLFormat = "apply";
        apply.ChildCount = 2;
        apply.OperatorSExpName = "@APPLY";
        apply.Fixity = Fixity.Infix;
        apply.Associativity = Associativity.Left;
        apply.HasVisualRepresentation = false;
        apply.Precedence = 300;
        apply.RestrictFromNavigation = true;
        apply.LineSpan = LineSpan.None;
        apply.ProhibitParent(new Rule(0, new string[] { "SPEC_TABLE_HEADER" }), new TransformTo("FUNCTION_DEFINITION"));
        apply.ProhibitChild(new Rule(0, new string[] { "PLACEHOLDER" }), new ReplaceChildDescriptor(0, "EMPTY_FUNCTION_NAME"));
        apply.ProhibitChild(new Rule(1, new string[] { "GROUPING" }), new ReplaceChildDescriptor(1, "ARGUMENT_LIST"));
        apply.RestrictChild(new Rule(0, new string[] { "EMPTY_FUNCTION_NAME", "IDENTIFIER", "PRIME", "MATRIX_INDEX", "OVERLOADED_BRACKET" }));
        apply.RestrictChild(new Rule(1, new string[] { "ARGUMENT_LIST" }), new BinaryMergeValueChildren());
        apply.Temporal = true;
        Add(apply);
        MathNodeDescriptor argumentList = new MathNodeDescriptor("ARGUMENT_LIST");
        argumentList.OperatorSExpName = "@ARGS";
        argumentList.RLFormat = "{2}";
        argumentList.ChildCount = 1;
        argumentList.Fixity = Fixity.Outfix;
        argumentList.NavigablePartCount = 2;
        argumentList.SetNavigablePartPositions(new int[] { 0, 1 });
        argumentList.Precedence = int.MaxValue;
        argumentList.SetContainerSlots(new int[] { 0 });
        argumentList.AlsoRemoveParent = true;
        argumentList.MustScopeParent = true;
        argumentList.AllowCaretOnRight = true;
        argumentList.IsScopable = false;
        argumentList.JumpThrough = true;
        argumentList.Family = OperatorFamily.Paren;
        argumentList.RestrictParent(new Rule(new string[] { "APPLY", "FUNCTION_DEFINITION" }), new TransformTo("GROUPING"));
        argumentList.ProhibitChild(new Rule(new string[] { "RANGE", "STEPRANGE" }));
        Add(argumentList);
        MathNodeDescriptor argumentSeparator = new MathNodeDescriptor("ARGUMENT_SEPARATOR");
        argumentSeparator.RLFormat = "{2} {3}";
        argumentSeparator.OperatorSExpName = "@SEP";
        argumentSeparator.ChildCount = 2;
        argumentSeparator.XMLFormat = "sequence";
        argumentSeparator.Fixity = Fixity.Infix;
        argumentSeparator.Associativity = Associativity.None;
        argumentSeparator.NavigablePartCount = 1;
        argumentSeparator.SetNavigablePartPositions(new int[] { 1 });
        argumentSeparator.Precedence = 30;
        argumentSeparator.LineSpan = LineSpan.MonoLine;
        argumentSeparator.RestrictParent(new Rule(new string[] { "ARGUMENT_SEPARATOR", "ARGUMENT_LIST", "MATRIX_INDEX", "SYMBOLIC_KEYWORD_STACK" }));
        argumentSeparator.RestrictParent(new Rule(0, new string[] { "GRADIENT" }));
        argumentSeparator.ProhibitChild(new Rule(new string[] { "RANGE", "STEPRANGE" }));
        argumentSeparator.OperatorVisualRepresentation = ",";
        argumentSeparator.IgnoreOperandsOnOvertype = true;
        Add(argumentSeparator);
        MathNodeDescriptor functionDefinition = new MathNodeDescriptor("FUNCTION_DEFINITION");
        functionDefinition.RLFormat = "(lambda:0x{0:x8} ({1}) {2})";
        functionDefinition.ChildCount = 2;
        functionDefinition.XMLFormat = "function";
        functionDefinition.OperatorSExpName = "@FUNCTION";
        functionDefinition.Fixity = Fixity.Infix;
        functionDefinition.Associativity = Associativity.None;
        functionDefinition.HasVisualRepresentation = false;
        functionDefinition.RestrictFromNavigation = true;
        functionDefinition.Precedence = 300;
        functionDefinition.LineSpan = LineSpan.None;
        functionDefinition.ProhibitChild(new Rule(0, new string[] { "PLACEHOLDER" }), new ReplaceChildDescriptor(0, "EMPTY_FUNCTION_NAME"));
        functionDefinition.ProhibitChild(new Rule(1, new string[] { "GROUPING" }), new ReplaceChildDescriptor(1, "ARGUMENT_LIST"));
        functionDefinition.RestrictChild(new Rule(0, new string[] { "EMPTY_FUNCTION_NAME", "IDENTIFIER" }));
        functionDefinition.RestrictChild(new Rule(1, new string[] { "ARGUMENT_LIST" }), new BinaryMergeValueChildren());
        functionDefinition.RestrictDescendant(new Rule(1, new string[] { "ARGUMENT_LIST", "ARGUMENT_SEPARATOR", "PLACEHOLDER", "IDENTIFIER" }));
        functionDefinition.RestrictParent(new Rule(0, new string[] { "DEFINITION", "GLOBAL_DEFINITION", "SPEC_TABLE_HEADER", "LOCAL_ASSIGNMENT" }), new TransformTo("APPLY"));
        functionDefinition.RestrictParent(new Rule(1, new string[] { "DEFINITION" }), new TransformTo("APPLY"));
        functionDefinition.RestrictParent(new Rule(2, new string[] { "INTEGRAL" }), new TransformTo("APPLY"));
        functionDefinition.ProhibitParent(new Rule(1, new string[] { "DEFINITION", "GLOBAL_DEFINITION", "LOCAL_ASSIGNMENT" }), new TransformTo("APPLY"));
        functionDefinition.ProhibitParent(new Rule(0, new string[] { "SPEC_TABLE_CELL" }), new TransformTo("APPLY"));
        Add(functionDefinition);
        MathNodeDescriptor opPlaceholder = new MathNodeDescriptor("OP_PLACEHOLDER");
        opPlaceholder.OperatorSExpName = "@OP_PLACEHOLDER";
        opPlaceholder.ChildCount = 2;
        opPlaceholder.XMLFormat = "unknownOp";
        opPlaceholder.Fixity = Fixity.Infix;
        opPlaceholder.LineSpan = LineSpan.VariantLine;
        opPlaceholder.Associativity = Associativity.None;
        opPlaceholder.HasVisualRepresentation = false;
        opPlaceholder.Precedence = 200;
        opPlaceholder.Temporal = true;
        opPlaceholder.IsImplicit = true;
        opPlaceholder.ProhibitChildren(new TransformTo("APPLY"), new Rule[] { new Rule(0, new string[] { "PLACEHOLDER" }), new Rule(1, new string[] { "GROUPING" }) });
        opPlaceholder.ProhibitChildren(new TransformTo("APPLY"), new Rule[] { new Rule(0, new string[] { "IDENTIFIER" }), new Rule(1, new string[] { "GROUPING" }) });
        opPlaceholder.ProhibitChildren(new TransformTo("APPLY"), new Rule[] { new Rule(0, new string[] { "PRIME" }), new Rule(1, new string[] { "GROUPING" }) });
        opPlaceholder.ProhibitChildren(new TransformTo("APPLY"), new Rule[] { new Rule(0, new string[] { "MATRIX_INDEX" }), new Rule(1, new string[] { "GROUPING" }) });
        opPlaceholder.RestrictChild(new Rule(new string[] {  }), new TransformTo("SCALE"));
        Add(opPlaceholder);
        MathNodeDescriptor matrix = new MathNodeDescriptor("MATRIX");
        matrix.Fixity = Fixity.Outfix;
        matrix.NavigablePartCount = 2;
        matrix.SetNavigablePartPositions(new int[] { 0, 1 });
        matrix.Precedence = 200;
        matrix.ChildCount = 1;
        matrix.IsNary = true;
        matrix.OperatorSExpName = "@MATRIX";
        matrix.AllowCaretOnLeft = true;
        matrix.AllowCaretOnRight = true;
        matrix.SetContainerSlots(new int[] { 0 });
        matrix.AllChildSlotsAreContainerSlots = true;
        matrix.OperatorVisualRepresentation = "[]";
        matrix.az = b_.b ??= new(r.e);
        matrix.InfoType = typeof(MatrixNodeInfo);
        matrix.XMLFormat = "matrix";
        matrix.AllowVerticalNavigation = true;
        Add(matrix);
        MathNodeDescriptor overloadedBracket = new MathNodeDescriptor("OVERLOADED_BRACKET");
        overloadedBracket.ChildCount = 2;
        overloadedBracket.Fixity = Fixity.Infix;
        overloadedBracket.LineSpan = LineSpan.VariantLine;
        overloadedBracket.Associativity = Associativity.Left;
        overloadedBracket.Precedence = 170;
        overloadedBracket.SetContainerSlots(new int[] { 1 });
        overloadedBracket.RestrictChild(new Rule(0, Array.Empty<string>()), new TransformTo("MATRIX_INDEX"));
        Add(overloadedBracket);
        MathNodeDescriptor range = new MathNodeDescriptor("RANGE");
        range.RLFormat = "(op_range2:0x{1:x8} {2} {3})";
        range.OperatorSExpName = "@RANGE";
        range.ChildCount = 2;
        range.Fixity = Fixity.Infix;
        range.LineSpan = LineSpan.MonoLine;
        range.Associativity = Associativity.Left;
        range.NavigablePartCount = 1;
        range.SetNavigablePartPositions(new int[] { 1 });
        range.Precedence = 50;
        range.OperatorSymbol = '\u2025';
        range.OperatorSymbolMargin = 2;
        range.OperatorVisualRepresentation = '\u2025'.ToString();
        range.ProhibitParent(new Rule(new string[] { "RANGE", "STEPRANGE" }));
        range.XMLFormat = "range";
        range.ProhibitDescendant(new Rule(MathNodeNames.AllLineBreakNodeNamesList));
        Add(range);
        MathNodeDescriptor steprange = new MathNodeDescriptor("STEPRANGE");
        steprange.RLFormat = "(op_range3:0x{1:x8} {2} {3} {4})";
        steprange.OperatorSExpName = "@STEPRANGE";
        steprange.ChildCount = 3;
        steprange.Fixity = Fixity.Special;
        steprange.Associativity = Associativity.None;
        steprange.NavigablePartCount = 2;
        steprange.SetNavigablePartPositions(new int[] { 1, 2 });
        steprange.Precedence = 51;
        steprange.SetContainerSlots(new int[] { 1 });
        steprange.OperatorSymbol = '\u002C';
        steprange.OperatorSymbolMargin = 2;
        steprange.OperatorVisualRepresentation = ",..";
        steprange.ProhibitParent(new Rule(new string[] { "RANGE", "STEPRANGE" }));
        steprange.XMLFormat = "stepRange";
        steprange.ProhibitDescendant(new Rule(MathNodeNames.AllLineBreakNodeNamesList));
        Add(steprange);
        MathNodeDescriptor specTableHeader = new MathNodeDescriptor("SPEC_TABLE_HEADER");
        specTableHeader.HasVisualRepresentation = false;
        specTableHeader.ChildCount = 1;
        specTableHeader.ProhibitNonLabeledIdChild(default(Rule), new AutoLabelIdChild(0));
        specTableHeader.ProhibitNonLabeledIdDescendant(default(Rule), new AutoLabelIdDescendant(IdLabels.Variable, 0));
        delegates.Add(a(new string[] { "PLACEHOLDER", "IDENTIFIER", "FUNCTION_DEFINITION", "OP_PLACEHOLDER", "MATRIX", "MATRIX_INDEX", "OVERLOADED_BRACKET", "MATRIX_COLUMN", "MATRIX_ROW" }));
        Add(specTableHeader);
        MathNodeDescriptor specTableScalingCell = new MathNodeDescriptor("SPEC_TABLE_SCALING_CELL");
        specTableScalingCell.ChildCount = 1;
        specTableScalingCell.RestrictFromNavigation = true;
        specTableScalingCell.HasVisualRepresentation = true;
        specTableScalingCell.ProhibitNonLabeledIdDescendant(default(Rule), new AutoLabelIdDescendant(IdLabels.Unit, 0));
        Add(specTableScalingCell);
        MathNodeDescriptor specTableCell = new MathNodeDescriptor("SPEC_TABLE_CELL");
        specTableCell.ChildCount = 1;
        specTableCell.RestrictFromNavigation = true;
        specTableCell.HasVisualRepresentation = false;
        Add(specTableCell);
        MathNodeDescriptor integral = new MathNodeDescriptor("INTEGRAL");
        integral.OperatorSExpName = "@INTEGRAL";
        integral.ChildCount = 4;
        integral.Fixity = Fixity.Special;
        integral.Associativity = Associativity.None;
        integral.PrimalChildPosition = 2;
        integral.NavigablePartCount = 2;
        integral.SetNavigablePartPositions(new int[] { 1, 3 });
        integral.AllowCaretOnLeft = true;
        integral.Precedence = 200;
        integral.SetContainerSlots(new int[] { 0, 1, 2 });
        integral.RestrictChild(new Rule(3, new string[] { "PLACEHOLDER", "IDENTIFIER" }), new ReparentNodeAndPullOutChild("SCALE", 3, 0, 1));
        integral.ProhibitChild(new Rule(2, new string[] { "FUNCTION_DEFINITION" }), new ReplaceChildDescriptor(2, "APPLY"));
        integral.ProhibitParent(new Rule("EXPONENTIATION", Array.Empty<int>()), new ReparentNode("GROUPING", 0));
        integral.XMLFormat = "integral";
        Add(integral);
        MathNodeDescriptor derivative = new MathNodeDescriptor("DERIVATIVE");
        derivative.OperatorSExpName = "@DERIV";
        derivative.ChildCount = 3;
        derivative.Fixity = Fixity.Special;
        derivative.LineSpan = LineSpan.Container;
        derivative.NavigablePartCount = 1;
        derivative.SetNavigablePartPositions(new int[] { 0 });
        derivative.AllowCaretOnLeft = true;
        derivative.Precedence = 110;
        derivative.OperatorSymbol = '\u0064';
        derivative.SetContainerSlots(new int[] { 0, 1 });
        derivative.RestrictChild(new Rule(0, new string[] { "PLACEHOLDER", "IDENTIFIER" }));
        derivative.RestrictChild(new Rule(1, new string[] { "PLACEHOLDER", "NUMERIC", "IDENTIFIER" }));
        derivative.ProhibitParent(new Rule(0, new string[] { "EXPONENTIATION" }), new ReparentNode("GROUPING", 0));
        derivative.ProhibitParent(new Rule(new string[] { "MULTIPLICATION", "INLINE_DIVISION" }, new int[] { 0, 1 }), new ReparentNode("GROUPING", 0));
        derivative.XMLFormat = "derivative";
        Add(derivative);
        MathNodeDescriptor partialDerivative = new MathNodeDescriptor("PARTIAL_DERIVATIVE");
        partialDerivative.OperatorSExpName = "@PART_DERIV";
        partialDerivative.ChildCount = 3;
        partialDerivative.Fixity = Fixity.Special;
        partialDerivative.LineSpan = LineSpan.Container;
        partialDerivative.NavigablePartCount = 1;
        partialDerivative.SetNavigablePartPositions(new int[] { 0 });
        partialDerivative.AllowCaretOnLeft = true;
        partialDerivative.Precedence = 110;
        partialDerivative.OperatorSymbol = '\u2202';
        partialDerivative.SetContainerSlots(new int[] { 0, 1 });
        partialDerivative.RestrictChild(new Rule(0, new string[] { "PLACEHOLDER", "IDENTIFIER" }));
        partialDerivative.RestrictChild(new Rule(1, new string[] { "PLACEHOLDER", "NUMERIC", "IDENTIFIER" }));
        partialDerivative.ProhibitParent(new Rule(0, new string[] { "EXPONENTIATION" }), new ReparentNode("GROUPING", 0));
        partialDerivative.ProhibitParent(new Rule(new string[] { "MULTIPLICATION", "INLINE_DIVISION" }, new int[] { 0, 1 }), new ReparentNode("GROUPING", 0));
        partialDerivative.XMLFormat = "partDerivative";
        Add(partialDerivative);
        MathNodeDescriptor limit = new MathNodeDescriptor("LIMIT");
        limit.RLFormat = "(op_limit{0}:0x{1:x8} (lambda ({2}) {5}) {3})";
        limit.OperatorSExpName = "@LIMIT";
        limit.ChildCount = 4;
        limit.Fixity = Fixity.Special;
        limit.LineSpan = LineSpan.Container;
        limit.NavigablePartCount = 1;
        limit.SetNavigablePartPositions(new int[] { 1 });
        limit.AllowCaretOnLeft = true;
        limit.Precedence = 110;
        limit.SetContainerSlots(new int[] { 0, 1, 2 });
        limit.AddDefaultNodeOverride(2, "LIMIT_SIDE");
        limit.RestrictChild(new Rule(0, new string[] { "PLACEHOLDER", "IDENTIFIER" }));
        limit.RestrictChild(new Rule(2, new string[] { "LIMIT_SIDE" }));
        limit.XMLFormat = "limit";
        Add(limit);
        MathNodeDescriptor prime = new MathNodeDescriptor("PRIME");
        prime.RLFormat = "(op_deriv_1:0x{1:x8} {2})";
        prime.OperatorSymbol = '\u2032';
        prime.OperatorSExpName = "@PRIME";
        prime.ChildCount = 1;
        prime.Fixity = Fixity.Suffix;
        prime.NavigablePartCount = 1;
        prime.SetNavigablePartPositions(new int[] { 1 });
        prime.AllowCaretOnRight = true;
        prime.Precedence = 180;
        prime.OperatorVisualRepresentation = '\u2032'.ToString();
        prime.XMLFormat = "functionDerivative";
        Add(prime);
        MathNodeDescriptor program = new MathNodeDescriptor("PROGRAM");
        program.XMLFormat = "program";
        program.OperatorSExpName = "@PROGRAM";
        program.Fixity = Fixity.Special;
        program.IsNary = true;
        program.IsLinearNary = true;
        program.ChildCount = 1;
        program.NavigablePartCount = 1;
        program.SetNavigablePartPositions(new int[] { 0 });
        program.AllowCaretOnLeft = true;
        program.AllowCaretOnRight = true;
        program.Precedence = 290;
        program.AllChildSlotsAreContainerSlots = true;
        program.OperatorVisualRepresentation = "|";
        program.Family = OperatorFamily.Program;
        program.AllowVerticalNavigation = true;
        Add(program);
        MathNodeDescriptor whileLoop = new MathNodeDescriptor("WHILE_LOOP");
        whileLoop.XMLFormat = "while";
        whileLoop.RLFormat = "(while:0x{1:x8} {2} {3})";
        whileLoop.OperatorSExpName = "@WHILE";
        whileLoop.Fixity = Fixity.Special;
        whileLoop.ChildCount = 2;
        whileLoop.NavigablePartCount = 1;
        whileLoop.SetNavigablePartPositions(new int[] { 0 });
        whileLoop.PrimalChildPosition = 1;
        whileLoop.SetInherentChildren(new int[] { 1 });
        whileLoop.AllowCaretOnLeft = true;
        whileLoop.AllowCaretOnRight = true;
        whileLoop.Precedence = 290;
        whileLoop.SetContainerSlots(new int[] { 0, 1 });
        whileLoop.OperatorText = "while";
        whileLoop.AllowVerticalNavigation = true;
        whileLoop.JumpIntoChildren = true;
        whileLoop.SetNavigatablePartRows(new int[] { 0 });
        whileLoop.SetChildrenRows(new int[] { 0, 1 });
        whileLoop.SetPrimalChildTypeoverExtendDirections(new Direction[] { Direction.Left, Direction.Right, Direction.Down });
        whileLoop.ProhibitChild(new Rule(1, new string[] { "PROGRAM" }), new ReplaceChildDescriptor(1, "BODY"));
        whileLoop.RestrictChild(new Rule(1, new string[] { "BODY" }), new ReparentChild("BODY", 1, 0));
        Add(whileLoop);
        MathNodeDescriptor forLoop = new MathNodeDescriptor("FOR_LOOP");
        forLoop.XMLFormat = "for";
        forLoop.RLFormat = "(for:0x{1:x8} {2} {3} {4})";
        forLoop.OperatorSExpName = "@FOR";
        forLoop.Fixity = Fixity.Special;
        forLoop.ChildCount = 3;
        forLoop.NavigablePartCount = 2;
        forLoop.SetNavigablePartPositions(new int[] { 0, 1 });
        forLoop.PrimalChildPosition = 2;
        forLoop.SetInherentChildren(new int[] { 2 });
        forLoop.AllowCaretOnLeft = true;
        forLoop.AllowCaretOnRight = true;
        forLoop.Precedence = 290;
        forLoop.SetContainerSlots(new int[] { 0, 1, 2 });
        forLoop.OperatorText = "for";
        forLoop.AllowVerticalNavigation = true;
        forLoop.JumpIntoChildren = true;
        forLoop.SetNavigatablePartRows(new int[] { 0, 0 });
        forLoop.SetChildrenRows(new int[] { 0, 0, 1 });
        forLoop.SetPrimalChildTypeoverExtendDirections(new Direction[] { Direction.Left, Direction.Right, Direction.Down });
        forLoop.RestrictChild(new Rule(0, new string[] { "PLACEHOLDER", "IDENTIFIER" }));
        forLoop.ProhibitChild(new Rule(2, new string[] { "PROGRAM" }), new ReplaceChildDescriptor(2, "BODY"));
        forLoop.RestrictChild(new Rule(2, new string[] { "BODY" }), new ReparentChild("BODY", 2, 0));
        forLoop.ProhibitNonLabeledIdDescendant(new Rule(0, Array.Empty<string>()), new AutoLabelIdDescendant(IdLabels.Variable, 0));
        Add(forLoop);
        MathNodeDescriptor body = new MathNodeDescriptor("BODY");
        body.OperatorSExpName = "@BODY";
        body.Fixity = Fixity.Special;
        body.IsNary = true;
        body.IsLinearNary = true;
        body.ChildCount = 1;
        body.NavigablePartCount = 1;
        body.SetNavigablePartPositions(new int[] { 0 });
        body.AllowCaretOnLeft = true;
        body.Precedence = 290;
        body.AllChildSlotsAreContainerSlots = true;
        body.OperatorVisualRepresentation = "|";
        body.Family = OperatorFamily.Program;
        body.AllowVerticalNavigation = true;
        body.RestrictParent(new Rule(1, new string[] { "WHILE_LOOP" }), new TransformTo("PROGRAM"));
        body.RestrictParent(new Rule(2, new string[] { "FOR_LOOP" }), new TransformTo("PROGRAM"));
        body.RestrictParent(new Rule(1, new string[] { "IF_THEN" }), new TransformTo("PROGRAM"));
        body.RestrictParent(new Rule(1, new string[] { "ELSE_IF" }), new TransformTo("PROGRAM"));
        body.RestrictParent(new Rule(0, new string[] { "ELSE" }), new TransformTo("PROGRAM"));
        body.RestrictParent(new Rule(1, new string[] { "ALSO_IF" }), new TransformTo("PROGRAM"));
        body.RestrictParent(new Rule("TRY", Array.Empty<int>()), new TransformTo("PROGRAM"));
        Add(body);
        MathNodeDescriptor breakDescriptor = new MathNodeDescriptor("BREAK");
        breakDescriptor.XMLFormat = "break";
        breakDescriptor.OperatorSExpName = "@BREAK";
        breakDescriptor.RLFormat = "break:0x{1:x8}";
        breakDescriptor.AllowCaretOnLeft = true;
        breakDescriptor.AllowCaretOnRight = true;
        breakDescriptor.Precedence = int.MaxValue;
        breakDescriptor.OperatorText = "break";
        breakDescriptor.NavigablePartCount = 1;
        Add(breakDescriptor);
        MathNodeDescriptor continueDescriptor = new MathNodeDescriptor("CONTINUE");
        continueDescriptor.XMLFormat = "continue";
        continueDescriptor.OperatorSExpName = "@CONTINUE";
        continueDescriptor.RLFormat = "continue:0x{1:x8}";
        continueDescriptor.AllowCaretOnLeft = true;
        continueDescriptor.AllowCaretOnRight = true;
        continueDescriptor.Precedence = int.MaxValue;
        continueDescriptor.OperatorText = "continue";
        continueDescriptor.NavigablePartCount = 1;
        Add(continueDescriptor);
        MathNodeDescriptor returnDescriptor = new MathNodeDescriptor("RETURN");
        returnDescriptor.XMLFormat = "return";
        returnDescriptor.OperatorSExpName = "@RETURN";
        returnDescriptor.RLFormat = "(return:0x{1:x8} {2})";
        returnDescriptor.ChildCount = 1;
        returnDescriptor.Fixity = Fixity.Prefix;
        returnDescriptor.NavigablePartCount = 1;
        returnDescriptor.SetNavigablePartPositions(new int[] { 0 });
        returnDescriptor.Precedence = 40;
        returnDescriptor.AllowCaretOnLeft = true;
        returnDescriptor.OperatorText = "return";
        Add(returnDescriptor);
        MathNodeDescriptor ifDescriptor = new MathNodeDescriptor("IF");
        ifDescriptor.XMLFormat = "if";
        ifDescriptor.OperatorSExpName = "@IF";
        ifDescriptor.Fixity = Fixity.Special;
        ifDescriptor.IsPairNary = true;
        ifDescriptor.FirstElementDescriptorName = "IF_THEN";
        ifDescriptor.MiddleElementDescriptorName = "ELSE_IF";
        ifDescriptor.LastElementDescriptorName = "ELSE";
        ifDescriptor.AlternateMiddleElementDescriptorName = "ALSO_IF";
        ifDescriptor.AlternateOperatorSExpName = "@IFALSO";
        ifDescriptor.ChildCount = 2;
        ifDescriptor.NavigablePartCount = 1;
        ifDescriptor.SetNavigablePartPositions(new int[] { 0 });
        ifDescriptor.PrimalChildPosition = 1;
        ifDescriptor.SetInherentChildren(new int[] { 1 });
        ifDescriptor.AllowCaretOnLeft = true;
        ifDescriptor.AllowCaretOnRight = true;
        ifDescriptor.Precedence = 290;
        ifDescriptor.SetContainerSlots(new int[] { 0, 1 });
        ifDescriptor.AllChildSlotsAreContainerSlots = true;
        ifDescriptor.OperatorText = "if";
        ifDescriptor.AllowVerticalNavigation = true;
        ifDescriptor.JumpIntoChildren = true;
        ifDescriptor.SetNavigatablePartRows(new int[] { 0 });
        ifDescriptor.SetChildrenRows(new int[] { 0, 1 });
        ifDescriptor.SetPrimalChildTypeoverExtendDirections(new Direction[] { Direction.Left, Direction.Right });
        ifDescriptor.ProhibitChild(new Rule(1, new string[] { "PROGRAM" }), new ReplaceChildDescriptor(1, "BODY"));
        ifDescriptor.RestrictChild(new Rule(1, new string[] { "BODY" }), new ReparentChild("BODY", 1, 0));
        Add(ifDescriptor);
        MathNodeDescriptor ifThen = new MathNodeDescriptor("IF_THEN");
        ifThen.IsPairNarySubElement = true;
        ifThen.ParentPairNaryDescriptorName = "IF";
        ifThen.Fixity = Fixity.Special;
        ifThen.ChildCount = 2;
        ifThen.NavigablePartCount = 1;
        ifThen.SetNavigablePartPositions(new int[] { 0 });
        ifThen.PrimalChildPosition = 1;
        ifThen.SetInherentChildren(new int[] { 1 });
        ifThen.SetContainerSlots(new int[] { 0, 1 });
        ifThen.OperatorText = "if";
        ifThen.AllowVerticalNavigation = true;
        ifThen.JumpIntoChildren = true;
        ifThen.SetNavigatablePartRows(new int[] { 0 });
        ifThen.SetChildrenRows(new int[] { 0, 1 });
        ifThen.SetPrimalChildTypeoverExtendDirections(new Direction[] { Direction.Left, Direction.Right });
        ifThen.ProhibitChild(new Rule(1, new string[] { "PROGRAM" }), new ReplaceChildDescriptor(1, "BODY"));
        ifThen.RestrictChild(new Rule(1, new string[] { "BODY" }), new ReparentChild("BODY", 1, 0));
        Add(ifThen);
        MathNodeDescriptor elseDescriptor = new MathNodeDescriptor("ELSE");
        elseDescriptor.OperatorSExpName = "@ELSE";
        elseDescriptor.IsPairNarySubElement = true;
        elseDescriptor.ParentPairNaryDescriptorName = "IF";
        elseDescriptor.Fixity = Fixity.Special;
        elseDescriptor.ChildCount = 1;
        elseDescriptor.NavigablePartCount = 1;
        elseDescriptor.SetNavigablePartPositions(new int[] { 0 });
        elseDescriptor.PrimalChildPosition = 0;
        elseDescriptor.SetInherentChildren(new int[] { 0 });
        elseDescriptor.SetContainerSlots(new int[] { 0 });
        elseDescriptor.OperatorText = "else";
        elseDescriptor.AllowVerticalNavigation = true;
        elseDescriptor.JumpIntoChildren = true;
        elseDescriptor.SetNavigatablePartRows(new int[] { 0 });
        elseDescriptor.SetChildrenRows(new int[] { 1 });
        elseDescriptor.SetPrimalChildTypeoverExtendDirections(new Direction[] { Direction.Left, Direction.Right });
        elseDescriptor.ProhibitChild(new Rule(0, new string[] { "PROGRAM" }), new ReplaceChildDescriptor(0, "BODY"));
        elseDescriptor.RestrictChild(new Rule(0, new string[] { "BODY" }), new ReparentChild("BODY", 0, 0));
        Add(elseDescriptor);
        MathNodeDescriptor elseIf = new MathNodeDescriptor("ELSE_IF");
        elseIf.OperatorSExpName = "@ELSEIF";
        elseIf.IsPairNarySubElement = true;
        elseIf.ParentPairNaryDescriptorName = "IF";
        elseIf.Fixity = Fixity.Special;
        elseIf.ChildCount = 2;
        elseIf.NavigablePartCount = 1;
        elseIf.SetNavigablePartPositions(new int[] { 0 });
        elseIf.PrimalChildPosition = 1;
        elseIf.SetInherentChildren(new int[] { 1 });
        elseIf.SetContainerSlots(new int[] { 0, 1 });
        elseIf.OperatorText = "elseif";
        elseIf.AllowVerticalNavigation = true;
        elseIf.JumpIntoChildren = true;
        elseIf.SetNavigatablePartRows(new int[] { 0 });
        elseIf.SetChildrenRows(new int[] { 0, 1 });
        elseIf.SetPrimalChildTypeoverExtendDirections(new Direction[] { Direction.Left, Direction.Right });
        elseIf.ProhibitChild(new Rule(1, new string[] { "PROGRAM" }), new ReplaceChildDescriptor(1, "BODY"));
        elseIf.RestrictChild(new Rule(1, new string[] { "BODY" }), new ReparentChild("BODY", 1, 0));
        Add(elseIf);
        MathNodeDescriptor alsoIf = new MathNodeDescriptor("ALSO_IF");
        alsoIf.OperatorSExpName = "@ALSOIF";
        alsoIf.IsPairNarySubElement = true;
        alsoIf.ParentPairNaryDescriptorName = "IF";
        alsoIf.Fixity = Fixity.Special;
        alsoIf.ChildCount = 2;
        alsoIf.NavigablePartCount = 1;
        alsoIf.SetNavigablePartPositions(new int[] { 0 });
        alsoIf.PrimalChildPosition = 1;
        alsoIf.SetInherentChildren(new int[] { 1 });
        alsoIf.SetContainerSlots(new int[] { 0, 1 });
        alsoIf.OperatorText = "alsoif";
        alsoIf.AllowVerticalNavigation = true;
        alsoIf.JumpIntoChildren = true;
        alsoIf.SetNavigatablePartRows(new int[] { 0 });
        alsoIf.SetChildrenRows(new int[] { 0, 1 });
        alsoIf.SetPrimalChildTypeoverExtendDirections(new Direction[] { Direction.Left, Direction.Right });
        alsoIf.ProhibitChild(new Rule(1, new string[] { "PROGRAM" }), new ReplaceChildDescriptor(1, "BODY"));
        alsoIf.RestrictChild(new Rule(1, new string[] { "BODY" }), new ReparentChild("BODY", 1, 0));
        Add(alsoIf);
        MathNodeDescriptor tryDescriptor = new MathNodeDescriptor("TRY");
        tryDescriptor.XMLFormat = "tryCatch";
        tryDescriptor.RLFormat = "(try:0x{1:x8} {2} {3})";
        tryDescriptor.OperatorSExpName = "@TRY";
        tryDescriptor.Fixity = Fixity.Special;
        tryDescriptor.ChildCount = 2;
        tryDescriptor.NavigablePartCount = 2;
        tryDescriptor.SetNavigablePartPositions(new int[] { 0, 1 });
        tryDescriptor.PrimalChildPosition = 0;
        tryDescriptor.SetInherentChildren(new int[] { 0, 1 });
        tryDescriptor.AllowCaretOnLeft = true;
        tryDescriptor.AllowCaretOnRight = true;
        tryDescriptor.Precedence = 290;
        tryDescriptor.SetContainerSlots(new int[] { 0, 1 });
        tryDescriptor.OperatorText = "try";
        tryDescriptor.AllowVerticalNavigation = true;
        tryDescriptor.JumpIntoChildren = true;
        tryDescriptor.SetNavigatablePartRows(new int[] { 0, 2 });
        tryDescriptor.SetChildrenRows(new int[] { 1, 3 });
        tryDescriptor.ProhibitChild(new Rule(0, new string[] { "PROGRAM" }), new ReplaceChildDescriptor(0, "BODY"));
        tryDescriptor.ProhibitChild(new Rule(1, new string[] { "PROGRAM" }), new ReplaceChildDescriptor(1, "BODY"));
        tryDescriptor.RestrictChild(new Rule(0, new string[] { "BODY" }), new ReparentChild("BODY", 0, 0));
        tryDescriptor.RestrictChild(new Rule(1, new string[] { "BODY" }), new ReparentChild("BODY", 1, 0));
        Add(tryDescriptor);
        d();
        foreach (Delegate0 registration in delegates)
        {
            registration.Invoke();
        }

    }

    [MirrorVerified("Release IL")]
    private void e()
    {
        MathNodeDescriptorPiggyback mathNodeDescriptor = new MathNodeDescriptorPiggyback("ScriptableControl", "MATRIX");
        mathNodeDescriptor.ChildCount = 1;
        mathNodeDescriptor.IsNary = true;
        mathNodeDescriptor.NavigablePartCount = 2;
        mathNodeDescriptor.Fixity = Fixity.Outfix;
        mathNodeDescriptor.SetNavigablePartPositions(0, 1);
        mathNodeDescriptor.SetInherentChildren(1);
        mathNodeDescriptor.SetContainerSlots(new int[1]);
        mathNodeDescriptor.AllowVerticalNavigation = false;
        mathNodeDescriptor.SetNavigatablePartRows(0, 2);
        mathNodeDescriptor.SetChildrenRows(0, 1);
        mathNodeDescriptor.IsSkipGenerateVisual = true;
        mathNodeDescriptor.SetPrimalChildTypeoverExtendDirections(Direction.Left, Direction.Right);
        mathNodeDescriptor.Precedence = 200;
        mathNodeDescriptor.FirstElementDescriptorName = "ScriptableControl";
        mathNodeDescriptor.LastElementDescriptorName = "ScriptableControl";
        mathNodeDescriptor.SetPrimalChildTypeoverExtendDirections(Direction.Left, Direction.Right);
        mathNodeDescriptor.OperatorSExpName = "@ScriptableControl";
        mathNodeDescriptor.RestrictParent(new Rule("DEFINITION", 1));
        mathNodeDescriptor.RestrictParent(new Rule("ROOT", new int[1]));
        mathNodeDescriptor.AllowCaretOnLeft = false;
        mathNodeDescriptor.AllowCaretOnRight = false;
        mathNodeDescriptor.AllChildSlotsAreContainerSlots = true;
        mathNodeDescriptor.OperatorVisualRepresentation = "[]";
        mathNodeDescriptor.az = b_.c ??= new(r.c);
        mathNodeDescriptor.InfoType = typeof(InputScriptableWithInputNodeInfo);
        mathNodeDescriptor.XMLFormat = "scriptableControl";
        Add(mathNodeDescriptor);
    }

    private void d()
    {
    MathNodeDescriptor mathNodeDescriptor = new MathNodeDescriptor("LB_ADDITION");
    mathNodeDescriptor.RLFormat = "(op_add:0x{1:x8} {2} {3})";
    mathNodeDescriptor.SplitOposite = "ADDITION";
    mathNodeDescriptor.LineSpan = LineSpan.SplitLine;
    mathNodeDescriptor.OperatorSymbol = '\u002B';
    mathNodeDescriptor.OperatorSymbolMargin = new SymbolMargin
    {
        Left = 0.0,
        Right = 2.0
    };
    mathNodeDescriptor.OperatorSExpName = "LB_+";
    mathNodeDescriptor.ChildCount = 2;
    mathNodeDescriptor.Fixity = Fixity.Infix;
    mathNodeDescriptor.Associativity = Associativity.None;
    mathNodeDescriptor.NavigablePartCount = 1;
    mathNodeDescriptor.SetNavigablePartPositions(1);
    mathNodeDescriptor.Precedence = 100;
    mathNodeDescriptor.OperatorVisualRepresentation = "+";
    Add(mathNodeDescriptor);
    MathNodeDescriptor mathNodeDescriptor2 = new MathNodeDescriptor("LB_SUBTRACTION");
    mathNodeDescriptor2.RLFormat = "(op_sub:0x{1:x8} {2} {3})";
    mathNodeDescriptor2.SplitOposite = "SUBTRACTION";
    mathNodeDescriptor2.LineSpan = LineSpan.SplitLine;
    mathNodeDescriptor2.OperatorSymbol = '\u002D';
    mathNodeDescriptor2.OperatorSymbolMargin = new SymbolMargin
    {
        Left = 0.0,
        Right = 2.0
    };
    mathNodeDescriptor2.OperatorSExpName = "LB_-";
    mathNodeDescriptor2.ChildCount = 2;
    mathNodeDescriptor2.Fixity = Fixity.Infix;
    mathNodeDescriptor2.Associativity = Associativity.Left;
    mathNodeDescriptor2.NavigablePartCount = 1;
    mathNodeDescriptor2.SetNavigablePartPositions(1);
    mathNodeDescriptor2.Precedence = 100;
    mathNodeDescriptor2.OperatorVisualRepresentation = "-";
    Add(mathNodeDescriptor2);
    MathNodeDescriptor mathNodeDescriptor3 = new MathNodeDescriptor("LB_MULTIPLICATION");
    mathNodeDescriptor3.RLFormat = "(op_mult:0x{1:x8} {2} {3})";
    mathNodeDescriptor3.SplitOposite = "MULTIPLICATION";
    mathNodeDescriptor3.LineSpan = LineSpan.SplitLine;
    mathNodeDescriptor3.OperatorSymbol = '\u22C5';
    mathNodeDescriptor3.OperatorSymbolMargin = new SymbolMargin
    {
        Left = 0.0,
        Right = 2.0
    };
    mathNodeDescriptor3.OperatorSExpName = "LB_*";
    mathNodeDescriptor3.ChildCount = 2;
    mathNodeDescriptor3.Fixity = Fixity.Infix;
    mathNodeDescriptor3.Associativity = Associativity.None;
    mathNodeDescriptor3.NavigablePartCount = 1;
    mathNodeDescriptor3.SetNavigablePartPositions(1);
    mathNodeDescriptor3.Precedence = 140;
    mathNodeDescriptor3.OperatorVisualRepresentation = "*";
    Add(mathNodeDescriptor3);
    MathNodeDescriptor mathNodeDescriptor4 = new MathNodeDescriptor("LB_INLINE_DIVISION");
    mathNodeDescriptor4.RLFormat = "(op_div:0x{1:x8} {2} {3})";
    mathNodeDescriptor4.SplitOposite = "INLINE_DIVISION";
    mathNodeDescriptor4.LineSpan = LineSpan.SplitLine;
    mathNodeDescriptor4.OperatorSExpName = "LB_÷";
    mathNodeDescriptor4.OperatorSymbol = '\u00F7';
    mathNodeDescriptor4.OperatorSymbolMargin = new SymbolMargin
    {
        Left = 0.0,
        Right = 2.0
    };
    mathNodeDescriptor4.ChildCount = 2;
    mathNodeDescriptor4.Fixity = Fixity.Infix;
    mathNodeDescriptor4.Associativity = Associativity.Left;
    mathNodeDescriptor4.NavigablePartCount = 1;
    mathNodeDescriptor4.SetNavigablePartPositions(1);
    mathNodeDescriptor4.Precedence = 140;
    mathNodeDescriptor4.OperatorVisualRepresentation = "÷";
    Add(mathNodeDescriptor4);
    }

    public static readonly DefaultDescriptorTable Default;

    public static FormattedString ClearSymbolicFunctionOperator;

    static DefaultDescriptorTable()
    {
    ClearSymbolicFunctionOperator = FormattedString.CreateEditable("clear");
    ClearSymbolicFunctionOperator.Insert(ClearSymbolicFunctionOperator.Length, "sym", 1);
    Default = new DefaultDescriptorTable();
    }

    private DefaultDescriptorTable()
    {
    f();
    c();
    b();
    }

    private void c()
    {
    FunctionOperatorsList = new List<FunctionOperatorDescriptor>
    {
        new FunctionOperatorDescriptor
        {
            Name = "root",
            ArgumentCount = 2,
            RlFormat = "(op_root:0x{1:x8} (as_f8 mc_TOL) (lambda ({3}) {2}) {3})",
            ArgumentLabels = new List<IdLabels?>
            {
                null,
                IdLabels.Variable
            }
        },
        new FunctionOperatorDescriptor
        {
            Name = "root",
            ArgumentCount = 4,
            RlFormat = "(op_root_bracket:0x{1:x8} (as_f8 mc_TOL) (lambda ({3}) {2}) {4} {5})",
            ArgumentLabels = new List<IdLabels?>
            {
                null,
                IdLabels.Variable,
                null,
                null
            }
        },
        new FunctionOperatorDescriptor
        {
            Name = "if",
            ArgumentCount = 3,
            RlFormat = "(if:0x{1:x8} {2} {3} {4})"
        },
        new FunctionOperatorDescriptor
        {
            Name = "clear",
            ArgumentCount = -1,
            RlFormat = "(undefine:0x{1:x8} {2})",
            ArgumentLabels = new List<IdLabels?> { IdLabels.Variable }
        },
        new FunctionOperatorDescriptor
        {
            Name = "clear.sym",
            ArgumentCount = -1,
            RlFormat = "(undefine-symbolic:0x{1:x8} {2})",
            ArgumentLabels = new List<IdLabels?> { IdLabels.Variable }
        },
        new FunctionOperatorDescriptor
        {
            Name = ClearSymbolicFunctionOperator.ToString(),
            ArgumentCount = -1,
            RlFormat = "(undefine-symbolic:0x{1:x8} {2})",
            ArgumentLabels = new List<IdLabels?> { IdLabels.Variable }
        },
        new FunctionOperatorDescriptor
        {
            Name = "find",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Find",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "minerr",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Minerr",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "maximize",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Maximize",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "minimize",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Minimize",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "odesolve",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Odesolve",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "pdesolve",
            ArgumentCount = -1,
            RlFormat = null
        },
        new FunctionOperatorDescriptor
        {
            Name = "Pdesolve",
            ArgumentCount = -1,
            RlFormat = null
        }
    };
    }

    [MirrorVerified("Release IL")]
    [System.Runtime.CompilerServices.SkipLocalsInit]
    private void b()
    {
        IDLabelMapDictionary = new Dictionary<string, IdLabels>
        {
            { "ORIGIN", IdLabels.System },
            { "TOL", IdLabels.System },
            { "CTOL", IdLabels.System },
            { "PRNCOLWIDTH", IdLabels.System },
            { "PRNPRECISION", IdLabels.System },
            { "CWD", IdLabels.System },
            { "Seed", IdLabels.System },
            { "in0", IdLabels.System },
            { "in1", IdLabels.System },
            { "in2", IdLabels.System },
            { "in3", IdLabels.System },
            { "in4", IdLabels.System },
            { "in5", IdLabels.System },
            { "in6", IdLabels.System },
            { "in7", IdLabels.System },
            { "in8", IdLabels.System },
            { "in9", IdLabels.System },
        };
    }

    [MirrorVerified("Release IL")]
    private Delegate0 a(params string[] names) => new c_ { a_ = this, b = new List<string>(names) }.a;

    private void a()
    {
    MathNodeDescriptor mathNodeDescriptor = base["RSCALE"];
    MathNodeDescriptor mathNodeDescriptor2 = base["MULTIPLICATION"];
    List<string> list = new List<string>();
    foreach (MathNodeDescriptor value in Values)
    {
        if (value.Precedence < mathNodeDescriptor2.Precedence && !value.HasContainerSlot)
        {
            list.Add(value.DescriptorName);
        }
    }
    mathNodeDescriptor.ProhibitChild(new Rule(1, list.ToArray()), new ReparentChild("GROUPING", 1));
    }

    partial class c_
    {
        [MirrorName("a")]
        public DefaultDescriptorTable a_;

        public List<string> b;

        [MirrorVerified("Release IL")]
        public c_() { }

        [MirrorStub]
        [MirrorBlocked("Mathcad calls get_Values with a non-virtual call on a field receiver, which Roslyn does not emit")]
        internal void a() => throw MirrorStub.NotImplemented();
    }
}
