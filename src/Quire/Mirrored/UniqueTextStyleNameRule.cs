#nullable disable

using System.Globalization;
using System.Windows.Controls;
using Quire.Controls.Core;

namespace Quire;

public partial class UniqueTextStyleNameRule
{
    private UniqueTextStyleNameHelper _helper;

    public string StyleNames { get; set; }

    public UniqueTextStyleNameHelper DependencyPropertyHelper
    {
        get
        {
            return _helper;
        }
        set
        {
            _helper = value;
            value?.SetValidator(this);
        }
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: Mathcad calls String.IndexOfAny with call and branches brtrue; Roslyn emits callvirt/brfalse")]
    public override ValidationResult Validate(object value, CultureInfo cultureInfo) => throw global::Quire.Mirror.MirrorStub.NotImplemented();
}
