using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

/// <summary>
/// Base class for Reel Manager
/// - Reel queries will be handled by this.
/// - For now it has:
///   * Reel creation will be handled by this.
///   * Reel Spining will be handled by this.
///   * Paylines will be handled by this
///   * Winings and Binus Games will be handled by this
///  Note:
/// Any additional Reel queries
///  * Needs to be handled by this extension of this class
/// </summary>
public abstract class ReelManager : MonoBehaviour
{
    //References
    ReelBase.Factory _reelFactory;
    internal ReelBase[] reels;
    internal List<string> suppliedResult = new List<string>();
    internal Vector2 _tileSize;
    internal bool canSpin;
    internal ReelsAnimation _reelAnimation;
    internal BottomPanel _basePanel;
    internal ExpandWild _expandWild;
    internal FindPaylineMatchManager _findPaylineMatchManager;
    internal SpinWheelManager _spinWheelManager;
    internal GameStateManager _gameStateManager;
    internal ErrorHandler _errorHandler;

    public CSLine[] lines;

    protected bool _autoSpin;
    public bool autoSpin
    {
        get { return _autoSpin; }
    }

    /// <summary>
    /// Set freeGame to true to enable Free/Bonus Game
    /// </summary>
    public event System.Action<bool> FreeGameValueChangedEvent;
    protected bool _freeGame;
    public bool freeGame
    {
        get { return _freeGame; }
        set
        {
            if (_freeGame == value)
                return;
            _freeGame = value;

            FreeGameValueChangedEvent?.Invoke(value);

            if (value)
                StartFreeGame();
            else
                EndFreeGame();
        }
    }

    //Injecting Dependcies
    [Inject]
    public void Constructor(ReelBase.Factory reelFactory, ReelsAnimation reelAnimation, BottomPanel bottomPanel
        , ExpandWild expandWild, FindPaylineMatchManager findPaylineMatchManager, SpinWheelManager spinWheelManager
        , GameStateManager gameStateManager, ErrorHandler errorHandler)
    {
        _reelFactory = reelFactory;
        _reelAnimation = reelAnimation;
        _basePanel = bottomPanel;
        _expandWild = expandWild;
        _findPaylineMatchManager = findPaylineMatchManager;
        _spinWheelManager = spinWheelManager;
        _gameStateManager = gameStateManager;
        _errorHandler = errorHandler;
    }

    /// <summary>
    /// Create Reels at Start
    /// </summary>
    private void Start()
    {
        //TODO: Change to number of reels
        reels = new ReelBase[5];
        _tileSize = GetTileSize();
        CreateReels();
    }

    /// <summary>
    /// Returns the tile size
    /// </summary>
    /// <returns></returns>
    private Vector2 GetTileSize()
    {
        RectTransform t = transform as RectTransform;
        return new Vector2(t.rect.size.x / 5f, t.rect.size.y / 3f);
    }

    /// <summary>
    /// Create Reels
    /// </summary>
    private void CreateReels()
    {
        for (int i = 0; i < reels.Length; i++)
        {
            reels[i] = CreateReel(i);
        }
    }

    /// <summary>
    /// Create and Return reel with particular ID
    /// </summary>
    /// <param name="ID"></param>
    /// <returns></returns>
    private ReelBase CreateReel(int ID)
    {
        ReelBase reelNew = _reelFactory.Create().reelBase;
        reelNew.transform.SetParent(transform);
        reelNew.StartWithSize(_tileSize, ID);
        reelNew.transform.localPosition = PositionForColumn(ID);
        reelNew.transform.SetAsFirstSibling();
        return reelNew;
    }

    /// <summary>
    /// Returns column postion using index value
    /// </summary>
    /// <param name="column"></param>
    /// <returns></returns>
    private Vector3 PositionForColumn(int column)
    {
        return new Vector3(_tileSize.x * 0.5f + _tileSize.x * column, 0f);
    }

    /// <summary>
    /// Function to start spining the reels
    /// </summary>
    public void Spin(System.Action action)
    {
        if (!canSpin)
            return;
        Animate(action);
    }


    /// <summary>
    /// Call the function to spin all individual reel
    /// </summary>
    private void Animate(System.Action action)
    {
        int count = reels.Length;
        for (int i = 0; i < count; i++)
        {
            reels[i].Animate(i == count - 1 ? action : null);
        }
    }

    /// <summary>
    /// Call this function to search for winning paylines
    /// </summary>
    internal void FindPayLines()
    {
        var paylines = _findPaylineMatchManager.GetPayLines(lines, CellToSymbol, _freeGame);
        if (paylines == null || paylines.Count == 0)
        {
            return;
        }
        CalculateResult(paylines);
    }

    /// <summary>
    /// Call this function to calculate the winnings 
    /// </summary>
    /// <param name="paylines"></param>
    protected virtual void CalculateResult(List<CSPayline> paylines)
    {
        try
        {
            var lineBet = (float)_basePanel.totalBet / lines.Length;
            float win = _findPaylineMatchManager.WinAmountForPaylines(paylines, lineBet);
            if (_freeGame)
            {
                _reelAnimation.StartAnimatePlayLines(paylines);
            }
            else
            {
                _basePanel.win = win;
                _reelAnimation.StartAnimatePlayLines(paylines);
            }
        }
        catch
        {
            _errorHandler.ShowErrorPopup(ErrorCode.NullError);
        }
    }

    /// <summary>
    /// Function to Start Free Game(in this case SpinWheel)
    /// </summary>
    public void StartFreeGame()
    {
        _spinWheelManager.Appear();
    }

    /// <summary>
    /// Function to End Free Game(in this case SpinWheel)
    /// </summary>
    public void EndFreeGame()
    {
        _spinWheelManager.Disappear();
    }

    /// <summary>
    /// Trigger Bonus Game via scatter
    /// </summary>
    /// <param name="scatterCount"></param>
    public virtual void BonusGame(int scatterCount)
    {
        freeGame = true;
    }

    /// <summary>
    /// Helper function to return symbol type based on position
    /// </summary>
    /// <param name="cell"></param>
    /// <returns></returns>
    public LPSymbol CellToSymbol(Cell cell)
    {
        LPSymbol symbol = reels[cell.column][cell.row];
        Debug.Assert(symbol != null, "Coundn't find symbol at cell: " + cell);
        return symbol;
    }

}