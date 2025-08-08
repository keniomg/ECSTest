using UnityEngine;

[CreateAssetMenu(fileName = "ZombieData", menuName = "ECS/ZombieData")]
public class ZombieData : ScriptableObject
{
    [field: SerializeField] public AudioClip DeathAudio { get; private set; }
}
