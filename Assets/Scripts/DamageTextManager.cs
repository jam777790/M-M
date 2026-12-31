using UnityEngine;
using UnityEngine.Pool;

public class DamageTextManager : MonoBehaviour
{
    public static DamageTextManager Instance { get; private set; }

    [SerializeField] private DamageText damageTextPrefab;
    private IObjectPool<DamageText> pool;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        pool = new ObjectPool<DamageText>(
            createFunc: () => Instantiate(damageTextPrefab, transform),
            actionOnGet: obj => obj.gameObject.SetActive(true),
            actionOnRelease: obj => obj.gameObject.SetActive(false),
            actionOnDestroy: obj => Destroy(obj.gameObject),
            defaultCapacity: 30,
            maxSize: 100
        );
    }

    public void ShowDamage(Vector3 worldPos, float damage)
    {
        if (damageTextPrefab == null) return;
        DamageText item = pool.Get();
        item.Setup(worldPos, Mathf.Max(1, Mathf.RoundToInt(damage)), obj => pool.Release(obj));
    }
}
