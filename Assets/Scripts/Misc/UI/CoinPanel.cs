using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using ValueExtension;

/// <summary>
/// This class handles the bottom meter
/// Currently it handles:
/// *Formatting the win amount
/// *Adding coins to the balance
/// </summary>
public class CoinPanel : MonoBehaviour
{
    public System.Action<CoinPanel> bankValueChanged;
    public Text text;
    public bool formatText;

    /// <summary>
    /// Set Bank Amount
    /// </summary>
    private float _bank;
    public float bank
    {
        get { return _bank; }
        set
        {
            text.text = Format(value);
            _bank = value;
            ValueChanged();
        }
    }

    private void OnDestroy()
    {
        LeanTween.cancel(text.gameObject);
    }

    private void Awake()
    {
        _bank = PlayerPrefs.GetFloat("Balance",500000);
        text.text = Format(_bank);
    }

    private string Format(float value)
    {
        return formatText ? string.Format("{0:0.00}", value) : value.ToKMB();
    }

    /// <summary>
    /// Function to Add coins
    /// </summary>
    /// <param name="coins"></param>
    /// <param name="animate"></param>
    public void Add(float coins, bool animate = true)
    {
        if (animate)
        {
            AddWithAnimation(coins, 1f);
        }
        else
        {
            bank += coins;
        }

    }
    /// <summary>
    /// Adding Coins using LeanTween
    /// </summary>
    /// <param name="value"></param>
    /// <param name="duration"></param>
    public void AddWithAnimation(float value, float duration)
    {
        LabelAction(text, _bank, _bank + value, duration);
        _bank += value;
        ValueChanged();
    }
    
    /// <summary>
    /// LeanTween Function 
    /// </summary>
    /// <param name="label"></param>
    /// <param name="from"></param>
    /// <param name="to"></param>
    /// <param name="time"></param>
    /// <returns></returns>
    public LTDescr LabelAction(Text label, float from, float to, float time)
    {
        return LeanTween.value(label.gameObject, from, to, time).setOnUpdate((float value) => {
            label.text = Format(value);
        });
    }

    /// <summary>
    /// Store the Current balance to PlayerPrefs
    /// </summary>
    private void ValueChanged()
    {
        bankValueChanged?.Invoke(this);
        PlayerPrefs.SetFloat("Balance", bank);
    }

}
