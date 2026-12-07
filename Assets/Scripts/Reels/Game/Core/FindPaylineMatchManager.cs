using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class handles the Paylines
/// - It handles 
/// *Finding the matching payline
/// *Checking current game for all possible winning paylines
/// *Checking for Bonus Game
/// </summary>
public class FindPaylineMatchManager : MonoBehaviour
{
    /// <summary>
    /// Function to check whether the current game has any of winning paylines
    /// </summary>
    /// <param name="lines"></param>
    /// <param name="symbolToCell"></param>
    /// <param name="freeGame"></param>
    /// <returns></returns>
    public List<CSPayline> GetPayLines(CSLine[] lines, System.Func<Cell, LPSymbol> symbolToCell, bool freeGame = false)
    {
        List<CSPayline> paylines = new List<CSPayline>();

        for (int r = 0; r < lines.Length; r++)
        {
            var line = lines[r];
            var payline = new CSPayline(line);

            for (int i = 0; i < line.count; i++)
            {
                var symbol = symbolToCell(line[i]);
                if (!payline.AddSymbol(symbol))
                {
                    break;
                }
            }

            if (payline.isWin())
            {
                paylines.Add(payline);
            }
        }

        if (!freeGame)
        {
            ScatterPlayLine scatterPlayLine = CheckScatter(symbolToCell);
            if (scatterPlayLine != null)
                paylines.Insert(0, scatterPlayLine);
        }

        return paylines;
    }

    /// <summary>
    /// Function to check for Bonus Game Trigger(3 or more Scatter Symbols)
    /// </summary>
    /// <param name="symbolToCell"></param>
    /// <returns></returns>
    public ScatterPlayLine CheckScatter(System.Func<Cell, LPSymbol> symbolToCell)
    {
        ScatterPlayLine scatter = new ScatterPlayLine();

        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 5; c++)
            {
               LPSymbol symbol = symbolToCell(new Cell(c, r));
                if (symbol.symbolType == SymbolType.SymbolScatter)
                {
                    scatter.AddSymbol(symbol);
                }
            }
        }
        return scatter.symbols.Count >= 3 ? scatter : null;
    }

    /// <summary>
    /// Function to calculate the Total Winnings from the current game
    /// </summary>
    /// <param name="paylines"></param>
    /// <param name="lineBet"></param>
    /// <returns></returns>
    public float WinAmountForPaylines(List<CSPayline> paylines, float lineBet)
    {
        float win = 0;
        for (int i = 0; i < paylines.Count; i++)
        {
            win += lineBet * paylines[i].win;
        }
        return win;
    }
}
/// <summary>
/// Helper class to handle the Custom List Navigation
/// </summary>
/// <typeparam name="T"></typeparam>
public class CSListNavigation<T> : List<T>
{
    private int _idx = 0;
    public int idx
    {
        get { return _idx; }
        set { _idx = CSInfinScrollValue(value, 0, Count - 1); }
    }

    public CSListNavigation(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Add(list[i]);
        }
    }

    private static int CSInfinScrollValue(int cur, int min, int max)
    {
        int v = cur;
        if (cur < 0) v = max;
        if (cur > max) v = min;
        return v;
    }

    public T Next
    {
        get { idx++; return this[idx]; }
    }

    public T Previous
    {
        get { idx--; return this[idx]; }
    }

    public T Current
    {
        get { return this[idx]; }
    }
}

/// <summary>
/// This class handles any Payline releated functionality
/// Currently It handles:
/// *Checking for all symbol combination for that payline
/// *Returns the Winning Symbol Type
/// *Matches and Returns the corresponding win amount
/// </summary>
public class CSPayline
{
    public CSLine line;
    public SymbolType type;
    public List<LPSymbol> symbols;
    public float win;

    public int count
    {
        get
        {
            if (symbols == null)
                return 0;
            return symbols.Count;
        }
    }

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="line"></param>
    public CSPayline(CSLine line = null)
    {
        this.line = line;
        this.type = SymbolType.SymbolNone;
        this.symbols = new List<LPSymbol>();

        win = 0f;
    }

    /// <summary>
    /// Function to add symbol data to symbols list
    /// </summary>
    /// <param name="symbol"></param>
    /// <returns></returns>
    public virtual bool AddSymbol(LPSymbol symbol)
    {
        Debug.Assert(symbol != null, "Symbol could not be null");

        if (symbol.symbolType == SymbolType.SymbolScatter)
        {
            return false;
        }

        if (symbols.Contains(symbol))
        {
            return true;
        }

        if (symbols.Count == 0)
        {
            type = symbol.symbolType;
        }
        else
        {
            if (type == SymbolType.SymbolWild)
                type = symbol.symbolType;
        }

        if (type != symbol.symbolType && symbol.symbolType != SymbolType.SymbolWild)
            return false;

        symbols.Add(symbol);

        return true;

    }

    /// <summary>
    /// Function to calculate the win
    /// </summary>
    /// <returns></returns>
    public bool isWin()
    {
        if (type == SymbolType.SymbolNone)
            return false;

        win = GetRule().Win(count);
        return win > 0f;
    }

    /// <summary>
    /// Function to get the paytable info for the symbols
    /// </summary>
    /// <returns></returns>
    private CSRule GetRule()
    {
        CSRule rule = null;
        for (int i = 0; i < symbols.Count && rule == null; i++)
        {
           LPSymbol symbol = symbols[i];
            if (symbol.symbolType == type)
                rule = symbol.Rule();
        }

        Debug.Assert(rule != null, "Could not find rule for type: " + type);
        return rule;
    }
}

/// <summary>
/// This class handles the Payline for the Scatter Symbol
/// *Extension of CSPayline class
/// </summary>
public class ScatterPlayLine : CSPayline
{
    public bool runned = false;

    public ScatterPlayLine() : base()
    {
        this.type = SymbolType.SymbolScatter;
    }

    public override bool AddSymbol(LPSymbol symbol)
    {
        if (symbol.symbolType != SymbolType.SymbolScatter || symbols.Contains(symbol))
            return false;

        symbols.Add(symbol);
        return true;
    }
}