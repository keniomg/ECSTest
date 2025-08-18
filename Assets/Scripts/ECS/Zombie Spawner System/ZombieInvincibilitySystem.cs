using Leopotam.EcsLite;
using UnityEngine;

public class ZombieInvincibilitySystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        var filter = world.Filter<ZombieTag>()
            .Inc<SpawnInvincibleComponent>()
            .End();

        foreach (var entity in filter)
        {
            ref var invincible = ref world.GetPool<SpawnInvincibleComponent>().Get(entity);
            invincible.Timer -= Time.deltaTime;

            if (invincible.Timer <= 0)
                world.GetPool<SpawnInvincibleComponent>().Del(entity);
        }
    }
}