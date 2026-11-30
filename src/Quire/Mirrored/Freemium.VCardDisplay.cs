#nullable disable
#pragma warning disable

using System.ComponentModel;

using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using Quire.VCard;

namespace Quire.Freemium;

public partial class VCardDisplay
{
    public global::Quire.VCard.VCard VCardInstance { get; private set; }

    public BitmapImage CardImage
    {
        get
        {
            if (VCardInstance.Photo == null)
            {
                return null;
            }
            BitmapImage bitmapImage = new BitmapImage();
            MemoryStream streamSource = new MemoryStream(VCardInstance.Photo);
            bitmapImage.BeginInit();
            bitmapImage.StreamSource = streamSource;
            bitmapImage.EndInit();
            return bitmapImage;
        }
    }

    public VCardDisplay()
    {
        VCardInstance = VCardFactory.GetInstance();
        InitializeComponent();
    }

    private void NavigateToUri(object sender, RoutedEventArgs e)
    {
        try
        {
            Uri uri = Url.NavigateUri;
            if (uri.ToString().ToLowerInvariant().IndexOf("://") <= 0)
            {
                uri = new Uri("http://" + uri);
            }
            string scheme = uri.Scheme;
            if (scheme == "http" || scheme == "https")
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = uri.ToString(),
                    UseShellExecute = true
                });
            }
        }
        catch (Exception)
        {
        }
    }

    private void EmailTo(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "mailto:" + Email.NavigateUri,
                UseShellExecute = true
            });
        }
        catch (Exception)
        {
        }
    }

    internal VCardDisplay _this;

    internal Hyperlink Email;

    internal Hyperlink Url;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/freemium/vcarddisplay.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                _this = (VCardDisplay)target;
                break;
            case 2:
                Email = (Hyperlink)target;
                Email.Click += EmailTo;
                break;
            case 3:
                Url = (Hyperlink)target;
                Url.Click += NavigateToUri;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
