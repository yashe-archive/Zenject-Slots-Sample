using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
/// <summary>
/// This class handles the HelpPage Setup
/// It handles
/// *Updating the current paytable values for all symbols
/// </summary>
public class HelpScreen : MonoBehaviour
{
    public List<SymbolHelpPageRef> symbolHelpRefernces;

    [Inject]
    ErrorHandler _errorHandler;

    public void Start()
    {
        for (var i = 0; i < symbolHelpRefernces.Count; i++)
        {
            try
            {
                symbolHelpRefernces[i].SetPayValues(PaytableSetup.instance.currentTableInfo[symbolHelpRefernces[i].symbolType.ToString()].Rules);
            }
            catch
            {
                _errorHandler.ShowErrorPopup(ErrorCode.NullError);
                return;
            }
        }
    }
}