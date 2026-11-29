#nullable disable
#pragma warning disable

using System;
using System.Windows;
using System.Windows.Markup;
using Quire.DevComponents.WpfRibbon;

namespace Quire;

public partial class SpellingRibbonBar
{
    internal ButtonEx Part_SpellingRibbonBar_SpellCheck;

    internal ButtonEx Part_SpellingRibbonBar_AddToDictionary;

    internal ProofingLanguageDropDownSelector Part_SpellingRibbonBar_ProofingLanguage;

    private bool _contentLoaded;

    [global::System.Diagnostics.DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (_contentLoaded)
        {
            return;
        }

        _contentLoaded = true;
        Uri resourceLocator = new Uri("/Quire;component/spellingribbonbar.xaml", UriKind.Relative);
        Application.LoadComponent(this, resourceLocator);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [global::System.Diagnostics.DebuggerNonUserCode]
    void global::System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                Part_SpellingRibbonBar_SpellCheck = (ButtonEx)target;
                break;
            case 2:
                Part_SpellingRibbonBar_AddToDictionary = (ButtonEx)target;
                break;
            case 3:
                Part_SpellingRibbonBar_ProofingLanguage = (ProofingLanguageDropDownSelector)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }
}
