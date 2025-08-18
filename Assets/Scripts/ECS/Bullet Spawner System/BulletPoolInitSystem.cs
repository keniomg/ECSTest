using Leopotam.EcsLite;
using UnityEngine;
using UnityEngine.Pool;

public class BulletPoolInitSystem : IEcsInitSystem
{
    public void Init(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();

        ObjectPool<GameObject> bulletPool = new(
            createFunc: () => GameObject.Instantiate(systems.GetShared<SharedData>().StaticData.BulletPoolData.BulletPrefab),
            actionOnGet: (bulletObject) => bulletObject.SetActive(true),
            actionOnRelease: (bulletObject) => bulletObject.SetActive(false),
            actionOnDestroy: (bulletObject) => GameObject.Destroy(bulletObject),
            defaultCapacity: systems.GetShared<SharedData>().StaticData.BulletPoolData.BulletPoolSize
            );

        systems.GetShared<SharedData>().BulletPool = bulletPool;
    }
}
