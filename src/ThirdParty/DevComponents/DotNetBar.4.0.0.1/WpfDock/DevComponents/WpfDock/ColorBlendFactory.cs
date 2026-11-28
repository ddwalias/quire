#nullable disable
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

internal partial class ColorBlendFactory
{
    [MirrorVerified("Release IL")]
    private Color m_BlendColor;

    [MirrorVerified("Release IL")]
    public ColorBlendFactory(Color blendColor)
    {
        m_BlendColor = blendColor;
    }

    [MirrorVerified("Release IL")]
    public override Color GetColor(int rgb)
    {
        if (rgb == -1)
        {
            return default;
        }

        return Color.FromArgb(byte.MaxValue, SoftLight((rgb & 0xFF0000) >> 16, m_BlendColor.R), SoftLight((rgb & 0xFF00) >> 8, m_BlendColor.G), SoftLight(rgb & 0xFF, m_BlendColor.B));
    }

    [MirrorVerified("Release IL")]
    public override Color GetColor(Color c)
    {
        if (c.A == 0)
        {
            return c;
        }

        return Color.FromArgb(c.A, SoftLight(c.R, m_BlendColor.R), SoftLight(c.G, m_BlendColor.G), SoftLight(c.B, m_BlendColor.B));
    }

    [MirrorVerified("Release IL")]
    internal static byte SoftLight(int a, int b)
    {
        int num = 0;
        num = a * b / 255;
        return (byte)(num + a * (255 - (255 - a) * (255 - b) / 255 - num) / 255);
    }

    [MirrorVerified("Release IL")]
    internal static Color SoftLight(Color c, Color light)
    {
        return Color.FromArgb(c.A, SoftLight(c.R, light.R), SoftLight(c.G, light.G), SoftLight(c.B, light.B));
    }
}
