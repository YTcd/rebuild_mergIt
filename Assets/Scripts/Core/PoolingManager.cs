using UnityEngine;
using UnityEngine.Pool;

public class PoolingManager : MonoBehaviour
{
    private static PoolingManager instance;
    public static PoolingManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<PoolingManager>();
                if (instance == null)
                    instance = new GameObject(nameof(PoolingManager)).AddComponent<PoolingManager>();
            }
            return instance;
        }
    }

    [SerializeField]
    private Icon iconPrefab;


    private IObjectPool<Icon> itemPool;
    private IObjectPool<FloatingText> floatingTextPool;

    public IObjectPool<Icon> ItemPool =>
        itemPool ??= new ObjectPool<Icon>(CreatePooledItem, OnTakeItemFromPool, OnReturnedItemToPool, OnDestroyPooledItem);
    public IObjectPool<FloatingText> FloatingTextPool =>
        floatingTextPool ??= new ObjectPool<FloatingText>(CreatePooledFloatingText, OnTakeFloatingTextFromPool, OnReturnedFloatingTextToPool, OnDestroyPooledFloatingText);


    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private Icon CreatePooledItem()
    {
        Icon poolItem = Instantiate(iconPrefab);
        return poolItem;
    }

    private void OnTakeItemFromPool(Icon icon)
    {
        icon.gameObject.SetActive(true);
    }

    private void OnReturnedItemToPool(Icon icon)
    {
        icon.gameObject.SetActive(false);
    }

    private void OnDestroyPooledItem(Icon pooledItem)
    {
        Destroy(pooledItem.gameObject);
    }

    private FloatingText CreatePooledFloatingText()
    {
        return new GameObject(nameof(FloatingText)).AddComponent<FloatingText>();
    }

    private void OnTakeFloatingTextFromPool(FloatingText floatingText)
    {
        floatingText.gameObject.SetActive(true);
    }

    private void OnReturnedFloatingTextToPool(FloatingText floatingText)
    {
        floatingText.gameObject.SetActive(false);
    }

    private void OnDestroyPooledFloatingText(FloatingText floatingText)
    {
        Destroy(floatingText.gameObject);
    }
}
