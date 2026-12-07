using Zenject;
using System;
using UnityEngine;
using System.Collections;

namespace States
{
    /// <summary>
    /// PreSpin State(During SpinPlay server request and the SpinResponse response)
    /// It handles:
    /// - Communication with server for symbol data
    /// - Checking for balance before initating the spin
    /// - Stopping any existing payline animation
    /// </summary>
    public class PreSpinState : GameStateEntity
    {
        //Refernces 
        readonly WaitingTime _waitingTime;
        readonly GameStateManager _gameStateManager;
        readonly AsyncProcessor _asyncProcessor;

        readonly LostPrincessReelManager _reelsManager;
        readonly ReelsAnimation _reelAnimation;
        readonly BottomPanel _bottomPanel;
        readonly CheatScript _cheatScript;
        readonly ErrorHandler _errorHandler;
        readonly SpinWheelManager _spinWheelManager;
        //Injecting Dependencies
        public PreSpinState(GameStateManager gameStateManager, WaitingTime waitingTime, AsyncProcessor asyncProcessor
            , LostPrincessReelManager reelsManager, ReelsAnimation reelsAnimation, BottomPanel bottomPanel,CheatScript cheatScript, 
            ErrorHandler errorHandler, SpinWheelManager spinWheelManager)
        {
            _waitingTime = waitingTime;
            _gameStateManager = gameStateManager;
            _asyncProcessor = asyncProcessor;
            _reelsManager = reelsManager;
            _reelAnimation = reelsAnimation;
            _bottomPanel = bottomPanel;
            _cheatScript = cheatScript;
            _errorHandler = errorHandler;
            _spinWheelManager = spinWheelManager;
        }

        public override void Initialize()
        {
            _reelsManager.FreeGameValueChangedEvent += FreeGameStatus;
        }

        public override void Tick()
        {

        }

        public override void Start()
        {
            Debug.Log("PreSpin Started");
            if (_reelsManager.freeGame)
            {
                _spinWheelManager.TurnWheel();
                _bottomPanel.spinAvailable = false;
                _bottomPanel.changeBet = false;
                return;
            }
            _reelAnimation.StopAnimatePlayLines();
            _bottomPanel.win = 0;
            _bottomPanel.winLabel.text = "";
            if (_bottomPanel.CanSpin && !_reelsManager.freeGame)
            {
                _bottomPanel._coinPanel.Add(-_bottomPanel.totalBet, false);
                _bottomPanel.spinAvailable = false;
                _bottomPanel.changeBet = false;
            }
            else
            {
                _errorHandler.ShowErrorPopup(ErrorCode.BalanceNotSufficent);
                _gameStateManager.ChangeState(GameState.Idle);
                return;
            }

            _asyncProcessor.StartCoroutine(WaitForResponse());
        }

        public override void Dispose()
        {
            _reelsManager.FreeGameValueChangedEvent -= FreeGameStatus;

        }


        private void FreeGameStatus(bool obj)
        {
            if (!obj)
                _gameStateManager.ChangeState(GameState.Idle);
        }

        private IEnumerator WaitForResponse()
        {
            if(_cheatScript.useCheat)
            {
                _gameStateManager.ChangeState(GameState.Spin);
                _cheatScript.useCheat = false;
                yield break;
            }
            yield return _asyncProcessor.StartCoroutine(BackendHttpsCalls.GetSymbolArray(data =>
            {
                if (data == null)
                {
                    _errorHandler.ShowErrorPopup(ErrorCode.NullError);
                    _bottomPanel._coinPanel.Add(_bottomPanel.totalBet, false);
                    _gameStateManager.ChangeState(GameState.Idle);
                }
                else
                {
                    //DATA IS A LIST<STRING>
                    _reelsManager.suppliedResult = data;
                    //Change State To SpinState when we get server response
                    Debug.Log("Switching to Spin State");
                    _gameStateManager.ChangeState(GameState.Spin);
                }
            }));

            //TODO: Error Message
        }
        
        [Serializable]
        public class WaitingTime
        {
            public float waitingTime;
        }

        /// <summary>
        /// Using factory to create dynamic instance to ensure that dependencies are filled in by zenject.
        /// </summary>
        public class Factory : PlaceholderFactory<PreSpinState>
        {

        }
    }
}