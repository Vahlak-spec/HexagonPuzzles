using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SimpleHexagonData", menuName = "ScriptableObjects/SimpleHexagonData")]
public class SimpleHexagonData : HexagonDataBase
{
    public override HexagonModeBase Bind()
    {
        HexagonModeBase mode = new SimpleHexagonMode();
        return mode;
    }
}
