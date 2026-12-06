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
}
