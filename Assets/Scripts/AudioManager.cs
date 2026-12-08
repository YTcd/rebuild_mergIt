using System.Collections.Generic;
using UnityEngine;

public enum Sfx { Spawn, Merge, Drop, Fail, Convert, GameOver }

// Resources/Audio 폴더의 클립을 이름으로 불러와 재생한다. BGM은 "bgm" 클립이 있을 때만 재생한다.
public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<AudioManager>();
                if (instance == null)
                    instance = new GameObject(nameof(AudioManager)).AddComponent<AudioManager>();
            }
            return instance;
        }
    }

    private const string AudioPath = "Audio/";

    private AudioSource bgmSource;
    private AudioSource sfxSource;
    private readonly Dictionary<Sfx, AudioClip> sfxClips = new Dictionary<Sfx, AudioClip>();

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.volume = 0.5f;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        foreach (Sfx sfx in System.Enum.GetValues(typeof(Sfx)))
            sfxClips[sfx] = Resources.Load<AudioClip>(AudioPath + sfx.ToString().ToLower());
    }

    public void PlayBgm()
    {
        if (bgmSource.isPlaying) return;

        AudioClip clip = Resources.Load<AudioClip>(AudioPath + "bgm");
        if (clip == null) return;

        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopBgm()
    {
        bgmSource.Stop();
    }

    public void PlaySfx(Sfx sfx)
    {
        AudioClip clip = sfxClips[sfx];
        if (clip == null) return;
        sfxSource.PlayOneShot(clip);
    }
}
