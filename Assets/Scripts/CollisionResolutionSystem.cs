using Leopotam.EcsLite;

public class CollisionResolutionSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<CollisionEvent>().End();

        foreach (int entity in filter)
        {
            ref CollisionEvent collisionEvent = ref world.GetPool<CollisionEvent>().Get(entity);

            if (collisionEvent.OwnEntity.Unpack(world, out int onwEntity) &&
                collisionEvent.OtherEntity.Unpack(world, out int otherEntity))
            {
                ProcessCollision(world, onwEntity, otherEntity, collisionEvent.Type);
            }

            world.DelEntity(entity);
        }
    }

    private void ProcessCollision(EcsWorld world, int ownEntity, int otherEntity, CollisionType type)
    {
        switch (type)
        {
            case CollisionType.PlayerToZombie:
                if (world.GetPool<SpawnInvincibleComponent>().Has(otherEntity) == false
                    || world.GetPool<SpawnInvincibleComponent>().Get(otherEntity).Timer <= 0)
                    world.GetPool<PlayerDestroyEvent>().Add(ownEntity);

                break;

            case CollisionType.PlayerToAmmo:
                ref AmmoAmountComponent ammo = ref world.GetPool<AmmoAmountComponent>().Get(otherEntity);

                if (world.GetPool<AmmoPickupEvent>().Has(ownEntity) == false)
                {
                    world.GetPool<AmmoPickupEvent>().Add(ownEntity).Value = ammo.Value;
                }
                else
                {
                    world.GetPool<AmmoPickupEvent>().Get(ownEntity).Value = ammo.Value;
                }

                world.GetPool<AmmoPickedUpEvent>().Add(otherEntity);
                world.GetPool<AmmoDestroyComponent>().Add(otherEntity);

                break;

            case CollisionType.BulletToZombie:
                if (world.GetPool<ZombieDamagedEvent>().Has(otherEntity) == false)
                    world.GetPool<ZombieDamagedEvent>().Add(otherEntity);

                if (world.GetPool<BulletDestroyEvent>().Has(ownEntity) == false)
                    world.GetPool<BulletDestroyEvent>().Add(ownEntity);

                break;

            default:
                break;

        }
    }
}
