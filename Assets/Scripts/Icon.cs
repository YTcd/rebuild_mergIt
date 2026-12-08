using DG.Tweening;
using UnityEngine;

public class Icon : MonoBehaviour
{
    [SerializeField]
    private Sprite[] iconSprites = new Sprite[5];

    private SpriteRenderer spriteRenderer;
    private int spriteIndex;
    private Vector2Int gridIndex;
    private GridHandler gridHandler;
    public bool IsBusy;
    public Vector3 BaseScale { get; private set; }
    private static readonly Color HighlightColor = new Color(1f, 0.85f, 0.3f);

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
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


        spriteRenderer.sortingOrder = 1;
        float spriteWorldSize = spriteRenderer.sprite.bounds.size.x;
        float scale = GameManager.Instance.TileSpriteSize / spriteWorldSize;
        BaseScale = new Vector3(scale, scale, 1f);
        transform.localScale = BaseScale;
    }

    // 생성 시 0 -> 1.1 -> 1 로 튀어나오는 연출
    public void PlayPopIn()
    {
        transform.DOKill(true);
        transform.localScale = Vector3.zero;
        DOTween.Sequence()
            .Append(transform.DOScale(BaseScale * 1.1f, 0.15f).SetEase(Ease.OutQuad))
            .Append(transform.DOScale(BaseScale, 0.1f).SetEase(Ease.InQuad))
            .SetTarget(transform);
    }

    // 합성 완료 시 펀치 스케일 연출
    public void PlayPunch()
    {
        transform.DOKill(true);
        transform.localScale = BaseScale;
        transform.DOPunchScale(BaseScale * 0.3f, 0.3f, 6, 0.5f);
    }

    public void SetReady(bool ready)
    {
        IsBusy = !ready;
        SetVisible(ready);
    }

    public void SetIconSprite(int index)
    {
        if (index < 0 || index >= iconSprites.Length) return;

        spriteIndex = index;
        spriteRenderer.sprite = iconSprites[index];
    }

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

        spriteRenderer.sortingOrder = 1;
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
        || spriteIndex == 4 || gridHandler.GetItem(nearestIndex).GetComponent<Icon>().IsBusy == true)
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

    // 합성 불가 위치에 드롭하면 좌우로 흔들린 뒤 원래 칸으로 돌아간다.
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
    }
}
