using UnityEngine;
using Zenject;

namespace States
{
    /// <summary>
    /// Idle State(Waiting for the play button or screen to be tapped)
    /// It handles:
    /// - Resets the spin and bet buttons state
    /// </summary>
    public class IdleState :  GameStateEntity
    {
        //Referneces
        readonly GameStateManager _gameStateManager;
        readonly AsyncProcessor _asyncProcessor;
        readonly BottomPanel _bottomPanel;

        //Injecting Dependencies
        public IdleState(GameStateManager gameStateManager, AsyncProcessor asyncProcessor,BottomPanel bottomPanel)
        {
            _gameStateManager = gameStateManager;
            _asyncProcessor = asyncProcessor;
            _bottomPanel = bottomPanel;
        }

        public override void Initialize()
        {
            Debug.Log("Idle State Initalized");
        }

        public override void Tick()
        {

        }

        public override void Start()
        {
            Debug.Log("Idle State");
            _bottomPanel.spinAvailable = true;
            _bottomPanel.changeBet = true;
        }

        public override void Dispose()
        {

        }

        /// <summary>
        /// Using factory to create dynamic instance to ensure that dependencies are filled in by zenject.
        /// </summary>
        public class Factory : PlaceholderFactory<IdleState>
        {

        }
    }
}