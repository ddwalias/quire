using System;
using System.Xml;
using Quire.Calculation.Core;
using Quire.Controls.Core.Serialization;
using Quire.EquationEditor.Tree;
using Quire.EquationEditor.Tree.Transform;
using Quire.Mirror;
using Quire.Native.PtcEquationEditor;
using Quire.Serialization;

namespace Quire.PersistentDataObjects;

public partial class MathTransformer
{
    // The singleton is a__ because the method a() takes the name a in the Mathcad metadata.
    [MirrorName("a")]
    private static readonly XmlNodeToMathNodeTransform a__;
    private static readonly MathNodeToXmlTransform b;
    private static readonly ax c;
    private static readonly XmcdToIResultNodeTransform d;
    private readonly XmlNode e;
    private readonly IResultManager f;
    private readonly XmlNamespaceManager g;
    private readonly IWorksheetMathPresentation h;
    private XmlNode i;
    private MathNode j;
    private string k;
    private IResultNode l;
    private int m = -1;
    private bool? n;
    private bool? o;

    static MathTransformer()
    {
        a__ = XmlNodeToMathNodeTransform.Default;
        b = MathNodeToXmlTransform.Default;
        c = ax.a__;
        d = new XmcdToIResultNodeTransform(new SimpleResultNodeFactory());
    }

    public XmlNode Math50Xml
    {
        get
        {
            if (i != null)
            {
                return i;
            }

            switch (e.NamespaceURI)
            {
                // Braces keep the switch temporary in local 0, as Mathcad has it.
                case "http://schemas.mathsoft.com/math30":
                {
                    MathNode node = MathNode;
                    if (node != null)
                    {
                        i = b.Transform(node);
                    }

                    break;
                }

                case "http://schemas.mathsoft.com/math50":
                    i = e;
                    break;
                default:
                    DebugTools.DevAssert(false, null);
                    break;
            }

            return i;
        }
    }

    [MirrorVerified("Release IL")]
    public MathNode MathNode
    {
        get
        {
            if (j != null)
            {
                return j;
            }

            try
            {
                MathNode node = a__.TransformToEditable(e, new WorksheetXmlTransformArgs(g, h));
                MathNode normalized = c.b(node);
                if (normalized == null)
                {
                    throw new NullReferenceException(string.Format("Failed to normalize or validate math tree {0}", node.SExpression));
                }

                j = normalized;
            }
            catch (NotImplementedException ex)
            {
                if (ex.Data.Contains("ElementName"))
                {
                    string elementName = (string)ex.Data["ElementName"];
                    switch (elementName)
                    {
                        case "command":
                        case "symEval":
                            throw new MC14ConversionLossException(MC14ConversionAnnotationType.Symbolic.ToString(), ex);
                        case "limit":
                            throw new MC14ConversionLossException(MC14ConversionAnnotationType.Limits.ToString(), ex);
                        case "dllFunc":
                            throw new MC14ConversionLossException(MC14ConversionAnnotationType.DllFunctions.ToString(), ex);
                        case "gradient":
                            throw new MC14ConversionLossException(MC14ConversionAnnotationType.GradientOperatorNotSupported.ToString(), ex);
                        default:
                            throw;
                    }
                }

                throw;
            }
            catch (Exception ex)
            {
                throw new MC14ConversionLossException(MC14ConversionAnnotationType.MathInterpretationError.ToString(), ex);
            }

            return j;
        }
    }

    public string SExpression
    {
        get
        {
            if (k != null)
            {
                return k;
            }

            MathNode node = MathNode;
            if (node != null)
            {
                k = node.SExpression;
            }

            return k;
        }
    }

    [MirrorVerified("Release IL")]
    public IResultNode ResultNode
    {
        get
        {
            if (l != null || o.HasValue)
            {
                return l;
            }

            string xpath = SpiritResolver.SimpleXpathCreator(".//", "ml", "result");
            XmlNode resultXml = e.SelectSingleNode(xpath, g);
            o = resultXml != null && resultXml.FirstChild != null;
            if (o.Value && XmlNodeToMathNodeTransform.IsMC14Document(resultXml) && a())
            {
                string localName = resultXml.FirstChild.LocalName;
                if (!(localName == "real" || localName == "complex"))
                {
                    o = false;
                }
            }

            if (o.Value)
            {
                try
                {
                    l = d.Transform(resultXml);
                }
                catch
                {
                    DebugTools.LogMessage("Cannot convert results");
                }
            }

            return l;
        }
    }

    public int ResultRefId
    {
        get
        {
            IResultNode result = ResultNode;
            if (result == null || IResultManagerHelper.IsResultRefIdSpecified(m))
            {
                return m;
            }

            if (f != null)
            {
                m = f.CreateOldResultRefId(result, null);
            }
            else
            {
                DebugTools.DevAssert(false, null);
            }

            return m;
        }
    }

    public bool ResultRefIdSpecified => IResultManagerHelper.IsResultRefIdSpecified(ResultRefId);

    [MirrorVerified("Release IL")]
    private bool a()
    {
        if (n.HasValue)
        {
            return n.Value;
        }

        string xpath = SpiritResolver.SimpleXpathCreator(".//", "ml", "unitOverride");
        XmlNode unitOverride = e.SelectSingleNode(xpath, g);
        n = unitOverride != null;
        return n.Value;
    }

    public MathTransformer(XmlNode xmlNode, XmlNamespaceManager nameSpaceManager, IResultManager resultManager, IWorksheetMathPresentation worksheetMathPresentation)
    {
        e = xmlNode;
        f = resultManager;
        g = nameSpaceManager;
        h = worksheetMathPresentation;
    }
}
