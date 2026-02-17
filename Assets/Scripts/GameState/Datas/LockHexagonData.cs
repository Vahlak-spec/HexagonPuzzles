using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LockHexagonData", menuName = "ScriptableObjects/LockHexagonData")]
public class LockHexagonData : HexagonDataBase
{
    public override HexagonModeBase Bind()
    {
        return new LockHexagonMode();
    }
}
