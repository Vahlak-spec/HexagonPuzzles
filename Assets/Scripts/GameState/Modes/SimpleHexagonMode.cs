using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleHexagonMode : HexagonModeBase
{
    public SimpleHexagonMode() { }
    public override bool CanDestroy() => true;
    public override bool CanRotate() => true;
    public override void OnInit() 
    {
        _hexagon.multeText.text = string.Empty;
    }
    public override void OnRotated() { }
}
