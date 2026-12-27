using UnityEngine;

// 목표 타일의 Collect 버튼. DraggerInputHandler가 클릭을 넘겨준다.
public class CollectButton : MonoBehaviour
{
    public GoalView View;

    public void Press() => GoalManager.Instance.Collect(View.Index);
}
