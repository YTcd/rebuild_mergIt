using UnityEngine;

// 게임 규칙 수치. Resources/GameConfig 에셋에서 읽는다.
[CreateAssetMenu(fileName = "GameConfig", menuName = "Mergit/Game Config")]
public class GameConfig : ScriptableObject
{
    [SerializeField, Min(2)]
    private int gridSize = 9;
    [SerializeField, Min(1), Tooltip("최고 레벨 인덱스 (0부터). Icon 스프라이트 수 - 1")]
    private int maxLevel = 4;
    [SerializeField, Tooltip("점수가 각 값 이상이면 생성 레벨이 1씩 오른다")]
    private int[] spawnLevelThresholds = { 100, 500 };

    public int GridSize => gridSize;
    public int MaxLevel => maxLevel;
    public int MaxSpawnLevel => maxLevel - 1;
    public int[] SpawnLevelThresholds => spawnLevelThresholds;

    private static GameConfig current;
    public static GameConfig Current
    {
        get
        {
            if (current == null)
            {
                current = Resources.Load<GameConfig>(nameof(GameConfig));
                if (current == null)
                {
                    Debug.LogError("Resources/GameConfig.asset이 없어 기본값을 사용합니다.");
                    current = CreateInstance<GameConfig>();
                }
            }
            return current;
        }
    }
}
