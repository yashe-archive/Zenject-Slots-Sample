using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

/// <summary>
/// It handles:
/// - Touch events
/// </summary>
public class OnReelTouch : MonoBehaviour,IPointerDownHandler
{
    [Inject]
    private GameStateManager _gameStateManager;
    [Inject]
    UIManager _uiManager;

    public void OnPointerDown(PointerEventData eventData)
    {
        _uiManager.StartSpining();
    }
}
