using Leopotam.EcsLite;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering.VirtualTexturing;

public class AmmoDropPoolInitSystem : IEcsInitSystem
{
    public void Init(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();

        ObjectPool<GameObject> ammoDropPool = new(
            createFunc: () => CreateAmmoDrop(systems),
            actionOnGet: (ammoDropObject) => ammoDropObject.SetActive(true),
            actionOnRelease: (ammoDropObject) => ammoDropObject.SetActive(false),
            actionOnDestroy: (ammoDropObject) => GameObject.Destroy(ammoDropObject),
            defaultCapacity: systems.GetShared<SharedData>().StaticData.AmmoDropPoolData.AmmoDropPoolSize
        );

        systems.GetShared<SharedData>().AmmoDropPool = ammoDropPool;
    }

    private GameObject CreateAmmoDrop(IEcsSystems systems)
    {
        GameObject ammoObject = Object.Instantiate(systems.GetShared<SharedData>().StaticData.AmmoDropPoolData.AmmoDropPrefab);
        ammoObject.gameObject.GetComponentInChildren<Canvas>().worldCamera = systems.GetShared<SharedData>().SceneData.Camera;

        return ammoObject;
    }
}
