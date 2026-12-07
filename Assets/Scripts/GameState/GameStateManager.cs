using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

/// <summary>
/// Handles the state of the game (including Idle to Prespin etc) 
/// It contains
/// - Refernces to the GameStateFactory class and GameStateEntity Class
/// </summary>
public class GameStateManager : MonoBehaviour
{
    private GameStateFactory _gameStateFactory;

    private GameStateEntity _gameState = null;

    [SerializeField]
    internal GameState _currentGameState;

    [SerializeField]
    internal GameState _previousGameState;

    //Zenject Call to get GameStateFactory Reference 
    [Inject]
    public void Construct(GameStateFactory gameStateFactory)
    {
        _gameStateFactory = gameStateFactory;
    }

    private void Start()
    {
        ChangeState(GameState.Initialize);
    }

    /// <summary>
    /// Changes the Game State
    /// </summary>
    /// <param name="state"></param>
    internal void ChangeState(GameState state)
    {
        if(_gameState != null)
        {
            _gameState.Dispose();
            _gameState = null;
        }

        _previousGameState = _currentGameState;
        _currentGameState = state;

        _gameState = _gameStateFactory.CreateState(state);
        _gameState.Start();

    }
}
