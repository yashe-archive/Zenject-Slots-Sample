using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Defines Cell Matrix for the reels
/// </summary>
[System.Serializable]
public class Cell
{
    public int column /*x*/, row /*y*/;

    public Cell(int column, int row)
    {
        this.row = row;
        this.column = column;
    }

    public static Cell Zero()
    {
        return new Cell(0, 0);
    }

    public static Cell One()
    {
        return new Cell(1, 1);
    }

    public static Cell Up()
    {
        return new Cell(0, 1);
    }

    public static Cell Down()
    {
        return new Cell(0, -1);
    }

    public static Cell Right()
    {
        return new Cell(1, 0);
    }

    public static Cell Left()
    {
        return new Cell(-1, 0);
    }

    public Cell NextColumn()
    {
        return new Cell(column + 1, row);
    }

    public Cell NextRow()
    {
        return new Cell(column, row + 1);
    }

    public Cell PreviousColumn()
    {
        return new Cell(column - 1, row);
    }

    public Cell PreviousRow()
    {
        return new Cell(column, row - 1);
    }

    public static Cell operator +(Cell c1, Cell c2)
    {
        return new Cell(c1.column + c2.column, c1.row + c2.row);
    }

    public static Cell operator -(Cell c1, Cell c2)
    {
        return new Cell(c1.column - c2.column, c1.row - c2.row);
    }

    public static Vector3 operator *(Vector3 v, Cell c)
    {
        return new Vector3(v.x * (float)c.column, v.y * (float)c.row);
    }

    public static bool operator ==(Cell a, Cell b)
    {
        return a.column == b.column && a.row == b.row;
    }
    public static bool operator !=(Cell a, Cell b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        return column == ((Cell)obj).column && row == ((Cell)obj).row;
    }

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString()
    {
        return column + ", " + row;
    }
}
[System.Serializable]
public class CS2DBoolArray
{
    [System.Serializable]
    public struct L2D
    {
        public bool[] l1;

        public bool this[int i]
        {
            get { return l1[i]; }
            set { l1[i] = value; }
        }

    }
    public L2D[] l0;

    public bool this[int c, int r]
    {
        get
        {
            return l0[c][r];
        }
        set
        {
            l0[c][r] = value;
        }
    }
}