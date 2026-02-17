using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] private GameStateBase[] _states;
    [SerializeField] private GameStateType _startstate;
    [Space]
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioMixerGroup _soundsGroup;
    [SerializeField] private AudioMixerGroup _musicGroup;
    [Space]
    [SerializeField] private Image _transition;

    private Sequence _transitionSequence;

    public void Start()
    {
        _transition.DOFade(0, 0);
        _transition.gameObject.SetActive(false);

        SoundsManager.InitPool(_soundsGroup, _musicGroup, _audioMixer);
        SoundsManager.PlayMusic("GameMusic");
        foreach (var item in _states)
        {
            item.Init(this);
            item.StopState();
        }

        Array.Find<GameStateBase>(_states, s => s.StateType == _startstate).LaunchState();
    }

    public void LaunchState(GameStateType state, bool _playTransition = false)
    {
        if (_transitionSequence != null)
            return;

        if (_playTransition)
        {
            _transitionSequence = DOTween.Sequence();

            _transition.gameObject.SetActive(true);

            _transitionSequence.Append(_transition.DOFade(1, 0.5f));
            _transitionSequence.AppendCallback(() =>
            {
                foreach (var item in _states)
                {
                    item.StopState();
                }
                Array.Find<GameStateBase>(_states, s => s.StateType == state).LaunchState();
            });
            _transitionSequence.Append(_transition.DOFade(0, 0.5f));
            _transitionSequence.AppendCallback(() => { _transition.gameObject.SetActive(false); _transitionSequence = null; });
        }
        else
        {
            foreach (var item in _states)
            {
                item.StopState();
            }

            Array.Find<GameStateBase>(_states, s => s.StateType == state).LaunchState();
        }
    }
    public void ContinueState(GameStateType state)
    {
        foreach (var item in _states)
        {
            item.StopState();
        }

        Array.Find<GameStateBase>(_states, s => s.StateType == state).ContinueState();
    }
}
