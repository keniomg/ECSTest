using Leopotam.EcsLite;

public class ZombieSpawnerInitSystem : IEcsInitSystem
{
    public void Init(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        int spawnerEntity = world.NewEntity();

        world.GetPool<ZombieSpawnerTag>().Add(spawnerEntity);
        world.GetPool<RandomTimerMinimumComponent>().Add(spawnerEntity).Value = systems.GetShared<SharedData>().StaticData.ZombieSpawnerData.MinimumSpawnDelay;
        world.GetPool<RandomTimerMaximumComponent>().Add(spawnerEntity).Value = systems.GetShared<SharedData>().StaticData.ZombieSpawnerData.MaximumSpawnDelay;
        world.GetPool<TimerBaseComponent>().Add(spawnerEntity);
        world.GetPool<TimerLeftComponent>().Add(spawnerEntity);
        world.GetPool<SpawnPointsComponent>().Add(spawnerEntity).Values = systems.GetShared<SharedData>().SceneData.ZombieSpawnPoints;
    }
}
