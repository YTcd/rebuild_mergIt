using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// GameConfig는 Assembly-CSharp에 있어 직접 참조할 수 없으므로 직렬화된 값으로 확인한다.
public class GameConfigAssetTests
{
    [Test]
    public void ResourcesAsset_LoadsAsGameConfigWithCurrentRules()
    {
        ScriptableObject config = Resources.Load<ScriptableObject>("GameConfig");

        Assert.IsNotNull(config, "Resources/GameConfig.asset is missing or its script binding is broken");
        Assert.AreEqual("GameConfig", config.GetType().Name);

        var so = new SerializedObject(config);
        Assert.AreEqual(9, so.FindProperty("gridSize").intValue);
        Assert.AreEqual(4, so.FindProperty("maxLevel").intValue);

        SerializedProperty thresholds = so.FindProperty("spawnLevelThresholds");
        Assert.AreEqual(2, thresholds.arraySize);
        Assert.AreEqual(100, thresholds.GetArrayElementAtIndex(0).intValue);
        Assert.AreEqual(500, thresholds.GetArrayElementAtIndex(1).intValue);
    }
}
