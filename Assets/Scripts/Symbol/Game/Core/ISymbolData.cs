using System.Collections;
using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Base Symbol Data Class
/// It holds
///  - Symbols will be handled by this.
///  - For now it has
///    * Symbol MA1
///    * Symbol MA2
///    * Symbol MA3
///    * Symbol MA4
///    * Symbol MI1
///    * Symbol MI2
///    * Symbol MI3
///    * Symbol MI4
///    * Symbol MI5
///    * Symbol Scatter
///    * Symbol Wild.
///
/// Note:
/// Any additional symbols
///  * Needs to be handled by this extension of this class
/// </summary>
public interface ISymbolData
{
    /// <summary>
    /// Gets sprite refernce for the image to be shown
    /// </summary>
	Sprite SpriteReference
    {
        get;
    }

    /// <summary>
    /// Gets the type of Symbol
    /// </summary>
    SymbolType SymbolType
    {
        get;
    }

    /// <summary>
    /// Gets the paytable info
    /// </summary>
    CSRule Rule
    {
        get;
        set;
    }

    /// <summary>
    /// Gets the Animation Data
    /// </summary>
    AnimationData AnimationData
    {
        get;
    }

}

/// <summary>
/// Base Class for the paytable info
/// </summary>
[Serializable]
public class CSRule
{
    public List<int> reward;
    public bool substitutesForWild = true;


    public float Win(int matchCount)
    {
        if (reward.Count == 0 || matchCount <= 0) return 1f;
        return reward[Mathf.Min(matchCount, reward.Count) - 1];
    }
}

/// <summary>
/// Base class for the animation data
/// </summary>
[Serializable]
public class AnimationData
{
    public Sprite[] frames;
    public float duration;
    public float delay;
}
