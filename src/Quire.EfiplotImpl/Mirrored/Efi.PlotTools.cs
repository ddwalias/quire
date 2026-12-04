#nullable disable
#pragma warning disable

using System;
using Quire.Mcd;
using Quire.Mpl.Run;

namespace Quire.Efi;

public partial class PlotTools
{
    public MatVal EliminateNearPoints(ref MatVal xs, ref MatVal ys, double dmax)
    {
        int[] array = HeapSort(xs);
        short[] items = new short[xs.Rows];
        int num = 0;
        int value = 0;
        int counter = 0;
        do
        {
            double otherValue = xs.get_real_mixed(array[num]);
            double nextValue = ys.get_real_mixed(array[num]);
            items[num] = 1;
            num++;
            value = -num;
            double currentValue = xs.get_real_mixed(array[num]);
            do
            {
                if (!(currentValue - otherValue < dmax))
                {
                    continue;
                }
                if (items[num] != -1)
                {
                    double calculatedValue = ys.get_real_mixed(array[num]);
                    if (Math.Abs(nextValue - calculatedValue) < dmax)
                    {
                        items[num] = -1;
                        counter++;
                    }
                    else if (value < 0)
                    {
                        value = num;
                    }
                }
                if (++num == xs.Rows)
                {
                    break;
                }
                currentValue = xs.get_real_mixed(array[num]);
            }
            while (currentValue - otherValue < dmax);
            if (value > 0)
            {
                num = value;
            }
        }
        while (num < xs.Rows - 1);
        int rowCount = xs.Rows - counter;
        MatVal matVal = MatVal.reserve(rowCount);
        MatVal matVal2 = MatVal.reserve(rowCount);
        for (int i = 0; i < xs.Rows; i++)
        {
            if (items[i] != -1)
            {
                matVal.PushRaw(xs.get_1(array[i]));
                matVal2.PushRaw(ys.get_1(array[i]));
            }
        }
        matVal.m_dim = xs.m_dim;
        matVal2.m_dim = ys.m_dim;
        MatVal matVal3 = MatVal.reserve(3);
        matVal3.PushRaw(matVal);
        matVal3.PushRaw(matVal2);
        matVal3.PushRaw(rowCount);
        return matVal3;
    }

    public MatVal EliminateCollinearPoints(ref MatVal xs, ref MatVal ys, double Max_Angle, uint ncycles)
    {
        MatVal matVal = EliminateCollinearPoints(ref xs, ref ys, Max_Angle);
        for (int i = 1; i < ncycles; i++)
        {
            MatVal xs2 = matVal.get_1(0) as MatVal;
            MatVal ys2 = matVal.get_1(1) as MatVal;
            matVal = EliminateCollinearPoints(ref xs2, ref ys2, Max_Angle);
        }
        return matVal;
    }

    private object ev(Function f, DimVal p)
    {
        try
        {
            return f.DynCall(p);
        }
        catch (Exception)
        {
            return NumVal.mcNaN;
        }
    }

    private void dmin_dmax(MatVal ys, out double dmin, out double dmax)
    {
        double num = double.PositiveInfinity;
        double maximum = double.NegativeInfinity;
        for (int i = 0; i < ys.Rows; i++)
        {
            double value = ys.get_real_mixed(i);
            if (value > maximum)
            {
                maximum = value;
            }
            if (value < num)
            {
                num = value;
            }
        }
        dmax = 0.2 * (maximum - num);
        dmin = 0.005 * (maximum - num);
    }

    private int[] HeapSort(MatVal A)
    {
        int rows = A.Rows;
        int[] order = new int[rows];
        double[] rarr = A.m_rarr;
        for (int i = 0; i < rows; i++)
        {
            order[i] = i;
        }
        int half = rows / 2;
        int last = rows - 1;
        int sifted = 0;
        double siftedValue = 0.0;
        while (true)
        {
            if (half > 0)
            {
                siftedValue = rarr[sifted = order[--half]];
            }
            else
            {
                siftedValue = rarr[sifted = order[last]];
                order[last] = order[0];
                if (--last == 0)
                {
                    order[0] = sifted;
                    break;
                }
            }
            int hole = half;
            int child = half + half + 1;
            while (child <= last)
            {
                if (child < last && rarr[order[child]] <= rarr[order[child + 1]])
                {
                    child++;
                }
                if (siftedValue <= rarr[order[child]])
                {
                    order[hole] = order[child];
                    hole = child;
                    child += child + 1;
                }
                else
                {
                    child = last + 1;
                }
            }
            order[hole] = sifted;
        }
        return order;
    }

    private int adaptiveSmoothing(Function F, ref MatVal ys, ref MatVal xs, double dmin, double dmax, int istart)
    {
        double angleTolerance = Math.PI / 180.0;
        // Mathcad copies the delta parameters into locals before the body; the Release IL keeps the copies.
        double maxDelta = dmax;
        double minDelta = dmin;
        MatVal xsOut = MatVal.reserve(xs.Rows);
        MatVal ysOut = MatVal.reserve(ys.Rows);
        int lastIndex = xs.Rows - 1;
        int outCount = 0;
        double segmentAngle = 0.0;
        double endX = 0.0;
        double endY = 0.0;
        if (istart % 2 > 0 && lastIndex > 2)
        {
            xsOut.mcd_set_1(outCount, new NumVal(xs.get_real_mixed(0)));
            ysOut.mcd_set_1(outCount++, new NumVal(ys.get_real_mixed(0)));
            istart = 1;
        }
        else
        {
            istart = 0;
        }
        bool oddSegments = lastIndex % 2 > 0;
        bool evenSegments = lastIndex % 2 == 0;
        int pairCount = lastIndex / 2;
        if (evenSegments && istart == 1)
        {
            pairCount--;
        }
        // Mathcad allocates these tail locals before the loop; the Release IL keeps that slot order.
        double lastX;
        double lastY;
        double tailLength;
        for (int i = 0; i < pairCount; i++)
        {
            double x0 = xs.get_real_mixed(2 * i + istart);
            double x1 = xs.get_real_mixed(2 * i + 1 + istart);
            endX = xs.get_real_mixed(2 * i + 2 + istart);
            double y0 = ys.get_real_mixed(2 * i + istart);
            double y1 = ys.get_real_mixed(2 * i + 1 + istart);
            endY = ys.get_real_mixed(2 * i + 2 + istart);
            double firstAngle = Math.Atan2(y1 - y0, x1 - x0);
            segmentAngle = Math.Atan2(endY - y1, endX - x1);
            double turn = Math.Abs(firstAngle - segmentAngle);
            double firstLength = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
            double secondLength = Math.Sqrt((endX - x1) * (endX - x1) + (endY - y1) * (endY - y1));
            xsOut.mcd_set_1(outCount, new NumVal(x0));
            ysOut.mcd_set_1(outCount++, new NumVal(y0));
            if ((turn > angleTolerance || firstLength > maxDelta) && firstLength > minDelta)
            {
                xsOut.mcd_set_1(outCount, new NumVal((x0 + x1) / 2.0));
                ysOut.mcd_set_1(outCount++, new NumVal(NumVal.mcNaN));
            }
            xsOut.mcd_set_1(outCount, new NumVal(x1));
            ysOut.mcd_set_1(outCount++, new NumVal(y1));
            if ((turn > angleTolerance || secondLength > maxDelta) && secondLength > minDelta)
            {
                xsOut.mcd_set_1(outCount, new NumVal((x1 + endX) / 2.0));
                ysOut.mcd_set_1(outCount++, new NumVal(NumVal.mcNaN));
            }
        }
        lastX = xs.get_real_mixed(lastIndex);
        lastY = ys.get_real_mixed(lastIndex);
        if ((!oddSegments || istart != 1) && (!evenSegments || istart != 0))
        {
            xsOut.mcd_set_1(outCount, new NumVal(endX));
            ysOut.mcd_set_1(outCount++, new NumVal(endY));
            tailLength = Math.Sqrt((lastX - endX) * (lastX - endX) + (lastY - endY) * (lastY - endY));
            if ((Math.Abs(Math.Atan2(lastY - endY, lastX - endX) - segmentAngle) > angleTolerance || tailLength > maxDelta) && tailLength > minDelta)
            {
                xsOut.mcd_set_1(outCount, new NumVal((endX + lastX) / 2.0));
                ysOut.mcd_set_1(outCount++, new NumVal(NumVal.mcNaN));
            }
        }
        xsOut.mcd_set_1(outCount, new NumVal(lastX));
        ysOut.mcd_set_1(outCount++, new NumVal(lastY));
        for (int j = 0; j < xsOut.Rows; j++)
        {
            if (double.IsNaN(ysOut.get_real_mixed(j)))
            {
                ysOut.set_1(j, ev(F, xsOut.get_1(j) as NumVal));
            }
        }
        xs = xsOut;
        ys = ysOut;
        return outCount;
    }

    private void adaptiveSmoothing(Function F, ref MatVal ys, ref MatVal xs)
    {
        double dmin = 0.0;
        double dmax = 0.0;
        int rows = ys.Rows;
        if (rows < 3)
        {
            return;
        }
        int written = 0;
        int istart = 0;
        do
        {
            dmin_dmax(ys, out dmin, out dmax);
            written = adaptiveSmoothing(F, ref ys, ref xs, dmin, dmax, istart);
        }
        while (istart++ < 3 && written < 2 * rows);
    }

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Release IL: Mathcad leaves the third ys value on the evaluation stack across the first Math.Atan2 call; C# cannot emit a value held on the stack across a statement.")]
    private MatVal EliminateCollinearPoints(ref MatVal xs, ref MatVal ys, double Max_Angle) => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    private void fill_center_pts(Function Fy, Function Fx, MatVal xci, ref MatVal prm, ref MatVal ys, ref MatVal xs)
    {
        MatVal xsOut = MatVal.reserve(xs.Rows + xci.Rows);
        MatVal ysOut = MatVal.reserve(xs.Rows + xci.Rows);
        MatVal prmOut = MatVal.reserve(xs.Rows + xci.Rows);
        int start = 0;
        for (int i = 0; i < xci.Rows; i++)
        {
            int split = (int)xci.get_real_mixed(i);
            for (int j = start; j <= split; j++)
            {
                xsOut.PushRaw(xs.get_real_mixed(j));
                ysOut.PushRaw(ys.get_real_mixed(j));
                prmOut.PushRaw(prm.get_real_mixed(j));
            }
            start = split + 1;
            double left = prm.get_real_mixed(split);
            double right = prm.get_real_mixed(split + 1);
            double mid = (left + right) / 2.0;
            xsOut.PushRaw(ev(Fx, new NumVal(mid)));
            ysOut.PushRaw(ev(Fy, new NumVal(mid)));
            prmOut.PushRaw(mid);
        }
        for (int k = start; k < xs.Rows; k++)
        {
            xsOut.PushRaw(xs.get_real_mixed(k));
            ysOut.PushRaw(ys.get_real_mixed(k));
            prmOut.PushRaw(prm.get_real_mixed(k));
        }
        xs = xsOut;
        ys = ysOut;
        prm = prmOut;
    }

    private MatVal adaptiveParametricSmoothing(MatVal ys, MatVal xs, double dmin, double dmax)
    {
        double angleTolerance = Math.PI / 90.0;
        // Mathcad copies the delta parameters into locals before the body; the Release IL keeps the copies.
        double maxDelta = dmax;
        double minDelta = dmin;
        MatVal indices = MatVal.reserve(xs.Rows);
        int lastIndex = xs.Rows - 1;
        int index = 0;
        for (int i = 0; i < lastIndex / 2; i++)
        {
            double x0 = xs.get_real_mixed(2 * i);
            double x1 = xs.get_real_mixed(2 * i + 1);
            double x2 = xs.get_real_mixed(2 * i + 2);
            double y0 = ys.get_real_mixed(2 * i);
            double y1 = ys.get_real_mixed(2 * i + 1);
            double y2 = ys.get_real_mixed(2 * i + 2);
            double firstAngle = Math.Atan2(y1 - y0, x1 - x0);
            double secondAngle = Math.Atan2(y2 - y1, x2 - x1);
            double turn = Math.Abs(firstAngle - secondAngle);
            double firstLength = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
            double secondLength = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
            if ((turn > angleTolerance || firstLength > maxDelta) && firstLength > minDelta)
            {
                indices.PushRaw(index);
            }
            index++;
            if ((turn > angleTolerance || secondLength > maxDelta) && secondLength > minDelta)
            {
                indices.PushRaw(index);
            }
            index++;
            if (i == lastIndex / 2 - 1 && lastIndex % 2 > 0)
            {
                double x3 = xs.get_real_mixed(lastIndex);
                double y3 = ys.get_real_mixed(lastIndex);
                double tailLength = Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2));
                if ((turn > angleTolerance || tailLength > maxDelta) && tailLength > minDelta)
                {
                    indices.PushRaw(index);
                }
            }
        }
        return indices;
    }

    private MatVal adaptiveParametricSmoothing(MatVal ys, MatVal xs, double dmin, double dmax, int istart)
    {
        double angleTolerance = Math.PI / 180.0;
        // Mathcad copies the delta parameters into locals before the body; the Release IL keeps the copies.
        double maxDelta = dmax;
        double minDelta = dmin;
        MatVal indices = MatVal.reserve(xs.Rows);
        int lastIndex = xs.Rows - 1;
        int index = 0;
        double segmentAngle = 0.0;
        double endX = 0.0;
        double endY = 0.0;
        if (istart % 2 > 0 && lastIndex > 2)
        {
            index++;
            istart = 1;
        }
        else
        {
            istart = 0;
        }
        bool oddSegments = lastIndex % 2 > 0;
        bool evenSegments = lastIndex % 2 == 0;
        int pairCount = lastIndex / 2;
        if (evenSegments && istart == 1)
        {
            pairCount--;
        }
        // Mathcad allocates these tail locals before the loop; the Release IL keeps that slot order.
        double lastX;
        double lastY;
        double tailLength;
        for (int i = 0; i < pairCount; i++)
        {
            double x0 = xs.get_real_mixed(2 * i + istart);
            double x1 = xs.get_real_mixed(2 * i + 1 + istart);
            endX = xs.get_real_mixed(2 * i + 2 + istart);
            double y0 = ys.get_real_mixed(2 * i + istart);
            double y1 = ys.get_real_mixed(2 * i + 1 + istart);
            endY = ys.get_real_mixed(2 * i + 2 + istart);
            double firstAngle = Math.Atan2(y1 - y0, x1 - x0);
            segmentAngle = Math.Atan2(endY - y1, endX - x1);
            double turn = Math.Abs(firstAngle - segmentAngle);
            double firstLength = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
            double secondLength = Math.Sqrt((endX - x1) * (endX - x1) + (endY - y1) * (endY - y1));
            if ((turn > angleTolerance || firstLength > maxDelta) && firstLength > minDelta)
            {
                indices.PushRaw(index);
            }
            index++;
            if ((turn > angleTolerance || secondLength > maxDelta) && secondLength > minDelta)
            {
                indices.PushRaw(index);
            }
            index++;
        }
        if ((oddSegments && istart == 1) || (evenSegments && istart == 0))
        {
            return indices;
        }
        lastX = xs.get_real_mixed(lastIndex);
        lastY = ys.get_real_mixed(lastIndex);
        tailLength = Math.Sqrt((lastX - endX) * (lastX - endX) + (lastY - endY) * (lastY - endY));
        if ((Math.Abs(Math.Atan2(lastY - endY, lastX - endX) - segmentAngle) > angleTolerance || tailLength > maxDelta) && tailLength > minDelta)
        {
            indices.PushRaw(index);
        }
        return indices;
    }

    private void adaptiveParametricSmoothing(Function Fy, Function Fx, RngVal rng, ref MatVal ys, ref MatVal xs)
    {
        double dmin = 0.0;
        double dmax = 0.0;
        int rows = ys.Rows;
        MatVal prm = MatVal.reserve(rng.Rsize);
        for (int i = 0; i < rng.Rsize; i++)
        {
            prm.PushRaw(rng.get(i));
        }
        int istart = 0;
        do
        {
            dmin_dmax(ys, out dmin, out dmax);
            MatVal xci = adaptiveParametricSmoothing(ys, xs, dmin, dmax, istart);
            fill_center_pts(Fy, Fx, xci, ref prm, ref ys, ref xs);
        }
        while (istart++ < 3 && xs.Rows < 2 * rows);
    }
}
