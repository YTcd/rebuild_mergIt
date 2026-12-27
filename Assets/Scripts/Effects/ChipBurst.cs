using System;
using DG.Tweening;
using UnityEngine;

// collect 연출: chip이 사방으로 터져 나온 뒤 차례로 target까지 날아간다. 하나 도착할 때마다 몫을 알린다.
public static class ChipBurst
{
    private const float BurstDuration = 0.25f;
    private const float FlyDuration = 0.45f;
    private const float Stagger = 0.05f;

    public static void Play(Vector3 from, Vector3 target, int pieces, int total, Action<int> onArrive, Action onDone)
    {
        float tileSize = GameManager.Instance.TileSpriteSize;
        Sprite sprite = ProceduralSprites.Chip;
        float scale = tileSize * 0.35f / sprite.bounds.size.x;
        int remaining = pieces;

        for (int i = 0; i < pieces; i++)
        {
            int share = total / pieces + (i < total % pieces ? 1 : 0);

            GameObject chip = new GameObject("Chip");
            chip.transform.position = from;
            chip.transform.localScale = new Vector3(scale, scale, 1f);
            SpriteRenderer sr = chip.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 10;

            float angle = (360f / pieces * i + UnityEngine.Random.Range(-20f, 20f)) * Mathf.Deg2Rad;
            Vector3 burst = from + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * tileSize * UnityEngine.Random.Range(0.8f, 1.3f);

            DOTween.Sequence()
                .Append(chip.transform.DOMove(burst, BurstDuration).SetEase(Ease.OutQuad))
                .AppendInterval(Stagger * i)
                .Append(chip.transform.DOMove(target, FlyDuration).SetEase(Ease.InCubic))
                .Join(chip.transform.DOScale(scale * 0.6f, FlyDuration))
                .OnComplete(() =>
                {
                    UnityEngine.Object.Destroy(chip);
                    onArrive?.Invoke(share);
                    if (--remaining == 0) onDone?.Invoke();
                })
                .SetTarget(chip.transform);
        }
    }
}
