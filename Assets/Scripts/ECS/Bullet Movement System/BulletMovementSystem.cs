using Leopotam.EcsLite;
using UnityEngine;

public class BulletMovementSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<BulletDirectionComponent>().Inc<BulletTag>().Inc<ViewComponent>().End();

        EcsPool<BulletDirectionComponent> bulletDirectionPool = world.GetPool<BulletDirectionComponent>();
        EcsPool<ViewComponent> bulletViewPool = world.GetPool<ViewComponent>();
        EcsPool<SpeedComponent> bulletSpeedPool = world.GetPool<SpeedComponent>();

        foreach (var entity in filter)
        {
            ref BulletDirectionComponent bulletDirection = ref bulletDirectionPool.Get(entity);
            ref ViewComponent bulletView = ref bulletViewPool.Get(entity);
            ref SpeedComponent bulletSpeed = ref bulletSpeedPool.Get(entity);

            bulletSpeed.Value = systems.GetShared<SharedData>().StaticData.BulletData.BulletSpeed;

            bulletView.Object.transform.position += (Vector3)bulletDirection.Value * bulletSpeed.Value * Time.deltaTime;
        }
    }
}