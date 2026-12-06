namespace Quire.Efi;

public partial struct Utl
{
    public static bool is_string(object value, predicate_string predicate, ref string result)
    {
        if (!is_string(value, ref result))
            return false;
        return predicate(result);
    }

    public static bool is_string(object value, ref string result)
    {
        string valueString = value as string;
        if (valueString is null && value is global::Quire.Mcd.DimVal dimension)
            valueString = dimension.IsString;
        if (valueString is null)
            return false;
        result = valueString;
        return true;
    }

    public static bool is_string(object value)
    {
        string result = null;
        return is_string(value, ref result);
    }

    [global::Quire.Mirror.MirrorStub]
    public static char as_wchar(object value, uint param, string message, predicate_wchar predicate) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public static string as_string(object value, uint param, string message, predicate_string predicate)
    {
        string result = null;
        if (is_string(value, ref result) && predicate(result))
            return result;
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return null;
    }

    // Preserve the reference assembly API for dependent projects; the Release mixed-mode target provides these bodies.
    public static global::Quire.Mcd.NumVal as_scalar(object value, uint param, string message,
        predicate_scalar predicate)
    {
        if (value is global::Quire.Mcd.NumVal number && predicate(number))
            return number;
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return null;
    }

    public static global::Quire.Mcd.NumVal as_scalar(object value, uint param, string message)
    {
        if (value is global::Quire.Mcd.NumVal number)
            return number;
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return null;
    }

    public static global::Quire.Mcd.NumVal as_scalar(object value, uint param) =>
        as_scalar(value, param, "must be scalar");

    public static global::Quire.Mcd.NumVal as_scalar(object value) =>
        as_scalar(value, uint.MaxValue, "must be scalar");

    [global::Quire.Mirror.MirrorStub]
    public static int as_int(object value, uint param, string message) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static int as_int(object value, uint param, string message, predicate_int predicate) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static int as_int(object value, uint param) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static int as_int(object value) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static double as_real(object value, uint param, string message, predicate_real predicate) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static double as_real(object value, uint param, string message) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static double as_real(object value, uint param) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static double as_real(object value) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static bool as_bool(object value, uint param, string message, predicate_bool predicate) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static bool as_bool(object value, uint param, string message) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static bool as_bool(object value, uint param) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    [global::Quire.Mirror.MirrorStub]
    public static bool as_bool(object value) =>
        throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public static global::Quire.Mcd.MatVal as_matrix(object value, uint param, string message)
    {
        if (value is global::Quire.Mcd.MatVal matrix)
            return matrix;
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return null;
    }

    public static global::Quire.Mcd.MatVal as_matrix(object value, uint param, string message,
        predicate_matrix predicate)
    {
        if (value is global::Quire.Mcd.MatVal matrix && predicate(matrix))
            return matrix;
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return null;
    }

    public static global::Quire.Mcd.MatVal as_matrix(object value, uint param) =>
        as_matrix(value, param, "must be matrix");

    public static global::Quire.Mcd.MatVal as_matrix(object value) =>
        as_matrix(value, uint.MaxValue, "must be matrix");
}
