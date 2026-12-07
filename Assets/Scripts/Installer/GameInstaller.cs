using Zenject;
using States;

/// <summary>
/// Binds all GameState releated dependencies
/// It handles
/// - Binding all the current GameStates with their respective Factories
/// - Binds AsyncProcessor Refernces
///
/// Note:
/// Any additional GameState Binding
///  * Needs to be handled by this extension of this class
/// </summary>
public class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        InstallGameManager();
        InstallMisc();
    }

    private void InstallGameManager()
    {
        Container.Bind<GameStateFactory>().AsSingle();

        Container.BindInterfacesAndSelfTo<InitializationState>().AsSingle();
        Container.BindInterfacesAndSelfTo<IdleState>().AsSingle();
        Container.BindInterfacesAndSelfTo<PreSpinState>().AsSingle();
        Container.BindInterfacesAndSelfTo<SpinState>().AsSingle();
        Container.BindInterfacesAndSelfTo<TransitionState>().AsSingle();
        Container.BindInterfacesAndSelfTo<CollectState>().AsSingle();

        Container.BindFactory<InitializationState, InitializationState.Factory>().WhenInjectedInto<GameStateFactory>();
        Container.BindFactory<IdleState, IdleState.Factory>().WhenInjectedInto<GameStateFactory>();
        Container.BindFactory<PreSpinState, PreSpinState.Factory>().WhenInjectedInto<GameStateFactory>();
        Container.BindFactory<SpinState, SpinState.Factory>().WhenInjectedInto<GameStateFactory>();
        Container.BindFactory<TransitionState, TransitionState.Factory>().WhenInjectedInto<GameStateFactory>();
        Container.BindFactory<CollectState, CollectState.Factory>().WhenInjectedInto<GameStateFactory>();
    }

    private void InstallMisc()
    {
        Container.Bind<AsyncProcessor>().FromNewComponentOnNewGameObject().AsSingle();
    }
}