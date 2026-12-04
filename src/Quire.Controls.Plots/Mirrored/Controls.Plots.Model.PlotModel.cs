#nullable disable
#pragma warning disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Xml;
using System.Globalization;
using Quire.Xml;
using Quire.Calculation.Core.Trace2DResults;
using Quire.Controls.Plots.Presenter;

namespace Quire.Controls.Plots.Model;

internal partial class PlotModel
{
    private const string TitleXmlNodeName = "ws:title";

    private static readonly global::System.Windows.Size _defaultViewPortDpi;

    public PlotModel()
        : this(PlotType.XY, _defaultViewPortDpi, new PlotTitleModel(), new PlotTitleModel(), new PlotTitleModel())
    {
    }

    public PlotModel(global::Quire.Controls.Plots.Presenter.PlotType type, global::System.Windows.Size viewPortDpi, global::Quire.Controls.Plots.IPlotTitleModel titleModel, global::Quire.Controls.Plots.IPlotTitleModel xAxisTitleModel, global::Quire.Controls.Plots.IPlotTitleModel yAxisTitleModel)
    {
        _viewPortDpi = viewPortDpi;
        Type = type;
        switch (Type)
        {
            case PlotType.XY:
                _rangeAxis = new AxisModel(AxesType.X, Type, xAxisTitleModel);
                _primaryResultAxis = new AxisModel(AxesType.Y, Type, yAxisTitleModel);
                _plotTitleModel = titleModel;
                _plotLegendModel = new PlotLegendModel(Type);
                HasOriginPositioning = true;
                break;
            case PlotType.Polar:
                _rangeAxis = new AxisModel(AxesType.Angular, Type);
                _primaryResultAxis = new AxisModel(AxesType.Radial, Type);
                _plotLegendModel = new PlotLegendModel(Type);
                _plotTitleModel = titleModel;
                HasOriginPositioning = false;
                break;
        }
    }

    private readonly global::System.Collections.Generic.List<global::Quire.Controls.Plots.Presenter.ITraceModel> _traces = new global::System.Collections.Generic.List<global::Quire.Controls.Plots.Presenter.ITraceModel>();

    private readonly global::Quire.Controls.Plots.Presenter.IAxisModel _rangeAxis;

    private readonly global::Quire.Controls.Plots.Presenter.IAxisModel _primaryResultAxis;

    private readonly global::Quire.Controls.Plots.IPlotTitleModel _plotTitleModel;

    private readonly global::Quire.Controls.Plots.Presenter.IPlotLegendModel _plotLegendModel;

    private readonly global::System.Windows.Size _viewPortDpi;

    private bool _showAxisExpressions = true;

    public bool ShowAxisExpressions
    {
        get
        {
            return _showAxisExpressions;
        }

        set
        {
            _showAxisExpressions = value;
            Notify(PropertyNames.ShowAxisExpressions);
        }
    }

    private void Notify(string propName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propName));
        }
    }

    public event global::System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

    public global::Quire.Controls.Plots.Presenter.PlotType Type { get; private set; }

    public global::Quire.Controls.Plots.Presenter.IPlotEquation ActiveEquation { get; set; }

    public IEnumerable<ITraceModel> Traces => _traces;

    public string RegionSExpression
    {
        get => throw new NotImplementedException();
    }

    public XmlNode PlotXmlNode
    {
        get
        {
            string namespaceURI = XmlWorksheetData.McdxNameSpaceManager.LookupNamespace(string.Empty);
            XmlDocument xmlDocument = new XmlDocument();
            XmlNode plotNode = xmlDocument.ImportNode(GraphRegionXmlNode, deep: true);
            XmlNode titleNode = xmlDocument.ImportNode(_plotTitleModel.RegionXmlNode, deep: true);
            plotNode.AppendChild(titleNode);
            XmlElement axes = xmlDocument.CreateElement("axes", namespaceURI);
            plotNode.AppendChild(axes);
            axes.AppendChild(GetAxisXmlNode(xmlDocument, _rangeAxis));
            axes.AppendChild(GetAxisXmlNode(xmlDocument, _primaryResultAxis));
            return plotNode;
        }
        set
        {
            if (value == null)
            {
                throw new ArgumentException("plot should have plot type sub element");
            }

            FireDeserializationStarted();
            createPlot(value);
            FireDeserializationFinished();
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Roslyn 10 StackOptimizer keeps the null-checked local on the stack (dup) where Mathcad stores and reloads it (stloc/ldloc)")]
    private void createPlot(XmlNode typeNode) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void DeserializeLegendItems(XmlNode typeNode, XmlNamespaceManager nmspmgr)
    {
        if (_plotLegendModel == null)
        {
            return;
        }
        XmlNode legendNode = typeNode.SelectSingleNode(XmlQualifiedName.ToString("legend", "ws"), nmspmgr);
        XmlNodeList legendItemNodes = legendNode?.SelectSingleNode(XmlQualifiedName.ToString("legend-label-items", "ws"), nmspmgr)?.SelectNodes(XmlQualifiedName.ToString("legend-label-item", "ws"), nmspmgr);
        if (legendItemNodes == null)
        {
            return;
        }
        _plotLegendModel.RegionXml = legendNode;
        List<PlotLegendItem> legendItems = _plotLegendModel.PlotLegendItems.OfType<PlotLegendItem>().ToList();
        if (legendItems.Count == 0)
        {
            return;
        }
        int serializedCount = legendItemNodes.Count;
        int modelCount = legendItems.Count;
        DebugTools.DevAssert(modelCount == serializedCount, "PlotLegend deserialization: item count mismatch (model vs serialized). Mapping will proceed with minimum count.");
        int count = Math.Min(modelCount, serializedCount);
        for (int i = 0; i < count; i++)
        {
            legendItems[i].SetRegionXmlNode(_plotLegendModel.DeS11NProvider, legendItemNodes[i]);
        }
    }

    private static XmlNode GetAxisXmlNode(XmlDocument xmlDoc, IAxisModel axis)
    {
        XmlNamespaceManager mcdxNameSpaceManager = XmlWorksheetData.McdxNameSpaceManager;
        string namespaceURI = mcdxNameSpaceManager.LookupNamespace(string.Empty);
        XmlElement axisElement = (XmlElement)xmlDoc.ImportNode(axis.RegionXmlNode, deep: true);
        XmlElement plotEquations = xmlDoc.CreateElement("plotEquations", namespaceURI);
        string xpath = string.Format("ws:{0}", axis.DomainXmlNodeName);
        axisElement.InsertBefore(plotEquations, axisElement.SelectSingleNode(xpath, mcdxNameSpaceManager));
        foreach (IEquationItem equation in axis.Equations)
        {
            plotEquations.AppendChild(xmlDoc.ImportNode(equation.Equation.GetRegionXmlNode(), deep: true));
        }
        return axisElement;
    }

    private IEnumerable<ITraceModel> SortedTraces
    {
        get
        {
            AxesType longestAxisType;
            IAxisModel longestAxis;
            if (rangeAxis.Equations.Count() > PrimaryResultAxis.Equations.Count())
            {
                longestAxisType = rangeAxis.Type;
                longestAxis = rangeAxis;
            }
            else
            {
                longestAxisType = PrimaryResultAxis.Type;
                longestAxis = PrimaryResultAxis;
            }

            // The captured name is part of the Release IL (display class field), so it keeps Mathcad's spelling.
            List<IPlotEquation> logestList = longestAxis.Equations.Select(equation => equation.Equation).ToList();
            return Traces.OrderBy(trace => logestList.IndexOf(trace.GetEquation(AxesTypeToIndex.Index(longestAxisType))));
        }
    }

    public XmlNode GraphRegionXmlNode
    {
        get
        {
            string namespaceURI = XmlWorksheetData.McdxNameSpaceManager.LookupNamespace(string.Empty);
            XmlDocument xmlDocument = new XmlDocument();
            string qualifiedName = Type == PlotType.XY ? "xyPlot" : "polarPlot";
            XmlElement plotElement = xmlDocument.CreateElement(qualifiedName, namespaceURI);
            if (_plotLegendModel != null)
            {
                XmlNode legendNode = xmlDocument.ImportNode(_plotLegendModel.RegionXml, deep: true);
                plotElement.AppendChild(legendNode);
                XmlElement legendItems = xmlDocument.CreateElement("legend-label-items", namespaceURI);
                legendNode.AppendChild(legendItems);
                foreach (IPlotLegendItem legendItem in _plotLegendModel.PlotLegendItems)
                {
                    if (legendItem is PlotLegendItem plotLegendItem)
                    {
                        legendItems.AppendChild(xmlDocument.ImportNode(plotLegendItem.GetRegionXmlNode(_plotLegendModel.S11NProvider), deep: true));
                    }
                }
            }
            XmlElement traces = xmlDocument.CreateElement("traces", namespaceURI);
            plotElement.AppendChild(traces);
            foreach (ITraceModel sortedTrace in SortedTraces)
            {
                XmlNode traceNode = xmlDocument.ImportNode(sortedTrace.RegionXmlNode, deep: true);
                traces.AppendChild(traceNode);
            }
            XmlElement graphSizeElement = xmlDocument.CreateElement("graph-size", namespaceURI);
            graphSizeElement.SetAttribute("width", GraphSize.Width.ToString(CultureInfo.InvariantCulture));
            graphSizeElement.SetAttribute("height", GraphSize.Height.ToString(CultureInfo.InvariantCulture));
            plotElement.AppendChild(graphSizeElement);
            return plotElement;
        }
        [global::Quire.Mirror.MirrorStub]
        [global::Quire.Mirror.MirrorBlocked("Release IL keeps value and the traces and graph-size nodes in named locals and the loop index in local 5; Roslyn folds the copy of value and the named node locals (dup), so no idiomatic body reproduces the locals layout.")]
        set => throw global::Quire.Mirror.MirrorStub.NotImplemented();
    }

    private global::System.Windows.Size _graphSize = global::System.Windows.Size.Empty;

    public Size GraphSize
    {
        get => _graphSize;
        set => _graphSize = value;
    }

    public IAxisModel rangeAxis => _rangeAxis;

    public IAxisModel PrimaryResultAxis => _primaryResultAxis;

    public IPlotTitleModel PlotTitleModel => _plotTitleModel;

    public IPlotLegendModel PlotLegendModel => _plotLegendModel;

    public bool HasOriginPositioning { get; set; }

    public global::Quire.Controls.Core.BackgroundTypeE BackgroundType { get; set; }

    public event global::System.Action DeserializationFinished;

    public event global::System.Action DeserializationStarted;

    public void DeserializeEpilog(bool isConvertedFromMathcad14)
    {
        if (isConvertedFromMathcad14)
        {
            foreach (ITraceModel trace in Traces)
            {
                trace.ResetIsTypeDefault(trace.Type == TraceType.Lines || trace.Type == TraceType.Waterfall);
            }
        }
    }

    public void FireDeserializationFinished()
    {
        if (DeserializationFinished != null)
        {
            DeserializationFinished();
        }
    }

    public void FireDeserializationStarted()
    {
        if (DeserializationStarted != null)
        {
            DeserializationStarted();
        }
    }

    public global::System.Collections.Generic.IEnumerable<global::Quire.Calculation.Core.ICalculatable> AxesLimitsExpressions => _rangeAxis.AxisCalculatables.Union(_primaryResultAxis.AxisCalculatables);

    public ITraceModel AddTrace(IAxisModel axis1, IEquationItem equation1, IAxisModel axis2, IEquationItem equation2)
    {
        ITraceModel newTrace = new TraceModel(Type, equation1, equation2, axis1, axis2, _viewPortDpi);
        AddTrace(newTrace);
        return newTrace;
    }

    public void AddTrace(ITraceModel newTrace)
    {
        _traces.Add(newTrace);
    }

    public void RemoveTrace(ITraceModel trace)
    {
        _traces.Remove(trace);
    }

    public TraceType GetDefaultTraceType()
    {
        if (_traces.All(trace => trace.Type != TraceType.Effects))
        {
            return TraceType.Lines;
        }

        return TraceType.Effects;
    }

    static PlotModel()
    {
        _defaultViewPortDpi = new global::System.Windows.Size(96.0, 96.0);
    }


    public ITraceModel FirstTraceInAppearanceOrder()
    {
        ITraceModel result = null;
        IEquationItem equation = rangeAxis.Equations.FirstOrDefault();
        if (equation != null)
        {
            result = equation.Traces.FirstOrDefault();
        }
        return result;
    }
}
