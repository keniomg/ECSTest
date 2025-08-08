using Leopotam.EcsLite;
using UnityEngine;

public class PlayerShootingInputSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<PlayerTag>().Inc<ShootKeyCodeComponent>().Inc<PlayerShootInputComponent>().End();
        EcsPool<ShootKeyCodeComponent> shootKeyCodePool = world.GetPool<ShootKeyCodeComponent>();
        EcsPool<PlayerShootInputComponent> shootInputPool = world.GetPool<PlayerShootInputComponent>();
        foreach (var entity in filter)
        {
            ref ShootKeyCodeComponent shootKeyCode = ref shootKeyCodePool.Get(entity);
            ref PlayerShootInputComponent shootInput = ref shootInputPool.Get(entity);

            shootInput.IsShooting = Input.GetKey(shootKeyCode.ShootKey);
        }
    }
}
