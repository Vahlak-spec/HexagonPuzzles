using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStateBase : MonoBehaviour
{
    protected GameController _controller;

    public virtual void Init(GameController controller) => _controller = controller;

    public virtual GameStateType StateType { get; }
    public virtual void LaunchState() { }
    public virtual void ContinueState() { }
    public virtual void StopState() { }

}

public enum GameStateType
{
    MainMenu,
    Lose,
    Win,
    Pause,
    Game,
    Settings,
}
