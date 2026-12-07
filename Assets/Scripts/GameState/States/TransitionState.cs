using Zenject;

namespace States
{
    /// <summary>
    /// Transition State (Transition to Bonus Game)
    /// </summary>
    public class TransitionState : GameStateEntity
    {
        //References
        readonly GameStateManager _gameStateManager;
        readonly AsyncProcessor _asyncProcessor;

        //Injecting Dependencies
        public TransitionState(GameStateManager gameStateManager, AsyncProcessor asyncProcessor)
        {
            _gameStateManager = gameStateManager;
            _asyncProcessor = asyncProcessor;
        }

        public override void Initialize()
        {

        }

        public override void Tick()
        {

        }

        public override void Start()
        {

        }

        public override void Dispose()
        {

        }

        /// <summary>
        /// Using factory to create dynamic instance to ensure that dependencies are filled in by zenject.
        /// </summary>
        public class Factory : PlaceholderFactory<TransitionState>
        {

        }
    }
}