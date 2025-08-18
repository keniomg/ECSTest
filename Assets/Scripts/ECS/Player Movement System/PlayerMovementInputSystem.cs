using Leopotam.EcsLite;
using UnityEngine;

public class PlayerMovementInputSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<PlayerHorizontalMovementInputComponent>().Inc<PlayerTag>().End();

        EcsPool<PlayerHorizontalMovementInputComponent> inputPool = world.GetPool<PlayerHorizontalMovementInputComponent>();

        foreach (var entity in filter)
        {
            ref PlayerHorizontalMovementInputComponent input = ref inputPool.Get(entity);
            input.Horizontal = Input.GetAxisRaw("Horizontal");
        }
    }
}
