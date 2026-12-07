using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UnityEngine.SceneManagement;
using Newtonsoft.Json;

/// <summary>
/// Handles Ui queries
/// It handles
/// - UI Events
///   * Start Spining
///   * Switch Scene
///
///Note:
/// Any additional UI Events 
/// * Needs to be handled by this class
/// </summary>
public class UIManager : MonoBehaviour
{
    //Injecting Dependencies 
    [InjectOptional]
    private  GameStateManager _gameStateManager;

    [Inject]
    ErrorHandler _errorHandler;

    /// <summary>
    /// Function to switch to PreSpin State
    /// </summary>
    public void StartSpining()
    {
        if (_gameStateManager._currentGameState == GameState.Idle)
        _gameStateManager.ChangeState(GameState.PreSpin);
    }
    
    /// <summary>
    /// Switch from Loading Scene to Game Scene and Downloads the paytable json
    /// </summary>
    public void SwitchScene()
    {
        StartCoroutine(BackendHttpsCalls.GetSlotConfig((payTable, list) =>
        {
            if (payTable == null || list == null)
            {
                _errorHandler.ShowErrorPopup(ErrorCode.NetworkError);
            }
            else
            {
                PaytableSetup.instance.currentTableInfo = payTable;
                PaytableSetup.instance.SetUpPayTable();
                PaytableSetup.instance.betValues = ToArray(list);
                SceneManager.LoadScene(1, LoadSceneMode.Single);
            }
        }));
    }
    /// <summary>
    /// Helper Function to convert object type to an Integer Array
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static int[] ToArray(object obj)
    {
        var json = JsonConvert.SerializeObject(obj);
        var arr = JsonConvert.DeserializeObject<int[]>(json);
        return arr;
    }
}
