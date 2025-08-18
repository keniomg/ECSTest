using Leopotam.EcsLite;
using UnityEngine;

public class GameOverSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();

        foreach (int entity in world.Filter<PlayerKilledEvent>().End())
        {
            int stateEntity = world.NewEntity();
            ref var state = ref world.GetPool<GameStateComponent>().Add(stateEntity);
            state.IsGameOver = true;
            Time.timeScale = 0;

            int uiEvent = world.NewEntity();
            world.GetPool<ShowGameOverMenuEvent>().Add(uiEvent);

            world.DelEntity(entity);
        }
    }
}
