using DG.Tweening;
using UnityEngine;

// 스프라이트 조각을 사방으로 흩뿌리고 사라지게 하는 파티클 연출 (최고 레벨 합성 시 사용)
public static class ParticleBurst
{
    private const int Count = 12;
    private const float Duration = 0.6f;

    public static void Play(Vector3 position, Sprite sprite)
    {
        float tileSize = GameManager.Instance.TileSpriteSize;
        float scale = tileSize * 0.3f / sprite.bounds.size.x;

        for (int i = 0; i < Count; i++)
        {
            GameObject piece = new GameObject("BurstPiece");
            piece.transform.position = position;
            piece.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 4;

            float angle = (360f / Count * i + Random.Range(-15f, 15f)) * Mathf.Deg2Rad;
            float distance = tileSize * Random.Range(1.2f, 2f);
            Vector3 target = position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

            DOTween.Sequence()
                .Append(piece.transform.DOMove(target, Duration).SetEase(Ease.OutQuad))
                .Join(piece.transform.DOScale(0f, Duration).SetEase(Ease.InQuad))
                .Join(sr.DOFade(0f, Duration))
                .OnComplete(() => Object.Destroy(piece))
                .SetTarget(piece.transform);
        }
    }
}
