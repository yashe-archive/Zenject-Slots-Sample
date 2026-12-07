using System;
using System.Collections;
using UnityEngine;
using Zenject;

namespace States
{
    /// <summary>
    /// Collection State(Reward Collection)
    /// It Handles:
    /// - Checking for Paylines
    /// - Checking for Expand Wild
    /// </summary>
    public class CollectState : GameStateEntity
    {
        //Refernces
        readonly GameStateManager _gameStateManager;
        readonly AsyncProcessor _asyncProcessor;
        readonly ExpandWild _expandWild;
        readonly LostPrincessReelManager _reelsManager;
        readonly BottomPanel _bottomPanel;

        //Injecting Dependencies 
        public CollectState(GameStateManager gameStateManager, AsyncProcessor asyncProcessor, ExpandWild expandWild
            , LostPrincessReelManager reelsManager, BottomPanel bottomPanel)
        {
            _gameStateManager = gameStateManager;
            _asyncProcessor = asyncProcessor;
            _expandWild = expandWild;
            _reelsManager = reelsManager;
            _bottomPanel = bottomPanel;
        }

        public override void Initialize()
        {

        }

        public override void Tick()
        {

        }

        public override void Start()
        {
            Debug.Log("CollectState Started");
            _expandWild.CheckExpandWild(() =>
            {
                _reelsManager.FindPayLines();
                _asyncProcessor.StartCoroutine(SwitchToIdleState());
            });
        }

        public override void Dispose()
        {

        }

        private IEnumerator SwitchToIdleState()
        {
            _gameStateManager.ChangeState(GameState.Idle);
            yield break;
        }

        /// <summary>
        /// Using factory to create dynamic instance to ensure that dependencies are filled in by zenject.
        /// </summary>
        public class Factory : PlaceholderFactory<CollectState>
        {

        }
    }
}