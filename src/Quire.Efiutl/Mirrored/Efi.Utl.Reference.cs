namespace Quire.Efi;

public partial struct Utl
{
    public static bool is_scalar(object value, predicate_scalar predicate, ref global::Quire.Mcd.NumVal result)
    {
        if (value is global::Quire.Mcd.NumVal scalar)
        {
            result = scalar;
            return predicate(scalar);
        }
        return false;
    }

    public static bool is_matrix(object value, predicate_matrix predicate, ref global::Quire.Mcd.MatVal result)
    {
        if (value is global::Quire.Mcd.MatVal matrix)
        {
            result = matrix;
            return predicate(matrix);
        }
        return false;
    }

    public static unsafe bool is_real(object value, predicate_real predicate, double* result)
    {
        if (value is global::Quire.Mcd.DimVal dimension && dimension.IsReal != 0)
        {
            if (result != null)
                *result = dimension.asReal();
            return predicate(*result);
        }
        return false;
    }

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

    public static unsafe int as_int(object value, uint param, string message)
    {
        int result;
        if (value is global::Quire.Mcd.DimVal dimension && dimension.isInt(&result))
            return result;
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return 0;
    }

    public static unsafe int as_int(object value, uint param, string message, predicate_int predicate)
    {
        int result;
        if (value is global::Quire.Mcd.DimVal dimension && dimension.isInt(&result) && predicate(result))
            return result;
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return 0;
    }

    public static int as_int(object value, uint param) => as_int(value, param, "must be integer");

    public static int as_int(object value) => as_int(value, uint.MaxValue, "must be integer");

    public static double as_real(object value, uint param, string message, predicate_real predicate)
    {
        if (value is global::Quire.Mcd.DimVal dimension && dimension.IsReal != 0)
        {
            double result = dimension.asReal();
            if (predicate(result))
                return result;
        }
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return 0.0;
    }

    public static double as_real(object value, uint param, string message)
    {
        if (value is global::Quire.Mcd.DimVal dimension && dimension.IsReal != 0)
            return dimension.asReal();
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return 0.0;
    }

    public static double as_real(object value, uint param) => as_real(value, param, "must be real");

    public static double as_real(object value) => as_real(value, uint.MaxValue, "must be real");

    public static unsafe bool as_bool(object value, uint param, string message, predicate_bool predicate)
    {
        int integer;
        if (value is global::Quire.Mcd.DimVal dimension && dimension.isInt(&integer))
        {
            bool result = integer != 0;
            if (predicate(result))
                return result;
        }
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return false;
    }

    public static unsafe bool as_bool(object value, uint param, string message)
    {
        int integer;
        if (value is global::Quire.Mcd.DimVal dimension && dimension.isInt(&integer))
            return integer != 0;
        global::Quire.Mpl.Run.AppException.Raise(message, param);
        return false;
    }

    public static bool as_bool(object value, uint param) => as_bool(value, param, "must be integer");

    public static bool as_bool(object value) => as_bool(value, uint.MaxValue, "must be integer");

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
