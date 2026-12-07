using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

/// <summary>
/// This class handles the cheat logic
/// </summary>
public class CheatScript : MonoBehaviour
{
    public List<Dropdown> symbols;
    internal List<string> symbolTypes = new List<string>();
    internal bool useCheat = false;
    [SerializeField] private GameObject helpScreen;
    private LostPrincessReelManager _reelManager;
    private UIManager _uiManager;

    [Inject]
    public void Constructor(LostPrincessReelManager reelManager, UIManager uiManager)
    {
        _reelManager = reelManager;
        _uiManager = uiManager;
    }

    public void Cheat()
    {
        useCheat = true;
        symbolTypes.Clear();
        helpScreen.SetActive(false);
        for(var i =0; i<15; i++)
        {
            symbolTypes.Add(symbols[i].captionText.text);
        }
        _reelManager.suppliedResult = symbolTypes;
        _uiManager.StartSpining();
    }
}
