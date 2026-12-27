using DG.Tweening;
using TMPro;
using UnityEngine;

public class Icon : MonoBehaviour
{
    [SerializeField]
    private Sprite[] iconSprites = new Sprite[GameManager.MaxLevel + 1];

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;
    private TextMeshPro levelText;
    private int spriteIndex;
    private Vector2Int gridIndex;
    private GridHandler gridHandler;
    public bool IsBusy;
    public Vector3 BaseScale { get; private set; }
    private static readonly Color HighlightColor = new Color(1f, 0.85f, 0.3f);

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
        levelText = CreateLevelText();
        gridHandler = GridHandler.Instance;
    }

    void OnDisable()
    {
        transform.DOKill();
        gridHandler.ReleaseItem(gridIndex);
    }

    public void Init(Vector2Int position, int itemLevel)
    {
        transform.DOKill();
        gridIndex = position;
        IsBusy = false;
        SetVisible(true);
        SetHighlight(false);
        SetIconSprite(itemLevel);

        Vector2 coodPos = gridHandler.GetPosition(position);
        transform.position = coodPos;


        SetSortingOrder(1);
        boxCollider.size = spriteRenderer.sprite.bounds.size;
        float spriteWorldSize = spriteRenderer.sprite.bounds.size.x;
        float scale = GameManager.Instance.TileSpriteSize / spriteWorldSize;
        BaseScale = new Vector3(scale, scale, 1f);
        transform.localScale = BaseScale;

        Vector3 extents = spriteRenderer.sprite.bounds.extents;
        levelText.transform.localScale = new Vector3(1f / scale, 1f / scale, 1f);
        levelText.transform.localPosition = new Vector3(extents.x * 0.7f, -extents.y * 0.7f, 0f);
    }

    private TextMeshPro CreateLevelText()
    {
        float tileSize = GameManager.Instance.TileSpriteSize;

        GameObject badge = new GameObject("LevelBadge");
        badge.transform.SetParent(transform, false);

        TextMeshPro text = badge.AddComponent<TextMeshPro>();
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.fontSize = tileSize * 3f;
        text.fontStyle = FontStyles.Bold;
        text.outlineWidth = 0.25f;
        text.outlineColor = Color.black;
        text.rectTransform.sizeDelta = new Vector2(tileSize * 0.5f, tileSize * 0.5f);
        return text;
    }

    public void SetSortingOrder(int order)
    {
        spriteRenderer.sortingOrder = order;
        levelText.sortingOrder = order + 1;
    }

    public void PlayPopIn()
    {
        transform.DOKill(true);
        transform.localScale = Vector3.zero;
        DOTween.Sequence()
            .Append(transform.DOScale(BaseScale * 1.1f, 0.15f).SetEase(Ease.OutQuad))
            .Append(transform.DOScale(BaseScale, 0.1f).SetEase(Ease.InQuad))
            .SetTarget(transform);
    }

    public void PlayPunch()
    {
        transform.DOKill(true);
        transform.localScale = BaseScale;
        transform.DOPunchScale(BaseScale * 0.3f, 0.3f, 6, 0.5f);
    }

    public void SetIconSprite(int index)
    {
        if (index < 0 || index >= iconSprites.Length) return;

        spriteIndex = index;
        spriteRenderer.sprite = iconSprites[index];
        levelText.SetText((index + 1).ToString());
    }

    public bool IsMaxLevel => spriteIndex == GameManager.MaxLevel;

    public int GetSpriteIndex()
    {
        return spriteIndex;
    }

    public void PrepareMerge()
    {
        gridHandler.ReleaseItem(gridIndex);
        gridIndex = new Vector2Int(-1, -1);
        IsBusy = true;
    }

    public int GetScore()
    {
        return 1 << spriteIndex;
    }

    public void UpgradeItem()
    {
        IsBusy = false;
        spriteIndex++;
        SetIconSprite(spriteIndex);
    }

    public void ReturnToOriginPos()
    {
        transform.position = gridHandler.GetPosition(gridIndex);
    }

    public void SnapToNearestCell()
    {
        Vector2 currentPos = (Vector2)transform.position;
        Vector2 nearestPos = currentPos;
        Vector2Int nearestIndex = new Vector2Int();
        float minValue = float.PositiveInfinity;
        for (int i = 0; i < GameManager.GridSize; i++)
        {
            for (int j = 0; j < GameManager.GridSize; j++)
            {
                Vector2 gridPos = gridHandler.GetPosition(new Vector2Int(i, j));
                float distance = Vector2.Distance(currentPos, gridPos);
                if (distance <= minValue)
                {
                    nearestPos = gridPos;
                    minValue = distance;
                    nearestIndex.x = i;
                    nearestIndex.y = j;
                }
            }
        }

        SetSortingOrder(1);
        if (nearestIndex == gridIndex)
        {
            ReturnToOriginPos();
        }
        else if (!gridHandler.HasItem(nearestIndex))
        {
            gridHandler.ReleaseItem(gridIndex);
            gridHandler.StoreItem(nearestIndex, gameObject);
            gridIndex = nearestIndex;
            transform.position = (Vector3)nearestPos;
            AudioManager.Instance.PlaySfx(Sfx.Drop);
        }
        else if (gridHandler.GetItem(nearestIndex).GetComponent<Icon>().GetSpriteIndex() != spriteIndex
        || IsMaxLevel || gridHandler.GetItem(nearestIndex).GetComponent<Icon>().IsBusy == true)
        {
            RejectDrop();
        }
        else
        {
            gridHandler.ReleaseItem(gridIndex);
            gridIndex = new Vector2Int(-1, -1);
            IsBusy = true;
            MergeManager.Instance.MergeItem(gameObject, nearestIndex);
        }

    }

    private void RejectDrop()
    {
        IsBusy = true;
        AudioManager.Instance.PlaySfx(Sfx.Fail);

        float strength = GameManager.Instance.TileSpriteSize * 0.15f;
        transform.DOKill();
        DOTween.Sequence()
            .Append(transform.DOShakePosition(0.25f, new Vector3(strength, 0f, 0f), 20, 0f, false, true))
            .Append(transform.DOMove(gridHandler.GetPosition(gridIndex), 0.15f).SetEase(Ease.OutQuad))
            .OnComplete(() => IsBusy = false)
            .SetTarget(transform);
    }

    public void SetHighlight(bool highlight)
    {
        spriteRenderer.color = highlight ? HighlightColor : Color.white;
    }

    public void SetVisible(bool visible)
    {
        spriteRenderer.enabled = visible;
        levelText.enabled = visible;
    }
}
