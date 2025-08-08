using Leopotam.EcsLite;

public class AmmoPickupSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<CurrentAmmoComponent>().Inc<AmmoPickupEvent>().End();

        foreach (var entity in filter)
        {
            world.GetPool<CurrentAmmoComponent>().Get(entity).Value += world.GetPool<AmmoPickupEvent>().Get(entity).Value;
            world.GetPool<AmmoPickupEvent>().Del(entity);
        }

        EcsFilter ammoFilter = world.Filter<AmmoTag>().Inc<AmmoPickedUpEvent>().End();

        foreach (var entity in ammoFilter)
        {
            int playAudioEvent = world.NewEntity();
            world.GetPool<PlayAudioEvent>().Add(playAudioEvent).Clip = systems.GetShared<SharedData>().StaticData.AmmoDropData.DropCollectAudio;

            world.GetPool<AmmoPickedUpEvent>().Del(entity);
        }
    }
}