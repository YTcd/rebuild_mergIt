using System;
using DG.Tweening;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField]
    private Camera mainCamera;
    [SerializeField]
    private Sprite tileSprite;
    [SerializeField]
    private GameObject board;
    [SerializeField]
    private RectTransform mergeButton;
    [SerializeField]
    private float buttonMargin = 24f;
    [SerializeField, Range(0.1f, 0.4f)]
    private float maxStripFraction = 0.22f;

    public const int GridSize = 9;
    public const int MaxLevel = 4;
    public const int MaxSpawnLevel = MaxLevel - 1;

    private float boardSize;
    private int lastWidth, lastHeight;

    public float TileSpriteSize = 74f;
    public Rect BoardBounds;

    private readonly GameStateMachine stateMachine = new GameStateMachine();
    public GameState State => stateMachine.State;
    public bool IsPlaying => State == GameState.Playing;
    public bool ChangeState(GameState next) => stateMachine.TryChange(next);

    public int Score { get; private set; }
    public event Action<int> ScoreChanged;

    protected override void OnAwake()
    {
        boardSize = TileSpriteSize * GridSize;
        Fit();
        GenerateBoard();
        MergeManager.Instance.Merged += (_, score) => AddScore(score);
    }

    // 플레이 중에만 점수를 더하고 ScoreChanged로 알린다.
    public void AddScore(int amount)
    {
        if (amount == 0 || !IsPlaying) return;

        Score += amount;
        ScoreChanged?.Invoke(Score);
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
            Fit();
    }

    private void Fit()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float w = Screen.width;
        float h = Screen.height;
        bool landscape = w >= h;
        float longAxis = Mathf.Max(w, h);
        float shortAxis = Mathf.Min(w, h);

        float freePixels = longAxis - shortAxis;

        Vector2 btnSize = mergeButton != null ? mergeButton.sizeDelta + mergeButton.anchoredPosition : new Vector2(160f, 131f);
        float needed = (landscape ? btnSize.x : btnSize.y) + 2f * buttonMargin;

        float boardScreenSize;
        float buttonScale;
        if (freePixels >= needed)
        {
            boardScreenSize = shortAxis;
            buttonScale = 1f;
        }
        else
        {
            float stripPixels = Mathf.Min(needed, longAxis * maxStripFraction);
            boardScreenSize = longAxis - stripPixels;
            buttonScale = Mathf.Min(1f, stripPixels / needed);
        }

        float worldPerPixel = boardSize / boardScreenSize;
        mainCamera.orthographicSize = worldPerPixel * h / 2f;

        Vector3 camPos = mainCamera.transform.position;
        if (landscape)
        {
            camPos.x = (w / 2f - boardScreenSize / 2f) * worldPerPixel;
            camPos.y = 0f;
        }
        else
        {
            camPos.x = 0f;
            camPos.y = -(h / 2f - boardScreenSize / 2f) * worldPerPixel;
        }
        mainCamera.transform.position = camPos;

        if (mergeButton != null)
            mergeButton.localScale = new Vector3(buttonScale, buttonScale, 1f);
    }

    public void ShakeCamera()
    {
        Transform cam = mainCamera.transform;
        cam.DOComplete();
        cam.DOShakePosition(0.35f, new Vector3(TileSpriteSize * 0.15f, TileSpriteSize * 0.15f, 0f), 20);
    }

    private void GenerateBoard()
    {
        float spriteWorldSize = tileSprite.bounds.size.x;
        float scale = TileSpriteSize / spriteWorldSize;
        float offset = (GridSize - 1) / 2f;

        float halfBoardSize = boardSize / 2f;
        BoardBounds = new Rect(-halfBoardSize, -halfBoardSize, boardSize, boardSize);

        for (int x = 0; x < GridSize; x++)
        {
            for (int y = 0; y < GridSize; y++)
            {
                Vector2 pos = new Vector2((x - offset) * TileSpriteSize, (y - offset) * TileSpriteSize);
                GridHandler.Instance.SetPosition(x, y, pos);

                GameObject tile = new GameObject($"Tile_{x}_{y}");
                tile.transform.SetParent(board.transform);
                tile.transform.position = pos;
                tile.transform.localScale = new Vector3(scale, scale, 1f);

                SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                sr.sprite = tileSprite;
                sr.sortingOrder = 0;
            }
        }
    }
}
