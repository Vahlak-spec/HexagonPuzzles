using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuState : GameStateBase
{
    public override GameStateType StateType => GameStateType.MainMenu;

    [SerializeField] private GameObject _uiGO;
    [Space]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [Space]
    [SerializeField] private TextMeshProUGUI _textMeshProUGUI;

    public override void Init(GameController controller)
    {
        base.Init(controller);
        _uiGO.SetActive(false);
        _playButton.onClick.AddListener(InfinityPlayButtonClick);
        _settingsButton.onClick.AddListener(SettingsButtonClick);
    }
    public override void ContinueState()
    {
        _uiGO.SetActive(true);
    }
    public override void LaunchState()
    {
        _uiGO.SetActive(true);

        _textMeshProUGUI.text = "Level" + (SaveManager.GetInt(SaveManager.SaveKey.TempLevel) + 1).ToString();
    }
    public override void StopState()
    {
        _uiGO.SetActive(false);
    }
    private void InfinityPlayButtonClick()
    {
        _controller.LaunchState(GameStateType.Game, true);
    }
    private void SettingsButtonClick()
    {
        _controller.LaunchState(GameStateType.Settings);
    }
}
