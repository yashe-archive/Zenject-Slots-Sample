using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Base Class for paylines
/// - Creates configuarable payline assets
/// It holds
/// - Payline Sprite
/// - Symbols Hit Position info(2D matrix postions(Column wise))
/// </summary>
[CreateAssetMenu(fileName = "Line", menuName = "Game/Game/Line")]
public class CSLine : ScriptableObject
{
    public int number;
    public Sprite sprite;
    public List<Cell> line;
    public int count
    {
        get
        {
            if (line == null)
                return 0;
            return line.Count;
        }
    }

    public Cell this[int index]
    {
        get
        {
            return line[index];
        }
        set
        {
            line[index] = value;
        }
    }
}