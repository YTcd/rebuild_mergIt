using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 씬을 실제로 열어 스크립트 삭제나 메서드 이름 변경으로 깨진 참조가 없는지 확인한다.
public class MainSceneTests
{
    private const string ScenePath = "Assets/Scenes/mainScene.unity";

    private static GameObject[] OpenAllObjects()
    {
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        return scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .Select(t => t.gameObject)
            .ToArray();
    }

    [Test]
    public void HasNoMissingScripts()
    {
        string[] broken = OpenAllObjects()
            .Where(go => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go) > 0)
            .Select(go => go.name)
            .ToArray();

        CollectionAssert.IsEmpty(broken);
    }

    [Test]
    public void ButtonClicksPointToExistingMethods()
    {
        foreach (Button button in OpenAllObjects().SelectMany(go => go.GetComponents<Button>()))
        {
            UnityEvent onClick = button.onClick;
            for (int i = 0; i < onClick.GetPersistentEventCount(); i++)
            {
                UnityEngine.Object target = onClick.GetPersistentTarget(i);
                string method = onClick.GetPersistentMethodName(i);
                Assert.IsNotNull(target, $"{button.name}: listener {i} has no target");
                Assert.IsNotNull(UnityEventBase.GetValidMethodInfo(target, method, Type.EmptyTypes),
                    $"{button.name}: {target.GetType().Name}.{method} not found");
            }
        }
    }
}
