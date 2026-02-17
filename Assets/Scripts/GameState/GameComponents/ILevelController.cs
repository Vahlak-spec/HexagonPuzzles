using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ILevelController
{
    public bool CanHexagonActivity();
    public Color GetColor(ColorEnum colorEnum);
    public void Lose();
    public void OnHexagonRemoved();
}
