using UnityEngine;

[CreateAssetMenu(fileName = "ZombieSpawnerData", menuName = "ECS/ZombieSpawnerData")]
public class ZombieSpawnerData : ScriptableObject
{
    [field: SerializeField] public float MinimumSpawnDelay { get; private set; }
    [field: SerializeField] public float MaximumSpawnDelay { get; private set; }
}
