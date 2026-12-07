using System;
using UnityEngine;
using Zenject;

/// <summary>
/// Symbol Class for Symbol MA4
/// </summary>
public class SymbolMA4 : ISymbolData
{
    public Setup _setup;

    [Inject]
    public SymbolMA4(Setup setup)
    {
        _setup = setup;
    }

    public Sprite SpriteReference
    {
        get
        {
            return _setup.sprite;
        }
    }

    public SymbolType SymbolType
    {
        get
        {
            return SymbolType.SymbolMA4;
        }
    }

    public CSRule Rule
    {
        get
        {
            return _setup.csRule;
        }
        set
        {

        }
    }

    public AnimationData AnimationData
    {
        get
        {
            return _setup.animationData;
        }
    }
    /// <summary>
    /// Setup Class 
    /// </summary>
    [Serializable]
    public class Setup
    {
        public Sprite sprite;
        public CSRule csRule;
        public AnimationData animationData;
    }
}
