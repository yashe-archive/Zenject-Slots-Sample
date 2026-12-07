using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

/// <summary>
/// This class handles the Payline  Animation
/// Currently It Handles
///*Sequentially animating the all the winning paylines
///*Stop all payline animation
/// </summary>
public class ReelsAnimation : MonoBehaviour
{
    private LostPrincessReelManager _reelsManager;
    public Image _line;

    private IEnumerator _paylineCoroutine = null;
    private CSListNavigation<CSPayline> _paylines = null;

    [Inject]
    public void Constructor(LostPrincessReelManager reelsManager)
    {
        _reelsManager = reelsManager;
    }
    
    /// <summary>
    /// Function to Start Animating Payline
    /// </summary>
    /// <param name="paylines"></param>
    /// <param name="callback"></param>
    public void StartAnimatePlayLines(List<CSPayline> paylines, System.Action callback = null)
    {
        if (paylines.Count == 0 || _paylines != null)
            return;

        _paylines = new CSListNavigation<CSPayline>(paylines);
        _paylineCoroutine = callback == null ? AnimatePaylines(_paylines) : AnimatePaylinesFreeGame(_paylines, callback);
        StartCoroutine(_paylineCoroutine);
    }

    /// <summary>
    /// Function to stop animating all the paylines
    /// </summary>
    public void StopAnimatePlayLines()
    {
        if (_paylines == null)
            return;

        StopCoroutine(_paylineCoroutine);
        StopPayline(_paylines.Current);

        _line.color = new Color(1f, 1f, 1f, 0f);
        _paylineCoroutine = null;
        _paylines = null;
    }

    /// <summary>
    /// Coroutine to animate all the paylines
    /// </summary>
    /// <param name="paylines"></param>
    /// <returns></returns>
    private IEnumerator AnimatePaylines(CSListNavigation<CSPayline> paylines)
    {
        StartPayline(paylines.Current);

        while (true)
        {
            yield return new WaitForSeconds(1.5f);
            StopPayline(paylines.Current);
            yield return new WaitForSeconds(0.5f);
            StartPayline(paylines.Next);
        }
    }
    /// <summary>
    /// Optional : To Animate free spin paylines
    /// </summary>
    /// <param name="paylines"></param>
    /// <param name="callback"></param>
    /// <returns></returns>
    private IEnumerator AnimatePaylinesFreeGame(CSListNavigation<CSPayline> paylines, System.Action callback)
    {
        float multiplier = 0.5f;
        for (int i = 0; i < paylines.Count; i++)
        {
            StartPayline(paylines[i], multiplier);
            yield return new WaitForSeconds(1.5f * multiplier);
            StopPayline(paylines[i]);
            yield return new WaitForSeconds(0.5f * multiplier);
        }

        if (callback != null)
            callback();
    }

    /// <summary>
    /// Fucntion to check winning paylines 
    /// </summary>
    /// <param name="payline"></param>
    /// <param name="multiplier"></param>
    private void StartPayline(CSPayline payline, float multiplier = 1f)
    {
        if (payline.type != SymbolType.SymbolScatter)
            SetLineForPayline(payline);
        else
            ScatterPayline(payline as ScatterPlayLine);

        foreach (var item in payline.symbols)
        {
            item.StartAnimation(payline, multiplier);
        }
    }

    /// <summary>
    /// Function to check Scatter Payline
    /// </summary>
    /// <param name="payline"></param>
    private void ScatterPayline(ScatterPlayLine payline)
    {
        if (payline.runned)
            return;
        payline.runned = true;
        _reelsManager.BonusGame(payline.symbols.Count);
    }

    /// <summary>
    /// Function to hide the payline
    /// </summary>
    /// <param name="payline"></param>
    private void StopPayline(CSPayline payline)
    {
        _line.color = new Color(1f, 1f, 1f, 0f);
        foreach (var item in payline.symbols)
        {
            item.StopAnimation();
        }
    }

    /// <summary>
    /// Function to show the payline
    /// </summary>
    /// <param name="payline"></param>
    private void SetLineForPayline(CSPayline payline)
    {
        _line.color = new Color(1f, 1f, 1f, 1f);

        int index = Mathf.Clamp(payline.count, 0, _reelsManager.reels.Length);
        //Optional: to show the payline behind the active symbols 
        //_line.transform.SetSiblingIndex(_reelsManager.reels.Length - index);
        _line.sprite = payline.line.sprite;
    }
}
