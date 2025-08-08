using Leopotam.EcsLite;
using UnityEngine;

public class CameraFollowSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();

        var playerFilter = world.Filter<PlayerTag>().Inc<ViewComponent>().End();

        if (playerFilter.GetEntitiesCount() == 0) 
            return;

        var cameraFilter = world.Filter<CameraTag>().Inc<ViewComponent>().End();

        if (cameraFilter.GetEntitiesCount() == 0) 
            return;

        int playerEntity = playerFilter.GetRawEntities()[0];
        int cameraEntity = cameraFilter.GetRawEntities()[0];

        Vector2 playerPos = world.GetPool<ViewComponent>().Get(playerEntity).Object.transform.position;
        GameObject cameraObject = world.GetPool<ViewComponent>().Get(cameraEntity).Object;

        cameraObject.transform.position = new(playerPos.x, playerPos.y, cameraObject.transform.position.z);
    }
}
