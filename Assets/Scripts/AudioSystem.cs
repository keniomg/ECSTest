using Leopotam.EcsLite;

public class AudioSystem : IEcsRunSystem
{
    public void Run(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();

        int audioPlayerEntity = world.Filter<AudioPlayerTag>().Inc<AudioSourceComponent>().End().GetRawEntities()[0];

        ref AudioSourceComponent audioSource = ref world.GetPool<AudioSourceComponent>().Get(audioPlayerEntity);

        EcsFilter audioEvents = world.Filter<PlayAudioEvent>().End();

        foreach (int eventEntity in audioEvents)
        {
            ref PlayAudioEvent evt = ref world.GetPool<PlayAudioEvent>().Get(eventEntity);
            audioSource.Source.PlayOneShot(evt.Clip);

            world.DelEntity(eventEntity);
        }
    }
}
