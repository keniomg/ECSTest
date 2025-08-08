using Leopotam.EcsLite;
using UnityEngine;

public class PlayerShootingSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<PlayerTag>().Inc<PlayerShootInputComponent>().Inc<TimerLeftComponent>()
            .Inc<TimerBaseComponent>().End();

        EcsPool<PlayerShootInputComponent> shootInputPool = world.GetPool<PlayerShootInputComponent>();
        EcsPool<TimerLeftComponent> currentCooldownPool = world.GetPool<TimerLeftComponent>();
        EcsPool<TimerBaseComponent> baseCooldownPool = world.GetPool<TimerBaseComponent>();

        foreach (var entity in filter)
        {
            ref PlayerShootInputComponent shootInput = ref shootInputPool.Get(entity);
            ref TimerLeftComponent cooldownLeft = ref currentCooldownPool.Get(entity);
            ref TimerBaseComponent baseCooldown = ref baseCooldownPool.Get(entity);

            if (shootInput.IsShooting && cooldownLeft.Value <= 0)
            {
                ref var shootEvent = ref world.GetPool<ShootEvent>().Add(entity);

                cooldownLeft.Value = baseCooldown.Value;
            }

            cooldownLeft.Value -= Time.deltaTime;
        }
    }
}
