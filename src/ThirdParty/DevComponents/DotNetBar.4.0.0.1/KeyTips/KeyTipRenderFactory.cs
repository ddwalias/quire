namespace Quire.DevComponents.WpfRibbon.KeyTips;

internal static partial class KeyTipRenderFactory
{
    private static KeyTipRenderer m_RibbonKeyTipRenderer = new RibbonKeyTipRenderer();

    private static KeyTipRenderer m_RibbonTabKeyTipRenderer = new RibbonTabKeyTipRenderer();

    private static KeyTipRenderer m_RibbonBarKeyTipRenderer = new RibbonBarKeyTipRenderer();

    private static KeyTipRenderer m_ButtonPopupKeyTipRenderer = new ButtonPopupKeyRenderer();

    private static KeyTipRenderer m_AppMenuKeyTipRenderer = new AppMenuKeyTipRenderer();

    public static KeyTipRenderer GetRenderer(object o)
    {
        if (o is Ribbon)
        {
            return m_RibbonKeyTipRenderer;
        }
        if (o is ApplicationMenu)
        {
            return m_AppMenuKeyTipRenderer;
        }
        if (o is RibbonTab)
        {
            return m_RibbonTabKeyTipRenderer;
        }
        if (o is RibbonBar)
        {
            return m_RibbonBarKeyTipRenderer;
        }
        if (o is ButtonDropDown)
        {
            return m_ButtonPopupKeyTipRenderer;
        }
        return null;
    }
}
