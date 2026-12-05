namespace Quire.EquationEditor.Tree;

public partial class StringToComboBoxMathTransformerForConvertor
{
    // Mathcad's static initializer has .initlocals False.
    [global::System.Runtime.CompilerServices.SkipLocalsInit]
    static StringToComboBoxMathTransformerForConvertor()
    {
        l = "(?:[Ee]" + b + "?\\d+)?";
        m = "\\d+(?:\\.\\d*)?" + l + "|\\.\\d+" + l;
        n = "ImaginarySuffix";
    }

    [global::System.Runtime.CompilerServices.SkipLocalsInit]
    public static string ExponentNotationToPrime(string value)
    {
        if (global::Quire.DebugTools.AssertNotNull(value, null).Failed ||
            global::Quire.DebugTools.DevAssert(new global::System.Text.RegularExpressions.Regex("^(" + m + ")$").Match(value).Success, null).Failed)
        {
            return value;
        }

        return global::System.Text.RegularExpressions.Regex.Replace(value.ToUpper(), "E(?!" + b + ")", "E+");
    }

    [global::Quire.Mirror.MirrorVerified("Release IL")]
    internal override bool bm(string text, out (bool isNegative, string number) result)
    {
        string optionalBl = "(?:" + bl() + ")";
        result = (false, null);
        if (text.IsNullOrEmpty())
        {
            return false;
        }

        global::System.Text.RegularExpressions.Regex regex1 = new global::System.Text.RegularExpressions.Regex($"^{f}(?<{g}>{bl()})?{f}(?<{h}>(?:\\d+)){f}$");
        global::System.Text.RegularExpressions.Regex regex2 = new global::System.Text.RegularExpressions.Regex($"^{f}(?<{g}>{bl()})?{f}(?<{h}>(?:{m}))(?<{n}>{e}){f}$");
        global::System.Text.RegularExpressions.Regex regex3 = new global::System.Text.RegularExpressions.Regex($"^{f}(?<{g}>{bl()})?(?<{h}>(?:{m})){f}(?:(?<{n}>{e})|{optionalBl})?{f}$");
        global::System.Text.RegularExpressions.Regex[] regexes = { regex1, regex2, regex3 };
        global::System.Text.RegularExpressions.Match match = regexes[0].Match(text);
        for (int index = 1; index < regexes.Length && !match.Success; index++)
        {
            match = regexes[index].Match(text);
        }

        if (match.Success)
        {
            string real = ExponentNotationToPrime(match.Groups[h].Value);
            result = (match.Groups[g].Value == a_, real + match.Groups[n].Value);
        }

        return match.Success;
    }

    [global::Quire.Mirror.MirrorVerified("Release IL")]
    internal override bool bn(string text, out (bool isNegative, string real, bool isSubtraction, string imaginary) result)
    {
        result = (false, null, false, null);
        if (text.IsNullOrEmpty())
        {
            return false;
        }

        string imaginaryPartNumber = "ImaginaryPartNumber";
        global::System.Text.RegularExpressions.Regex regex = new global::System.Text.RegularExpressions.Regex($"^{f}(?<{g}>{bl()})?(?<{i}>{m}){f}(?<{k}>{b}){f}(?<{imaginaryPartNumber}>{m})?(?<{n}>{e}){f}$");
        global::System.Text.RegularExpressions.Match match = regex.Match(text);
        if (match.Success && match.Groups[k].Success)
        {
            string imaginary = match.Groups[imaginaryPartNumber].Value;
            imaginary = imaginary.IsNotEmpty() ? ExponentNotationToPrime(imaginary) : imaginary;
            string suffix = match.Groups[n].Value;
            imaginary = imaginary.IsNullOrEmpty() ? "1" + suffix : imaginary + suffix;
            string real = ExponentNotationToPrime(match.Groups[i].Value);
            result = (match.Groups[g].Value == a_, real, match.Groups[k].Value == a_, imaginary);
        }

        return match.Success;
    }

    [global::Quire.Mirror.MirrorVerified("Release IL")]
    protected override string bl() => b;
}
