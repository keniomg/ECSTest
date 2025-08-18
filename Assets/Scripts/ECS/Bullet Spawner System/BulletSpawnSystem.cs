using Leopotam.EcsLite;
using UnityEngine;

public class BulletSpawnSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<ShootEvent>()
            .Inc<ShootTransformComponent>()
            .Inc<PlayerDirectionXComponent>()
            .Inc<CurrentAmmoComponent>()
            .End();

        foreach (var playerEntity in filter)
        {
            ProcessBulletSpawn(systems, world, playerEntity);
        }
    }

    private void ProcessBulletSpawn(IEcsSystems systems, EcsWorld world, int playerEntity)
    {
        ref var shootPoint = ref world.GetPool<ShootTransformComponent>().Get(playerEntity);
        ref var playerDirection = ref world.GetPool<PlayerDirectionXComponent>().Get(playerEntity);

        int bulletEntity = CreateBulletEntity(world);
        SetupBulletComponents(systems, world, bulletEntity, shootPoint.Value);

        ConfigureBulletDirection(world, bulletEntity, playerDirection.Value);
        UpdatePlayerAmmo(world, playerEntity);

        world.GetPool<ShootEvent>().Del(playerEntity);
    }

    private int CreateBulletEntity(EcsWorld world)
    {
        int bulletEntity = world.NewEntity();
        world.GetPool<BulletTag>().Add(bulletEntity);

        return bulletEntity;
    }

    private void SetupBulletComponents(IEcsSystems systems, EcsWorld world, int bulletEntity, Transform shootPosition)
    {
        ref var bulletView = ref world.GetPool<ViewComponent>().Add(bulletEntity);
        bulletView.Object = GetBulletFromPool(systems);
        bulletView.Object.transform.position = shootPosition.position;

        SetupBulletCollider(world, bulletEntity, bulletView.Object);
        AddSpeedComponent(systems, world, bulletEntity);
    }

    private GameObject GetBulletFromPool(IEcsSystems systems)
    {
        return systems.GetShared<SharedData>().BulletPool.Get();
    }

    private void SetupBulletCollider(EcsWorld world, int bulletEntity, GameObject bulletObject)
    {
        var collider = bulletObject.GetComponent<Collider2D>();
        world.GetPool<ColliderComponent>().Add(bulletEntity).Value = collider;

        var bulletEntityView = bulletObject.AddComponent<EntityView>();
        bulletEntityView.Init(world, bulletEntity);
    }

    private void AddSpeedComponent(IEcsSystems systems, EcsWorld world, int bulletEntity)
    {
        float speed = systems.GetShared<SharedData>().StaticData.BulletData.BulletSpeed;
        world.GetPool<SpeedComponent>().Add(bulletEntity).Value = speed;
    }

    private void ConfigureBulletDirection(EcsWorld world, int bulletEntity, float playerDirection)
    {
        ref var bulletDirection = ref world.GetPool<BulletDirectionComponent>().Add(bulletEntity);
        var bulletObject = world.GetPool<ViewComponent>().Get(bulletEntity).Object;

        Vector2 localScale = bulletObject.transform.localScale;
        localScale.x *= Mathf.Sign(playerDirection);
        bulletDirection.Value = new Vector2(localScale.x * bulletObject.transform.localScale.x, 0);
    }

    private void UpdatePlayerAmmo(EcsWorld world, int playerEntity)
    {
        ref var currentAmmo = ref world.GetPool<CurrentAmmoComponent>().Get(playerEntity);
        currentAmmo.Value--;
    }
}