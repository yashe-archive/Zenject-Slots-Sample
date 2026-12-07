using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Zenject;

/// <summary>
/// Symbol Class for Symbol MA1
/// </summary>
public class SymbolMA1 : ISymbolData
{
    public Setup _setup;

    [Inject]
    public SymbolMA1(Setup setup)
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
            return SymbolType.SymbolMA1;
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
