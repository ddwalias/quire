#nullable disable
#pragma warning disable

using System;
using System.Collections.Generic;
using Quire.Mcd;
using Quire.Mpl.Run;

namespace Quire.Efi;

public partial class ContourUtil
{
    public ContourUtil()
    {
    }

    public int ContourGradient(List<shpPoint3D> cntr, glMesh grid, Function F)
    {
        for (int i = 0; i < cntr.Count - 2; i++)
        {
            shpPoint3D shpPoint3D2 = cntr[i];
            shpPoint3D shpPoint3D3 = cntr[i + 1];
            shpPoint3D shpPoint3D4 = cntr[i + 2];
            double num = shpPoint3D3.X() - shpPoint3D2.X();
            double value = shpPoint3D3.Y() - shpPoint3D2.Y();
            if (Math.Abs(num) < 1E-07 && Math.Abs(value) < 1E-07)
            {
                continue;
            }
            double otherValue = shpPoint3D4.X() - shpPoint3D3.X();
            double nextValue = shpPoint3D4.Y() - shpPoint3D3.Y();
            if ((!(Math.Abs(otherValue) < 1E-07) || !(Math.Abs(nextValue) < 1E-07)) && num * nextValue - value * otherValue > 1E-05)
            {
                get_bisectorX(shpPoint3D2, shpPoint3D3, shpPoint3D4, out var x, out var y);
                double x2 = shpPoint3D3.X() + 0.1 * (x - shpPoint3D3.X());
                double y2 = shpPoint3D3.Y() + 0.1 * (y - shpPoint3D3.Y());
                int currentValue = i - 1;
                if (currentValue < 0)
                {
                    currentValue += cntr.Count;
                }
                shpPoint3D p = cntr[currentValue];
                currentValue = i + 3;
                if (currentValue > cntr.Count - 1)
                {
                    currentValue -= cntr.Count;
                }
                shpPoint3D p2 = cntr[currentValue];
                double calculatedValue = get_nearest_in_vertex_value(p, shpPoint3D2, shpPoint3D3, shpPoint3D4, p2, new shpPoint3D(x2, y2, 0.0), grid);
                double sampleValue = shpPoint3D3.Z();
                if (double.IsNaN(calculatedValue))
                {
                    return -2;
                }
                if (sampleValue > calculatedValue)
                {
                    return -1;
                }
                if (sampleValue < calculatedValue)
                {
                    return 1;
                }
            }
        }
        return -2;
    }

    private void get_bisectorX(shpPoint3D p1, shpPoint3D p2, shpPoint3D p3, out double x, out double y)
    {
        double num = Math.Sqrt((p2.X() - p1.X()) * (p2.X() - p1.X()) + (p2.Y() - p1.Y()) * (p2.Y() - p1.Y()));
        double distance = Math.Sqrt((p3.X() - p2.X()) * (p3.X() - p2.X()) + (p3.Y() - p2.Y()) * (p3.Y() - p2.Y()));
        double otherValue = Math.Sqrt((p3.X() - p1.X()) * (p3.X() - p1.X()) + (p3.Y() - p1.Y()) * (p3.Y() - p1.Y()));
        double value = otherValue / (1.0 + num / distance);
        double nextValue = otherValue - value;
        x = (p3.X() - p1.X()) * nextValue / otherValue + p1.X();
        y = (p3.Y() - p1.Y()) * nextValue / otherValue + p1.Y();
    }

    private int segXseg(shpPoint3D p11, shpPoint3D p12, shpPoint3D p21, shpPoint3D p22, out double h1, out double h2, out double xs, out double ys)
    {
        double num = p12.X() - p11.X();
        double value = p12.Y() - p11.Y();
        double otherValue = p22.X() - p21.X();
        double nextValue = p22.Y() - p21.Y();
        double currentValue = p21.X() - p11.X();
        double calculatedValue = p21.Y() - p11.Y();
        double sampleValue = otherValue * value - nextValue * num;
        h1 = Math.Sqrt(num * num + value * value);
        h2 = Math.Sqrt(otherValue * otherValue + nextValue * nextValue);
        xs = double.NaN;
        ys = double.NaN;
        if (Math.Abs(sampleValue) == 0.0)
        {
            return 0;
        }
        double limitValue = 1.0 / sampleValue;
        double coordinate = (otherValue * calculatedValue - nextValue * currentValue) * limitValue;
        double measurement = (num * calculatedValue - value * currentValue) * limitValue;
        if (coordinate < 0.0 || coordinate > 1.0 || measurement < 0.0 || measurement > 1.0)
        {
            return 0;
        }
        xs = p11.X() + coordinate * num;
        ys = p11.Y() + coordinate * value;
        return 1;
    }

    private double shape_Qd(double s, double t, int node)
    {
        if (node == 0)
        {
            return (1.0 - s) * (1.0 - t) / 4.0;
        }
        if (node == 1)
        {
            return (1.0 + s) * (1.0 - t) / 4.0;
        }
        if (node == 2)
        {
            return (1.0 + s) * (1.0 + t) / 4.0;
        }
        return (1.0 - s) * (1.0 + t) / 4.0;

    }

    public double polyArea(List<shpPoint3D> strip)
    {
        int count = strip.Count;
        double[] array = new double[count + 1];
        double[] array2 = new double[count + 1];
        int num = 0;
        foreach (shpPoint3D item in strip)
        {
            array[num] = item.X();
            array2[num] = item.Y();
            num++;
        }
        array[count] = array[0];
        array2[count] = array2[0];
        double areaSum = 0.0;
        for (int i = 0; i < count; i++)
        {
            areaSum += (array[i + 1] + array[i]) * (array2[i + 1] - array2[i]);
        }
        areaSum *= 0.5;
        return areaSum;
    }

    private double interpGridData(double x, double y, glMesh grid)
    {
        double cellWidth = grid.Rect().Dx / (double)(grid.m_cols - 1);
        double cellHeight = grid.Rect().Dy / (double)(grid.m_rows - 1);
        int col = (int)((x - grid.Rect().xmin) / cellWidth);
        int row = (int)((y - grid.Rect().ymin) / cellHeight);
        if (row == grid.m_rows - 1)
        {
            row--;
        }
        if (col == grid.m_cols - 1)
        {
            col++;
        }
        double[] corners = new double[4];
        corners[0] = grid.Vertex(row, col).Z();
        corners[1] = grid.Vertex(row, col + 1).Z();
        corners[2] = grid.Vertex(row + 1, col + 1).Z();
        corners[3] = grid.Vertex(row + 1, col).Z();
        double originX = grid.Vertex(row, col).X();
        double originY = grid.Vertex(row, col).Y();
        double s = -1.0 + 2.0 * (x - originX) / cellWidth;
        double t = -1.0 + 2.0 * (y - originY) / cellHeight;
        double sum = 0.0;
        for (row = 0; row < 4; row++)
        {
            sum += corners[row] * shape_Qd(s, t, row);
        }
        return sum;
    }

    public void MakeBLoop(LRect3 rect, List<shpPoint3D> strip)
    {
        double edgeTolerance = 1E-07;
        double cornerTolerance = 1E-15;
        shpPoint3D first = strip[0];
        shpPoint3D last = strip[strip.Count - 1];
        double z = last.Z();
        // Each four-term test is grouped in pairs; a flat chain of && leaves the false exits in other places.
        bool onEdges = (Math.Abs(first.X() - rect.xmin) < edgeTolerance && Math.Abs(first.Y() - rect.ymin) < edgeTolerance) && (Math.Abs(last.X() - rect.xmin) < edgeTolerance && Math.Abs(last.Y() - rect.ymax) < edgeTolerance);
        if (onEdges)
        {
            return;
        }
        bool bottomLeftCorner = (Math.Abs(first.Y() - rect.ymin) < cornerTolerance && Math.Abs(first.X() - rect.xmax) < cornerTolerance) && (Math.Abs(last.Y() - rect.ymax) < cornerTolerance && Math.Abs(last.X() - rect.xmin) < cornerTolerance);
        if (bottomLeftCorner)
        {
            shpPoint3D bottomLeft = new shpPoint3D(rect.xmin, rect.ymin, z);
            strip.Add(bottomLeft);
            return;
        }
        bool topRightCorner = (Math.Abs(last.Y() - rect.ymin) < cornerTolerance && Math.Abs(last.X() - rect.xmax) < cornerTolerance) && (Math.Abs(first.Y() - rect.ymax) < cornerTolerance && Math.Abs(first.X() - rect.xmin) < cornerTolerance);
        if (topRightCorner)
        {
            shpPoint3D topRight = new shpPoint3D(rect.xmax, rect.ymax, z);
            strip.Add(topRight);
            return;
        }
        bool topLeftCorner = (Math.Abs(first.Y() - rect.ymin) < cornerTolerance && Math.Abs(first.X() - rect.xmin) < cornerTolerance) && (Math.Abs(last.Y() - rect.ymax) < cornerTolerance && Math.Abs(last.X() - rect.xmax) < cornerTolerance);
        if (topLeftCorner)
        {
            shpPoint3D topLeft = new shpPoint3D(rect.xmin, rect.ymax, z);
            strip.Add(topLeft);
            return;
        }
        bool bottomRightCorner = (Math.Abs(last.Y() - rect.ymin) < cornerTolerance && Math.Abs(last.X() - rect.xmin) < cornerTolerance) && (Math.Abs(first.Y() - rect.ymax) < cornerTolerance && Math.Abs(first.X() - rect.xmax) < cornerTolerance);
        if (bottomRightCorner)
        {
            shpPoint3D bottomRight = new shpPoint3D(rect.xmax, rect.ymin, z);
            strip.Add(bottomRight);
            return;
        }
        bool bottomRightEdge = (Math.Abs(first.Y() - rect.ymin) < edgeTolerance && Math.Abs(last.X() - rect.xmax) < edgeTolerance) || (Math.Abs(last.Y() - rect.ymin) < edgeTolerance && Math.Abs(first.X() - rect.xmax) < edgeTolerance);
        if (bottomRightEdge)
        {
            shpPoint3D edgeBottomRight = new shpPoint3D(rect.xmax, rect.ymin, z);
            strip.Add(edgeBottomRight);
            return;
        }
        bool topRightEdge = (Math.Abs(first.X() - rect.xmax) < edgeTolerance && Math.Abs(last.Y() - rect.ymax) < edgeTolerance) || (Math.Abs(last.X() - rect.xmax) < edgeTolerance && Math.Abs(first.Y() - rect.ymax) < edgeTolerance);
        if (topRightEdge)
        {
            shpPoint3D edgeTopRight = new shpPoint3D(rect.xmax, rect.ymax, z);
            strip.Add(edgeTopRight);
            return;
        }
        bool topLeftEdge = (Math.Abs(first.X() - rect.xmin) < edgeTolerance && Math.Abs(last.Y() - rect.ymax) < edgeTolerance) || (Math.Abs(last.X() - rect.xmin) < edgeTolerance && Math.Abs(first.Y() - rect.ymax) < edgeTolerance);
        if (topLeftEdge)
        {
            shpPoint3D edgeTopLeft = new shpPoint3D(rect.xmin, rect.ymax, z);
            strip.Add(edgeTopLeft);
            return;
        }
        bool bottomLeftEdge = (Math.Abs(first.X() - rect.xmin) < edgeTolerance && Math.Abs(last.Y() - rect.ymin) < edgeTolerance) || (Math.Abs(last.X() - rect.xmin) < edgeTolerance && Math.Abs(first.Y() - rect.ymin) < edgeTolerance);
        if (bottomLeftEdge)
        {
            shpPoint3D edgeBottomLeft = new shpPoint3D(rect.xmin, rect.ymin, z);
            strip.Add(edgeBottomLeft);
            return;
        }
        bool spansYMinToYMax = Math.Abs(first.Y() - rect.ymin) < edgeTolerance && Math.Abs(last.Y() - rect.ymax) < edgeTolerance;
        if (spansYMinToYMax)
        {
            shpPoint3D leftTop = new shpPoint3D(rect.xmin, rect.ymax, z);
            strip.Add(leftTop);
            shpPoint3D leftBottom = new shpPoint3D(rect.xmin, rect.ymin, z);
            strip.Add(leftBottom);
            return;
        }
        bool spansYMaxToYMin = Math.Abs(last.Y() - rect.ymin) < edgeTolerance && Math.Abs(first.Y() - rect.ymax) < edgeTolerance;
        if (spansYMaxToYMin)
        {
            shpPoint3D rightBottom = new shpPoint3D(rect.xmax, rect.ymin, z);
            strip.Add(rightBottom);
            shpPoint3D rightTop = new shpPoint3D(rect.xmax, rect.ymax, z);
            strip.Add(rightTop);
            return;
        }
        bool spansXMinToXMax = Math.Abs(first.X() - rect.xmin) < edgeTolerance && Math.Abs(last.X() - rect.xmax) < edgeTolerance;
        if (spansXMinToXMax)
        {
            shpPoint3D topRightPoint = new shpPoint3D(rect.xmax, rect.ymax, z);
            strip.Add(topRightPoint);
            shpPoint3D topLeftPoint = new shpPoint3D(rect.xmin, rect.ymax, z);
            strip.Add(topLeftPoint);
            return;
        }
        bool spansXMaxToXMin = Math.Abs(last.X() - rect.xmin) < edgeTolerance && Math.Abs(first.X() - rect.xmax) < edgeTolerance;
        if (spansXMaxToXMin)
        {
            shpPoint3D bottomLeftPoint = new shpPoint3D(rect.xmin, rect.ymin, z);
            strip.Add(bottomLeftPoint);
            shpPoint3D bottomRightPoint = new shpPoint3D(rect.xmax, rect.ymin, z);
            strip.Add(bottomRightPoint);
        }
    }

    public NumVal BGpoint(List<List<shpPoint3D>> allcontours, List<int> bCntrIdx, LRect3 rect)
    {
        if (bCntrIdx.Count == 0)
        {
            return new NumVal(rect.xmin, 1.0);
        }
        double tolerance = 0.0001;
        List<double[]> list = new List<double[]>();
        int side = 1;
        double edge = rect.ymin;
        while (true)
        {
            // Mathcad tests the sides with an if chain, not a switch table; the Release IL keeps that shape.
            if (side == 2)
            {
                edge = rect.ymax;
            }
            else if (side == 3)
            {
                edge = rect.xmin;
            }
            else if (side == 4)
            {
                edge = rect.xmax;
            }
            list.Clear();
            foreach (int item in bCntrIdx)
            {
                double start;
                double end;
                double startEdge;
                double endEdge;
                List<shpPoint3D> contour = allcontours[item];
                if (side < 3)
                {
                    start = contour[0].X();
                    end = contour[contour.Count - 1].X();
                    startEdge = contour[0].Y();
                    endEdge = contour[contour.Count - 1].Y();
                }
                else
                {
                    start = contour[0].Y();
                    end = contour[contour.Count - 1].Y();
                    startEdge = contour[0].X();
                    endEdge = contour[contour.Count - 1].X();
                }
                if (Math.Abs(startEdge - edge) < tolerance || Math.Abs(endEdge - edge) < tolerance)
                {
                    if (start < end)
                    {
                        list.Add(new double[2] { start, -1.0 });
                        list.Add(new double[2] { end, 1.0 });
                    }
                    else
                    {
                        list.Add(new double[2] { end, -1.0 });
                        list.Add(new double[2] { start, 1.0 });
                    }
                }
            }
            if (list.Count == 0 && ++side <= 4)
            {
                continue;
            }
            if (list.Count == 0)
            {
                return new NumVal(rect.xmin, 1.0);
            }
            list.Sort(new BCntrComparer());
            double position = 0.0;
            bool found = false;
            for (int i = 0; i < list.Count - 1; i++)
            {
                double[] current = list[i];
                double[] third = list[2];
                if (current[1] > 0.0 && third[1] < 0.0)
                {
                    found = true;
                    position = (current[0] + third[0]) / 2.0;
                    break;
                }
            }
            if (!found)
            {
                found = true;
                double[] first = list[0];
                double[] last = list[list.Count - 1];
                if (side < 3 && first[0] > rect.xmin)
                {
                    position = (first[0] + rect.xmin) / 2.0;
                }
                else if (side > 2 && first[0] > rect.ymin)
                {
                    position = (first[0] + rect.ymin) / 2.0;
                }
                else if (side < 3 && last[0] < rect.xmax)
                {
                    position = (last[0] + rect.xmax) / 2.0;
                }
                else if (side > 2 && first[0] < rect.ymax)
                {
                    position = (last[0] + rect.ymax) / 2.0;
                }
                else
                {
                    found = false;
                }
            }
            if (found)
            {
                return new NumVal(position, side);
            }
            if (++side > 4)
            {
                break;
            }
        }
        return new NumVal(double.NaN);
    }

    private double get_nearest_in_vertex_value(shpPoint3D p0, shpPoint3D p1, shpPoint3D p2, shpPoint3D p3, shpPoint3D p4, shpPoint3D pi, glMesh grid)
    {
        double cellWidth = grid.Rect().Dx / (double)(grid.m_cols - 1);
        double cellHeight = grid.Rect().Dy / (double)(grid.m_rows - 1);
        int col = (int)((pi.X() - grid.Rect().xmin) / cellWidth);
        int row = (int)((pi.Y() - grid.Rect().ymin) / cellHeight);
        if (row == grid.m_rows - 1)
        {
            row--;
        }
        if (col == grid.m_cols - 1)
        {
            col++;
        }
        double h;
        double h2;
        double xs;
        double ys;
        shpPoint3D probe = new shpPoint3D(grid.Vertex(row, col).X() + cellWidth / 2.0, grid.Vertex(row, col).Y() + cellHeight / 2.0, 0.0);
        if (segXseg(probe, pi, p0, p1, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p1, p2, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p2, p3, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p3, p4, out h, out h2, out xs, out ys) == 0)
        {
            return (grid.Vertex(row, col).Z() + grid.Vertex(row, col + 1).Z() + grid.Vertex(row + 1, col + 1).Z() + grid.Vertex(row + 1, col).Z()) / 4.0;
        }
        double nearest = double.NaN;
        double nearestDistance = grid.Rect().Dx + grid.Rect().Dy;
        if (segXseg(grid.Vertex(row, col), pi, p0, p1, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row, col), pi, p1, p2, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row, col), pi, p2, p3, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row, col), pi, p3, p4, out h, out h2, out xs, out ys) == 0)
        {
            nearest = grid.Vertex(row, col).Z();
            nearestDistance = h;
        }
        if (segXseg(grid.Vertex(row, col + 1), pi, p0, p1, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row, col + 1), pi, p1, p2, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row, col + 1), pi, p2, p3, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row, col + 1), pi, p3, p4, out h, out h2, out xs, out ys) == 0 && h < nearestDistance)
        {
            nearestDistance = h;
            nearest = grid.Vertex(row, col + 1).Z();
        }
        if (segXseg(grid.Vertex(row + 1, col + 1), pi, p0, p1, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row + 1, col + 1), pi, p1, p2, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row + 1, col + 1), pi, p2, p3, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row + 1, col + 1), pi, p3, p4, out h, out h2, out xs, out ys) == 0 && h < nearestDistance)
        {
            nearestDistance = h;
            nearest = grid.Vertex(row + 1, col + 1).Z();
        }
        if (segXseg(grid.Vertex(row + 1, col), pi, p0, p1, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row + 1, col), pi, p1, p2, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row + 1, col), pi, p2, p3, out h, out h2, out xs, out ys) == 0 && segXseg(grid.Vertex(row + 1, col), pi, p3, p4, out h, out h2, out xs, out ys) == 0 && h < nearestDistance)
        {
            nearestDistance = h;
            nearest = grid.Vertex(row + 1, col).Z();
        }
        if (double.IsNaN(nearest))
        {
            probe = new shpPoint3D(grid.Vertex(row, col).X() + cellWidth / 100.0, grid.Vertex(row, col).Y() + cellHeight / 100.0, 0.0);
            if (segXseg(probe, pi, p0, p1, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p1, p2, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p2, p3, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p3, p4, out h, out h2, out xs, out ys) == 0)
            {
                return grid.Vertex(row, col).Z();
            }
            probe = new shpPoint3D(grid.Vertex(row, col + 1).X() - cellWidth / 100.0, grid.Vertex(row, col + 1).Y() + cellHeight / 100.0, 0.0);
            if (segXseg(probe, pi, p0, p1, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p1, p2, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p2, p3, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p3, p4, out h, out h2, out xs, out ys) == 0)
            {
                return grid.Vertex(row, col + 1).Z();
            }
            probe = new shpPoint3D(grid.Vertex(row + 1, col + 1).X() - cellWidth / 100.0, grid.Vertex(row + 1, col + 1).Y() - cellHeight / 100.0, 0.0);
            if (segXseg(probe, pi, p0, p1, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p1, p2, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p2, p3, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p3, p4, out h, out h2, out xs, out ys) == 0)
            {
                return grid.Vertex(row + 1, col + 1).Z();
            }
            probe = new shpPoint3D(grid.Vertex(row + 1, col).X() + cellWidth / 100.0, grid.Vertex(row + 1, col).Y() - cellHeight / 100.0, 0.0);
            if (segXseg(probe, pi, p0, p1, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p1, p2, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p2, p3, out h, out h2, out xs, out ys) == 0 && segXseg(probe, pi, p3, p4, out h, out h2, out xs, out ys) == 0)
            {
                return grid.Vertex(row + 1, col).Z();
            }
            return double.NaN;
        }
        return nearest;
    }
}
