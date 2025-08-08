using Leopotam.EcsLite;

public class AmmoDropDestroySystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<AmmoDestroyComponent>().Inc<ViewComponent>().End();

        foreach (var entity in filter)
        {
            systems.GetShared<SharedData>().AmmoDropPool.Release(world.GetPool<ViewComponent>().Get(entity).Object);
            world.DelEntity(entity);
        }
    }
}
