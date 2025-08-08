using Leopotam.EcsLite;
using System.Collections.Generic;
using UnityEngine;

public class ZombieSpawnerSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        SharedData sharedData = systems.GetShared<SharedData>();
        EcsFilter filter = world.Filter<ZombieSpawnerTag>().End();

        foreach (var spawnerEntity in filter)
        {
            ref var timerMinimum = ref world.GetPool<RandomTimerMinimumComponent>().Get(spawnerEntity);
            ref var timerMaximum = ref world.GetPool<RandomTimerMaximumComponent>().Get(spawnerEntity);
            ref var timerBase = ref world.GetPool<TimerBaseComponent>().Get(spawnerEntity);
            ref var timerLeft = ref world.GetPool<TimerLeftComponent>().Get(spawnerEntity);

            if (timerLeft.Value <= 0)
            {
                SpawnRandomZombie(systems, sharedData, spawnerEntity);
                timerBase.Value = Random.Range(timerMinimum.Value, timerMaximum.Value);
                timerLeft.Value = timerBase.Value;
            }

            timerLeft.Value -= Time.deltaTime;
        }
    }

    private void SpawnRandomZombie(IEcsSystems systems, SharedData sharedData, int spawnerEntity)
    {
        int randomPoolIndex = Random.Range(0, sharedData.ZombiePools.Count);
        var zombiePool = sharedData.ZombiePools[randomPoolIndex];

        GameObject zombieObject = zombiePool.Get();
        InitializeZombie(systems, zombieObject, spawnerEntity);
    }

    private void InitializeZombie(IEcsSystems systems, GameObject zombieObject, int spawnerEntity)
    {
        EcsWorld world = systems.GetWorld();
        int zombieEntity = world.NewEntity();
        world.GetPool<ZombieTypeComponent>().Add(zombieEntity).TypeIndex =
            Random.Range(0, systems.GetShared<SharedData>().ZombiePools.Count);
        ZombieView zombieView = zombieObject.GetComponent<ZombieView>();

        if (zombieObject.TryGetComponent<EntityView>(out var entityView) == false)
            entityView = zombieObject.AddComponent<EntityView>();

        entityView.Init(world, zombieEntity);

        world.GetPool<SpawnInvincibleComponent>().Add(zombieEntity).Timer = 0.5f;
        world.GetPool<ColliderComponent>().Add(zombieEntity).Value = zombieObject.GetComponent<Collider2D>();
        world.GetPool<ZombieTag>().Add(zombieEntity);
        world.GetPool<ViewComponent>().Add(zombieEntity).Object = zombieObject;
        world.GetPool<ZombieAnimationState>().Add(zombieEntity).CurrentState = ZombieAnimationState.State.Run;

        world.GetPool<CurrentHealthComponent>().Add(zombieEntity).Value = zombieView.ZombieHealth;
        world.GetPool<MaximumHealthComponent>().Add(zombieEntity).Value = zombieView.ZombieHealth;
        world.GetPool<SpeedComponent>().Add(zombieEntity).Value = zombieView.ZombieSpeed;

        var healthBarView = zombieObject.GetComponentInChildren<HealthBarView>();
        healthBarView.Slider.maxValue = zombieView.ZombieHealth;
        healthBarView.Slider.value = zombieView.ZombieHealth;

        ref var healthBar = ref world.GetPool<HealthBarComponent>().Add(zombieEntity);
        healthBar.Slider = healthBarView.Slider;

        ref var spawnPoints = ref world.GetPool<SpawnPointsComponent>().Get(spawnerEntity);
        zombieObject.transform.position = GetRandomSpawnPoint(spawnPoints.Values);

        world.GetPool<AnimatorComponent>().Add(zombieEntity).Value =
            zombieObject.TryGetComponent(out Animator animator) ? animator : null;
    }

    private Vector2 GetRandomSpawnPoint(List<Transform> spawnPoints) =>
        spawnPoints[Random.Range(0, spawnPoints.Count)].position;
}