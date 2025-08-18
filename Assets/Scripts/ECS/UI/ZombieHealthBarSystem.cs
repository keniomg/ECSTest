using Leopotam.EcsLite;
using UnityEngine;

public class ZombieHealthBarSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<ZombieTag>().Inc<HealthBarComponent>().Inc<CurrentHealthComponent>().End();

        foreach (int entity in filter)
        {
            ref HealthBarComponent healthBar = ref world.GetPool<HealthBarComponent>().Get(entity);
            ref CurrentHealthComponent currentHealth = ref world.GetPool<CurrentHealthComponent>().Get(entity);

            healthBar.Slider.value = currentHealth.Value;
        }
    }
}