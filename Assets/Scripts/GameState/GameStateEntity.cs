using System;
using Zenject;

/// <summary>
/// Base class for GameStates
/// It holds
///  - Game state will be handled by this.
///  - For now it has
///    * Game Initilize for server interact
///    * Game Idle
///    * Game Pre-spin
///    * Game Spin
///    * Switch to idle once receive response from server.
///
/// Note:
/// Any additional game state
///  * Needs to be handled by this extension of this class
/// </summary>
public abstract class GameStateEntity : IInitializable, ITickable, IDisposable
{
    public virtual void Dispose()
    {

    }

    public virtual void Start()
    {
       
    }

    public virtual void Initialize()
    {
      
    }

    public virtual void Tick()
    {
     
    }
}
