#nullable disable
using System.Collections.Generic;
using System.Linq;
using Quire.Controls.Core;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree;

public partial class MathNodeDescriptorTable
{
    public IList<FunctionOperatorDescriptor> FunctionOperatorsList;

    public IDictionary<string, IdLabels> IDLabelMapDictionary;

    public IEnumerable<IMathNodeDescriptor> ValueDescriptors
    {
        get
        {
            foreach (MathNodeDescriptor value in Values)
            {
                if (value.CarriesValue && !value.ExplicitValue)
                {
                    yield return value;
                }
            }
        }
    }

    public IEnumerable<IMathNodeDescriptor> FormattedStringValueDescriptors
    {
        get
        {
            foreach (MathNodeDescriptor valueDescriptor in ValueDescriptors)
            {
                if (valueDescriptor.InfoType == typeof(IdentifierNodeInfo))
                {
                    yield return valueDescriptor;
                }
            }
        }
    }

    public void Add(MathNodeDescriptor descriptor)
    {
        Add(descriptor.DescriptorName, descriptor);
    }

    public MathNodeDescriptor FindMatchingValueDescriptor(string value)
    {
        foreach (MathNodeDescriptor valueDescriptor in ValueDescriptors)
        {
            if (IsMatchingDescriptor(valueDescriptor, value))
            {
                return valueDescriptor;
            }
        }
        return null;
    }

    public MathNodeDescriptor FindMatchingValueDescriptor(FormattedString value)
    {
        string text = value.ToString();
        foreach (MathNodeDescriptor valueDescriptor in FormattedStringValueDescriptors)
        {
            if (IsMatchingDescriptor(valueDescriptor, text))
            {
                return valueDescriptor;
            }
        }
        return null;
    }

    public bool IsMatchingDescriptor(IMathNodeDescriptor descriptor, string value)
    {
        if (descriptor.CarriesValue && descriptor.MatchRegex != null)
        {
            return descriptor.MatchRegex.IsMatch(value);
        }
        return false;
    }

    public FunctionOperatorDescriptor GetFunctionOperatorDescriptor(string name, int argumentCount)
    {
        a closure = new a();
        closure.a_ = name;
        closure.b = argumentCount;
        return FunctionOperatorsList.FirstOrDefault(closure.a__);
    }

    [MirrorVerified("Release IL")]
    public MathNodeDescriptorTable() { }

    partial class a
    {
        [MirrorVerified("Release IL")]
        public a() { }

        [MirrorName("a")]
        internal bool a__(FunctionOperatorDescriptor descriptor) =>
            descriptor.Name == a_ && (descriptor.ArgumentCount == b || descriptor.ArgumentCount == -1);
    }
}
