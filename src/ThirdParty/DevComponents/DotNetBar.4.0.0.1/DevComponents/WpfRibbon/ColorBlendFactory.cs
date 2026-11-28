#nullable disable
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfRibbon;

internal partial class ColorBlendFactory
{
    [MirrorVerified("Release IL")]
    private Color m_BlendColor;

    [MirrorVerified("Release IL")]
    public ColorBlendFactory(Color blendColor)
    {
        m_BlendColor = blendColor;
    }

    public override Color GetColor(int rgb)
    {
        if (rgb == -1)
        {
            return default;
        }
        return Color.FromArgb(byte.MaxValue, SoftLight((rgb & 0xFF0000) >> 16, m_BlendColor.R), SoftLight((rgb & 0xFF00) >> 8, m_BlendColor.G), SoftLight(rgb & 0xFF, m_BlendColor.B));
    }

    public override Color GetColor(Color c)
    {
        if (c.A == 0)
        {
            return c;
        }
        return Color.FromArgb(c.A, SoftLight(c.R, m_BlendColor.R), SoftLight(c.G, m_BlendColor.G), SoftLight(c.B, m_BlendColor.B));
    }

    internal static byte SoftLight(int a, int b)
    {
        int product = 0;
        product = a * b / 255;
        return (byte)(product + a * (255 - (255 - a) * (255 - b) / 255 - product) / 255);
    }

    internal static Color SoftLight(Color c, Color light)
    {
        return Color.FromArgb(c.A, SoftLight(c.R, light.R), SoftLight(c.G, light.G), SoftLight(c.B, light.B));
    }
}
