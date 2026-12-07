using UnityEngine;
using Zenject;
using System;
using Random = UnityEngine.Random;
using SymbolFormatter;

/// <summary>
///  Defines the base reel
///  It holds:
///  - Symbol Creation
///  - Animation Logic
/// </summary>
public class ReelBase : MonoBehaviour
{
    //References
    LPSymbol.Factory _symbol;
    private Vector2 _tileSize;
    private int _count = 4;
    private LPSymbol[] _symbols;
    private Vector2 _size;
    private int _column;
    private States.SpinState.WaitTime _waitTime;
    private ReelManager _reelManager;
    [HideInInspector] public ReelBase[] reels;

    internal ReelBase reelBase
    {
        get
        {
            return this;
        }
    }

    //Injecting symbol dependency
   [Inject]
   public void Constructor(LPSymbol.Factory symbol, States.SpinState.WaitTime waitTime, LostPrincessReelManager reelManager)
    {
        _symbol = symbol;
        _waitTime = waitTime;
        _reelManager = reelManager;
    }

    /// <summary>
    /// Returns Symbol with the type
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public LPSymbol this[int index]
    {
        get
        {
            return _symbols[index];
        }
        set
        {
            _symbols[index] = value;
        }
    }

    //Called when the active
    void Awake()
    {
        _symbols = new LPSymbol[_count];
    }

    /// <summary>
    /// Define reel size with respect to reel background
    /// </summary>
    /// <param name="tile"></param>
    /// <param name="ID"></param>
    public void StartWithSize(Vector2 tile, int ID)
    {
        _tileSize = tile;
        _column = ID;

        _size = new Vector2(tile.x, tile.y * _count);
        (transform as RectTransform).sizeDelta = _size;
        transform.localScale = new Vector3(1f,1f,1f);
        CreateSymbols(ID);
    }

    /// <summary>
    /// Create Symbol for the particular column
    /// </summary>
    /// <param name="column"></param>
    public void CreateSymbols(int column)
    {
        for (int i = 0; i < _count; i++)
        {
            _symbols[i] = CreateSymbol(new Cell(column, i));
        }
    }

    /// <summary>
    /// Create Symbol at the cell
    /// </summary>
    /// <param name="cell"></param>
    /// <returns></returns>
    private LPSymbol CreateSymbol(Cell cell)
    {
        LPSymbol fLSymbol = _symbol.Create().flSymbol;
        fLSymbol.transform.SetParent(transform);

        int rand = Random.Range(2, Enum.GetNames(typeof(SymbolType)).Length);
        SymbolType symbolType = (SymbolType)rand;

        fLSymbol.StartWith(symbolType, cell, PositionForRow(cell.row));
        return fLSymbol;
    }

    /// <summary>
    /// Returns Row Postion
    /// </summary>
    /// <param name="row"></param>
    /// <returns></returns>
    private Vector3 PositionForRow(int row)
    {
        return new Vector3(0f, _tileSize.y * 0.5f + _tileSize.y * row);
    }

    /// <summary>
    /// Start Animation using LeanTween
    /// </summary>
    /// <returns></returns>
    public LTDescr Animate(System.Action callback)
    {
        return Parallax(6, PositionForRow(-1), PositionForRow(3), 2.5f, 0.1f).setOnComplete(() => {
            callback?.Invoke();
        });
    }

    /// <summary>
    /// Current LeanTween Effect Used
    /// </summary>
    /// <param name="roll"></param>
    /// <param name="min"></param>
    /// <param name="max"></param>
    /// <param name="duration"></param>
    /// <param name="delay"></param>
    /// <returns></returns>
    private LTDescr Parallax(int roll, Vector3 min, Vector3 max, float duration, float delay)
    {
        int count = _symbols.Length;
        roll *= count;
        float h = _tileSize.y * roll;
        float prev = 0f;

        int lastRoll = roll - count;

        LTDescr action = LeanTween.value(gameObject, 0f, 1f, duration).setOnUpdate((float dt) =>
        {
            float curr = h * dt;
            int currTile = (int)(curr / _tileSize.y);
            float delta = curr - prev;
            for (int i = 0; i < count; i++)
            {
                LPSymbol symbol = _symbols[i];
                Vector3 v = symbol.transform.localPosition;
                v.y -= delta;

                if (v.y - min.y <= 0.01f)
                {
                    v.y = max.y + (v.y - min.y);
                    SymbolType type = SymbolType.SymbolNone;
                    if (currTile > lastRoll && i < count - 1)
                    {
                       var result = _reelManager.suppliedResult[_column * 3 + (2-i)];

                        SymbolType symbolType = result.ToSymbolType();
                        type = symbolType;
                    }
                    else
                    {
                        int rand = Random.Range(2, Enum.GetNames(typeof(SymbolType)).Length + 1);
                        SymbolType symbolType = (SymbolType)rand;
                        type = symbolType;
                    }
                    symbol.SetType(type);
                }

                symbol.transform.localPosition = v;
            }
            prev = curr;
        }).setEaseInOutSine().setDelay((float)_column * delay);

        return action;
    }

    /// <summary>
    /// Using factory to create dynamic instance to ensure that dependencies are filled in by zenject.
    /// </summary>
    public class Factory : PlaceholderFactory<ReelBase>
    {

    }
}

