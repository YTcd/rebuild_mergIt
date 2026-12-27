using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 화면을 검게 덮은 뒤 씬을 로드하고 다시 걷어내는 전환 연출. 오버레이는 씬이 바뀌어도 유지된다.
public static class ScreenFader
{
    private const float Duration = 0.3f;

    private static Image overlay;

    public static void LoadScene(int buildIndex)
    {
        Image image = GetOverlay();
        image.raycastTarget = true;
        DOTween.Kill(image);

        FadeTo(image, 1f).OnComplete(() =>
        {
            SceneManager.LoadScene(buildIndex);
            FadeTo(image, 0f).OnComplete(() => image.raycastTarget = false);
        });
    }

    private static Tween FadeTo(Image image, float alpha) =>
        DOTween.To(() => image.color.a, a => image.color = new Color(0f, 0f, 0f, a), alpha, Duration)
            .SetUpdate(true)
            .SetTarget(image);

    private static Image GetOverlay()
    {
        if (overlay != null) return overlay;

        GameObject root = new GameObject(nameof(ScreenFader));
        Object.DontDestroyOnLoad(root);
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;
        root.AddComponent<GraphicRaycaster>();

        overlay = new GameObject("Overlay").AddComponent<Image>();
        overlay.transform.SetParent(root.transform, false);
        overlay.color = new Color(0f, 0f, 0f, 0f);
        overlay.raycastTarget = false;
        RectTransform rect = overlay.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return overlay;
    }
}
