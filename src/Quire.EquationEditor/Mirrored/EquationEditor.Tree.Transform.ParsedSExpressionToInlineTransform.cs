using Quire.Mirror;

namespace Quire.EquationEditor.Tree.Transform;

public partial class ParsedSExpressionToInlineTransform
{
    private global::System.Windows.Documents.Span d(ParsedSExpression parsed)
    {
        var span = new global::System.Windows.Documents.Span();
        global::System.Collections.Generic.List<ParsedSExpression> items = parsed.SExpList;
        if (parsed.HasValue)
        {
            span.Inlines.Add(c(parsed));
        }
        else
        {
            if (!items[0].HasValue || items[0].Value != "@ID")
            {
                throw new InvalidSExpression(string.Format(
                    "Inline s-expressions must either be a simple string or the 1st atom must be {0} : {1}",
                    "@ID",
                    SExpressionParser.UnParse(parsed)));
            }

            span.Inlines.AddRange(a(items.GetRange(1, items.Count - 1)));
        }

        return span;
    }

    private global::System.Collections.Generic.IList<global::System.Windows.Documents.Inline> a(
        global::System.Collections.Generic.List<ParsedSExpression> parsed)
    {
        return parsed.ConvertAll<global::System.Windows.Documents.Inline>(c);
    }

    private global::System.Windows.Documents.Inline c(ParsedSExpression parsed)
    {
        if (!parsed.IsValid)
        {
            throw new InvalidSExpression("Logic Error: ParsedSExpression is Invalid");
        }

        global::System.Windows.Documents.Inline inline;
        // Mathcad branches on HasValue to the Run path before the list path.
        if (parsed.HasValue)
        {
            inline = b(parsed);
        }
        else
        {
            inline = a(parsed);
        }
        if (inline == null)
        {
            return null;
        }

        if (!global::System.String.IsNullOrEmpty(parsed.Label))
        {
            throw new InvalidSExpression(string.Format(
                "Labels are not supported in Inline s-expressions: {0}",
                SExpressionParser.UnParse(parsed)));
        }

        return inline;
    }

    private global::System.Windows.Documents.Run b(ParsedSExpression parsed)
    {
        return new global::System.Windows.Documents.Run(parsed.Value);
    }

    public global::System.Windows.Documents.Span Transform(ParsedSExpression parsed)
    {
        return d(parsed);
    }

    public const string ComplexIdentifierAtom = "@ID";

    [MirrorName("a")]
    private readonly global::System.Collections.Generic.Dictionary<string, global::System.Func<global::System.Windows.Documents.Inline>> a__ = a();

    [System.Runtime.CompilerServices.SkipLocalsInit]
    private static global::System.Collections.Generic.Dictionary<string, global::System.Func<global::System.Windows.Documents.Inline>> a()
    {
        return new global::System.Collections.Generic.Dictionary<string, global::System.Func<global::System.Windows.Documents.Inline>>
        {
            { "@BOLD", a_.b_ ?? (a_.b_ = new global::System.Func<global::System.Windows.Documents.Inline>(a_.a__.e)) },
            { "@ITALIC", a_.c_ ?? (a_.c_ = new global::System.Func<global::System.Windows.Documents.Inline>(a_.a__.d)) },
            { "@UNDERLINE", a_.d_ ?? (a_.d_ = new global::System.Func<global::System.Windows.Documents.Inline>(a_.a__.c)) },
            { "@SUB", a_.e_ ?? (a_.e_ = new global::System.Func<global::System.Windows.Documents.Inline>(a_.a__.b)) },
            { "@RUN", a_.f ?? (a_.f = new global::System.Func<global::System.Windows.Documents.Inline>(a_.a__.a)) }
        };
    }

    private global::System.Windows.Documents.Inline a(ParsedSExpression parsed)
    {
        global::System.Collections.Generic.List<ParsedSExpression> items = parsed.SExpList;
        if (items.Count == 1)
        {
            return c(items[0]);
        }
        ParsedSExpression first = items[0];
        if (first.HasList)
        {
            throw new InvalidSExpression(string.Format("MathNode s-expressions must have a value not a list as the 1st atom of a multi-atom list: {0}", SExpressionParser.UnParse(parsed)));
        }
        string value = first.Value;
        if (!a__.ContainsKey(value))
        {
            throw new InvalidSExpression(string.Format("Unknown operator name in s-expression: {0}", SExpressionParser.UnParse(parsed)));
        }
        global::System.Windows.Documents.Inline inline = a__[value]();
        if (!(inline is global::System.Windows.Documents.Span span))
        {
            if (items.Count > 2 || items[1].HasList)
            {
                throw new InvalidSExpression(string.Format("Could not create inline for s-expression, too many children: {0}", SExpressionParser.UnParse(parsed)));
            }
            global::System.Windows.Documents.Run run = (global::System.Windows.Documents.Run)inline;
            run.Text = items[1].Value;
            return run;
        }
        global::System.Collections.Generic.IList<global::System.Windows.Documents.Inline> range = a(items.GetRange(1, items.Count - 1));
        span.Inlines.AddRange(range);
        return span;
    }

    partial class a_
    {
        [MirrorName("a")]
        public static readonly a_ a__;

        [MirrorName("b")]
        public static global::System.Func<global::System.Windows.Documents.Inline> b_;

        [MirrorName("c")]
        public static global::System.Func<global::System.Windows.Documents.Inline> c_;

        [MirrorName("d")]
        public static global::System.Func<global::System.Windows.Documents.Inline> d_;

        [MirrorName("e")]
        public static global::System.Func<global::System.Windows.Documents.Inline> e_;

        public static global::System.Func<global::System.Windows.Documents.Inline> f;

        static a_()
        {
            a__ = new a_();
        }

        [MirrorVerified("Release IL")]
        public a_() { }
    }
}
