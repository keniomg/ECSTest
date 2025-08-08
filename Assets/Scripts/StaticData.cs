using UnityEngine;

[CreateAssetMenu(fileName = "StaticData", menuName = "ECS/StaticData")]
public class StaticData : ScriptableObject
{
    [field: SerializeField] public PlayerData PlayerData { get; private set; }
    [field: SerializeField] public WeaponData WeaponData { get; private set; }
    [field: SerializeField] public BulletPoolData BulletPoolData { get; private set; }
    [field: SerializeField] public BulletData BulletData { get; private set; }
    [field: SerializeField] public ZombiePoolData ZombiePoolData { get; private set; }
    [field: SerializeField] public ZombieData ZombieData { get; private set; }
    [field: SerializeField] public ZombieSpawnerData ZombieSpawnerData { get; private set; }
    [field: SerializeField] public AmmoDropPoolData AmmoDropPoolData { get; private set; }
    [field: SerializeField] public AmmoDropData AmmoDropData { get; private set; }
}
