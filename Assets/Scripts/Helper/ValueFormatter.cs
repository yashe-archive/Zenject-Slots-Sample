using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace ValueExtension
{
    /// <summary>
    /// Extension Method to convert float values to K,M,B format
    /// </summary>
    public static class ValueFormatter
    {
        public static string ToKMB(this float num)
        {
            if (num > 999999999 || num < -999999999)
            {
                return num.ToString("0,,,.###B", CultureInfo.InvariantCulture);
            }
            else
            if (num > 999999 || num < -999999)
            {
                return num.ToString("0,,.##M", CultureInfo.InvariantCulture);
            }
            else
            if (num > 999 || num < -999)
            {
                return num.ToString("0,.#K", CultureInfo.InvariantCulture);
            }
            else
            {
                return num.ToString(CultureInfo.InvariantCulture);
            }
        }
    }
}
