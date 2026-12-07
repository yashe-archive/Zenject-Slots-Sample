using System;
using UnityEngine;
using Zenject;

/// <summary>
/// Symbol Class for Symbol MI5
/// </summary>
public class SymbolMI5 : ISymbolData
{
    public Setup _setup;

    [Inject]
    public SymbolMI5(Setup setup)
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
            return SymbolType.SymbolMI5;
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
        set
        {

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
