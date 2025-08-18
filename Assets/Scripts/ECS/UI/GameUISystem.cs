using Leopotam.EcsLite;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUISystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();

        foreach (int uiEntity in world.Filter<GameUIComponent>().End())
        {
            ref var ui = ref world.GetPool<GameUIComponent>().Get(uiEntity);

            var showMenuFilter = world.Filter<ShowGameOverMenuEvent>().End();

            if (showMenuFilter.GetEntitiesCount() > 0)
            {
                ui.GameOverMenu.gameObject.SetActive(true);
                world.DelEntity(showMenuFilter.GetRawEntities()[0]);
            }
        }

        var restartFilter = world.Filter<RestartGameEvent>().End();

        if (restartFilter.GetEntitiesCount() > 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            world.DelEntity(restartFilter.GetRawEntities()[0]);
            Time.timeScale = 1;
        }

        var quitFilter = world.Filter<QuitGameEvent>().End();

        if (quitFilter.GetEntitiesCount() > 0)
        {
            Application.Quit();
            world.DelEntity(quitFilter.GetRawEntities()[0]);
        }
    }
}
