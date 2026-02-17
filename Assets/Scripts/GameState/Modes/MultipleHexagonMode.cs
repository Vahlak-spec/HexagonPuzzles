using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultipleHexagonMode : HexagonModeBase
{
    private int _left;

    public MultipleHexagonMode(int needDestroide)
    {
        _left = needDestroide;
    }

    public override bool CanDestroy()
    {
        _left--;
        if (_left <= 0)
            return true;

        if(_left == 1)
            _hexagon.multeText.text = string.Empty;
        else
            _hexagon.multeText.text = "X" + _left;

        return false;
    }

    public override bool CanRotate() => true;

    public override void OnInit()
    {
        _hexagon.multeText.text = "X" + _left;
    }

    public override void OnRotated()
    {

    }
}
