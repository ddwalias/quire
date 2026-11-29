#nullable disable
using System.Windows;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal partial class ButtonDropDownAutoSizeBag
{
    [MirrorVerified("Release IL")]
    private eButtonPartVisibility m_PartVisibility;

    [MirrorVerified("Release IL")]
    private eButtonImagePosition m_ImagePosition;

    [MirrorVerified("Release IL")]
    private bool m_UseSmallImage;

    [MirrorVerified("Release IL")]
    private eExpandPosition m_ExpandPosition = eExpandPosition.Right;

    [MirrorVerified("Release IL")]
    public override void RecordSetting(UIElement item)
    {
        if (SettingsRecorded)
        {
            return;
        }

        ButtonDropDown buttonDropDown = item as ButtonDropDown;
        m_PartVisibility = buttonDropDown.PartVisibility;
        m_ImagePosition = buttonDropDown.ImagePosition;
        m_UseSmallImage = buttonDropDown.UseSmallImage;
        m_ExpandPosition = buttonDropDown.ExpandPosition;
        base.RecordSetting(item);
    }

    [MirrorVerified("Release IL")]
    public override void RestoreSettings()
    {
        if (!SettingsRecorded)
        {
            return;
        }

        ButtonDropDown buttonDropDown = Element as ButtonDropDown;
        buttonDropDown.PartVisibility = m_PartVisibility;
        buttonDropDown.ImagePosition = m_ImagePosition;
        buttonDropDown.UseSmallImage = m_UseSmallImage;
        buttonDropDown.ExpandPosition = m_ExpandPosition;
        base.RestoreSettings();
    }
}
