using System.Collections.Generic;
using UnityEngine;

public enum GoalState { Waiting, Filled, Collected }

// 컨셉 하나의 목표 진행 상태. 아이템이 목표를 채우면 Filled, collect 하면 Collected.
public sealed class GoalTracker
{
    private readonly GoalSpec[] specs;
    private readonly GoalState[] states;

    public GoalTracker(IReadOnlyList<GoalSpec> goals)
    {
        specs = new GoalSpec[goals.Count];
        for (int i = 0; i < goals.Count; i++) specs[i] = goals[i];
        states = new GoalState[specs.Length];
    }

    public int Count => specs.Length;
    public GoalSpec this[int index] => specs[index];
    public GoalState StateOf(int index) => states[index];

    public bool AllCollected
    {
        get
        {
            foreach (GoalState state in states)
                if (state != GoalState.Collected) return false;
            return true;
        }
    }

    // level을 요구하는 대기 중 목표 가운데 from에서 가장 가까운 것을 채운다. 거리가 같으면 앞 번호.
    public bool TryClaim(int level, Vector2Int from, out int index)
    {
        index = -1;
        int bestDistance = int.MaxValue;
        for (int i = 0; i < specs.Length; i++)
        {
            if (states[i] != GoalState.Waiting || specs[i].Level != level) continue;

            int distance = (specs[i].Cell - from).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                index = i;
            }
        }

        if (index < 0) return false;
        states[index] = GoalState.Filled;
        return true;
    }

    public bool Collect(int index)
    {
        if (states[index] != GoalState.Filled) return false;
        states[index] = GoalState.Collected;
        return true;
    }
}
