using Leopotam.EcsLite;
using UnityEngine;

public class CameraInitSystem : IEcsInitSystem
{
    public void Init(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        GameObject cameraObject = Camera.main.gameObject;

        int cameraEntity = world.NewEntity();
        world.GetPool<CameraTag>().Add(cameraEntity);
        world.GetPool<ViewComponent>().Add(cameraEntity).Object = cameraObject;
    }
}
