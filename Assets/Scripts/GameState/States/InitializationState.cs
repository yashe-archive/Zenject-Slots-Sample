using UnityEngine;
using Zenject;

namespace States
{
    /// <summary>
    /// Initalization State(Base State for prerequisites before game start)
    /// </summary>
    public class InitializationState :  GameStateEntity
    {
        //Referneces
        readonly GameStateManager _gameStateManager;

        //Injecting Dependencies
        public InitializationState(GameStateManager gameStateManager)
        {
            _gameStateManager = gameStateManager;
        }

        public override void Initialize()
        {
            Debug.Log("States Initalized");
        }

        public override void Tick()
        {

        }

        public override void Start()
        {
            //Change to Idle State when ready
            _gameStateManager.ChangeState(GameState.Idle);
        }

        public override void Dispose()
        {

        }

        /// <summary>
        /// Using factory to create dynamic instance to ensure that dependencies are filled in by zenject.
        /// </summary>
        public class Factory : PlaceholderFactory<InitializationState>
        {

        }
    }
}