#nullable disable
#pragma warning disable

using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Quire.Controls.Core;

namespace Quire;

internal partial class MathSymbolMenuItemConverter
{
    public static readonly double OperatorImageWidth = 80.0;

    public static readonly double OperatorImageHeight = 24.0;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not string text)
        {
            return value;
        }
        if (text.StartsWith("IMAGE#"))
        {
            Image image = new Image
            {
                Width = OperatorImageWidth
            };
            BitmapImage bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.UriSource = new Uri(string.Format("pack://application:,,,/Quire;component/images/operators/{0}", text.Split('#')[1]));
            bitmapImage.EndInit();
            image.Source = bitmapImage;
            image.Height = OperatorImageHeight;
            image.Stretch = Stretch.Uniform;
            return image;
        }
        return new TextBlock
        {
            Text = text,
            LayoutTransform = new ScaleTransform(1.3, 1.3),
            FontFamily = new FontFamily(new Uri("pack://application:,,,"), FontConstants.EmbedFontFullPath + "Mathcad UniMath Prime")
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
