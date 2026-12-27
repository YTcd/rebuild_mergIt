using System;
using UnityEngine;

// 전용 이미지가 나오기 전까지 쓰는 코드 생성 스프라이트 (chip, 체크 배지, 둥근 버튼).
public static class ProceduralSprites
{
    private static Sprite chip, check, button;

    public static Sprite Chip => chip != null ? chip : chip = Make(64, 64, (x, y) =>
    {
        float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f));
        Color gold = new Color(1f, 0.78f, 0.2f), ring = new Color(0.85f, 0.35f, 0.15f);
        Color c = d > 22f && d < 27f ? ring : gold;
        c.a = Mathf.Clamp01(30.5f - d);
        return c;
    });

    public static Sprite Check => check != null ? check : check = Make(64, 64, (x, y) =>
    {
        Vector2 p = new Vector2(x, y);
        float d = Vector2.Distance(p, new Vector2(31.5f, 31.5f));
        float stroke = Mathf.Min(Segment(p, new Vector2(17, 33), new Vector2(28, 21)), Segment(p, new Vector2(28, 21), new Vector2(47, 43)));
        Color c = Color.Lerp(new Color(0.25f, 0.75f, 0.3f), Color.white, Mathf.Clamp01(4.5f - stroke));
        c.a = Mathf.Clamp01(30.5f - d);
        return c;
    });

    public static Sprite Button => button != null ? button : button = Make(128, 48, (x, y) =>
    {
        const float radius = 20f;
        float qx = Mathf.Max(Mathf.Abs(x - 63.5f) - (64f - radius - 1f), 0f);
        float qy = Mathf.Max(Mathf.Abs(y - 23.5f) - (24f - radius - 1f), 0f);
        float d = Mathf.Sqrt(qx * qx + qy * qy);
        Color c = y > 26 ? new Color(0.45f, 0.85f, 0.35f) : new Color(0.3f, 0.7f, 0.25f);
        c.a = Mathf.Clamp01(radius + 0.5f - d);
        return c;
    });

    private static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    private static Sprite Make(int width, int height, Func<int, int, Color> pixel)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
        };
        var pixels = new Color[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                pixels[y * width + x] = pixel(x, y);
        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
    }
}
