using System;
using System.Collections.Generic;
using Quire.Controls.Core;
using Quire.EquationEditor;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.View;
using Quire.Mirror;
using Quire.Services;

namespace Quire.Native.PtcEquationEditor;

internal partial class j
{
    public j(IVisualMathRegionNode region, IEquationEditorSettings settings)
        : this(region.VisualFactory, settings)
    {
    }

    protected static IFrameworkElementFacade a()
    {
        if (f == null || !f.IsConnected)
        {
            return f = AppServiceRegistry.GetService<IFrameworkElementFacade>();
        }

        return f;
    }

    public IVisualMathNode Transform(
        MathNode subTreeRoot,
        ref IDictionary<MathNode, IVisualMathNode> modelToViewMap,
        IMathFormat mathFormatToApply,
        bool overideLabelColor,
        object labelIdFormatDictionary)
    {
        if (subTreeRoot == null)
        {
            return null;
        }

        if (subTreeRoot.Parent != null
            && subTreeRoot.Parent is RootMathNode
            && subTreeRoot.Parent.HasVisualRepresentation)
        {
            subTreeRoot = subTreeRoot.Parent;
        }

        if (modelToViewMap != null)
        {
            foreach (KeyValuePair<MathNode, IVisualMathNode> item in modelToViewMap)
            {
                if (item.Value is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }
        }

        modelToViewMap = new Dictionary<MathNode, IVisualMathNode>();
        return a(subTreeRoot, modelToViewMap, mathFormatToApply, overideLabelColor, labelIdFormatDictionary);
    }
}
