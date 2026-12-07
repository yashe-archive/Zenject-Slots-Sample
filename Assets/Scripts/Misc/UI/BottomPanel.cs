using UnityEngine;
using UnityEngine.UI;
using ValueExtension;
using Zenject;
/// <summary>
/// This class handles the bottom meter
/// Currently it handles:
/// * Refernces to all bottom panel elements like bet, win and balance
/// * Handles the bet values
/// * Handles the Win Amount Addition
/// * Handles the Bet deductions
/// </summary>
public class BottomPanel : MonoBehaviour
{
    internal CoinPanel _coinPanel;
    internal ErrorHandler _errorHandler;

    [Inject]
    public void Constructor(CoinPanel coinPanel, ErrorHandler errorHandler)
    {
        _coinPanel = coinPanel;
        _errorHandler = errorHandler;
    }

    [SerializeField]
    private Button increaseBetButton;
    [SerializeField]
    private Button decreaseBetButton;

    private bool _changeBet = true;
    public bool changeBet
    {
        get { return _changeBet; }
        set
        {
            _changeBet = value;
            increaseBetButton.interactable = value;
            decreaseBetButton.interactable = value;
            if(increaseBetButton.interactable == true && decreaseBetButton.interactable == true)
            UpdateBet(_step);
        }
    }

    public Text betLabel;
    private int _totalBet = 0;
    public int totalBet
    {
        get { return _totalBet; }
        set
        {
            if (_totalBet == value)
                return;

            if (betLabel != null)
            {
                BetLabelAnimate(_totalBet, value);
            }

            _totalBet = value;
        }
    }

    public Text winLabel;
    private float _win;
    public float win
    {
        get { return _win; }
        set
        {
            _win = value;
            WinAmount(value);
            if (winLabel != null)
                winLabel.text = value.ToKMB();
        }
    }

    [SerializeField]
    private Button spinButton;
    private bool _spinAvailable;
    public bool spinAvailable
    {
        get { return _spinAvailable; }
        set
        {
            _spinAvailable = value;
            spinButton.interactable = _spinAvailable;
        }
    }

    private int[] _betvalue = { 0 };
    private int[] betValues
    {
        get {
            try
            {
                return PaytableSetup.instance.betValues;
            }
            catch
            {
                _errorHandler.ShowErrorPopup(ErrorCode.NullError);
            }
            return _betvalue;
            }
    }
    protected int _step = 0;
    
    public bool CanSpin
    {
        get
        {
            return _coinPanel.bank >= _totalBet;
        }
    }
    
    public virtual void OnChangeBet(int val)
    {
        _step = Mathf.Clamp(_step + val, 0, betValues.Length - 1);
        UpdateBet(_step);
    }

    public virtual void OnBetMax()
    {
        _step = betValues.Length - 1;
        UpdateBet(_step);
    }

    private void UpdateBet(int val)
    {
        if (val == betValues.Length - 1)
        {
            increaseBetButton.interactable = false;
        }
        else if (val == 0)
        {
            decreaseBetButton.interactable = false;
        }
        else
        {
            increaseBetButton.interactable = true;
            decreaseBetButton.interactable = true;
        }
        totalBet = betValues[val];
    }

    protected virtual void WinAmount(float value)
    {
        if (value <= 0)
            return;
        _coinPanel.Add(value);
    }
    
    private void BetLabelAnimate(float from, float to)
    {
        LeanTween.cancel(betLabel.gameObject);
        LeanTween.value(betLabel.gameObject, from, to, 0.2f).setOnUpdate((float v) =>
        {
            betLabel.text = v.ToKMB();
        });
    }
}
