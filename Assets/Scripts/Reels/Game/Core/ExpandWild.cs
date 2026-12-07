using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

/// <summary>
/// Class to Handle the functionality of Expanding Wild
/// Currently it handles
/// *Checking for expanding wild
/// *Animating the expanding wild icon
/// *Switch the other symbols in the reel to wild
/// </summary>
public class ExpandWild : MonoBehaviour
{
    private LostPrincessReelManager _reels;

    [Inject]
    private void Constructor(LostPrincessReelManager reelsManager)
    {
        _reels = reelsManager;
    }

    /// <summary>
    /// Function to check if there any wild in the reel
    /// </summary>
    /// <param name="callback"></param>
    public void CheckExpandWild(System.Action callback)
    {
        List<LPSymbol> wilds = GetWilds();
        if (wilds == null || wilds.Count == 0)
        {
            callback();
            return;
        }

        float delay = 0f;

        for (int i = 0; i < wilds.Count; i++)
        {
            LPSymbol symbol = wilds[i];

            float time = SwapMove(symbol);
            LeanTween.delayedCall(time, () => {
                CheckExpandWild(symbol);
            });
            time += 1f;
            if (delay < time)
                delay = time;
        }

        LeanTween.delayedCall(delay, callback);
    }

    /// <summary>
    /// Function to start the expand wild animation
    /// </summary>
    /// <param name="symbol"></param>
    private void CheckExpandWild(LPSymbol symbol)
    {
        Vector2 pivot = new Vector2(0.5f, 1f - (1f / 3f * 0.5f));
        RectTransform rect = symbol.transform as RectTransform;

        float duration = symbol.SetExpand();
        rect.pivot = pivot;
        LeanTween.delayedCall(duration * 0.7f, () => { SetReelsWild(symbol); });
    }

    /// <summary>
    /// Function to check if wild symbol is at the top(First symbol)
    /// </summary>
    /// <param name="symbol"></param>
    /// <returns></returns>
    private float SwapMove(LPSymbol symbol)
    {
        if (symbol.cell.row >= 2)
            return 0f;
        LPSymbol top = _reels.CellToSymbol(new Cell(symbol.cell.column, 2));
        symbol.transform.SetSiblingIndex(_reels.reels.Length);

        return SwapSymbols(symbol, top, 250);
    }

    /// <summary>
    /// Function to swap the postion of two symbols 
    /// </summary>
    /// <param name="s1"></param>
    /// <param name="s2"></param>
    /// <param name="speed"></param>
    /// <returns></returns>
    private float SwapSymbols(LPSymbol s1, LPSymbol s2, float speed)
    {
        _reels.reels[s1.cell.column][s1.cell.row] = s2;
        _reels.reels[s2.cell.column][s2.cell.row] = s1;

        Cell t = s1.cell;
        s1.cell = s2.cell;
        s2.cell = t;

        Vector3 p1 = s1.transform.position;
        Vector3 p2 = s2.transform.position;

        float duration = CalculateDuration(p1, p2, speed);

        LeanTween.move(s1.gameObject, p2, duration);
        LeanTween.move(s2.gameObject, p1, duration);
        return duration;
    }
    /// <summary>
    /// Helper function to calculate time duration
    /// </summary>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="speed"></param>
    /// <returns></returns>
    public static float CalculateDuration(Vector3 start, Vector3 end, float speed)
    {
        return Vector3.Distance(start, end) / speed;
    }
    /// <summary>
    /// Function to check all the wilds in the current result
    /// </summary>
    /// <returns></returns>
    private List<LPSymbol> GetWilds()
    {
        var wilds = new List<LPSymbol>();
        for (int c = 0; c < _reels.reels.Length; c++)
        {
            for (int r = 2; r >= 0; r--)
            {
                if (_reels.reels[c][r].symbolType == SymbolType.SymbolWild)
                {
                    wilds.Add(_reels.reels[c][r]);
                    break;
                }
            }
        }
        return wilds;
    }
    /// <summary>
    /// Function to change all other symbols to wild symbol 
    /// </summary>
    /// <param name="symbol"></param>
    private void SetReelsWild(LPSymbol symbol)
    {
        for (int i = 0; i < 3; i++)
        {
            var s = _reels.reels[symbol.cell.column][i];
            s.symbolType = SymbolType.SymbolWild;
            s.replacement = symbol;
        }
    }
}
