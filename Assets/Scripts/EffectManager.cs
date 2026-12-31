using UnityEngine;
using UnityEngine.Pool;

public class EffectManager : MonoBehaviour
{
    public static EffectManager Instance { get; private set; }

    [SerializeField] private PooledParticle hitEffectPrefab;
    [SerializeField] private PooledParticle smokeEffectPrefab;

    private IObjectPool<PooledParticle> hitPool;
    private IObjectPool<PooledParticle> smokePool;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        hitPool = CreatePool(hitEffectPrefab);
        smokePool = CreatePool(smokeEffectPrefab);
    }

    private IObjectPool<PooledParticle> CreatePool(PooledParticle prefab)
    {
        return new ObjectPool<PooledParticle>(
            createFunc: () => Instantiate(prefab, transform),
            actionOnGet: obj => obj.gameObject.SetActive(true),
            actionOnRelease: obj => obj.gameObject.SetActive(false),
            actionOnDestroy: obj => Destroy(obj.gameObject),
            defaultCapacity: 20,
            maxSize: 80
        );
    }

    public void PlayHitEffect(Vector3 pos)
    {
        if (hitEffectPrefab == null) return;
        PooledParticle fx = hitPool.Get();
        fx.Play(pos, obj => hitPool.Release(obj));
    }

    public void PlaySmokeEffect(Vector3 pos)
    {
        if (smokeEffectPrefab == null) return;
        PooledParticle fx = smokePool.Get();
        fx.Play(pos, obj => smokePool.Release(obj));
    }
}
