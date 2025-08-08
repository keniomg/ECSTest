using Leopotam.EcsLite;

public class PlayerAnimationSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<PlayerTag>()
            .Inc<AnimatorComponent>()
            .Inc<PlayerHorizontalMovementInputComponent>()
            .Inc<PlayerShootInputComponent>()
            .End();

        foreach (int entity in filter)
        {
            ref AnimatorComponent animator = ref world.GetPool<AnimatorComponent>().Get(entity);
            ref PlayerHorizontalMovementInputComponent movement = ref world.GetPool<PlayerHorizontalMovementInputComponent>().Get(entity);
            ref PlayerShootInputComponent shooting = ref world.GetPool<PlayerShootInputComponent>().Get(entity);
            ref PlayerAnimationState state = ref world.GetPool<PlayerAnimationState>().Get(entity);

            PlayerAnimationState.State newState;

            if (movement.Horizontal != 0)
            {
                newState = shooting.IsShooting ?
                    PlayerAnimationState.State.ShootRun :
                    PlayerAnimationState.State.Run;
            }
            else
            {
                newState = shooting.IsShooting ?
                    PlayerAnimationState.State.ShootIdle :
                    PlayerAnimationState.State.Idle;
            }

            if (state.CurrentState != newState)
            {
                state.CurrentState = newState;
                animator.Value.Play(newState.ToString());
            }
        }
    }
}
