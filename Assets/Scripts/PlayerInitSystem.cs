using Leopotam.EcsLite;
using UnityEngine;

public class PlayerInitSystem : IEcsInitSystem
{
    public void Init(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        int playerEntity = world.NewEntity();
        PlayerData playerData = systems.GetShared<SharedData>().StaticData.PlayerData;

        var audioSource = playerData.PlayerPrefab.GetComponent<AudioSource>();
        GameObject playerObject = Object.Instantiate(playerData.PlayerPrefab);
        playerObject.transform.position = systems.GetShared<SharedData>().SceneData.PlayerSpawnPoint.position;
        EntityView playerEntityView = playerObject.GetComponent<EntityView>();
        AmmoDisplayView ammoDisplayView = systems.GetShared<SharedData>().SceneData.AmmoDisplayView;
        var collider = playerObject.GetComponent<Collider2D>();

        world.GetPool<ColliderComponent>().Add(playerEntity).Value = collider;
        world.GetPool<PlayerTag>().Add(playerEntity);
        world.GetPool<PlayerHorizontalMovementInputComponent>().Add(playerEntity);
        world.GetPool<ViewComponent>().Add(playerEntity).Object = playerObject;
        world.GetPool<ShootTransformComponent>().Add(playerEntity).Value = playerObject.GetComponentInChildren<ShootTransform>().transform;
        world.GetPool<PlayerShootInputComponent>().Add(playerEntity);
        world.GetPool<Rigidbody2DComponent>().Add(playerEntity).Rigidbody = playerObject.TryGetComponent(out Rigidbody2D rigidbody2D) ? rigidbody2D : null;
        world.GetPool<HorizontalSpeedComponent>().Add(playerEntity).Value = playerData.PlayerSpeed;
        world.GetPool<ShootKeyCodeComponent>().Add(playerEntity).ShootKey = playerData.ShootKey;
        world.GetPool<TimerBaseComponent>().Add(playerEntity).Value = systems.GetShared<SharedData>().StaticData.WeaponData.Cooldown;
        world.GetPool<TimerLeftComponent>().Add(playerEntity).Value = 0;
        world.GetPool<AnimatorComponent>().Add(playerEntity).Value = playerObject.TryGetComponent(out Animator animator) ? animator : null;
        world.GetPool<PlayerAnimationState>().Add(playerEntity).CurrentState = PlayerAnimationState.State.Idle;
        world.GetPool<AudioSourceComponent>().Add(playerEntity).Source = audioSource;
        world.GetPool<AmmoDisplayComponent>().Add(playerEntity).Text = ammoDisplayView.Text;
        world.GetPool<CurrentAmmoComponent>().Add(playerEntity).Value = playerData.MaximumAmmoAmount;
        world.GetPool<PlayerDirectionXComponent>().Add(playerEntity);

        playerEntityView.Init(world, playerEntity);
    }
}
