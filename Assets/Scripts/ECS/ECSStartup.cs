using Leopotam.EcsLite;
using UnityEngine;

public class ECSStartup : MonoBehaviour
{
    [SerializeField] private SceneData _sceneData;
    [SerializeField] private StaticData _staticData;

    private EcsWorld _world;
    private EcsSystems _updateSystems;
    private EcsSystems _fixedUpdateSystems;

    private void Start()
    {
        var sharedData = new SharedData
        {
            StaticData = _staticData,
            SceneData = _sceneData,
            BulletPool = null,
            ZombiePools = null,
            AmmoDropPool = null
        };

        _world = new EcsWorld();
        _updateSystems = new EcsSystems(_world, sharedData);
        _fixedUpdateSystems = new EcsSystems(_world, sharedData);

        _updateSystems
            .Add(new CameraInitSystem())
            .Add(new PlayerInitSystem())
            .Add(new BulletPoolInitSystem())
            .Add(new ZombiePoolInitSystem())
            .Add(new AmmoDropPoolInitSystem())
            .Add(new ZombieSpawnerInitSystem())
            .Add(new AudioSystemInitSystem())
            .Add(new PlayerShootingSystem())
            .Add(new BulletSpawnSystem())
            .Add(new BulletDestroySystem())
            .Add(new ZombieSpawnerSystem())
            .Add(new ZombieDamageSystem())
            .Add(new ZombieDestroySystem())
            .Add(new ZombieHealthBarSystem())
            .Add(new ZombieAnimationSystem())
            .Add(new PlayerAnimationSystem())
            .Add(new AmmoGameOverSystem())
            .Add(new AmmoDropSpawnSystem())
            .Add(new AmmoPickupSystem())
            .Add(new AmmoDropDestroySystem())
            .Add(new PlayerAmmoDisplaySystem())
            .Add(new WorldAmmoDisplaySystem())
            .Add(new PlayerDestroySystem())
            .Add(new GameUIInitSystem())
            .Add(new GameOverSystem())
            .Add(new GameUISystem())
            .Add(new AudioSystem())
            .Add(new CameraFollowSystem())
            .Add(new ZombieInvincibilitySystem())
            .Add(new CollisionDetectionSystem())
            .Add(new CollisionResolutionSystem())
            .Init();

        _fixedUpdateSystems
            .Add(new PlayerMovementInputSystem())
            .Add(new PlayerShootingInputSystem())
            .Add(new PlayerMovementSystem())
            .Add(new ZombieMovementSystem())
            .Add(new BulletMovementSystem())
            .Init();
    }

    private void Update()
    {
        _updateSystems?.Run();
    }

    private void FixedUpdate()
    {
        _fixedUpdateSystems?.Run();
    }

    private void OnDestroy()
    {
        _updateSystems?.Destroy();
        _fixedUpdateSystems?.Destroy();
        _world?.Destroy();
    }
}