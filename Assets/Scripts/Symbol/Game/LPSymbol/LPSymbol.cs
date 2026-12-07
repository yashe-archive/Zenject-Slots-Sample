using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

/// <summary>
/// Enum for all Symbol Types
/// </summary>
public enum SymbolType
{
    SymbolNone = 1,
    SymbolMA1 = 2,
    SymbolMA2 = 3,
    SymbolMA3 = 4,
    SymbolMA4 = 5,
    SymbolMI1 = 6,
    SymbolMI2 = 7,
    SymbolMI3 = 8,
    SymbolMI4 = 9,
    SymbolMI5 = 10,
    SymbolScatter = 11,
    SymbolWild = 12,
}

/// <summary>
/// Base Symbol Class
/// It holds:
/// - Symbol queries will be handled by this.
/// - For now it has:  
///   * Changing the type of symbols
///
/// Note:
/// Any additional Symbol queries
///  * Needs to be handled by this extension of this class
/// </summary>
[RequireComponent(typeof(Image))]
public class LPSymbol : MonoBehaviour
{
    //Referneces
    List<ISymbolData> symbolData;
    protected ISymbolData currentSymbolData;
    public Dictionary<SymbolType, ISymbolData> dictionaryData;
    public SymbolType symbolType;
    public Cell cell;
    [HideInInspector] public LPSymbol replacement = null;
    [SerializeField]
    internal Image _image;
    private RectTransform _rect;
    private int _animationId;
    
    public AnimationData wildExpand;
    public AnimationData wildExpandStay;

    private LostPrincessReelManager _reelManager;
    /// <summary>
    /// Current FLSymbol Reference
    /// </summary>
    internal LPSymbol flSymbol
    {
        get
        {
            return this;
        }
    }

    //Injecting Symbol Data 
    [Inject]
    public void Constructor(SymbolMA1 symbolMA1,SymbolMI2 symbolMI2, SymbolMI1 symbolMI1, SymbolMA3 symbolMA3,
        SymbolMA4 symbolMA4,SymbolMA2 symbolMA2, SymbolMI3 symbolMI3,SymbolMI4 symbolMI4,SymbolMI5 symbolMI5,
        SymbolScatter symbolScatter,SymbolWild symbolWild, LostPrincessReelManager reelManager)
    {
        symbolData = new List<ISymbolData>();

        symbolData.Add(symbolMA1);
        symbolData.Add(symbolMA2);
        symbolData.Add(symbolMA3);
        symbolData.Add(symbolMA4);

        symbolData.Add(symbolMI1);
        symbolData.Add(symbolMI2);
        symbolData.Add(symbolMI3);
        symbolData.Add(symbolMI4);
        symbolData.Add(symbolMI5);

        symbolData.Add(symbolScatter);
        symbolData.Add(symbolWild);

        _reelManager = reelManager;

    }

    //Create dictonary based on the symbol data
    void Awake()
    {
        _rect = transform as RectTransform;
        dictionaryData = CreateDictionaryData(symbolData);

    }

    /// <summary>
    /// Create Symbol at Position with Cell and type 
    /// </summary>
    /// <param name="type"></param>
    /// <param name="cell"></param>
    /// <param name="position"></param>
    public void StartWith(SymbolType type, Cell cell, Vector3 position)
    {
        this.cell = cell;
        _rect.localPosition = position;
        SetType(type);
    }

    /// <summary>
    /// Set Symbol Type
    /// </summary>
    /// <param name="type"></param>
    public void SetType(SymbolType type)
    {
        if (type == SymbolType.SymbolNone)
        {
            _image.sprite = null;
            _image.rectTransform.sizeDelta = Vector3.zero;
            return;
        }

        symbolType = type;
        _rect.pivot = new Vector2(0.5f, 0.5f);
        replacement = null;

        currentSymbolData = dictionaryData[type];
        Debug.Assert(currentSymbolData != null, "Coundn't find data for type " + type);

        _image.sprite = currentSymbolData.SpriteReference;
        _image.SetNativeSize();
        //_image.rectTransform.sizeDelta = new Vector2(250f, 250f);
        _image.transform.localScale = new Vector3(1f, 1f, 1f);
    }

    /// <summary>
    /// Create Dictionary with SymbolType as key and SymbolData as value
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    private Dictionary<SymbolType, ISymbolData> CreateDictionaryData(List<ISymbolData> data)
    {
        Dictionary<SymbolType, ISymbolData> dictionary = new Dictionary<SymbolType, ISymbolData>();
        for (int i = 0; i < data.Count; i++)
        {
            dictionary.Add(data[i].SymbolType, data[i]);
        }

        return dictionary;
    }

    /// <summary>
    /// Function to get the current paytable info
    /// </summary>
    /// <returns></returns>
    public CSRule Rule()
    {
        return currentSymbolData.Rule;
    }

    /// <summary>
    /// Function to start animating the symbol
    /// </summary>
    /// <param name="payline"></param>
    /// <param name="multiplier"></param>
    public virtual void StartAnimation(CSPayline payline, float multiplier = 1f)
    {
        if (replacement != null)
        {
            _animationId = replacement.ExpandWildStayAnimation(multiplier);
        }
        else
        {
            _animationId = AnimateWithFrames(_image, currentSymbolData.AnimationData, multiplier).id;
        }
    }

    /// <summary>
    /// Funciton to Animate the expanding wild symbol
    /// </summary>
    /// <param name="multiplier"></param>
    /// <returns></returns>
    private int ExpandWildStayAnimation(float multiplier)
    {
        return AnimateWithFrames(_image, wildExpandStay, multiplier).id;
    }

    /// <summary>
    /// Function to Stop the current Animation
    /// </summary>
    public virtual void StopAnimation()
    {
        LeanTween.cancel(_animationId);
    }

    /// <summary>
    /// LeanTween Function to animate the symbol
    /// </summary>
    /// <param name="image"></param>
    /// <param name="animationData"></param>
    /// <param name="multiplier"></param>
    /// <param name="reverse"></param>
    /// <returns></returns>
    private LTDescr AnimateWithFrames(Image image, AnimationData animationData, float multiplier = 1f, bool reverse = false)
    {
        int prev = -1;
        int count = animationData.frames.Length;

        return LeanTween.value(image.gameObject, 0f, 1f, animationData.duration * multiplier).setOnUpdate(delegate (float a) {
            for (int i = 0; i < count; i++)
            {
                float v = a;
                if (reverse) v = 1f - v;
                int index = (int)((count - 1) * v);
                if (index != prev)
                {
                    image.sprite = animationData.frames[index];
                    prev = index;
                }
            }
        });
    }
    
    /// <summary>
    /// Function to Setup Expand Wild symbol 
    /// </summary>
    /// <returns></returns>
    public float SetExpand()
    {
        _image.sprite = wildExpand.frames[0];
        _image.SetNativeSize();
         var _size = new Vector2(_reelManager._tileSize.x, _reelManager._tileSize.y * 3);
        (transform as RectTransform).sizeDelta = _size;
        transform.localScale = new Vector3(1f, 1f, 1f);
        AnimateWithFrames(_image, wildExpand);
        return wildExpand.duration;
    }


    /// <summary>
    /// Using factory to create dynamic instance to ensure that dependencies are filled in by zenject.
    /// </summary>
    public class Factory : PlaceholderFactory<LPSymbol>
    {

    }
}
