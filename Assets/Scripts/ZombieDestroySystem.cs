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
            ref var view = ref world.GetPool<ViewComponent>().Get(entity);
            ref var zombieType = ref world.GetPool<ZombieTypeComponent>().Get(entity);

            if (sharedData.StaticData.ZombieData.DeathAudio != null)
            {
                int playAudioEvent = world.NewEntity();
                world.GetPool<PlayAudioEvent>().Add(playAudioEvent).Clip = sharedData.StaticData.ZombieData.DeathAudio;
            }

            int bulletDropEntity = world.NewEntity();

            world.GetPool<AmmoTag>().Add(bulletDropEntity);
            world.GetPool<AmmoAmountComponent>().Add(bulletDropEntity).Value =
                Random.Range(sharedData.StaticData.AmmoDropData.MinimumDropValue,
                            sharedData.StaticData.AmmoDropData.MaximumDropValue + 1);
            world.GetPool<ColliderComponent>().Add(bulletDropEntity);
            world.GetPool<ViewComponent>().Add(bulletDropEntity);
            world.GetPool<AmmoDropDisplayComponent>().Add(bulletDropEntity);

            ref var dropPos = ref world.GetPool<AmmoPositionComponent>().Add(bulletDropEntity);
            dropPos.Value = new Vector2(view.Object.transform.position.x,
                view.Object.transform.position.y - view.Object.transform.localScale.y / 2);

            sharedData.ZombiePools[zombieType.TypeIndex].Release(view.Object);

            view.Object = null;
            world.DelEntity(entity);
        }
    }
}
