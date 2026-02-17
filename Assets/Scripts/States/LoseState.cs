using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoseState : GameStateBase
{
    public override GameStateType StateType => GameStateType.Lose;
    
    [SerializeField] private TextMeshProUGUI _text;
    [Space]
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _toMainMenuButton;
    [Space]
    [SerializeField] private GameObject _uiGO;
    [Space]
    [SerializeField] private string[] _texts;

    public override void Init(GameController controller)
    {
        base.Init(controller);

        _restartButton.onClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            _controller.LaunchState(GameStateType.Game, true);
        }));
        _toMainMenuButton.onClick.AddListener((UnityEngine.Events.UnityAction)(() =>
        {
            _controller.LaunchState(GameStateType.MainMenu, true);
        }));
    }
    public override void ContinueState()
    {
        _uiGO.SetActive(true);
    }
    public override void LaunchState()
    {
        SoundsManager.PlaySound("Lose");

        _uiGO.SetActive(true);

        _text.text = _texts[Random.Range(0, _texts.Length)];
    }
    public override void StopState()
    {
        _uiGO.SetActive(false);
    }
}
