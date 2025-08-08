using Leopotam.EcsLite;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ZombiePoolInitSystem : IEcsInitSystem
{
    public void Init(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        SharedData sharedData = systems.GetShared<SharedData>();
        ZombiePoolData poolData = sharedData.StaticData.ZombiePoolData;

        sharedData.ZombiePools = new List<IObjectPool<GameObject>>();

        foreach (var prefab in poolData.Prefabs)
        {
            var pool = new ObjectPool<GameObject>(
                createFunc: () => CreateZombie(prefab),
                actionOnGet: (zombie) => zombie.SetActive(true),
                actionOnRelease: (zombie) => zombie.SetActive(false),
                defaultCapacity: poolData.ZombiePoolSize
            );

            sharedData.ZombiePools.Add(pool);
        }
    }

    private GameObject CreateZombie(GameObject prefab) => Object.Instantiate(prefab);
}