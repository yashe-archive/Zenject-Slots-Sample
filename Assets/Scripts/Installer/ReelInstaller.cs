using UnityEngine;
using Zenject;

/// <summary>
/// Binds all Reel dependencies
/// It holds
///  - Reel Prefab required to create reels
///  - Binds the Factory class to ReelBase class
/// </summary>
public class ReelInstaller : MonoInstaller
{
    [SerializeField]
    GameObject reel;

    public override void InstallBindings()
    {
        Container.BindFactory<ReelBase, ReelBase.Factory>().FromSubContainerResolve().ByNewContextPrefab(reel);
    }
}