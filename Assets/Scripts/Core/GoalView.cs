using DG.Tweening;
using TMPro;
using UnityEngine;

// 보드 위 목표 타일 하나의 표시: 타일, 요구 아이템 실루엣과 레벨, 채워지면 체크와 Collect 버튼.
public class GoalView : MonoBehaviour
{
    private static readonly Color Silhouette = new Color(0f, 0f, 0f, 0.35f);

    private SpriteRenderer tile;
    private SpriteRenderer item;
    private SpriteRenderer check;
    private TextMeshPro levelText;
    private GameObject collectButton;

    public int Index { get; private set; }

    public static GoalView Create(Transform parent)
    {
        GoalView view = new GameObject(nameof(GoalView)).AddComponent<GoalView>();
        view.transform.SetParent(parent, false);
        view.Build();
        return view;
    }

    private void Build()
    {
        float tileSize = GameManager.Instance.TileSpriteSize;

        tile = AddRenderer("Tile", 1);
        item = AddRenderer("Item", 2);
        check = AddRenderer("Check", 4);
        check.sprite = ProceduralSprites.Check;
        check.transform.localPosition = new Vector3(tileSize * 0.3f, tileSize * 0.3f, 0f);
        check.transform.localScale = Vector3.one * (tileSize * 0.4f / check.sprite.bounds.size.x);

        levelText = AddText(transform, "Level", "", tileSize * 2.5f, 3);
        levelText.transform.localPosition = new Vector3(0f, -tileSize * 0.32f, 0f);

        collectButton = new GameObject("CollectButton");
        collectButton.transform.SetParent(transform, false);
        collectButton.transform.localPosition = new Vector3(0f, -tileSize * 0.28f, 0f);
        SpriteRenderer buttonSprite = collectButton.AddComponent<SpriteRenderer>();
        buttonSprite.sprite = ProceduralSprites.Button;
        buttonSprite.sortingOrder = 6;
        float buttonScale = tileSize * 0.9f / buttonSprite.sprite.bounds.size.x;
        collectButton.transform.localScale = new Vector3(buttonScale, buttonScale, 1f);
        collectButton.AddComponent<BoxCollider2D>().size = buttonSprite.sprite.bounds.size;
        collectButton.AddComponent<CollectButton>().View = this;

        TextMeshPro label = AddText(collectButton.transform, "Label", "Collect", tileSize * 1.8f, 7);
        label.transform.localScale = Vector3.one / buttonScale;
    }

    private SpriteRenderer AddRenderer(string name, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = order;
        return sr;
    }

    private static TextMeshPro AddText(Transform parent, string name, string text, float fontSize, int order)
    {
        float tileSize = GameManager.Instance.TileSpriteSize;
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.outlineWidth = 0.25f;
        tmp.outlineColor = Color.black;
        tmp.sortingOrder = order;
        tmp.rectTransform.sizeDelta = new Vector2(tileSize * 1.2f, tileSize * 0.4f);
        tmp.SetText(text);
        return tmp;
    }

    // 대기 상태로 표시한다: 컨셉의 목표 타일(없으면 바닥 타일에 대표 색상)과 요구 아이템 실루엣.
    public void Show(int index, Vector3 position, ConceptData concept, GoalSpec goal)
    {
        float tileSize = GameManager.Instance.TileSpriteSize;
        Index = index;
        transform.position = position;
        transform.DOKill();
        transform.localScale = Vector3.one;
        gameObject.SetActive(true);

        tile.sprite = concept.GoalTile != null ? concept.GoalTile : concept.Floor;
        tile.color = concept.GoalTile != null ? Color.white : concept.Accent;
        tile.transform.localScale = Vector3.one * (tileSize / tile.sprite.bounds.size.x);

        item.sprite = concept.ItemSprites[goal.Level];
        item.color = Silhouette;
        item.transform.localScale = Vector3.one * (tileSize * 0.8f / item.sprite.bounds.size.x);

        levelText.SetText("Lv.{0}", goal.Level + 1);
        levelText.enabled = true;
        check.enabled = false;
        collectButton.SetActive(false);
    }

    public void SetFilled()
    {
        item.color = Color.white;
        levelText.enabled = false;
        check.enabled = true;
        collectButton.SetActive(true);
        transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 6, 0.5f);
    }

    public void SetCollected()
    {
        collectButton.SetActive(false);
        item.color = new Color(1f, 1f, 1f, 0.5f);
    }
}
