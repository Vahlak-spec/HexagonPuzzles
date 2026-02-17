using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "LevelData", menuName = "ScriptableObjects/LevelData")]
public class LevelData : ScriptableObject
{
    [field: SerializeField] public LineData[] Lines { get; private set; }
    [field: SerializeField] public Vector3 offset { get; private set; }
    [field: SerializeField] public float scale {  get; private set; }

    [System.Serializable]
    public class LineData
    {
        [field: SerializeField] public HexagonData[] Hexagons { get; private set; }
    }

    [System.Serializable]
    public class HexagonData
    {
        [field: SerializeField] public ColorEnum color { get; private set; }
        [field: SerializeField] public HexagonDataBase mode { get; private set; }
    }
}
