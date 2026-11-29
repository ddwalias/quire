#nullable disable
using System;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class ButtonDropDownCommandExtender
{
    [MirrorVerified("Release IL")]
    public ButtonDropDownCommandExtender(string header) : this(header, null, null) { }

    [MirrorVerified("Release IL")]
    public ButtonDropDownCommandExtender(string header, string image) : this(header, image, null) { }

    [MirrorVerified("Release IL")]
    private string m_Header = string.Empty;

    [MirrorVerified("Release IL")]
    private ImageSource m_ImageSource;

    [MirrorVerified("Release IL")]
    private ImageSource m_ImageSmallSource;

    [MirrorVerified("Release IL")]
    private bool m_IsChecked;

    [MirrorVerified("Release IL")]
    private bool m_SyncIsChecked = true;

    [MirrorVerified("Release IL")]
    public bool SyncIsChecked { get => m_SyncIsChecked; set => m_SyncIsChecked = value; }

    [MirrorVerified("Release IL")]
    private bool m_SyncHeader = true;

    [MirrorVerified("Release IL")]
    public bool SyncHeader { get => m_SyncHeader; set => m_SyncHeader = value; }

    [MirrorVerified("Release IL")]
    private bool m_SyncImageSource = true;

    [MirrorVerified("Release IL")]
    public bool SyncImageSource { get => m_SyncImageSource; set => m_SyncImageSource = value; }

    [MirrorVerified("Release IL")]
    private bool m_SyncImageSmallSource = true;

    [MirrorVerified("Release IL")]
    public bool SyncImageSmallSource { get => m_SyncImageSmallSource; set => m_SyncImageSmallSource = value; }

    [MirrorVerified("Release IL")]
    public string Header
    {
        get
        {
            return m_Header;
        }
        set
        {
            if (m_Header != value)
            {
                m_Header = value;
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    [MirrorVerified("Release IL")]
    public ImageSource ImageSource
    {
        get
        {
            return m_ImageSource;
        }
        set
        {
            if (m_ImageSource != value)
            {
                m_ImageSource = value;
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    [MirrorVerified("Release IL")]
    public ImageSource ImageSmallSource
    {
        get
        {
            return m_ImageSmallSource;
        }
        set
        {
            if (m_ImageSmallSource != value)
            {
                m_ImageSmallSource = value;
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    [MirrorVerified("Release IL")]
    public bool IsChecked
    {
        get
        {
            return m_IsChecked;
        }
        set
        {
            if (m_IsChecked != value)
            {
                m_IsChecked = value;
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    [MirrorVerified("Release IL")]
    public ButtonDropDownCommandExtender()
    {
    }

    [MirrorVerified("Release IL")]
    public ButtonDropDownCommandExtender(string header, string image, string imageSmall)
    {
        m_Header = header;
        if (image != null && image.Length > 0)
        {
            m_ImageSource = new BitmapImage(new Uri(image, UriKind.RelativeOrAbsolute));
        }

        if (imageSmall != null && imageSmall.Length > 0)
        {
            m_ImageSmallSource = new BitmapImage(new Uri(imageSmall, UriKind.RelativeOrAbsolute));
        }
    }
}
