using UnityEngine;

// 씬에 하나만 존재하는 매니저의 공통 베이스. 처음 접근할 때 씬에서 찾고, 없으면 새로 만든다.
public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    private static T instance;
    public static bool HasInstance => instance != null;
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<T>();
                if (instance == null)
                    instance = new GameObject(typeof(T).Name).AddComponent<T>();
            }
            return instance;
        }
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = (T)this;
        OnAwake();
    }

    protected virtual void OnAwake() { }
}
