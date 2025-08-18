using Leopotam.EcsLite;
using System.Collections.Generic;
using UnityEngine;

public class CollisionDetectionSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();

        foreach (var entity in world.Filter<ColliderComponent>().End())
        {
            ref var colliderComponent = ref world.GetPool<ColliderComponent>().Get(entity);

            if (colliderComponent.Value == null)
                continue;

            CheckCollisions(world, entity, colliderComponent.Value);
        }
    }

    private void CheckCollisions(EcsWorld world, int entity, Collider2D ourCollider)
    {
        var contacts = new List<Collider2D>();

        if (ourCollider.OverlapCollider(new ContactFilter2D().NoFilter(), contacts) <= 0)
            return;

        foreach (var contact in contacts)
        {
            if (contact.TryGetComponent<EntityView>(out var otherView) == false)
                continue;

            if (otherView.PackedEntity.Unpack(world, out int otherEntity))
            {
                CreateCollisionEvent(world, entity, otherEntity);
            }
        }
    }

    private void CreateCollisionEvent(EcsWorld world, int ownEntity, int otherEntity)
    {
        CollisionType collisionType = GetCollisionType(world, ownEntity, otherEntity);

        if (collisionType == CollisionType.None)
            return;

        int eventEntity = world.NewEntity();
        ref CollisionEvent collisionEvent = ref world.GetPool<CollisionEvent>().Add(eventEntity);
        collisionEvent.OwnEntity = world.PackEntity(ownEntity);
        collisionEvent.OtherEntity = world.PackEntity(otherEntity);
        collisionEvent.Type = collisionType;
    }

    private CollisionType GetCollisionType(EcsWorld world, int ownEntity, int otherEntity)
    {
        if (world.GetPool<BulletTag>().Has(ownEntity) && world.GetPool<ZombieTag>().Has(otherEntity))
            return CollisionType.BulletToZombie;

        if (world.GetPool<PlayerTag>().Has(ownEntity) && world.GetPool<ZombieTag>().Has(otherEntity))
            return CollisionType.PlayerToZombie;

        if (world.GetPool<PlayerTag>().Has(ownEntity) && world.GetPool<AmmoTag>().Has(otherEntity))
            return CollisionType.PlayerToAmmo;

        return CollisionType.None;
    }
}