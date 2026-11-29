#nullable disable
using System.Windows.Media;
using Quire.Mirror;

namespace Quire.DevComponents.WpfDock;

internal partial class ColorFactory
{
    [MirrorVerified("Release IL")]
    public ColorFactory() { }

    public abstract Color GetColor(int color);

    public abstract Color GetColor(Color color);
}
