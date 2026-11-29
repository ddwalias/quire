# Quire.EquationEditor Native.PtcEquationEditor and Transform lane

Owner: claude-eqed-xform. Branch feature/claude-eqed-xform. Native ax, at, r, a6, ay, ah, ak and the Transform types are mirrored; Release IL passes.

Members parked with `[MirrorBlocked]` (one line each; the reason is the attribute text):

- `StringToComboBoxMathTransformer.bm` (EquationEditor.Tree.StringToComboBoxMathTransformer.cs:38): Mathcad calls Regex.Match on the new Regex with callvirt, which Roslyn emits as call for a new expression
- `StringToComboBoxMathTransformer.a` (EquationEditor.Tree.StringToComboBoxMathTransformer.cs:42): Mathcad calls Regex.Match on the new Regex with callvirt, which Roslyn emits as call for a new expression
- `StringToComboBoxMathTransformer.bn` (EquationEditor.Tree.StringToComboBoxMathTransformer.cs:46): Mathcad calls Regex.Match on the new Regex with callvirt, which Roslyn emits as call for a new expression
- `Transform.MathNodeToRlTransformer.Closures.p` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Closures.cs:192): Mathcad stores the named string.Format arguments in string locals; this compiler types the temporaries as object
- `Transform.MathNodeToRlTransformer.Closures.a` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Closures.cs:340): Mathcad loads the format string before the Stack locals are created, which a C# string.Format call cannot emit
- `Transform.MathNodeToRlTransformer.Closures.a` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Closures.cs:351): Mathcad lambda calls the captured transformer with call; a closure-class receiver is emitted as callvirt
- `Transform.MathNodeToRlTransformer.Closures.a` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Closures.cs:358): Mathcad lambda calls the captured transformer with call; a closure-class receiver is emitted as callvirt
- `Transform.MathNodeToRlTransformer.Members.EscapeIdentifier` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:141): string.Format with four or more arguments goes through Mathcad's obfuscated bs:: InlineArray helpers
- `Transform.MathNodeToRlTransformer.Members.GetLabelRLSuffix` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:372): Mathcad's LabelForNoLabel getter is named a, which a C# property accessor cannot express
- `Transform.MathNodeToRlTransformer.Members.w` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:476): string.Format with four or more arguments goes through Mathcad's obfuscated bs:: InlineArray helpers
- `Transform.MathNodeToRlTransformer.Members.v` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:480): string.Format with four or more arguments goes through Mathcad's obfuscated bs:: InlineArray helpers
- `Transform.MathNodeToRlTransformer.Members.r` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:516): string.Format with four or more arguments goes through Mathcad's obfuscated bs:: InlineArray helpers
- `Transform.MathNodeToRlTransformer.Members.o` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:532): string.Format with four or more arguments goes through Mathcad's obfuscated bs:: InlineArray helpers
- `Transform.MathNodeToRlTransformer.Members.n` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:536): string.Format with four or more arguments goes through Mathcad's obfuscated bs:: InlineArray helpers
- `Transform.MathNodeToRlTransformer.Members.h` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:560): string.Format with four or more arguments goes through Mathcad's obfuscated bs:: InlineArray helpers
- `Transform.MathNodeToRlTransformer.Members.g` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:564): Roslyn folds the constant nil hole into the interpolated literal; Mathcad appends it as a formatted hole
- `Transform.MathNodeToRlTransformer.Members.e` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:568): string.Format with four or more arguments goes through Mathcad's obfuscated bs:: InlineArray helpers
- `Transform.MathNodeToRlTransformer.Members.b` (EquationEditor.Tree.Transform.MathNodeToRlTransformer.Members.cs:607): string.Format with four or more arguments goes through Mathcad's obfuscated bs:: InlineArray helpers
- `Transform.MathNodeToXmlTransform.TransformInlineDivision` (EquationEditor.Tree.Transform.MathNodeToXmlTransform.cs:488): Mathcad's null-coalescing throw leaves no pop, which C# cannot emit
- `Transform.ParsedSExpressionToComboBoxInputControlData.a` (EquationEditor.Tree.Transform.ParsedSExpressionToComboBoxInputControlData.cs:305): Mathcad shares one return false block placed before the body and assigns the item list with stloc and ldloc inside the condition, a layout Roslyn does not emit
- `Transform.ParsedSExpressionToComboBoxInputControlData.a` (EquationEditor.Tree.Transform.ParsedSExpressionToComboBoxInputControlData.cs:309): the HasValue lambda is Mathcad's method b inside nested class b, which C# cannot declare because a member cannot share its enclosing type's name
- `Transform.XmlNodeToMathNodeTransform.g` (EquationEditor.Tree.Transform.XmlNodeToMathNodeTransform.cs:488): Mathcad calls Match with callvirt on the new Regex, which this C# compiler emits as call
- `a6.a` (Native.PtcEquationEditor.a6.cs:543): Mathcad lowers this two-case switch as an if chain with the switch temporary first; this compiler emits a jump table order and different local slots
- `ah.FormatUnitMonomial` (Native.PtcEquationEditor.ah.cs:446): Mathcad materializes PowerNumerator < 0 with clt before branching, which this compiler never emits
- `ak.r` (Native.PtcEquationEditor.ak.cs:177): Mathcad calls LinearSegment.b(), a method sharing its name with the const field b; C# cannot declare both
- `ak.l` (Native.PtcEquationEditor.ak.cs:250): Mathcad compares the segment's right node with ceq/brtrue after the left-node bne.un.s; Roslyn ends the || chain with beq.s
- `ak.j` (Native.PtcEquationEditor.ak.cs:312): Mathcad materializes the segment-changed test as ceq/ceq/br before brtrue; Roslyn branches directly
- `ak.a` (Native.PtcEquationEditor.ak.cs:365): Mathcad keeps the float NodeInfoValueLength on the evaluation stack across the caret nullable temporaries; Roslyn evaluates the caret first
- `ak.a` (Native.PtcEquationEditor.ak.cs:401): Mathcad materializes the do/while exit test (a == b || a != null && a.Equals(b)) as a bool before brfalse, and numbers the result local first
- `ak.d` (Native.PtcEquationEditor.ak.cs:913): Mathcad materializes (nodes[0] is RootMathNode || nodes[0].IsScopingBoundary) as a bool before brfalse; Roslyn branches directly
- `at.e` (Native.PtcEquationEditor.at.cs:208): Mathcad materializes IsInfix && !HasContainerSlot as a bool with ceq before branching, which this compiler never emits
- `at.d` (Native.PtcEquationEditor.at.cs:212): Mathcad compares the two nodes with ceq and brfalse where this compiler emits bne.un
- `at.c` (Native.PtcEquationEditor.at.cs:216): Mathcad keeps the first bool operand on the stack across the isBase assignment, which this compiler spills to a local
- `at.a` (Native.PtcEquationEditor.at.cs:409): Mathcad lambda calls the captured at.a with call; a closure-class receiver is emitted as callvirt
- `ax.a` (Native.PtcEquationEditor.ax.cs:264): Mathcad emits the throw of a null-coalescing throw expression without the pop Roslyn adds
- `ax.a` (Native.PtcEquationEditor.ax.cs:477): Mathcad lambda calls the captured ax.a() with call; a closure-class receiver is emitted as callvirt
- `ax.a` (Native.PtcEquationEditor.ax.cs:489): Mathcad lambda calls the captured ax.a() with call; a closure-class receiver is emitted as callvirt
- `ax.a` (Native.PtcEquationEditor.ax.cs:501): Mathcad lambda calls the captured ax.a() with call; a closure-class receiver is emitted as callvirt
- `ax.a` (Native.PtcEquationEditor.ax.cs:513): Mathcad lambda calls the captured ax.a() with call; a closure-class receiver is emitted as callvirt
- `ax.a` (Native.PtcEquationEditor.ax.cs:538): Mathcad lambda calls the captured ax.a() with call; a closure-class receiver is emitted as callvirt

## Quire.Controls.EquationControl (Controls.Internal fences and Visual* types)

Rule learned: Mathcad's struct property reads (Size, Rect, Point) go through one shared temporary, so write them inline (`ContentSize.Width`) rather than into named locals; named locals shift every later slot.

- `Fence.CalculateGlyphGap(ExtendedFont)` (Controls.Internal.Fence.cs): Mathcad stores the second ink box into the same Rect local it reads Top from while the first Top waits on the stack; Roslyn uses a fresh temporary
- `HorizontalFence.MeasureOverride` (Controls.Internal.HorizontalFence.cs): Mathcad branches on Geometry.IsEmpty() with brfalse into the Bounds arm and falls through to the 0.0 arm; this compiler emits the opposite polarity or an extra br
- `HorizontalFence.OnRender` (Controls.Internal.HorizontalFence.cs): same Geometry.IsEmpty() branch shape as MeasureOverride
- `VisualNthRootOperatorNode.MeasureStaticLayout` (Controls.Internal.VisualNthRootOperatorNode.cs): Mathcad's foreach over the array keeps no element local (the element is consumed straight off the stack); Roslyn always declares one
- `RubberBandHighlighter.IsParentVisibilitySensitive` and `ResizableParentNode` (Controls.Internal.RubberBandHighlighter.cs): Mathcad's property-pattern locals are numbered in a different order from Roslyn's, which changes local encodings and branch sizes
- `RubberBandHighlighter.AreLinesRectanglesNotIntersect_DEBUG`: Mathcad materializes the ContainsStepRange || test as a bool (ldc.i4.1 join) before brtrue, which Roslyn never emits
- `RubberBandHighlighter.GetChildRect`: Mathcad keeps the TransformToVisual result on the evaluation stack across the next statements instead of in a local
- `RubberBandHighlighter.OnRender`: Mathcad lowers the two-case switch on CornerStyle as a switch opcode with three targets; Roslyn emits an if chain
- Lambda ordinals: Roslyn numbers `<>c` lambdas by the member's position in the type, so the four constructors had to precede the LinesElements property to reproduce `b__26_0`.
- `VisualOutfixNodeEditor.UpdateParens` (Controls.Internal.VisualOutfixNodeEditor.cs): Mathcad stores NodeChildren to a local in the middle of the RubberBandHighlighter constructor call, after pushing `this` and `Region.RootNode`; Roslyn evaluates a declared local before the statement
- Iterator ordinals: the `d__N` suffix of an iterator getter follows the property's position in the file (two getters later adds four to N), so `VisualLinearBinaryOperatorNode.CoreElements` sits after `Operator` and `VisualSubscriptOperatorNode.CoreElements` after `TextBaselineY`.
- `VisualLinearUnaryNode.GetNodeAtPoint` (Controls.Internal.VisualLinearUnaryNode.cs): Mathcad numbers the property-pattern locals (visualSymbolNode, symbolBounds) ahead of the left/right doubles; Roslyn numbers declared locals first
- `VisualMultiLineAligningBinaryOperatorNode.GetSymbolRectangle` (Controls.Internal.VisualMultiLineAligningBinaryOperatorNode.cs): Mathcad numbers the pattern local ahead of the Rect local while keeping the new-Rect arm first; any C# form that allocates the pattern variable first flips the ternary arms
- Iterator ordinals follow Mathcad's source order, not decompiler order: constructors and the static constructor precede the properties (VisualLinearUnaryNode, VisualSymbolicEvaluationNode), and `VisualMultiLineWrappingBinaryOperatorNode.CoreElementsTopLine` is the last member.
- `VisualMatrixNode.NodeChildren`, `SetupResizeIndicatorBehaviour`, `MeasureOverride`, `ArrangeOverride`, `PopulateMatrixHeadings`, `ConstructMatrixGrid` (Controls.Internal.VisualMatrixNode.cs): each differs in local slot order, closure ordinal, or branch layout (reasons on the members)
- `VisualBinaryOperatorNodeEditor` static constructor and `OnOperatorSelectedChanged`: the metadata temporary and the selected-branch polarity differ from Roslyn's emit; the file stays at its pre-group state
- `VisualDerivativeOperatorNodeBase.CoreElements` (Controls.Internal.VisualDerivativeOperatorNodeBase.cs): the iterator suffix (d__ number) follows Mathcad's member position among the class's lambdas and iterators; the position here yields a different number
- `VisualDerivativeOperatorNodeBase.MeasureStaticLayout`: the LayoutItem array and symbol offset are held in locals in a different order (first difference at #2)
- `VisualScoper.OnScoperModeChanged`: Mathcad lowers the two-case switch on EquationEditModeEnum with a switch opcode; Roslyn emits an if chain for two cases
