using Leopotam.EcsLite;
using UnityEngine;

public class ZombieDamageSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        var filter = world.Filter<ZombieTag>().Inc<CurrentHealthComponent>().Inc<ZombieDamagedEvent>().End();

        foreach (var entity in filter)
        {
            ref var health = ref world.GetPool<CurrentHealthComponent>().Get(entity);
            ref var damage = ref world.GetPool<ZombieDamagedEvent>().Get(entity);

            health.Value -= systems.GetShared<SharedData>().StaticData.BulletData.BulletDamage;

            if (health.Value <= 0)
            {
                world.GetPool<ZombieDestroyEvent>().Add(entity);

                ref var view = ref world.GetPool<ViewComponent>().Get(entity);
            }

            world.GetPool<ZombieDamagedEvent>().Del(entity);
        }
    }
}
