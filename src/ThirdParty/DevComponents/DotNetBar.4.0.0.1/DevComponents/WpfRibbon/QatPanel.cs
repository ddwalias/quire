#nullable disable
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class QatPanel
{
    [MirrorVerified("Release IL")]
    private UIElementCollection m_Children;

    [MirrorVerified("Release IL")]
    private ItemContainerGenerator m_ItemGenerator;

    [MirrorVerified("Release IL")]
    private List<UIElement> m_GeneratedChildren;

    [MirrorVerified("Release IL")]
    private bool m_ChildrenGenerated;

    [MirrorVerified("Release IL")]
    private Thickness m_OldMargin;

    [MirrorVerified("Release IL")]
    public QatPanel() { }

    [MirrorVerified("Release IL")]
    internal bool IsCompleteOverflow
    {
        get
        {
            if (m_Children != null && m_Children.Count == 0 && OverflowPanel != null && OverflowPanel.Children.Count > 0)
            {
                return true;
            }
            return false;
        }
    }

    [MirrorVerified("Release IL")]
    private Qat Qat => base.TemplatedParent as Qat;

    [MirrorVerified("Release IL")]
    internal List<UIElement> GeneratedChildren
    {
        get
        {
            if (m_GeneratedChildren == null)
            {
                m_GeneratedChildren = new List<UIElement>(10);
            }
            return m_GeneratedChildren;
        }
    }

    [MirrorVerified("Release IL")]
    private QatOverflowPanel OverflowPanel
    {
        get
        {
            Qat qat = Qat;
            if (qat != null)
            {
                return qat.OverflowPanel;
            }
            return null;
        }
    }

    [MirrorVerified("Release IL")]
    protected override int VisualChildrenCount
    {
        get
        {
            if (m_Children == null)
            {
                return base.VisualChildrenCount;
            }
            return m_Children.Count;
        }
    }

    [MirrorVerified("Release IL")]
    internal bool HasOnlyCustomizeItem
    {
        get
        {
            if (!m_ChildrenGenerated)
            {
                return false;
            }
            if (Children.Count == 1 && Children[0] is QatCustomizeButton)
            {
                return true;
            }
            return false;
        }
    }

    [MirrorVerified("Release IL")]
    [Browsable(false)]
    public new UIElementCollection Children
    {
        get
        {
            if (m_ChildrenGenerated)
            {
                return m_Children;
            }
            return base.Children;
        }
    }

    [MirrorVerified("Release IL")]
    protected override Size MeasureOverride(Size availableSize)
    {
        if (!LayoutHelpers.IsEmpty(m_OldMargin))
        {
            Margin = m_OldMargin;
            m_OldMargin = default;
        }
        GenerateChildren();
        Size availableSize2 = new Size(double.PositiveInfinity, availableSize.Height);
        bool isItemsHost = IsItemsHost;
        QatOverflowPanel overflowPanel = OverflowPanel;
        if (isItemsHost)
        {
            if (overflowPanel != null)
            {
                overflowPanel.Children.Clear();
            }
            m_Children.Clear();
            foreach (UIElement generatedChild in m_GeneratedChildren)
            {
                m_Children.Add(generatedChild);
                Qat.SetIsOverflowItem(generatedChild, false);
            }
        }
        int num = m_GeneratedChildren.Count - 1;
        bool flag = false;
        Size result = default;
        for (int i = 0; i <= num; i++)
        {
            UIElement uIElement = m_GeneratedChildren[i];
            uIElement.Measure(availableSize2);
            Size desiredSize = uIElement.DesiredSize;
            desiredSize.Width = Math.Round(desiredSize.Width);
            desiredSize.Height = Math.Round(desiredSize.Height);
            if (flag || (LayoutHelpers.GreaterThan(desiredSize.Width + result.Width, availableSize.Width) && overflowPanel != null))
            {
                Qat.SetIsOverflowItem(uIElement, true);
                flag = true;
            }
            else
            {
                result.Width += desiredSize.Width;
                result.Height = Math.Max(desiredSize.Height, result.Height);
            }
        }
        if (flag)
        {
            for (int index = num; index >= 0; index--)
            {
                UIElement element = m_GeneratedChildren[index];
                if (Qat.GetIsOverflowItem(element))
                {
                    m_Children.Remove(element);
                    overflowPanel.Children.Insert(0, element);
                }
            }
        }
        Qat qat = Qat;
        if (qat != null)
        {
            qat.HasOverflowItems = flag;
        }
        if (IsCompleteOverflow && !LayoutHelpers.IsEmpty(Margin))
        {
            m_OldMargin = Margin;
            Margin = default;
        }
        return result;
    }

    [MirrorVerified("Release IL")]
    protected override Size ArrangeOverride(Size finalSize)
    {
        int num = m_Children.Count - 1;
        double num2 = 0.0;
        for (int i = 0; i <= num; i++)
        {
            UIElement uIElement = m_Children[i];
            uIElement.Arrange(new Rect(num2, 0.0, uIElement.DesiredSize.Width, Math.Max(uIElement.DesiredSize.Height, finalSize.Height)));
            num2 += Math.Round(uIElement.DesiredSize.Width);
        }
        return finalSize;
    }

    [MirrorVerified("Release IL")]
    private void GenerateChildren()
    {
        if (m_ChildrenGenerated)
        {
            return;
        }
        Qat qat = Qat;
        if (IsItemsHost && qat != null)
        {
            if (m_ItemGenerator == null)
            {
                m_ItemGenerator = ((IItemContainerGenerator)qat.ItemContainerGenerator).GetItemContainerGeneratorForPanel(this);
                m_ItemGenerator.ItemsChanged += OnItemsChanged;
            }
            IItemContainerGenerator itemGenerator = m_ItemGenerator;
            itemGenerator.RemoveAll();
            if (m_Children == null)
            {
                m_Children = CreateUIElementCollection(null);
            }
            else
            {
                m_Children.Clear();
            }
            GeneratedChildren.Clear();
            QatOverflowPanel overflowPanel = OverflowPanel;
            if (overflowPanel != null)
            {
                overflowPanel.Children.Clear();
            }
            using (itemGenerator.StartAt(new GeneratorPosition(-1, 0), GeneratorDirection.Forward))
            {
                UIElement uIElement;
                while ((uIElement = itemGenerator.GenerateNext() as UIElement) != null)
                {
                    m_GeneratedChildren.Add(uIElement);
                    m_Children.Add(uIElement);
                    Qat.SetIsOverflowItem(uIElement, false);
                    itemGenerator.PrepareItemContainer(uIElement);
                }
            }
            m_ChildrenGenerated = true;
        }
        else
        {
            m_Children = InternalChildren;
        }
    }

    [MirrorVerified("Release IL")]
    private void OnItemsChanged(object sender, ItemsChangedEventArgs e)
    {
        NotifyCollectionChangedAction action = e.Action;
        if ((uint)action <= 1u || action == NotifyCollectionChangedAction.Reset)
        {
            m_ChildrenGenerated = false;
            GenerateChildren();
        }
        InvalidateMeasure();
    }

    [MirrorVerified("Release IL")]
    protected override Visual GetVisualChild(int index)
    {
        if (index < 0 || index >= VisualChildrenCount)
        {
            throw new ArgumentOutOfRangeException("index", index, "Argument for Visual child is out of range");
        }
        if (m_Children == null)
        {
            return base.GetVisualChild(index);
        }
        return m_Children[index];
    }
}
