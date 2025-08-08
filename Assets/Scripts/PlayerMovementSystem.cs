using Leopotam.EcsLite;
using UnityEngine;

public class PlayerMovementSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<PlayerTag>().Inc<PlayerHorizontalMovementInputComponent>()
            .Inc<Rigidbody2DComponent>().Inc<HorizontalSpeedComponent>().Inc<ViewComponent>().End();

        EcsPool<PlayerHorizontalMovementInputComponent> inputPool = world.GetPool<PlayerHorizontalMovementInputComponent>();
        EcsPool<Rigidbody2DComponent> rigidbodyPool = world.GetPool<Rigidbody2DComponent>();
        EcsPool<HorizontalSpeedComponent> speedPool = world.GetPool<HorizontalSpeedComponent>();
        EcsPool<ViewComponent> viewPool = world.GetPool<ViewComponent>();

        foreach (var entity in filter)
        {
            ref PlayerHorizontalMovementInputComponent input = ref inputPool.Get(entity);
            ref Rigidbody2DComponent rigidbody = ref rigidbodyPool.Get(entity);
            ref HorizontalSpeedComponent speed = ref speedPool.Get(entity);
            ref ViewComponent view = ref viewPool.Get(entity);

            rigidbody.Rigidbody.velocity = new Vector2(input.Horizontal * speed.Value, rigidbody.Rigidbody.velocity.y);

            if (input.Horizontal != 0)
            {
                Vector2 newScale = view.Object.transform.localScale;
                newScale.x = Mathf.Sign(input.Horizontal) * Mathf.Abs(newScale.x);
                view.Object.transform.localScale = newScale;
                world.GetPool<PlayerDirectionXComponent>().Get(entity).Value = newScale.x;
            }
        }
    }
}
