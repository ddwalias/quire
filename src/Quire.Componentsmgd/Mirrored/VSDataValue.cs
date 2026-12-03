using System;
using System.Runtime.InteropServices;
using Quire.Automation;
using Quire.Mcd;
using Quire.VSINTERFACESLib;

namespace Quire.Components;

public partial class VSDataValue : MatrixValue, IVSDataType, IVSUnitData, IPersistStream, IPersist, IVSPersistStream
{
    private static readonly byte[] MatrixMarker = new byte[7] { 255, 255, 255, 255, 255, 255, 255 };
    private GCHandle handleR;
    private GCHandle handleI;

    public IVSDataType GetElement(uint row, uint col)
    {
        object element = ((global::Mathcad.IMatrixValue)this).GetElement((int)row, (int)col);
        return VSValueFactory.Instance.AutomationToVSData(element) as IVSDataType;
    }

    public void SetElement(uint row, uint col, IVSDataType elem)
    {
        object element = VSValueFactory.Instance.VSDataToAutomation(elem);
        ((global::Mathcad.IMatrixValue)this).SetElement((int)row, (int)col, element);
    }

    public IVSDataType GetSubmatrix(uint srow, uint scol, VSDATABOUNDS bounds)
    {
        MatVal eng = Matrix.SubMatrix(srow, srow + (uint)bounds.Rows, scol, scol + (uint)bounds.Cols);
        object auto = VSValueFactory.Instance.EngineToAutomation(eng);
        return VSValueFactory.Instance.AutomationToVSData(auto) as IVSDataType;
    }

    public void SetSubmatrix(uint drow, uint dcol, IVSDataType mat)
    {
        MatVal matVal;
        if (mat.Dimensions == 1)
        {
            matVal = VSValueFactory.Instance.AutomationToEngine(mat) as MatVal;
        }
        else
        {
            object auto = VSValueFactory.Instance.VSDataToAutomation(mat);
            matVal = VSValueFactory.Instance.AutomationToEngine(auto) as MatVal;
        }
        if (matVal.Rows > Rows - drow || matVal.Cols > Cols - dcol)
        {
            matVal = matVal.SubMatrix(0u, (uint)Math.Min(matVal.Rows, Rows - drow), 0u, (uint)Math.Min(matVal.Cols, Cols - dcol));
        }
        Matrix.setblock((int)drow, (int)dcol, matVal);
    }

    public void Load(System.Runtime.InteropServices.ComTypes.IStream pStm)
    {
        Load(pStm, old: false);
    }

    public void Load(System.Runtime.InteropServices.ComTypes.IStream pStm, bool old)
    {
        try
        {
            if (pStm == null)
            {
                throw new ArgumentNullException();
            }
            BitStream bitStream = new BitStream(pStm);
            bitStream.ReadUInt();
            uint type = bitStream.ReadUInt();
            bitStream.ReadUInt();
            bitStream.ReadUInt();
            bitStream.ReadUInt();
            bitStream.ReadUInt();
            uint cols = bitStream.ReadUInt() + 1;
            uint rows = bitStream.ReadUInt() + 1;
            bitStream.ReadUInt();
            InitNew(rows, cols, type == 3);
            for (int i = 0; i < cols; i++)
            {
                for (int j = 0; j < rows; j++)
                {
                    double r = bitStream.ReadDouble();
                    if (MatVal.IsPtrNan(ref r))
                    {
                        string text = bitStream.ReadString(old);
                        if (text != null)
                        {
                            Matrix.set_2(j, i, text);
                            continue;
                        }
                        IVSDataType iVSDataType = new VSDataValue();
                        ((IPersistStream)iVSDataType).Load(pStm);
                        SetElement(j, i, iVSDataType);
                    }
                    else
                    {
                        Matrix.set_2(j, i, r);
                    }
                }
            }
            if (IsComplex)
            {
                bitStream.ReadUInt();
                bitStream.ReadUInt();
                for (int k = 0; k < cols; k++)
                {
                    for (int l = 0; l < rows; l++)
                    {
                        double imag = bitStream.ReadDouble();
                        Matrix.set_2i(l, k, imag);
                    }
                }
            }
        }
        finally
        {
            Marshal.ReleaseComObject(pStm);
        }
    }

    public void Save(System.Runtime.InteropServices.ComTypes.IStream pStm, bool fClearDirty)
    {
        Save(pStm, fClearDirty, old: false);
    }

    public void Save(System.Runtime.InteropServices.ComTypes.IStream pStm, bool fClearDirty, bool old)
    {
        try
        {
            if (pStm == null)
            {
                throw new ArgumentNullException();
            }
            BitStream bitStream = new BitStream(pStm);
            bitStream.WriteUInt(1u);
            bitStream.WriteUInt((uint)DataType);
            bitStream.WriteUInt(8u);
            bitStream.WriteUInt(Dimensions);
            bitStream.WriteUInt(0u);
            bitStream.WriteUInt(0u);
            bitStream.WriteUInt((uint)(Matrix.Cols - 1));
            bitStream.WriteUInt((uint)(Matrix.Rows - 1));
            bitStream.WriteUInt((uint)(Matrix.Rows * Matrix.Cols));
            for (int i = 0; i < Matrix.Cols; i++)
            {
                for (int j = 0; j < Matrix.Rows; j++)
                {
                    double r = Matrix.get_real(j, i);
                    bitStream.WriteDouble(r);
                    if (MatVal.IsPtrNan(ref r))
                    {
                        object obj = Matrix.get_2(j, i);
                        if (obj is string)
                        {
                            bitStream.WriteString((string)obj, old);
                            continue;
                        }
                        bitStream.WriteSome(MatrixMarker);
                        ((IPersistStream)GetElement((uint)j, (uint)i)).Save(pStm, fClearDirty: false);
                    }
                }
            }
            if (IsComplex)
            {
                bitStream.WriteUInt(1u);
                bitStream.WriteUInt((uint)(Matrix.Rows * Matrix.Cols));
                for (int k = 0; k < Matrix.Cols; k++)
                {
                    for (int l = 0; l < Matrix.Rows; l++)
                    {
                        bitStream.WriteDouble(Matrix.get_imag(l, k));
                    }
                }
            }
        }
        finally
        {
            Marshal.ReleaseComObject(pStm);
        }
    }

    public bool IsScalar
    {
        get
        {
            if (Matrix.Rows == 1)
            {
                return Matrix.Cols == 1;
            }
            return false;
        }
    }

    public VSDATATYPE DataType
    {
        get
        {
            if (IsScalar && IsString(0u, 0u))
            {
                return VSDATATYPE.VSDATATYPE_STRING;
            }
            if (IsComplex)
            {
                return VSDATATYPE.VSDATATYPE_COMPLEX;
            }
            return VSDATATYPE.VSDATATYPE_REAL;
        }
    }

    public uint Dimensions
    {
        get
        {
            if (!IsScalar)
            {
                return 2u;
            }
            return 1u;
        }
    }

    public VSDATABOUNDS Bounds
    {
        get
        {
            return new VSDATABOUNDS
            {
                Rows = Matrix.Rows,
                Cols = Matrix.Cols
            };
        }
        set
        {
            if (value.Rows < Rows || value.Cols < Cols)
            {
                MatVal matVal = Matrix;
                if (Rows > value.Rows || Cols > value.Cols)
                {
                    matVal = matVal.SubMatrix(0u, (uint)Math.Min(Rows, value.Rows), 0u, (uint)Math.Min(Cols, value.Cols));
                }
                core = new MatVal(matVal);
            }
            else if (value.Rows > Rows || value.Cols > Cols)
            {
                core = Matrix.mcd_set_2(value.Rows - 1, value.Cols - 1, new NumVal(0));
            }
        }
    }

    public virtual bool IsDimensionless => Dim.Id_b(Dim);

    public Guid Clsid
    {
        get
        {
            if (IsComplex)
            {
                return new Guid("{6DB86EC5-0A1A-11E0-B0C0-11F8E2A8C36C}");
            }
            return new Guid("{6DA95394-0A1A-11E0-8D8A-11F8E2A8C36C}");
        }
    }

    public int IsDirty
    {
        get
        {
            if (!Matrix.Immutable)
            {
                return 0;
            }
            return -1;
        }
    }

    public long MaxSize
    {
        get
        {
            long num = 36 + Matrix.Rows * Matrix.Cols * 8;
            if (Matrix.HasPtrs)
            {
                foreach (int item in Matrix.m_parr)
                {
                    int i = Matrix.RowOf(item);
                    int j = Matrix.ColOf(item);
                    object obj = Matrix.get_2(i, j);
                    if (obj is string text)
                    {
                        num += text.Length * 2;
                    }
                    else
                    {
                        num += ((IPersistStream)obj).MaxSize + 7;
                    }
                    num += 7;
                }
            }
            return num;
        }
    }

    public VSDataValue()
    {
    }

    public VSDataValue(MatVal mat)
        : base(mat)
    {
    }

    private void SetPowers(double[] powers)
    {
        DimVal dimVal = (DimVal)core;
        int[] global = RuntimeOptions.the_unit_system.ChangeBasis(powers);
        Mcd.Type.Product dimensions = RuntimeOptions.the_unit_system.GetDimensions(global);
        dimVal.m_dim = Dim.New(dimensions);
    }

    private double[] GetPowers()
    {
        int[] global = ((Dim == null) ? new int[RuntimeOptions.the_unit_system.Rank] : Dim.Coordinates);
        return RuntimeOptions.the_unit_system.ChangeBasis(global);
    }

    public void InitNew(uint rows, uint cols, bool bImag)
    {
        core = new MatVal((int)rows, (int)cols, bImag);
    }

    public IVSDataType Clone()
    {
        return new VSDataValue(new MatVal(Matrix));
    }

    public int Lock(bool writeLock)
    {
        lock (this)
        {
            if (handleR.IsAllocated || Matrix.Rows == 0 || Matrix.Cols == 0)
            {
                throw HRESULT.S_FALSE;
            }
            if (!Matrix.Packed || (writeLock && Matrix.Immutable))
            {
                core = new MatVal(Matrix);
            }
            handleR = GCHandle.Alloc(Matrix.m_rarr, GCHandleType.Pinned);
            return ((IntPtr)handleR.AddrOfPinnedObject()).ToInt32();
        }
    }

    public int LockI(bool writeLock)
    {
        lock (this)
        {
            if (handleI.IsAllocated || !IsComplex || Matrix.Rows == 0 || Matrix.Cols == 0)
            {
                throw HRESULT.S_FALSE;
            }
            if (!Matrix.Packed || (writeLock && Matrix.Immutable))
            {
                core = new MatVal(Matrix);
            }
            handleI = GCHandle.Alloc(Matrix.m_iarr, GCHandleType.Pinned);
            return ((IntPtr)handleI.AddrOfPinnedObject()).ToInt32();
        }
    }

    public void Unlock()
    {
        lock (this)
        {
            handleR.Free();
        }
    }

    public void UnlockI()
    {
        lock (this)
        {
            handleI.Free();
        }
    }

    public bool IsString(uint row, uint col)
    {
        return Matrix.mcd_get_2((int)row, (int)col) is string;
    }

    public bool IsMatrix(uint row, uint col)
    {
        return Matrix.mcd_get_2((int)row, (int)col) is MatVal;
    }

    public bool IsObject(uint row, uint col)
    {
        return !(Matrix.mcd_get_2((int)row, (int)col) is NumVal);
    }

    public string GetStringValue(uint row, uint col)
    {
        return ((DimVal)Matrix.mcd_get_2((int)row, (int)col)).IsString;
    }

    public void SetStringValue(uint row, uint col, string str)
    {
        core = Matrix.mcd_set_2((int)row, (int)col, new StrVal(str));
    }

    public void SetUnitSystem(int unit_sys)
    {
        if (unit_sys != 4)
        {
            throw new InvalidOperationException("deprecated method");
        }
    }

    public void GetUnitSystem(ref int unit_sys)
    {
        unit_sys = 4;
    }

    public void GetNumBaseUnits(ref int res)
    {
        res = RuntimeOptions.the_unit_system.Rank;
    }

    public void SetUnitValue(int index, double val)
    {
        if (index >= RuntimeOptions.the_unit_system.Rank || index < 0)
        {
            throw new ArgumentException();
        }
        double[] powers = GetPowers();
        powers[index] = val;
        SetPowers(powers);
    }

    public void GetUnitValue(int index, ref double result)
    {
        if (index >= RuntimeOptions.the_unit_system.Rank || index < 0)
        {
            throw new ArgumentException();
        }
        result = GetPowers()[index];
    }

    public void GetUnitName(int index, ref string result)
    {
        switch (index)
        {
        case 0:
            result = "Mass";
            break;
        case 1:
            result = "Length";
            break;
        case 2:
            result = "Time";
            break;
        case 3:
            result = "Current";
            break;
        case 4:
            result = "Temperature";
            break;
        case 5:
            result = "Luminosity";
            break;
        case 6:
            result = "Substance";
            break;
        case 7:
            result = "Money";
            break;
        default:
            throw new ArgumentException();
        }
    }
}
