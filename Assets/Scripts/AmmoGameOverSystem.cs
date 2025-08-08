using Leopotam.EcsLite;

public class AmmoGameOverSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<CurrentAmmoComponent>().Inc<PlayerTag>().End();

        foreach (var entity in filter)
        {
            if (world.GetPool<CurrentAmmoComponent>().Get(entity).Value <= 0 &&
                    world.GetPool<PlayerDestroyEvent>().Has(entity) == false)
            {
                world.GetPool<PlayerDestroyEvent>().Add(entity);
            }
        }
    }
}