using Zenject;
using UnityEngine;
using System;
using System.Collections;

namespace States
{
    /// <summary>
    /// Spin State(Reels Spining State)
    /// </summary>
    public class SpinState : GameStateEntity
    {
        //References
        readonly GameStateManager _gameStateManager;
        readonly AsyncProcessor _asyncProcessor;
        readonly WaitTime _waitTime;
        readonly LostPrincessReelManager _reelsManager;

        //Injecting Dependencies
        public SpinState(GameStateManager gameStateManager, WaitTime waitTime, AsyncProcessor asyncProcessor, LostPrincessReelManager reelsManager)
        {
            _gameStateManager = gameStateManager;
            _asyncProcessor = asyncProcessor;
            _waitTime = waitTime;
            _reelsManager = reelsManager;
        }

        public override void Initialize()
        {
            //Debug.Log("Spin State Initalized");
        }

        //Start Spining 
        public override void Start()
        {
            Debug.Log("SpinState Started");
            _reelsManager.canSpin = true;
            _reelsManager.Spin(() =>
            {
                _asyncProcessor.StartCoroutine(WaitForResponse());
            });
        }

        public override void Tick()
        {

        }

        /// <summary>
        /// Switch to Collection State
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitForResponse()
        {
            _reelsManager.enabled = false;
            _reelsManager.canSpin = false;
            _gameStateManager.ChangeState(GameState.Collect);
            yield break;
        }

        public override void Dispose()
        {
            Debug.Log("Spin State Disposed");
        }

        //Temporary(No Server Response)
        [Serializable]
        public class WaitTime
        {
            public float waitingTime;
        }

        /// <summary>
        /// Using factory to create dynamic instance to ensure that dependencies are filled in by zenject.
        /// </summary>
        public class Factory : PlaceholderFactory<SpinState>
        {

        }
    }
}