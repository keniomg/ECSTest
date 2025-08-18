using Leopotam.EcsLite;

public class GameUIInitSystem : IEcsInitSystem
{
    public void Init(IEcsSystems systems)
    {
        var world = systems.GetWorld();
        var sceneData = systems.GetShared<SharedData>().SceneData;

        int uiEntity = world.NewEntity();
        ref var ui = ref world.GetPool<GameUIComponent>().Add(uiEntity);

        ui.GameOverMenu = sceneData.GameOverMenu;
        ui.RestartButton = ui.GameOverMenu.RestartButton;
        ui.QuitButton = ui.GameOverMenu.QuitButton;

        ui.RestartButton.onClick.AddListener(() =>
        {
            int eventEntity = world.NewEntity();
            world.GetPool<RestartGameEvent>().Add(eventEntity);
        });

        ui.QuitButton.onClick.AddListener(() =>
        {
            int eventEntity = world.NewEntity();
            world.GetPool<QuitGameEvent>().Add(eventEntity);
        });
    }
}