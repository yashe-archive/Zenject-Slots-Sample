using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SymbolHelpPageRef : MonoBehaviour
{
    public SymbolType symbolType;
    public Image symbolSprite;
    public List<Text> payTableInfo;

    public void SetPayValues(List<int> values)
    {
        for(var i = 0; i < payTableInfo.Count ; i++)
        {
            payTableInfo[i].text = (payTableInfo.Count - i).ToString() + " X  " + values[payTableInfo.Count - 1 - i].ToString();
            if (values[payTableInfo.Count - 1 - i] == 0)
            {
                payTableInfo[i].gameObject.SetActive(false);
            }
        }
    }
}
