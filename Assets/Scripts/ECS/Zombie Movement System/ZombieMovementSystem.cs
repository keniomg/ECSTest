using Leopotam.EcsLite;
using UnityEngine;

public class ZombieMovementSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();

        if (!TryGetPlayerPosition(world, out Vector2 playerPosition))
            return;

        ProcessZombieMovement(world, playerPosition);
    }

    private bool TryGetPlayerPosition(EcsWorld world, out Vector2 playerPosition)
    {
        EcsFilter playerFilter = world.Filter<PlayerTag>().Inc<ViewComponent>().End();

        if (playerFilter.GetEntitiesCount() == 0)
        {
            playerPosition = Vector2.zero;

            return false;
        }

        playerPosition = world.GetPool<ViewComponent>().Get(playerFilter.GetRawEntities()[0]).Object.transform.position;

        return true;
    }

    private void ProcessZombieMovement(EcsWorld world, Vector2 playerPosition)
    {
        EcsFilter zombieFilter = world.Filter<ZombieTag>()
            .Inc<ViewComponent>()
            .Inc<SpeedComponent>()
            .End();

        foreach (var entity in zombieFilter)
        {
            MoveZombieTowardsPlayer(world, entity, playerPosition);
            UpdateZombieOrientation(world, entity, playerPosition);
            UpdateHealthBarOrientation(world, entity);
        }
    }

    private void MoveZombieTowardsPlayer(EcsWorld world, int entity, Vector2 playerPosition)
    {
        ref var view = ref world.GetPool<ViewComponent>().Get(entity);
        float speed = world.GetPool<SpeedComponent>().Get(entity).Value;

        view.Object.transform.position = Vector2.MoveTowards(
            view.Object.transform.position,
            playerPosition,
            speed * Time.deltaTime);
    }

    private void UpdateZombieOrientation(EcsWorld world, int entity, Vector2 playerPosition)
    {
        ref var view = ref world.GetPool<ViewComponent>().Get(entity);
        Vector3 scale = view.Object.transform.localScale;

        float directionSign = Mathf.Sign(playerPosition.x - view.Object.transform.position.x);
        scale.x = directionSign * Mathf.Abs(scale.x);

        view.Object.transform.localScale = scale;
    }

    private void UpdateHealthBarOrientation(EcsWorld world, int entity)
    {
        ref var healthBar = ref world.GetPool<HealthBarComponent>().Get(entity);

        if (healthBar.Slider == null) 
            return;

        ref var view = ref world.GetPool<ViewComponent>().Get(entity);
        Vector3 healthBarScale = healthBar.Slider.transform.localScale;

        healthBarScale.x = Mathf.Abs(healthBarScale.x) * Mathf.Sign(view.Object.transform.localScale.x);
        healthBar.Slider.transform.localScale = healthBarScale;
    }
}