using ModestTree;
using States;

/// <summary>
/// Enum for Game States
/// </summary>
internal enum GameState
{
    Initialize,
    Idle,
    PreSpin,
    Spin,
    Transition,
    Collect
}

/// <summary>
/// Handles the creation of Game States
/// It holds
/// - References to all GameState Factories
/// 
/// Note:
/// Any additional game state
///  * Needs to add the factory reference to this class
///  * Needs to add the Game State to the enum GameState
/// </summary>
public class GameStateFactory
{
    //References
    private readonly InitializationState.Factory _initializationFactory;
    private readonly IdleState.Factory _idleFactory;
    private readonly PreSpinState.Factory _preSpinFactory;
    private readonly SpinState.Factory _spinFactory;
    private readonly CollectState.Factory _collectionFactory;
    private readonly TransitionState.Factory _transistionState;

    //Injecting Dependencies
    public GameStateFactory(InitializationState.Factory initalizationFactory,
                            IdleState.Factory idleFactory,
                            PreSpinState.Factory preSpinFactory,
                            SpinState.Factory spinFactory,
                            CollectState.Factory collectionFactory,
                            TransitionState.Factory transistionState)
    {
        _initializationFactory = initalizationFactory;
        _idleFactory = idleFactory;
        _preSpinFactory = preSpinFactory;
        _spinFactory = spinFactory;
        _collectionFactory = collectionFactory;
        _transistionState = transistionState;
    }

    /// <summary>
    /// Returns the specified GameState
    /// </summary>
    /// <param name="gameState"></param>
    /// <returns></returns>
    internal GameStateEntity CreateState(GameState gameState)
    {
        switch(gameState)
        {
            case GameState.Initialize: return _initializationFactory.Create();
            case GameState.Idle: return _idleFactory.Create();
            case GameState.PreSpin: return _preSpinFactory.Create();
            case GameState.Spin: return _spinFactory.Create();
            case GameState.Transition:return _transistionState.Create();
            case GameState.Collect: return _collectionFactory.Create();
        }
        throw Assert.CreateException("State doesn't exsits");
    }
}
