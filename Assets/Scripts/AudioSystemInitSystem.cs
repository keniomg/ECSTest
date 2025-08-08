using Leopotam.EcsLite;
using UnityEngine;

public class AudioSystemInitSystem : IEcsInitSystem
{
    public void Init(IEcsSystems systems)
    {
        EcsWorld world = systems.GetWorld();
        int audioEntity = world.NewEntity();

        AudioSource audioSource = systems.GetShared<SharedData>().SceneData.AudioSource;
        world.GetPool<AudioPlayerTag>().Add(audioEntity);
        world.GetPool<ViewComponent>().Add(audioEntity).Object = audioSource.gameObject;
        world.GetPool<AudioSourceComponent>().Add(audioEntity).Source = audioSource;
    }
}
