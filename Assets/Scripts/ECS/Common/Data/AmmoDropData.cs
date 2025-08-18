using UnityEngine;

[CreateAssetMenu(fileName = "AmmoDropData", menuName = "ECS/AmmoDropData")]
public class AmmoDropData : ScriptableObject
{
    [field: SerializeField] public AudioClip DropCollectAudio { get; private set; }
    [field: SerializeField] public int MinimumDropValue { get; private set; }
    [field: SerializeField] public int MaximumDropValue { get; private set; }
}
