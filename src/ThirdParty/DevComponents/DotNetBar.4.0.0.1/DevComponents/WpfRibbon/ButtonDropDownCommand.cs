#nullable disable
using System.Windows.Input;
using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

public partial class ButtonDropDownCommand
{
    [MirrorVerified("Release IL")]
    public ButtonDropDownCommand(string header, string name, Type ownerType) : this(header, name, string.Empty, string.Empty, ownerType, null) { }

    [MirrorVerified("Release IL")]
    public ButtonDropDownCommand(string header, string name, Type ownerType, InputGestureCollection inputGestures) : this(header, name, string.Empty, string.Empty, ownerType, inputGestures) { }

    [MirrorVerified("Release IL")]
    public ButtonDropDownCommand(string header, string name, string image, Type ownerType) : this(header, name, image, string.Empty, ownerType, null) { }

    [MirrorVerified("Release IL")]
    public ButtonDropDownCommand(string header, string name, string image, Type ownerType, InputGestureCollection inputGestures) : this(header, name, image, string.Empty, ownerType, inputGestures) { }

    [MirrorVerified("Release IL")]
    public ButtonDropDownCommand(string header, string name, string image, string imageSmall, Type ownerType) : this(header, name, image, imageSmall, ownerType, null) { }

    [MirrorVerified("Release IL")]
    private string m_Header = string.Empty;

    [MirrorVerified("Release IL")]
    private ImageSource m_ImageSource;

    [MirrorVerified("Release IL")]
    private ImageSource m_ImageSmallSource;

    [MirrorVerified("Release IL")]
    private string m_ImageSourceString = "";

    [MirrorVerified("Release IL")]
    private string m_ImageSmallSourceString = "";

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
    private ImageSource LoadImage(string source)
    {
        ImageSource result = null;
        try
        {
            result = new BitmapImage(new Uri(source, UriKind.RelativeOrAbsolute));
        }
        catch
        {
        }
        return result;
    }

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
            if (m_ImageSource == null && m_ImageSourceString.Length > 0)
            {
                m_ImageSource = LoadImage(m_ImageSourceString);
            }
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
            if (m_ImageSmallSource == null && m_ImageSmallSourceString.Length > 0)
            {
                m_ImageSmallSource = LoadImage(m_ImageSmallSourceString);
            }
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
    public ButtonDropDownCommand()
    {
    }

    [MirrorVerified("Release IL")]
    public ButtonDropDownCommand(string header, string name, string image, string imageSmall, Type ownerType, InputGestureCollection inputGestures) : base(name, ownerType, inputGestures)
    {
        if (header != null)
        {
            m_Header = header;
        }

        if (image != null && image.Length > 0)
        {
            m_ImageSourceString = image;
        }

        if (imageSmall != null && imageSmall.Length > 0)
        {
            m_ImageSmallSourceString = imageSmall;
        }
    }

    [MirrorVerified("Release IL")]
    public ButtonDropDownCommand(string header, string name, ImageSource image, ImageSource imageSmall, Type ownerType, InputGestureCollection inputGestures) : base(name, ownerType, inputGestures)
    {
        if (header != null)
        {
            m_Header = header;
        }

        m_ImageSource = image;
        m_ImageSmallSource = imageSmall;
    }
}
