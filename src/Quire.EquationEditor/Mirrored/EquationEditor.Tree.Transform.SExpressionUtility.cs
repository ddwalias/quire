using System.Text;
using System.Text.RegularExpressions;

namespace Quire.EquationEditor.Tree.Transform;

public partial class SExpressionUtility
{
    private static Regex b;

    public SExpressionUtility()
    {
    }

    public static string EscapeIdValue(string str)
    {
        foreach (char c in a_)
        {
            str = str.Replace(c.ToString(), string.Concat('\\', c));
        }

        return str;
    }

    public static string EscapeStringValue(string str)
    {
        str = str.Replace("\\", "\\\\");
        str = str.Replace("\"", "\\\"");
        return str;
    }

    public static string CleanWhitespace(string unclean)
    {
        var text = unclean.Trim();
        var matches = b.Matches(text);
        var builder = new StringBuilder();
        int position = 0;
        string segment;
        foreach (Match item in matches)
        {
            var value = text.Substring(item.Index, item.Length);
            int length = item.Index - position;
            segment = text.Substring(position, length);
            builder.Append(a(segment));
            builder.Append(value);
            position = item.Index + item.Length;
        }

        segment = text.Substring(position);
        builder.Append(a(segment));
        return builder.ToString();
    }

    private static string a(string text)
    {
        text = Regex.Replace(text, "\\(\\s+", "(");
        text = Regex.Replace(text, "\\s+\\)", ")");
        return Regex.Replace(text, "\\s+", " ");
    }

    static SExpressionUtility()
    {
        a_ = new char[5] { '\\', '"', ':', '(', ')' };
        b = new Regex("\"(?:[^\"\\\\]|\\\\.)*\"");
    }
}
