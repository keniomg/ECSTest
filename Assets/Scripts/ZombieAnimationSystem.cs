using Leopotam.EcsLite;

public class ZombieAnimationSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        EcsFilter filter = world.Filter<ZombieTag>()
            .Inc<AnimatorComponent>()
            .End();

        foreach (int entity in filter)
        {
            ref AnimatorComponent animator = ref world.GetPool<AnimatorComponent>().Get(entity);
            ref ZombieAnimationState state = ref world.GetPool<ZombieAnimationState>().Get(entity);

            if (state.CurrentState != ZombieAnimationState.State.Run)
            {
                state.CurrentState = ZombieAnimationState.State.Run;
                animator.Value.Play("Run");
            }
        }
    }
}
