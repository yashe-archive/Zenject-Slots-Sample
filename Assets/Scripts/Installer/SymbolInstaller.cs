using UnityEngine;
using Zenject;

/// <summary>
/// Binds all Symbol Dependencies
/// It handles
/// - Binding all Symbol Data to ISymbolData
/// - Binding FLSymbolFactory to FLSymbol for object creation
/// It holds
/// - Symbol Prefab used for creating the the symbol
///Any additional symbols
///  * Needs to be bound by this extension of this class
/// </summary>
public class SymbolInstaller : MonoInstaller
{
    [SerializeField]
    GameObject Symbol;

    public override void InstallBindings()
    {
        InstallSymbol();
    }


    public void InstallSymbol()
    {
        Container.BindInterfacesAndSelfTo<SymbolMI1>().AsSingle();
        Container.BindInterfacesAndSelfTo<SymbolMI2>().AsSingle();
        Container.BindInterfacesAndSelfTo<SymbolMI3>().AsSingle();
        Container.BindInterfacesAndSelfTo<SymbolMI4>().AsSingle();
        Container.BindInterfacesAndSelfTo<SymbolMI5>().AsSingle();

        Container.BindInterfacesAndSelfTo<SymbolMA1>().AsSingle();
        Container.BindInterfacesAndSelfTo<SymbolMA2>().AsSingle();
        Container.BindInterfacesAndSelfTo<SymbolMA3>().AsSingle();
        Container.BindInterfacesAndSelfTo<SymbolMA4>().AsSingle();

        Container.BindInterfacesAndSelfTo<SymbolScatter>().AsSingle();
        Container.BindInterfacesAndSelfTo<SymbolWild>().AsSingle();

        Container.BindFactory<LPSymbol, LPSymbol.Factory>().FromSubContainerResolve().ByNewContextPrefab(Symbol);
    }

}