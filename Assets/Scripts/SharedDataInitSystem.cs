using Leopotam.EcsLite;

public class SharedDataInitSystem : IEcsInitSystem
{
    private readonly StaticData _staticData;
    private readonly SceneData _sceneData;

    public SharedDataInitSystem(StaticData staticData, SceneData sceneData)
    {
        _staticData = staticData;
        _sceneData = sceneData;
    }

    public void Init(IEcsSystems systems)
    {
        SharedData sharedData = new();

        sharedData.BulletPool = null;
        sharedData.ZombiePools = null;
        sharedData.AmmoDropPool = null;
        sharedData.StaticData = _staticData;
        sharedData.SceneData = _sceneData;
    }
}