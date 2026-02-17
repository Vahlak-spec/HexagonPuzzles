using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockHexagonMode : HexagonModeBase
{
    public override bool CanDestroy() => true;

    public override bool CanRotate() => false;

    public override void OnInit() 
    {
        _hexagon.lockSprite.gameObject.SetActive(true);
    }
    public override void OnRotated() { }

}
