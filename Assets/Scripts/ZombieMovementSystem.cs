using Leopotam.EcsLite;
using UnityEngine;
using UnityEngine.Windows;

public class ZombieMovementSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();

        EcsFilter zombieFilter = world.Filter<ZombieTag>().Inc<ViewComponent>().Inc<SpeedComponent>().End();
        EcsFilter playerFilter = world.Filter<PlayerTag>().Inc<ViewComponent>().End();

        if (playerFilter.GetEntitiesCount() == 0)
            return;

        Vector2 playerPosition = world.GetPool<ViewComponent>().Get(playerFilter.GetRawEntities()[0]).Object.transform.position;

        foreach (var entity in zombieFilter)
        {
            ref var view = ref world.GetPool<ViewComponent>().Get(entity);
            float speed = world.GetPool<SpeedComponent>().Get(entity).Value;

            view.Object.transform.position = Vector2.MoveTowards(view.Object.transform.position, playerPosition, speed * Time.deltaTime);

            Vector3 scale = view.Object.transform.localScale;
            scale.x = Mathf.Sign(playerPosition.x - view.Object.transform.position.x) * Mathf.Abs(scale.x);
            view.Object.transform.localScale = scale;

            ref var healthBar = ref world.GetPool<HealthBarComponent>().Get(entity);

            Vector3 healthBarScale = healthBar.Slider.transform.localScale;
            healthBarScale.x = Mathf.Abs(healthBarScale.x) * Mathf.Sign(scale.x);
            healthBar.Slider.transform.localScale = healthBarScale;
        }
    }
}
