using System;
using UnityEngine;
using Zenject;

/// <summary>
/// Symbol Call for Symbol Scatter
/// </summary>
public class SymbolScatter : ISymbolData
{
    public Setup _setup;

    [Inject]
    public SymbolScatter(Setup setup)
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
            return SymbolType.SymbolScatter;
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
