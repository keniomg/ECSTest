using Leopotam.EcsLite;
using UnityEngine;

public class ZombieDestroySystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<ZombieTag>()
            .Inc<ZombieDestroyEvent>()
            .Inc<ViewComponent>()
            .Inc<ZombieTypeComponent>()
            .End();

        var sharedData = systems.GetShared<SharedData>();

        foreach (var entity in filter)
        {
            ProcessZombieDestruction(world, sharedData, entity);
        }
    }

    private void ProcessZombieDestruction(EcsWorld world, SharedData sharedData, int entity)
    {
        ref var view = ref world.GetPool<ViewComponent>().Get(entity);
        ref var zombieType = ref world.GetPool<ZombieTypeComponent>().Get(entity);

        PlayDeathSound(world, sharedData);
        CreateAmmoDrop(world, sharedData, view.Object.transform);
        ReturnZombieToPool(sharedData, zombieType.TypeIndex, view.Object);

        world.DelEntity(entity);
    }

    private void PlayDeathSound(EcsWorld world, SharedData sharedData)
    {
        if (sharedData.StaticData.ZombieData.DeathAudio != null)
        {
            int playAudioEvent = world.NewEntity();
            world.GetPool<PlayAudioEvent>().Add(playAudioEvent).Clip =
                sharedData.StaticData.ZombieData.DeathAudio;
        }
    }

    private void CreateAmmoDrop(EcsWorld world, SharedData sharedData, Transform zombieTransform)
    {
        int bulletDropEntity = world.NewEntity();

        world.GetPool<AmmoTag>().Add(bulletDropEntity);
        SetAmmoAmount(world, sharedData, bulletDropEntity);

        world.GetPool<ColliderComponent>().Add(bulletDropEntity);
        world.GetPool<ViewComponent>().Add(bulletDropEntity);
        world.GetPool<AmmoDropDisplayComponent>().Add(bulletDropEntity);

        SetAmmoDropPosition(world, bulletDropEntity, zombieTransform);
    }

    private void SetAmmoAmount(EcsWorld world, SharedData sharedData, int bulletDropEntity)
    {
        var ammoData = sharedData.StaticData.AmmoDropData;
        int amount = Random.Range(
            ammoData.MinimumDropValue,
            ammoData.MaximumDropValue + 1);

        world.GetPool<AmmoAmountComponent>().Add(bulletDropEntity).Value = amount;
    }

    private void SetAmmoDropPosition(EcsWorld world, int bulletDropEntity, Transform zombieTransform)
    {
        ref var dropPos = ref world.GetPool<AmmoPositionComponent>().Add(bulletDropEntity);
        Vector2 position = zombieTransform.position;
        float yOffset = zombieTransform.localScale.y / 2;

        dropPos.Value = new Vector2(
            position.x,
            position.y - yOffset);
    }

    private void ReturnZombieToPool(SharedData sharedData, int typeIndex, GameObject zombieObject)
    {
        sharedData.ZombiePools[typeIndex].Release(zombieObject);
    }
}