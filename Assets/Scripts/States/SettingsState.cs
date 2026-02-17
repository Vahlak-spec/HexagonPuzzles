using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class SettingsState : GameStateBase
{
    public override GameStateType StateType => GameStateType.Settings;

    [SerializeField] private GameObject _uiGO;
    [Space]
    [SerializeField] private Toggle _musicToggle;
    [SerializeField] private Toggle _soundToggle;
    [Space]
    [SerializeField] private Button _backToMenu;

    public override void Init(GameController controller)
    {
        base.Init(controller);
        _uiGO.SetActive(false);

        int soundValue = (int)SaveManager.GetFloat(SaveManager.SaveKey.SoundFalue);
        int musicValue = (int)SaveManager.GetFloat(SaveManager.SaveKey.MusicValue);

        SoundsManager.SetStreamVolume(SoundStreams.EFFECTS, soundValue);
        SoundsManager.SetStreamVolume(SoundStreams.MUSIC, musicValue);

        _soundToggle.isOn = soundValue == 1;
        _musicToggle.isOn = musicValue == 1;

        _soundToggle.onValueChanged.AddListener(ChangeSoundToggle);
        _musicToggle.onValueChanged.AddListener(ChangeMusicToggle);

        _backToMenu.onClick.AddListener(() => 
        {
            _controller.LaunchState(GameStateType.MainMenu);
        });
    }
    public override void ContinueState()
    {
        _uiGO.SetActive(true);
    }
    public override void LaunchState()
    {
        _uiGO.SetActive(true);
    }
    public override void StopState()
    {
        _uiGO.SetActive(false);
    }
    private void ChangeSoundToggle(bool value)
    {
        int soundValue = value ? 1 : 0;

        SaveManager.SaveFloat(SaveManager.SaveKey.SoundFalue, soundValue);
        SoundsManager.SetStreamVolume(SoundStreams.EFFECTS, soundValue);
    }

    private void ChangeMusicToggle(bool value)
    {
        int musicValue = value ? 1 : 0;

        SaveManager.SaveFloat(SaveManager.SaveKey.MusicValue, musicValue);
        SoundsManager.SetStreamVolume(SoundStreams.MUSIC, musicValue);
    }
}
