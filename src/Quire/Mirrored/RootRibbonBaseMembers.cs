using System.Windows.Input;

namespace Quire;

public partial class MCADRibbonBar
{
    public MCADRibbonBar() => InitializeComponent();
}

public partial class RegionBorderRibbonBar
{
    public RegionBorderRibbonBar() => InitializeComponent();
}

public partial class SpellingRibbonBar
{
    public SpellingRibbonBar() => InitializeComponent();
}

public partial class StylesAndLabelsFormatRibbonBar
{
    public StylesAndLabelsFormatRibbonBar() => InitializeComponent();
}

public partial class TextAndRegionFormatRibbonBar
{
    public TextAndRegionFormatRibbonBar() => InitializeComponent();
}

public partial class TextStylesRibbonBar
{
    public TextStylesRibbonBar()
    {
        InitializeComponent();
        CommandBindings.Add(new CommandBinding(EditTextStyleCommand, HandleEditTextStyle));
        CommandBindings.Add(new CommandBinding(CreateTextStyleCommand, HandleCreateTextStyle));
        CommandBindings.Add(new CommandBinding(DeleteTextStyleCommand, HandleDeleteTextStyle));
    }
}
