using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using SymbolFormatter;

public class PaytableSetup : MonoBehaviour
{
    public Dictionary<string, PayTableInfo> currentTableInfo = new Dictionary<string, PayTableInfo>();
    List<ISymbolData> symbolData;
    public int[] betValues;
    public static PaytableSetup instance;

    [Inject]
    public void Constructor(SymbolMA1 symbolMA1, SymbolMI2 symbolMI2, SymbolMI1 symbolMI1, SymbolMA3 symbolMA3,
        SymbolMA4 symbolMA4, SymbolMA2 symbolMA2, SymbolMI3 symbolMI3, SymbolMI4 symbolMI4, SymbolMI5 symbolMI5,
        SymbolScatter symbolScatter, SymbolWild symbolWild)
    {   
        symbolData = new List<ISymbolData>();

        symbolData.Add(symbolMA1);
        symbolData.Add(symbolMA2);
        symbolData.Add(symbolMA3);
        symbolData.Add(symbolMA4);

        symbolData.Add(symbolMI1);
        symbolData.Add(symbolMI2);
        symbolData.Add(symbolMI3);
        symbolData.Add(symbolMI4);
        symbolData.Add(symbolMI5);

        symbolData.Add(symbolScatter);
        symbolData.Add(symbolWild);
    }

    private void Awake()
    {
        instance = this;
    }

    public void SetUpPayTable()
    {
        foreach (var variable in currentTableInfo)
        {
           var currentSymbol =  symbolData.Find(symbol => symbol.SymbolType == variable.Key.ToSymbolType());

            if (currentSymbol == null)
                return;

            currentSymbol.Rule.reward = variable.Value.Rules;
            currentSymbol.Rule.substitutesForWild = variable.Value.SubstituteForWild;
        }
    }
}
