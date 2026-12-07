using UnityEngine;
using Zenject;
using States;
using System;

/// <summary>
/// Binds Additional Settings required in some GameStates
/// Creates a Asset Menu to customize the data
/// It holds
///  - Referneces to Prespin and Spin WaitingTime Class
///  - Binds the AssetMenu value to their respective class
/// </summary>
[CreateAssetMenu(fileName = "GameSettingsInstaller", menuName = "Installers/GameSettingsInstaller")]
public class GameSettingsInstaller : ScriptableObjectInstaller<GameSettingsInstaller>
{
    public GameStateSettings gameState;

    [Serializable]
    public class GameStateSettings
    {
        public PreSpinState.WaitingTime preSpinSettings;
        public SpinState.WaitTime spinStateSettings;
    }

    public override void InstallBindings()
    {
        Container.BindInstance(gameState.preSpinSettings);
        Container.BindInstance(gameState.spinStateSettings);
    }
}