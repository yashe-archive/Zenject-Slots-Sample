using System;
using UnityEngine;
using Zenject;

/// <summary>
/// Symbol Class for Symbol MI3
/// </summary>
public class SymbolMI3 : ISymbolData
{
    public Setup _setup;

    [Inject]
    public SymbolMI3(Setup setup)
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
            return SymbolType.SymbolMI3;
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
