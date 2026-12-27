using System;
using UnityEngine;

// 목표 타일 하나: 보드 칸과 요구 레벨 (0부터 시작하는 레벨 인덱스).
[Serializable]
public struct GoalSpec
{
    [SerializeField]
    private Vector2Int cell;
    [SerializeField, Min(0)]
    private int level;

    public Vector2Int Cell => cell;
    public int Level => level;

    public GoalSpec(Vector2Int cell, int level)
    {
        this.cell = cell;
        this.level = level;
    }
}
