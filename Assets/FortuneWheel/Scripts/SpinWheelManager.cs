using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;
using Zenject;
/// <summary>
/// Manages the bonus spin wheel minigame
/// It holds:
/// - Wheel Spining Logic
/// - Reward Logic
/// - BackEnd Communication Logic
///  Note:
/// Any additional SpinWheel functions
///  * Needs to be handled by extension of this class
/// </summary>
public class SpinWheelManager : MonoBehaviour
{
    #region PublicVariables

    [Header("References")]
    public GameObject wheel; 			  //Rotatable Object with rewards
    public GameObject winingPie;
    public GameObject content;
    #endregion PublicVariables

    #region PrivateVariables
    
    private float _finalAngle;
    private float _startAngle = 0;
    private float maxLerpRotationTime = 5f;
    private int numberOfCircles = 5;
    private int _scaleId = 0;

    // Fill the necessary angles (for example: 12 sectors means fill the list with angles of 30 degrees step)
    private float[] _sectorsAngles = new float[] { 30, 60, 90, 120, 150, 180, 210, 240, 270, 300, 330, 360 };
    internal CoinPanel _coinPanel;
    private BottomPanel _bottomPanel;
    private LostPrincessReelManager _reelsManager;
    private ErrorHandler _errorHandler;
    #endregion PrivateVariables
    
    [Inject]
    public void Constructor(CoinPanel coinPanel, BottomPanel bottomPanel, ErrorHandler errorHandler, LostPrincessReelManager reelManager)
    {
        _coinPanel = coinPanel;
        _bottomPanel = bottomPanel;
        _errorHandler = errorHandler;
        _reelsManager = reelManager;
    }
    

    #region PublicMethods

    public void TurnWheel()
    {
        StartCoroutine(BackendHttpsCalls.GetSpinWheel(data =>
        {
            if (data == 404)
            {
                _errorHandler.ShowErrorPopup(ErrorCode.NotDefienedError);
            }
            else
            {
                //DATA IS A INT
                _finalAngle = -(numberOfCircles * 360 + data);
                var wheelRect = wheel.transform as RectTransform;
                LeanTween.rotate(wheelRect, _finalAngle, maxLerpRotationTime).setOnComplete(Reward).setEaseInOutSine();
            }
            
        }));
    }

    /// <summary>
    /// Function To show the winning pie
    /// </summary>
    private void Reward()
    {
        winingPie.SetActive(true);
        LeanTween.delayedCall(3f, () => {
            _startAngle = _finalAngle % 360;
            GiveAwardByAngle();
        });
    }

    #endregion PublicMethods

    #region PrivateMethods
    private void GiveAwardByAngle()
    {
        // Set up rewards for every sector of wheel
        // StepAngle - 360
        // Prizes from right to left on the wheel(Clockwise)
        switch ((int)_startAngle)
        {
            case 0:
                RewardCoins(10000);
                break;
            case -330:
                RewardCoins(750);
                break;
            case -300:
                RewardCoins(1500);
                break;
            case -270:
                RewardCoins(3000);
                break;
            case -240:
                RewardCoins(750);
                break;
            case -210:
                RewardCoins(1500);
                break;
            case -180:
                RewardCoins(5000);
                break;
            case -150:
                RewardCoins(750);
                break;
            case -120:
                RewardCoins(1500);
                break;
            case -90:
                RewardCoins(3000);
                break;
            case -60:
                RewardCoins(750);
                break;
            case -30:
                RewardCoins(1500);
                break;
            default: //Fallback, if for some reason we don't get the right angle
                RewardCoins(10000);
                break;
        }

    }
    /// <summary>
    /// Function To Reward Coins
    /// </summary>
    /// <param name="awardCoins"></param>
    private void RewardCoins(int awardCoins)
    {
        _bottomPanel.win = awardCoins;
        _reelsManager.freeGame = false;
    }

    /// <summary>
    /// Function to Animate the entry of the Bonus Game
    /// </summary>
    public void Appear()
    {
        _startAngle = 0;
        wheel.transform.eulerAngles = Vector3.zero;
        Scale(LeanTweenType.easeOutBack);
    }

    /// <summary>
    /// Function to Animate the exit of the Bonus Game
    /// </summary>
    public void Disappear()
    {
        winingPie.SetActive(false);
        Scale(LeanTweenType.easeInBack);
    }

    /// <summary>
    /// LeanTween Function to Scale the Bonus Game Object
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    private LTDescr Scale(LeanTweenType type)
    {
        LeanTween.cancel(_scaleId);

        float scale = 0f;
        switch (type)
        {
            case LeanTweenType.easeInBack: scale = 0f; break;
            case LeanTweenType.easeOutBack: scale = 1f; break;
            default: break;
        }

        content.transform.localScale = Vector3.one * (scale > 0.5f ? 0f : 1f);
        LTDescr action = LeanTween.scale(content, Vector3.one * scale, 1.5f).setEase(type).setIgnoreTimeScale(true);
        _scaleId = action.id;
        return action;
    }

    #endregion
}
