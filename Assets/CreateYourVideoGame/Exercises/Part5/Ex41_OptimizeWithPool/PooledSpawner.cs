using UnityEngine;
using UnityEngine.Pool;

public class PooledSpawner : MonoBehaviour
{
    [SerializeField] PooledFruit prefab;
    [SerializeField] float interval = 1f;
    [SerializeField] float rangeX = 2.2f;

    ObjectPool<PooledFruit> pool;
    float timer;

    void Awake()
    {
        pool = new ObjectPool<PooledFruit>(
            createFunc: () =>
            {
                var f = Instantiate(prefab);
                f.Pool = pool;
                return f;
            },
            actionOnGet: f => f.gameObject.SetActive(true),
            actionOnRelease: f => f.gameObject.SetActive(false),
            actionOnDestroy: f => Destroy(f.gameObject),
            defaultCapacity: 10, maxSize: 30);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < interval) return;
        timer = 0f;

        var fruit = pool.Get();
        fruit.transform.position = new Vector3(
            Random.Range(-rangeX, rangeX), transform.position.y, 0f);
    }
}
