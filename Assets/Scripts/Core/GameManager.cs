using System;
using DG.Tweening;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField]
    private Camera mainCamera;
    [SerializeField]
    private GameObject board;
    [SerializeField]
    private RectTransform mergeButton;
    [SerializeField]
    private float buttonMargin = 24f;
    [SerializeField, Range(0.1f, 0.4f)]
    private float maxStripFraction = 0.22f;

    private float boardSize;
    private int lastWidth, lastHeight;

    public float TileSpriteSize = 74f;
    public Rect BoardBounds;

    private SpriteRenderer[,] floorTiles;
    private SpriteRenderer background;
    private SpriteRenderer frame;

    private int conceptIndex;
    public ConceptData Concept => GameConfig.Current.Concepts[conceptIndex];
    public event Action<ConceptData> ConceptChanged;

    private readonly GameStateMachine stateMachine = new GameStateMachine();
    public GameState State => stateMachine.State;
    public bool IsPlaying => State == GameState.Playing;
    public bool ChangeState(GameState next) => stateMachine.TryChange(next);

    public int Score { get; private set; }
    public event Action<int> ScoreChanged;

    protected override void OnAwake()
    {
        boardSize = TileSpriteSize * GameConfig.Current.GridSize;
        GenerateBoard();
        ApplyConcept();
        Fit();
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

        FitBackground();
    }

    public void ShakeCamera()
    {
        Transform cam = mainCamera.transform;
        cam.DOComplete();
        cam.DOShakePosition(0.35f, new Vector3(TileSpriteSize * 0.15f, TileSpriteSize * 0.15f, 0f), 20);
    }

    // 바닥 타일, 배경, 보드 프레임 오브젝트를 만든다. 스프라이트는 ApplyConcept에서 입힌다.
    private void GenerateBoard()
    {
        int gridSize = GameConfig.Current.GridSize;
        float offset = (gridSize - 1) / 2f;

        float halfBoardSize = boardSize / 2f;
        BoardBounds = new Rect(-halfBoardSize, -halfBoardSize, boardSize, boardSize);

        floorTiles = new SpriteRenderer[gridSize, gridSize];
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                Vector2 pos = new Vector2((x - offset) * TileSpriteSize, (y - offset) * TileSpriteSize);
                GridHandler.Instance.SetPosition(x, y, pos);
                floorTiles[x, y] = CreateRenderer($"Tile_{x}_{y}", pos, 0);
            }
        }

        background = CreateRenderer("Background", Vector2.zero, -10);
        frame = CreateRenderer("BoardFrame", Vector2.zero, -1);
        frame.drawMode = SpriteDrawMode.Sliced;
    }

    private SpriteRenderer CreateRenderer(string name, Vector2 position, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(board.transform);
        go.transform.position = position;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
        return sr;
    }

    // 현재 컨셉의 바닥, 배경, 프레임을 입힌다. 선택 항목이 비어 있으면 숨긴다.
    private void ApplyConcept()
    {
        ConceptData concept = Concept;

        foreach (SpriteRenderer tile in floorTiles)
        {
            tile.sprite = concept.Floor;
            tile.transform.localScale = Vector3.one * (TileSpriteSize / concept.Floor.bounds.size.x);
        }

        background.sprite = concept.Background;
        background.enabled = concept.Background != null;
        FitBackground();

        frame.sprite = concept.BoardFrame;
        frame.enabled = concept.BoardFrame != null;
        if (frame.enabled)
            frame.size = Vector2.one * boardSize * 1.08f;

        ConceptChanged?.Invoke(concept);
    }

    // 다음 컨셉으로 넘어간다. 마지막 다음은 첫 컨셉이다.
    public void NextConcept()
    {
        conceptIndex = (conceptIndex + 1) % GameConfig.Current.Concepts.Length;
        ApplyConcept();
    }

    // 배경이 카메라 화면 전체를 덮도록 위치와 크기를 맞춘다.
    private void FitBackground()
    {
        if (background == null || background.sprite == null) return;

        float viewHeight = mainCamera.orthographicSize * 2f;
        float viewWidth = viewHeight * mainCamera.aspect;
        Vector2 spriteSize = background.sprite.bounds.size;
        float scale = Mathf.Max(viewWidth / spriteSize.x, viewHeight / spriteSize.y);

        Vector3 camPos = mainCamera.transform.position;
        background.transform.position = new Vector3(camPos.x, camPos.y, 0f);
        background.transform.localScale = new Vector3(scale, scale, 1f);
    }
}
