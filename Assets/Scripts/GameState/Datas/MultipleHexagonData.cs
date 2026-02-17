using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MultipleHexagonData", menuName = "ScriptableObjects/MultipleHexagonData")]
public class MultipleHexagonData : HexagonDataBase
{
    [SerializeField] private int _count;

    public override HexagonModeBase Bind()
    {
        return new MultipleHexagonMode(_count);
    }
}
