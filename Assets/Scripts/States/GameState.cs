using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class GameState : GameStateBase, ILevelController
{
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _menuButton;
    [Space]
    [SerializeField] private Button _howToButton;
    [SerializeField] private GameObject _HTP_GO;
    [Space]
    [SerializeField] private ColorData[] _colorDatas;
    [SerializeField] private HexagonsLine[] _hexagonsLines;
    [Space]
    [SerializeField] private LevelData[] _levels;
    [SerializeField] private int _tempLevel;
    [SerializeField] private Transform _levelTransform;
    [Space]
    [SerializeField] private TextMeshProUGUI _levelText;

    private Coroutine _waitToCheckCoroutine;

    public override GameStateType StateType => GameStateType.Game;

    public override void Init(GameController controller)
    {
        base.Init(controller);

        _restartButton.onClick.AddListener(() => 
        { 
            StopState();
            _controller.LaunchState(GameStateType.Game, true); 
        });
        _menuButton.onClick.AddListener(() => 
        {
            StopState();
            _controller.LaunchState(GameStateType.MainMenu, true); 
        });
        _howToButton.onClick.AddListener(() => _HTP_GO.SetActive(true));

        for (int i = 0; i < _hexagonsLines.Length; i++)
            for (int j = 0; j < _hexagonsLines[i].Hexagons.Length; j++)
                _hexagonsLines[i].Hexagons[j].Init(this, GetNeibersHexagons(new Vector2Int(i, j)));
    }

    private List<Hexagon> hexagons = new List<Hexagon>();

    private Hexagon[] GetNeibersHexagons(Vector2Int vector2Int)
    {
        hexagons.Clear();

        if (CanGetHexagon(vector2Int.x, vector2Int.y - 1))
        {
            hexagons.Add(_hexagonsLines[vector2Int.x].Hexagons[vector2Int.y - 1]);
        }
        if (CanGetHexagon(vector2Int.x, vector2Int.y + 1))
        {
            hexagons.Add(_hexagonsLines[vector2Int.x].Hexagons[vector2Int.y + 1]);
        }

        if (CanGetHexagon(vector2Int.x + 1, vector2Int.y))
        {
            hexagons.Add(_hexagonsLines[vector2Int.x + 1].Hexagons[vector2Int.y]);
        }
        if (CanGetHexagon(vector2Int.x - 1, vector2Int.y))
        {
            hexagons.Add(_hexagonsLines[vector2Int.x - 1].Hexagons[vector2Int.y]);
        }

        if ((float)vector2Int.x % 2f == 0)
        {
            if (CanGetHexagon(vector2Int.x + 1, vector2Int.y - 1))
            {
                hexagons.Add(_hexagonsLines[vector2Int.x + 1].Hexagons[vector2Int.y - 1]);
            }
            if (CanGetHexagon(vector2Int.x - 1, vector2Int.y - 1))
            {
                hexagons.Add(_hexagonsLines[vector2Int.x - 1].Hexagons[vector2Int.y - 1]);
            }
        }
        else
        {
            if (CanGetHexagon(vector2Int.x + 1, vector2Int.y + 1))
            {
                hexagons.Add(_hexagonsLines[vector2Int.x + 1].Hexagons[vector2Int.y + 1]);
            }
            if (CanGetHexagon(vector2Int.x - 1, vector2Int.y + 1))
            {
                hexagons.Add(_hexagonsLines[vector2Int.x - 1].Hexagons[vector2Int.y + 1]);
            }
        }

        return hexagons.ToArray();
    }
    private bool CanGetHexagon(int i, int j)
    {
        if (i < 0) return false;
        if (j < 0) return false;
        if (i >= _hexagonsLines.Length) return false;
        if (_hexagonsLines[i].Hexagons.Length <= j) return false;

        return true;
    }
    public override void ContinueState()
    {

    }
    public override void LaunchState()
    {
        _HTP_GO.SetActive(false);

        _tempLevel = SaveManager.GetInt(SaveManager.SaveKey.TempLevel);

        if (_tempLevel >= _levels.Length)
            _tempLevel = _levels.Length - 1;

        _levelText.text = "Level " + (_tempLevel + 1).ToString();

        _levelTransform.localPosition = _levels[_tempLevel].offset;
        _levelTransform.localScale = Vector3.one * _levels[_tempLevel].scale;

        for (int i = 0; i < _hexagonsLines.Length; i++)
        {
            for (int j = 0; j < _hexagonsLines[i].Hexagons.Length; j++)
            {
                _hexagonsLines[i].Hexagons[j].OnLaunch(_levels[_tempLevel].Lines[i].Hexagons[j]);
            }
        }
    }
    public override void StopState()
    {
        for (int i = 0; i < _hexagonsLines.Length; i++)
            for (int j = 0; j < _hexagonsLines[i].Hexagons.Length; j++)
                _hexagonsLines[i].Hexagons[j].OnStop();
    }
    public bool CanHexagonActivity()
    {
        for (int i = 0; i < _hexagonsLines.Length; i++)
        {
            for (int j = 0; j < _hexagonsLines[i].Hexagons.Length; j++)
            {
                if (_hexagonsLines[i].Hexagons[j].IsActive && !_hexagonsLines[i].Hexagons[j].CanInteract)
                    return false;
            }
        }
        return true;
    }
    public Color GetColor(ColorEnum colorEnum)
    {
        return Array.Find(_colorDatas, c => c.colorType == colorEnum).color;
    }
    public void OnHexagonRemoved()
    {
        if (IsWin())
        {
            _tempLevel++;

            if(_tempLevel >= _levels.Length)
                _tempLevel = _levels.Length - 1;

            SaveManager.SaveInt(SaveManager.SaveKey.TempLevel, _tempLevel);

            _controller.LaunchState(GameStateType.Win);
            return;
        }
        if (_waitToCheckCoroutine == null)
        {
            _waitToCheckCoroutine = StartCoroutine(WaitToCheck());
        }
    }
    private bool IsWin()
    {
        for (int i = 0; i < _hexagonsLines.Length; i++)
            for (int j = 0; j < _hexagonsLines[i].Hexagons.Length; j++)
                if (_hexagonsLines[i].Hexagons[j].IsActive)
                    return false;

        return true;
    }
    private IEnumerator WaitToCheck()
    {
        while (!CanHexagonActivity())
        {
            yield return new WaitForSeconds(0.1f);
        }

        for (int i = 0; i < _hexagonsLines.Length; i++)
        {
            for (int j = 0; j < _hexagonsLines[i].Hexagons.Length; j++)
            {
                _hexagonsLines[i].Hexagons[j].TryLosed();
            }
        }

        _waitToCheckCoroutine = null;
    }
    public void Lose()
    {
        if (CanHexagonActivity())
            _controller.LaunchState(GameStateType.Lose);
    }
    [System.Serializable]
    private class ColorData
    {
        [field: SerializeField] public ColorEnum colorType { get; private set; }
        [field: SerializeField] public Color color { get; private set; }
    }
    [System.Serializable]
    private class HexagonsLine
    {
        [field: SerializeField] public Hexagon[] Hexagons { get; private set; }
    }
}
