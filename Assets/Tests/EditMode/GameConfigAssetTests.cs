using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// GameConfig, ConceptData는 Assembly-CSharp에 있어 직접 참조할 수 없으므로 직렬화된 값으로 확인한다.
public class GameConfigAssetTests
{
    private SerializedObject config;

    [SetUp]
    public void SetUp()
    {
        ScriptableObject asset = Resources.Load<ScriptableObject>("GameConfig");
        Assert.IsNotNull(asset, "Resources/GameConfig.asset is missing or its script binding is broken");
        Assert.AreEqual("GameConfig", asset.GetType().Name);
        config = new SerializedObject(asset);
    }

    [Test]
    public void BoardRules_MatchCurrentGame()
    {
        Assert.AreEqual(9, config.FindProperty("gridSize").intValue);
        Assert.AreEqual(4, config.FindProperty("maxLevel").intValue);
    }

    [Test]
    public void Concepts_AreThreeInDemoOrder()
    {
        CollectionAssert.AreEqual(
            new[] { "Golden Tree", "Mimic", "Teacup Ghost" },
            Concepts().ConvertAll(c => c.FindProperty("displayName").stringValue));
    }

    [Test]
    public void EachConcept_HasArtForEveryLevelAndValidGoals()
    {
        int gridSize = config.FindProperty("gridSize").intValue;
        int maxLevel = config.FindProperty("maxLevel").intValue;

        foreach (SerializedObject concept in Concepts())
        {
            string name = concept.targetObject.name;

            SerializedProperty items = concept.FindProperty("itemSprites");
            Assert.AreEqual(maxLevel + 1, items.arraySize, $"{name}: item sprite count");
            for (int i = 0; i < items.arraySize; i++)
                Assert.IsNotNull(items.GetArrayElementAtIndex(i).objectReferenceValue, $"{name}: item sprite {i}");
            Assert.IsNotNull(concept.FindProperty("floor").objectReferenceValue, $"{name}: floor");

            int spawnLevel = concept.FindProperty("spawnLevel").intValue;
            Assert.That(spawnLevel, Is.InRange(0, maxLevel), $"{name}: spawn level");

            SerializedProperty goals = concept.FindProperty("goals");
            Assert.That(goals.arraySize, Is.InRange(1, 5), $"{name}: goal count");
            var cells = new HashSet<Vector2Int>();
            for (int i = 0; i < goals.arraySize; i++)
            {
                SerializedProperty goal = goals.GetArrayElementAtIndex(i);
                Vector2Int cell = goal.FindPropertyRelative("cell").vector2IntValue;
                int level = goal.FindPropertyRelative("level").intValue;

                Assert.That(cell.x, Is.InRange(0, gridSize - 1), $"{name}: goal {i} x");
                Assert.That(cell.y, Is.InRange(0, gridSize - 1), $"{name}: goal {i} y");
                Assert.IsTrue(cells.Add(cell), $"{name}: goal {i} shares a cell");
                Assert.That(level, Is.InRange(spawnLevel, maxLevel), $"{name}: goal {i} level");
            }
        }
    }

    private List<SerializedObject> Concepts()
    {
        SerializedProperty list = config.FindProperty("concepts");
        var result = new List<SerializedObject>();
        for (int i = 0; i < list.arraySize; i++)
        {
            Object concept = list.GetArrayElementAtIndex(i).objectReferenceValue;
            Assert.IsNotNull(concept, $"concept {i} reference is broken");
            result.Add(new SerializedObject(concept));
        }
        return result;
    }
}
