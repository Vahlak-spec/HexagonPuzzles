using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class HexagonModeBase
{
    protected Hexagon _hexagon;
    public void Init(Hexagon hexagon)
    {
        _hexagon = hexagon;
        OnInit();
    }
    public abstract void OnInit();
    public abstract void OnRotated();
    public abstract bool CanDestroy();
    public abstract bool CanRotate();
}
