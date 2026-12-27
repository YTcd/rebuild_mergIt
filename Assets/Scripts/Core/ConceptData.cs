using UnityEngine;

// 컨셉 하나의 디자인과 목표. 비어 있는 선택 항목(배경, 목표 타일, 프레임)은 표시하지 않거나 대체 표시를 쓴다.
[CreateAssetMenu(fileName = "Concept", menuName = "Mergit/Concept")]
public class ConceptData : ScriptableObject
{
    [SerializeField]
    private string displayName;
    [SerializeField, Tooltip("레벨 순서 (0번이 Lv.1)")]
    private Sprite[] itemSprites;
    [SerializeField]
    private Sprite floor;
    [SerializeField, Tooltip("선택")]
    private Sprite background;
    [SerializeField, Tooltip("선택. 비어 있으면 바닥 타일에 대표 색상을 입혀 쓴다")]
    private Sprite goalTile;
    [SerializeField, Tooltip("선택. 9-slice 테두리를 지정하면 보드 크기에 맞춰 늘어난다")]
    private Sprite boardFrame;
    [SerializeField]
    private Color accent = Color.white;
    [SerializeField, Min(0), Tooltip("생성되는 아이템 레벨 인덱스")]
    private int spawnLevel;
    [SerializeField]
    private GoalSpec[] goals;

    public string DisplayName => displayName;
    public Sprite[] ItemSprites => itemSprites;
    public Sprite Floor => floor;
    public Sprite Background => background;
    public Sprite GoalTile => goalTile;
    public Sprite BoardFrame => boardFrame;
    public Color Accent => accent;
    public int SpawnLevel => spawnLevel;
    public GoalSpec[] Goals => goals;
}
