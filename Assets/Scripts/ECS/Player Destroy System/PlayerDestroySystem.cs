using Leopotam.EcsLite;
using UnityEngine;

public class PlayerDestroySystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<PlayerTag>().Inc<PlayerDestroyEvent>().Inc<ViewComponent>().End();

        foreach (var entity in filter)
        {
            world.DelEntity(entity);

            int playerKilledEventEntity = world.NewEntity();
            world.GetPool<PlayerKilledEvent>().Add(playerKilledEventEntity);

            int playAudioEvent = world.NewEntity();
            world.GetPool<PlayAudioEvent>().Add(playAudioEvent).Clip = 
                systems.GetShared<SharedData>().StaticData.PlayerData.ZombieCollisionAudio;
        }
    }
}
