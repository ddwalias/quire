using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Quire.Controls.Core;
using Quire.PersistentData;
using Quire.Serialization;
using Quire.Wpf;

namespace Quire.Controls.Worksheet;

public partial class PageNumberControl
{
    private static readonly Type _typeOfThis;

    static PageNumberControl()
    {
        _typeOfThis = typeof(PageNumberControl);
        FrameworkElement.TagProperty.OverrideMetadata(_typeOfThis, new FrameworkPropertyMetadata(null, HandleTagChanged));
    }

    private static void HandleTagChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
    {
        if (args.NewValue == null || DebugTools.DevAssert(args.NewValue is string, null).Failed)
        {
            return;
        }
        string text = (string)args.NewValue;
        PageNumberControl pageNumberControl = (PageNumberControl)obj;
        if (text != pageNumberControl.Text)
        {
            pageNumberControl.InvalidateMeasure();
        }
    }

    protected override Size MeasureOverride(Size constraint)
    {
        if (Tag is string text)
        {
            Text = text;
        }
        return base.MeasureOverride(constraint);
    }

    public bool ClearTextForXamlSerialization
    {
        get
        {
            return true;
        }
        set
        {
            if (DebugTools.DevAssert(value, null).Passed)
            {
                ClearValue(TextBox.TextProperty);
            }
        }
    }

    public override string TemplateFormat
    {
        get
        {
            return base.TemplateFormat;
        }
        set
        {
            if (!IsValidTemplateKey(value))
            {
                value = GetTemplateKeyFromGivenFormat(value);
            }
            TemplateKey = value;
            base.TemplateFormat = GetPageNumberFormat(value);
        }
    }

    public override object GetRegionPersistentData(IS11NProvider s11NProvider)
    {
        HeaderAndFooterResources hfResources = ResourceProvider<HeaderAndFooterResources>.Instance;
        string template = hfResources.Keys.OfType<string>().FirstOrDefault((string key) => (string)hfResources[key] == TemplateKey);
        DebugTools.DevAssert(Enum.TryParse<pageNumberTemplate>(fieldTypePageNumber.EnumSerializationValues.Keys.FirstOrDefault((string key) => fieldTypePageNumber.EnumSerializationValues[key] == template), ignoreCase: true, out var result), "failed to parse page number template");
        return new fieldType
        {
            Item = new fieldTypePageNumber
            {
                template = result,
                templateSpecified = true
            },
            ItemElementName = ItemChoiceType1.pageNumber,
            text = GetRegionTextPersistentData(s11NProvider)
        };
    }

    public override IList<IRegionPersistentData> SetRegionPersistentData(IDeS11NProvider d11NProvider, object data)
    {
        if (data is fieldType fieldType2)
        {
            HeaderAndFooterResources instance = ResourceProvider<HeaderAndFooterResources>.Instance;
            string key = fieldTypePageNumber.EnumSerializationValues[((fieldTypePageNumber)fieldType2.Item).template.ToString()];
            TemplateFormat = (string)instance[key];
            base.SetRegionPersistentData(d11NProvider, data);
            return null;
        }
        throw new ArgumentException("should be of fieldType");
    }

    public string TemplateKey { get; private set; }

    private static string GetPageNumberFormat(string template)
    {
        StringBuilder stringBuilder = new StringBuilder();
        int placeholderIndex = 0;
        foreach (char character in template)
        {
            if (character == '#')
            {
                stringBuilder.AppendFormat("{{{0}}}", placeholderIndex++);
            }
            else
            {
                stringBuilder.Append(character);
            }
        }
        return stringBuilder.ToString();
    }

    private bool IsValidTemplateKey(string template)
    {
        HeaderAndFooterResources hfResources = ResourceProvider<HeaderAndFooterResources>.Instance;
        return hfResources.Keys.OfType<string>().FirstOrDefault((string key) => (string)hfResources[key] == template) != null;
    }

    private string GetTemplateKeyFromGivenFormat(string format)
    {
        StringBuilder stringBuilder = new StringBuilder();
        return stringBuilder.AppendFormat(format, "#", "#").ToString();
    }
}
