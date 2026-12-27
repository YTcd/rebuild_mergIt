using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// 실제 씬에서 데모 루프를 돌려 본다: 생성과 합성으로 목표를 채우고 collect 해서 chip을 받는다.
// 게임 코드는 Assembly-CSharp에 있어 테스트 어셈블리가 직접 참조할 수 없으므로 리플렉션으로 호출한다.
public class DemoLoopTests
{
    private static Type T(string name) => Type.GetType($"{name}, Assembly-CSharp", true);
    private static object Find(string type) => UnityEngine.Object.FindFirstObjectByType(T(type));
    private static object Instance(string type) => T(type).BaseType.GetProperty("Instance").GetValue(null);
    private static object Call(object target, string method, params object[] args) =>
        target.GetType().GetMethod(method, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Invoke(target, args);
    private static T Get<T>(object target, string property) => (T)target.GetType().GetProperty(property).GetValue(target);

    [UnityTest]
    public IEnumerator FirstConcept_FillGoalAndCollect_AddsChips()
    {
        SceneManager.LoadScene("mainScene");
        yield return null;
        yield return null;

        object gameManager = Instance("GameManager");
        Call(Find("StartScreen"), "StartGame");
        Assert.AreEqual("Playing", Get<object>(gameManager, "State").ToString());

        object concept = Get<object>(gameManager, "Concept");
        Assert.AreEqual("Golden Tree", Get<string>(concept, "DisplayName"));

        object spawner = Find("ItemSpawner");
        object merger = Find("AutoMerger");
        Type collectType = T("CollectButton");

        // golden_tree 목표는 Lv.3 하나. Lv.1을 생성하고 자동 합성하면 결국 Lv.3이 목표로 흡수된다.
        Component collect = null;
        for (int i = 0; i < 40 && collect == null; i++)
        {
            Call(spawner, "GenerateIcon");
            Call(merger, "AutoMerge");
            yield return new WaitForSeconds(0.3f);
            collect = UnityEngine.Object.FindObjectsByType(collectType, FindObjectsSortMode.None).Cast<Component>().FirstOrDefault();
        }
        Assert.IsNotNull(collect, "goal was never filled (no active Collect button)");

        Call(collect, "Press");
        yield return new WaitForSeconds(1.5f);

        Assert.AreEqual(30, Get<int>(gameManager, "Chips"), "Lv.3 goal pays (2 + 1) * 10 chips");

        // 유일한 목표를 collect 했으므로 다음 컨셉으로 자동 전환된다.
        yield return new WaitForSeconds(1.5f);
        Assert.AreEqual("Mimic", Get<string>(Get<object>(gameManager, "Concept"), "DisplayName"));
        Assert.AreEqual("Playing", Get<object>(gameManager, "State").ToString());
        Assert.AreEqual(30, Get<int>(gameManager, "Chips"), "chips carry over to the next concept");

        Type iconType = T("Icon");
        Assert.AreEqual(0, UnityEngine.Object.FindObjectsByType(iconType, FindObjectsSortMode.None).Length, "board is cleared");
        Assert.AreEqual(3, UnityEngine.Object.FindObjectsByType(T("GoalView"), FindObjectsSortMode.None).Length, "mimic has 3 goals");
    }
}
