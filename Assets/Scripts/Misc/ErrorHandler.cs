using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using UnityEngine.SceneManagement;

public enum ErrorCode
{
    NetworkError = 0,
    NullError = 1,
    NotDefienedError = 2,
    BalanceNotSufficent = 3
}

public class ErrorHandler : MonoBehaviour
{
    public GameObject errorPopup;
    public Text headerText;
    public Text descriptionText;
    public GameObject closeButton;
    public GameObject addCoinsButton;

    [InjectOptional]
    private CoinPanel _coinPanel;
    [InjectOptional]
    private LostPrincessReelManager _reelManager;

    public void ShowErrorPopup(ErrorCode errorCode)
    {
        switch (errorCode)
        {
            case ErrorCode.NetworkError:
                headerText.text = "Aw Snap!";
                descriptionText.text = "Something went wrong, please check your internet settings and restart the app";
                break;
            case ErrorCode.NullError:
                headerText.text = "Aw Snap!";
                descriptionText.text = "Something went wrong, please check your internet settings and try again";
                break;
            case ErrorCode.NotDefienedError:
                headerText.text = "Aw Snap!";
                descriptionText.text = "Something went wrong, please check your internet settings and try again";
                break;
            case ErrorCode.BalanceNotSufficent:
                headerText.text = "Not Enough Balance";
                descriptionText.text = "Please buy more coins";
                addCoinsButton.SetActive(true);
                break;
            default: Debug.LogError("NOt Handled Exception");
                break;
        }
        errorPopup.SetActive(true);
    }

    public void HideErrorPopup()
    {
        if(SceneManager.GetActiveScene().buildIndex == 0)
        {
            Application.Quit();
        }
        else
        {
            addCoinsButton.SetActive(false);
            if (_reelManager.freeGame)
                _reelManager.EndFreeGame();
            errorPopup.SetActive(false);
        }
    }

    public void AddCoins()
    {
        _coinPanel.Add(100000);
    }
}
