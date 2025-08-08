using Leopotam.EcsLite;
using UnityEngine;

public class BulletSpawnSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<ShootEvent>().Inc<ShootTransformComponent>()
        .Inc<PlayerDirectionXComponent>().Inc<CurrentAmmoComponent>().End();

        EcsPool<ShootTransformComponent> shootPointPool = world.GetPool<ShootTransformComponent>();
        EcsPool<PlayerDirectionXComponent> playerDirectionPool = world.GetPool<PlayerDirectionXComponent>();

        EcsPool<BulletTag> bulletTagPool = world.GetPool<BulletTag>();
        EcsPool<ViewComponent> bulletViewPool = world.GetPool<ViewComponent>();
        EcsPool<BulletDirectionComponent> bulletDirectionPool = world.GetPool<BulletDirectionComponent>();

        foreach (var playerEntity in filter)
        {
            ref ShootTransformComponent shootPoint = ref shootPointPool.Get(playerEntity);
            ref PlayerDirectionXComponent playerDirection = ref playerDirectionPool.Get(playerEntity);
            int bulletEntity = world.NewEntity();

            ref BulletDirectionComponent bulletDirection = ref bulletDirectionPool.Add(bulletEntity);
            ref ViewComponent bulletView = ref bulletViewPool.Add(bulletEntity);

            world.GetPool<SpeedComponent>().Add(bulletEntity).Value = systems.GetShared<SharedData>().StaticData.BulletData.BulletSpeed;
            bulletTagPool.Add(bulletEntity);

            bulletView.Object = systems.GetShared<SharedData>().BulletPool.Get();
            bulletView.Object.transform.position = shootPoint.Value.position;
            ref GameObject bulletObject = ref bulletView.Object;
            EntityView bulletEntityView = bulletObject.AddComponent<EntityView>();
            var collider = bulletObject.GetComponent<Collider2D>();
            world.GetPool<ColliderComponent>().Add(bulletEntity).Value = collider;
            bulletEntityView.Init(world, bulletEntity);
            Vector2 localScale = bulletObject.transform.localScale;
            localScale.x *= Mathf.Sign(playerDirection.Value);
            bulletDirection.Value = new(localScale.x * bulletObject.transform.localScale.x, 0);

            world.GetPool<CurrentAmmoComponent>().Get(playerEntity).Value--;

            world.GetPool<ShootEvent>().Del(playerEntity);
        }
    }
}
