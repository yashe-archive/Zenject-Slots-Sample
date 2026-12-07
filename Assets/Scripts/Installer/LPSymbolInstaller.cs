using System;
using UnityEngine;
using Zenject;

/// <summary>
/// Binds all symbol Data to respective symbols
/// Creates a Asset Menu to customize the data
/// It holds
/// - Setup class references for all symbol types
/// - Binds AssetMenu data to their respective symbols
///
/// Note:
/// Any additional symbols data linking
///  * Needs to be handled by this extension of this class
/// </summary>
[CreateAssetMenu(fileName = "LPSymbolInstaller", menuName = "Installers/LPSymbolInstaller")]
public class LPSymbolInstaller : ScriptableObjectInstaller<LPSymbolInstaller>
{
    public SymbolSetup symbolSetup;

    [Serializable]
    public class SymbolSetup
    {
        public SymbolMA1.Setup SymbolMA1Setup;
        public SymbolMA2.Setup SymbolMA2Setup;
        public SymbolMA3.Setup SymbolMA3Setup;
        public SymbolMA4.Setup SymbolMA4Setup;

        public SymbolMI1.Setup SymbolMI1Setup;
        public SymbolMI2.Setup SymbolMI2Setup;
        public SymbolMI3.Setup SymbolMI3Setup;
        public SymbolMI4.Setup SymbolMI4Setup;
        public SymbolMI5.Setup SymbolMI5Setup;

        public SymbolScatter.Setup SymbolScatterSetup;
        public SymbolWild.Setup SymbolWildSetup;

    }
    
    public override void InstallBindings()
    {
        Container.BindInstance(symbolSetup.SymbolMA1Setup);
        Container.BindInstance(symbolSetup.SymbolMA2Setup);
        Container.BindInstance(symbolSetup.SymbolMA3Setup);
        Container.BindInstance(symbolSetup.SymbolMA4Setup);

        Container.BindInstance(symbolSetup.SymbolMI1Setup);
        Container.BindInstance(symbolSetup.SymbolMI2Setup);
        Container.BindInstance(symbolSetup.SymbolMI3Setup);
        Container.BindInstance(symbolSetup.SymbolMI4Setup);
        Container.BindInstance(symbolSetup.SymbolMI5Setup);

        Container.BindInstance(symbolSetup.SymbolScatterSetup);
        Container.BindInstance(symbolSetup.SymbolWildSetup);
    }
}
