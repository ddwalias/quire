namespace Quire.Efi.User;

public partial class Function
{
    public object Hidden1(object cwd, object arg1)
    {
        m_cwd = cwd;
        return Invoke1(arg1);
    }

    public object Hidden2(object cwd, object arg1, object arg2)
    {
        m_cwd = cwd;
        return Invoke2(arg1, arg2);
    }

    public object Hidden3(object cwd, object arg1, object arg2, object arg3)
    {
        m_cwd = cwd;
        return Invoke3(arg1, arg2, arg3);
    }

    public object Hidden4(object cwd, object arg1, object arg2, object arg3, object arg4)
    {
        m_cwd = cwd;
        return Invoke4(arg1, arg2, arg3, arg4);
    }

    public object Hidden5(object cwd, object arg1, object arg2, object arg3, object arg4, object arg5)
    {
        m_cwd = cwd;
        return Invoke5(arg1, arg2, arg3, arg4, arg5);
    }

    public object Hidden6(object cwd, object arg1, object arg2, object arg3, object arg4, object arg5, object arg6)
    {
        m_cwd = cwd;
        return Invoke6(arg1, arg2, arg3, arg4, arg5, arg6);
    }

    public object Hidden7(object cwd, object arg1, object arg2, object arg3, object arg4, object arg5, object arg6, object arg7)
    {
        m_cwd = cwd;
        return Invoke7(arg1, arg2, arg3, arg4, arg5, arg6, arg7);
    }

    public object Hidden8(object cwd, object arg1, object arg2, object arg3, object arg4, object arg5, object arg6, object arg7, object arg8)
    {
        m_cwd = cwd;
        return Invoke8(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
    }

    public object Hidden9(object cwd, object arg1, object arg2, object arg3, object arg4, object arg5, object arg6, object arg7, object arg8, object arg9)
    {
        m_cwd = cwd;
        return Invoke9(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
    }

    public object Hidden10(object cwd, object arg1, object arg2, object arg3, object arg4, object arg5, object arg6, object arg7, object arg8, object arg9, object arg10)
    {
        m_cwd = cwd;
        return Invoke10(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
    }
}
