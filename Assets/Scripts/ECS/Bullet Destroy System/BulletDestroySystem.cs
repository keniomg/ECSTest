using Leopotam.EcsLite;
using UnityEngine;

public class BulletDestroySystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<BulletDestroyEvent>().Inc<ViewComponent>().Inc<BulletTag>().End();

        foreach (var entity in filter)
        {
            ref ViewComponent view = ref world.GetPool<ViewComponent>().Get(entity);
            GameObject bulletObject = view.Object;
            systems.GetShared<SharedData>().BulletPool.Release(bulletObject);
            world.DelEntity(entity);
        }
    }
}
