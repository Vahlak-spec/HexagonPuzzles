using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static LevelData;

public class Hexagon : MonoBehaviour
{
    public bool IsActive => gameObject.activeSelf;
    public bool CanInteract => gameObject.activeSelf && _rotateSequence == null && _removeSequence == null;
    public ColorEnum TempColor => _tempColor;

    [SerializeField] private Transform _scaleTransform;
    [SerializeField] private Transform _rotateTransform;
    [SerializeField] private SpriteRenderer _sprite;
    [SerializeField] private Collider2D _collider;
    [Space]
    [SerializeField] private float _rotateAngle;
    [field: SerializeField] public TextMeshProUGUI multeText { get; private set; }
    [field: SerializeField] public SpriteRenderer lockSprite { get; private set; }

    private Hexagon[] _neibersHexagon;

    private ColorEnum _tempColor;

    private ILevelController _levelController;

    private Sequence _rotateSequence;
    private Sequence _removeSequence;

    private Coroutine _waitToTryRemove;

    private HexagonModeBase _mode;

    public void Init(ILevelController levelController, Hexagon[] neibersHexagon)
    {
        _neibersHexagon = neibersHexagon;
        _levelController = levelController;
    }
    public void OnLaunch(HexagonData data)
    {
        _collider.enabled = true;

        lockSprite.gameObject.SetActive(false);
        multeText.text = string.Empty;

        if (data.color == ColorEnum.None)
        {
            gameObject.SetActive(false);
            return;
        }

        _mode = data.mode.Bind();
        _mode.Init(this);

        _tempColor = data.color;

        if (_removeSequence != null)
            _removeSequence.Kill();

        if (_rotateSequence != null)
            _rotateSequence.Kill();

        _sprite.color = _levelController.GetColor(data.color);
        gameObject.SetActive(true);
        _rotateTransform.eulerAngles = Vector3.zero;
        _scaleTransform.localScale = Vector3.one;
    }
    public void OnStop()
    {
        if (_removeSequence != null)
            _removeSequence.Kill();

        if (_rotateSequence != null)
            _rotateSequence.Kill();

        if (_waitToTryRemove != null)
            StopCoroutine(_waitToTryRemove);

        _collider.enabled = false;
    }
    public void TryRotate()
    {
        _rotateSequence = DOTween.Sequence();

        Vector3 newRotate = _rotateTransform.eulerAngles;
        newRotate.z += _rotateAngle;

        SoundsManager.PlaySound("Rotate");

        _rotateSequence.Append(_rotateTransform.DORotate(newRotate, 0.5f));

        _rotateSequence.InsertCallback(0.2f, () =>
        {
            for (int i = 0; i < _neibersHexagon.Length; i++)
            {
                if (_neibersHexagon[i].TempColor == _tempColor && _neibersHexagon[i].CanInteract)
                    _neibersHexagon[i].TryRotate();
            }
        });
        _rotateSequence.InsertCallback(0.3f, () =>
        {
            _sprite.color = _levelController.GetColor(Utile.GetNextEnum(_tempColor));
        });
        _rotateSequence.AppendCallback(() =>
        {
            _tempColor = Utile.GetNextEnum(_tempColor);
            _rotateSequence = null;

            TryRemove();
        });
    }
    private void TryRemove()
    {
        _waitToTryRemove = StartCoroutine(WaitToTryRemove());
    }
    private IEnumerator WaitToTryRemove()
    {
        while (!_levelController.CanHexagonActivity())
        {
            yield return new WaitForSeconds(0.1f);
        }

        int j = 0;
        int k = 0;

        for (int i = 0; i < _neibersHexagon.Length; i++)
        {
            if (!_neibersHexagon[i].CanInteract) continue;

            if (_neibersHexagon[i].TempColor == _tempColor)
            {
                j++;
                k = i;
            }
        }

        if (j == 1)
        {
            if (_neibersHexagon[k].CanRemove(this))
                RemoveAllAround();
        }
        if (j > 1)
        {
            RemoveAllAround();
        }
    }
    public bool CanRemove(Hexagon hexagon)
    {
        for (int i = 0; i < _neibersHexagon.Length; i++)
        {
            if (_neibersHexagon[i] != hexagon && _neibersHexagon[i].TempColor == _tempColor)
                return true;
        }

        return false;
    }
    public void RemoveAllAround()
    {
        _removeSequence = DOTween.Sequence();

        bool canDestroy = _mode.CanDestroy();

        if (canDestroy)
            _removeSequence.Append(_scaleTransform.DOScale(Vector3.zero, 0.5f));
        else
        {
            _removeSequence.Append(_scaleTransform.DOScale(Vector3.one * 0.75f, 0.3f));
            _removeSequence.Append(_scaleTransform.DOScale(Vector3.one, 0.2f));
        }

        _removeSequence.InsertCallback(0.1f, () =>
        {
            for (int i = 0; i < _neibersHexagon.Length; i++)
            {
                if (_neibersHexagon[i].CanInteract && _neibersHexagon[i].TempColor == _tempColor)
                    _neibersHexagon[i].RemoveAllAround();
            }
        });

        if (canDestroy)
            _removeSequence.AppendCallback(() =>
            {
                SoundsManager.PlaySound("Remove");

                gameObject.SetActive(false);
                _removeSequence = null;

                _levelController.OnHexagonRemoved();
            });
        else
            _removeSequence.AppendCallback(() =>
            {
                _removeSequence = null;
            });
    }
    private void OnMouseDown()
    {
        if (!_levelController.CanHexagonActivity())
            return;

        if (!_mode.CanRotate())
            return;

        TryRotate();
    }

    internal void TryLosed()
    {
        if (!IsActive) return;

        int j = 0;
        int k = 0;

        for (int i = 0; i < _neibersHexagon.Length; i++)
        {
            if (_neibersHexagon[i].IsActive)
            {
                j++;
                k = i;
            }
        }

        if (j == 1)
        {
            if (!_neibersHexagon[k].HaveActiveNeibBesides(this))
            {
                Lose();
            }
        }
        if (j == 0)
        {
            Lose();
        }
    }
    public bool HaveActiveNeibBesides(Hexagon hexagon)
    {
        for (int i = 0; i < _neibersHexagon.Length; i++)
        {
            if (_neibersHexagon[i].IsActive && _neibersHexagon[i] != hexagon)
                return true;
        }

        return false;
    }
    public void Lose()
    {
        _sprite.color = Color.gray;

        _levelController.Lose();
    }
}
