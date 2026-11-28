#nullable disable
using System;
using System.Collections.Generic;
using System.Text;
using Quire.Mirror;

namespace Quire.EquationEditor.Tree.Transform;

public partial class SExpressionParser
{
    [MirrorName("a")]
    private string a__;

    [MirrorName("b")]
    private ParsedSExpression b_ = new ParsedSExpression();

    [MirrorName("c")]
    private bool c_;

    [MirrorName("d")]
    private string d_;

    [MirrorName("e")]
    private static readonly char[] e_;

    private readonly Stack<ParsedSExpression> f = new Stack<ParsedSExpression>();

    private StringBuilder g = new StringBuilder();

    private readonly List<string> h = new List<string>();

    public string SExpression
    {
        get => a__;
        set
        {
            a__ = value;
            e();
        }
    }

    public ParsedSExpression Parsed
    {
        get => b_;
        set
        {
            b_ = value;
            a__ = UnParse(b_);
        }
    }

    [MirrorVerified("Release IL")]
    public bool IsValid => c_;

    [MirrorVerified("Release IL")]
    public string ReasonInvalid => d_;

    public static string UnParse(ParsedSExpression parsed)
    {
        if (!parsed.IsValid)
        {
            return string.Empty;
        }
        if (parsed.HasValue)
        {
            string text;
            if (parsed.IsString)
            {
                text = "\"" + SExpressionUtility.EscapeStringValue(parsed.Value) + "\"";
            }
            else
            {
                text = SExpressionUtility.EscapeIdValue(parsed.Value);
            }
            if (!string.IsNullOrEmpty(parsed.Label))
            {
                text = text + ":" + parsed.Label;
            }
            return text;
        }
        StringBuilder builder = new StringBuilder();
        foreach (ParsedSExpression child in parsed.SExpList)
        {
            builder.Append(' ');
            builder.Append(UnParse(child));
        }
        builder[0] = '(';
        builder.Append(')');
        return builder.ToString();
    }

    private void e()
    {
        f.Clear();
        f.Push(new ParsedSExpression());
        f.Peek().SExpList = new List<ParsedSExpression>();
        try
        {
            bool label = false;
            IEnumerator<char> enumerator = SExpressionUtility.CleanWhitespace(a__).GetEnumerator();
            while (enumerator.MoveNext())
            {
                char current = enumerator.Current;
                switch (current)
                {
                    case '(':
                        d();
                        break;
                    case ')':
                        if (label)
                        {
                            label = false;
                            b();
                        }
                        else
                        {
                            c();
                        }
                        a();
                        break;
                    case ' ':
                        if (label)
                        {
                            label = false;
                            b();
                        }
                        else
                        {
                            c();
                        }
                        break;
                    case ':':
                        if (f.Peek().SExpList.Count == 0)
                        {
                            g.Append(current);
                        }
                        else
                        {
                            label = true;
                        }
                        break;
                    case '"':
                        a(enumerator);
                        break;
                    case '\\':
                        enumerator.MoveNext();
                        g.Append(a(enumerator.Current));
                        break;
                    default:
                        g.Append(current);
                        break;
                }
            }
            c();
        }
        catch (InvalidSExpression ex)
        {
            f.Clear();
            b_ = new ParsedSExpression();
            c_ = false;
            d_ = ex.Message;
            return;
        }
        if (f.Count != 1)
        {
            f.Clear();
            b_ = new ParsedSExpression();
            c_ = false;
            d_ = "S-expression was not well formed";
            return;
        }
        ParsedSExpression root = f.Pop();
        if (root.SExpList == null)
        {
            throw new InvalidOperationException("Logic Error: Top of stack should have a list");
        }
        if (root.SExpList.Count != 1)
        {
            f.Clear();
            b_ = new ParsedSExpression();
            c_ = false;
            if (root.SExpList.Count == 0)
            {
                d_ = "S-expression must contain at least one atom or list";
            }
            else
            {
                d_ = "Multiple atoms must be enclosed in a list";
            }
        }
        else
        {
            b_ = root.SExpList[0];
            c_ = true;
            d_ = string.Empty;
        }
    }

    private void a(IEnumerator<char> A_0)
    {
        StringBuilder builder = new StringBuilder();
        bool closed = false;
        while (!closed && A_0.MoveNext())
        {
            switch (A_0.Current)
            {
                case '"':
                    closed = true;
                    break;
                case '\\':
                    A_0.MoveNext();
                    builder.Append(a(A_0.Current));
                    break;
                default:
                    builder.Append(A_0.Current);
                    break;
            }
        }
        ParsedSExpression item = new ParsedSExpression
        {
            IsString = true,
            Value = builder.ToString()
        };
        f.Peek().SExpList.Add(item);
    }

    private char a(char A_0)
    {
        a_ closure = new a_();
        closure.a__ = A_0;
        if (Array.Exists(e_, closure.a))
        {
            return closure.a__;
        }
        throw new InvalidSExpression(a__);
    }

    private void d()
    {
        ParsedSExpression list = new ParsedSExpression();
        list.SExpList = new List<ParsedSExpression>();
        f.Peek().SExpList.Add(list);
        f.Push(list);
    }

    private void c()
    {
        if (g.Length == 0)
        {
            return;
        }
        ParsedSExpression atom = new ParsedSExpression();
        atom.Value = g.ToString();
        f.Peek().SExpList.Add(atom);
        g = new StringBuilder();
    }

    private void b()
    {
        if (g.Length < 1)
        {
            throw new InvalidSExpression("Empty labels are invalid");
        }
        string text = g.ToString();
        if (h.Contains(text))
        {
            throw new InvalidSExpression("Label was already used on a different atom or list");
        }
        h.Add(text);
        List<ParsedSExpression> list = f.Peek().SExpList;
        ParsedSExpression last = list[list.Count - 1];
        if (!string.IsNullOrEmpty(last.Label))
        {
            throw new InvalidSExpression("Re-labeling is not allowed");
        }
        last.Label = text;
        g = new StringBuilder();
    }

    private void a()
    {
        f.Pop();
        if (f.Count == 0)
        {
            throw new InvalidSExpression("Unexpected closing parenthesis");
        }
    }

    [MirrorStub]
    [MirrorBlocked("new char[5] {...} loads its data from Mathcad's obfuscated <PrivateImplementationDetails> container bs, which the gate does not pair with Quire's")]
    static SExpressionParser()
    {
        e_ = new char[5] { '\\', '"', ':', '(', ')' };
    }

    partial class a_
    {
        [MirrorName("a")]
        public char a__;

        [MirrorVerified("Release IL")]
        public a_() { }

        internal bool a(char A_0)
        {
            return A_0 == a__;
        }
    }
}
