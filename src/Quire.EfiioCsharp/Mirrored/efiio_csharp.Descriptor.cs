#nullable disable
#pragma warning disable

using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Quire.Mcd;
using Quire.Mpl.Run;

namespace Quire.efiio_csharp;

public partial class Descriptor
{
    protected int m_Left;

    protected int m_Top;

    protected int m_Right;

    protected int m_Bottom;

    protected object m_Fill;

    protected int m_blank;

    protected bool m_init_from_rowcol;

    protected int m_r;

    protected int m_nr;

    protected int m_c;

    protected int m_nc;

    private int m_Width;

    private int m_Height;

    private bool m_IsRange;

    protected string m_SheetName;

    protected int m_SheetIndex = -1;

    protected string m_Dimension;

    private string m_A1ref;

    private string m_R1C1ref;

    public int Left => m_Left;

    public int Top => m_Top;

    public int Right => m_Right;

    public int Bottom => m_Bottom;

    public object Fill
    {
        get
        {
            return m_Fill;
        }
        set
        {
            m_Fill = ((value == null) ? new NumVal(NumVal.NaN) : value);
        }
    }

    public int BlankRows => m_blank;

    public int Width
    {
        get
        {
            return m_Width;
        }
        set
        {
            m_Width = value;
        }
    }

    public int Height
    {
        get
        {
            return m_Height;
        }
        set
        {
            m_Height = value;
        }
    }

    public bool IsRange
    {
        get
        {
            return m_IsRange;
        }
        set
        {
            m_IsRange = value;
        }
    }

    public string Dimension
    {
        get
        {
            return m_Dimension;
        }
        set
        {
            string dimension = value;
            // Release IL tests the null and empty cases in one branch to the shared exit.
            if (dimension != null && dimension != string.Empty)
            {
                m_IsRange = dimension.IndexOf(':') >= 0;
                string var;
                string var2;
                string var3;
                string var4;
                Match match;
                if ((match = ExcelSupport.s_A1DimensionRegex.Match(dimension)).Success)
                {
                    var = match.Result("${left}").ToUpperInvariant();
                    var2 = match.Result("${top}");
                    var3 = match.Result("${right}").ToUpperInvariant();
                    var4 = match.Result("${bottom}");
                    m_Left = ExcelSupport.colToInt(var);
                    m_Top = int.Parse(var2);
                    m_Right = ExcelSupport.colToInt(var3);
                    m_Bottom = int.Parse(var4);
                }
                else if ((match = ExcelSupport.s_R1C1DimensionRegex.Match(dimension)).Success)
                {
                    var = match.Result("${leftnum}");
                    var2 = match.Result("${topnum}");
                    var3 = match.Result("${rightnum}");
                    var4 = match.Result("${bottomnum}");
                    m_Left = int.Parse(var);
                    m_Top = int.Parse(var2);
                    m_Right = int.Parse(var3);
                    m_Bottom = int.Parse(var4);
                }
                else if ((match = ExcelSupport.s_A1ReferenceRegex.Match(dimension)).Success)
                {
                    var = match.Result("${col}").ToUpperInvariant();
                    var2 = match.Result("${row}");
                    var3 = var;
                    var4 = var2;
                    m_Left = ExcelSupport.colToInt(var);
                    m_Top = int.Parse(var2);
                    m_Right = m_Left;
                    m_Bottom = m_Top;
                }
                else
                {
                    if ((match = ExcelSupport.s_R1C1ReferenceRegex.Match(dimension)).Success)
                    {
                        var = match.Result("${colnum}");
                        var2 = match.Result("${rownum}");
                        var3 = var;
                        var4 = var2;
                        m_Left = int.Parse(var);
                        m_Top = int.Parse(var2);
                        m_Right = m_Left;
                        m_Bottom = m_Top;
                    }
                    else
                    {
                        AppException.Raise("bad dimension", 2u);
                        return;
                    }
                }
                m_Dimension = dimension;
                m_Width = m_Right - m_Left + 1;
                m_Height = m_Bottom - m_Top + 1;
                if (m_Left > m_Right)
                {
                    swap(ref m_Right, ref m_Left);
                    swap(ref var, ref var3);
                }
                if (m_Top > m_Bottom)
                {
                    swap(ref m_Top, ref m_Bottom);
                    swap(ref var2, ref var4);
                }
                if (m_init_from_rowcol)
                {
                    if (m_nr > 0)
                    {
                        m_Top = m_r;
                        m_Height = m_nr;
                        m_Bottom = m_Top + m_Height - 1;
                    }
                    else
                    {
                        m_Height -= m_r - m_Top;
                        m_Top = m_r;
                    }
                    if (m_nc > 0)
                    {
                        m_Left = m_c;
                        m_Width = m_nc;
                        m_Right = m_Left + m_Width - 1;
                    }
                    else
                    {
                        m_Width -= m_c - m_Left;
                        m_Left = m_c;
                    }
                }
            }
        }
    }

    public string SheetName => m_SheetName;

    public bool HasSheetName => m_SheetName != null;

    public bool HasSheetIndex => m_SheetIndex >= 0;

    public int SheetIndex => m_SheetIndex;

    public bool HasDimension => m_Dimension != null;

    public string A1ref
    {
        get
        {
            if (m_A1ref == null)
            {
                string text = MakeA1Reference(m_Top, m_Left);
                string label = MakeA1Reference(m_Bottom, m_Right);
                m_A1ref = ((text == label) ? text : string.Format("{0}:{1}", text, label));
            }
            return m_A1ref;
        }
    }

    public string R1C1ref
    {
        get
        {
            if (m_R1C1ref == null)
            {
                string text = MakeR1C1Reference(m_Top, m_Left);
                string label = MakeR1C1Reference(m_Bottom, m_Right);
                m_R1C1ref = ((text == label) ? text : string.Format("{0}:{1}", text, label));
            }
            return m_R1C1ref;
        }
    }

    public Descriptor(string descriptor)
        : this(descriptor, 2u)
    {
    }

    public Descriptor(string descriptor, uint sheetarg)
    {
        m_init_from_rowcol = false;
        m_r = 0;
        m_c = 0;
        m_nr = 0;
        m_nc = 0;
        m_Fill = new NumVal(NumVal.NaN);
        if (string.IsNullOrEmpty(descriptor))
        {
            return;
        }
        int num = descriptor.IndexOf('[');
        if (num >= 0)
        {
            int value = descriptor.IndexOf(']');
            if (value >= 0)
            {
                string s = descriptor.Substring(num + 1, value - num - 1);
                m_SheetIndex = int.Parse(s);
                if (m_SheetIndex > 0)
                {
                    m_SheetIndex--;
                }
                else
                {
                    AppException.Raise(string.Format("bad sheet index", default(ReadOnlySpan<object>)), sheetarg);
                }
                descriptor = descriptor.Substring(value + 1);
            }
            else
            {
                AppException.Raise(string.Format("bad sheet index", default(ReadOnlySpan<object>)), sheetarg);
            }
        }
        else
        {
            int otherValue = descriptor.LastIndexOf('!');
            if (otherValue >= 0)
            {
                m_SheetName = descriptor.Substring(0, otherValue);
                descriptor = descriptor.Substring(otherValue + 1);
            }
            else
            {
                m_SheetName = null;
            }
        }
        Dimension = descriptor;
    }

    public Descriptor(string descriptor, int matrix_rows, int matrix_cols)
        : this(descriptor, 5u)
    {
        if (m_Dimension == null)
        {
            Dimension = string.Format("A1:{0}{1}", ExcelSupport.intToCol(matrix_cols), matrix_rows);
            return;
        }
        if (IsRange)
        {
            if (matrix_rows != m_Height || matrix_cols != m_Width)
            {
                AppException.Raise(string.Format("specified dimension\t{0}\t{1}\t{2}", m_Dimension, matrix_rows, matrix_cols), 3u);
                return;
            }
        }
        else
        {
            Dimension = string.Format("{0}{1}:{2}{3}", ExcelSupport.intToCol(Left), Top, ExcelSupport.intToCol(Left + matrix_cols - 1), Top + matrix_rows - 1);
        }
    }

    public Descriptor(int r, int c, int matrix_rows, int matrix_cols)
        : this("")
    {
        if (matrix_rows > 0 && matrix_cols > 0)
        {
            Dimension = string.Format("{0}{1}:{2}{3}", ExcelSupport.intToCol(c), r, ExcelSupport.intToCol(c + matrix_cols - 1), r + matrix_rows - 1);
        }
        else
        {
            m_init_from_rowcol = true;
            m_r = r;
            m_c = c;
            m_nr = matrix_rows;
            m_nc = matrix_cols;
        }
    }

    private int ParseBlankParameter(object blank)
    {
        if (blank == null)
        {
            return 2;
        }
        string text = blank as string;
        if (text == null)
        {
            AppException.Raise("must be string", 4u);
        }
        if (text.Equals("skip"))
        {
            return 1;
        }
        if (text.Equals("read"))
        {
            return 2;
        }
        if (text.StartsWith("stop"))
        {
            return 3;
        }
        AppException.Raise("must be \"skip\", \"read\", or \"stop reading\"", 4u);
        return 0;
    }

    public int SetBlank(object blank)
    {
        m_blank = ParseBlankParameter(blank);
        return m_blank;
    }

    public Descriptor(string descriptor, object fill, object blank)
        : this(descriptor)
    {
        Fill = fill;
        SetBlank(blank);
    }

    public Descriptor(string descriptor, object fill)
        : this(descriptor)
    {
        Fill = fill;
    }

    public Descriptor(string descriptor, int matrix_rows, int matrix_cols, object fill)
        : this(descriptor, matrix_rows, matrix_cols)
    {
        Fill = fill;
    }

    public Descriptor(int r, int c, int matrix_rows, int matrix_cols, object fill)
        : this(r, c, matrix_rows, matrix_cols)
    {
        Fill = fill;
    }

    public Descriptor(int r, int c, int matrix_rows, int matrix_cols, object fill, object blankrows)
        : this(r, c, matrix_rows, matrix_cols)
    {
        Fill = fill;
        SetBlank(blankrows);
    }

    public static string MakeA1Dimension(int top, int left, int bottom, int right)
    {
        return string.Format("{0}{1}:{2}{3}", ExcelSupport.intToCol(left), top, ExcelSupport.intToCol(right), bottom);
    }

    public static string MakeR1C1Dimension(int top, int left, int bottom, int right)
    {
        return string.Format("R{0}C{1}:R{2}C{3}", top, left, bottom, right);
    }

    public static string MakeA1Reference(int row, int col)
    {
        return string.Format("{0}{1}", ExcelSupport.intToCol(col), row);
    }

    public static string MakeR1C1Reference(int row, int col)
    {
        return string.Format("R{0}C{1}", row, col);
    }
}
