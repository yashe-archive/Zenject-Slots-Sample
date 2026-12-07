using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SymbolFormatter
{
    /// <summary>
    /// Extension Function to help change backend symbol data format to current in-game format
    /// </summary>
    public static class SymbolResultFormatter
    {
        public static SymbolType ToSymbolType(this string type)
        {
            switch (type)
            {
                case "SS":
                case "SymbolScatter":
                    return SymbolType.SymbolScatter;

                case "WS":
                case "SymbolWild":
                    return SymbolType.SymbolWild;

                case "MA1":
                case "SymbolMA1":
                    return SymbolType.SymbolMA1;
                case "MA2":
                case "SymbolMA2":
                    return SymbolType.SymbolMA2;
                case "MA3":
                case "SymbolMA3":
                    return SymbolType.SymbolMA3;
                case "MA4":
                case "SymbolMA4":
                    return SymbolType.SymbolMA4;

                case "MI1":
                case "SymbolMI1":
                    return SymbolType.SymbolMI1;
                case "MI2":
                case "SymbolMI2":
                    return SymbolType.SymbolMI2;
                case "MI3":
                case "SymbolMI3":
                    return SymbolType.SymbolMI3;
                case "MI4":
                case "SymbolMI4":
                    return SymbolType.SymbolMI4;
                case "MI5":
                case "SymbolMI5":
                    return SymbolType.SymbolMI5;

                default: return SymbolType.SymbolNone;
            }
        }
    }
}