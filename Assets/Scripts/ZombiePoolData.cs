using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ZombiePoolData", menuName = "ECS/ZombiePoolData")]
public class ZombiePoolData : ScriptableObject
{
    [field: SerializeField] public List<GameObject> Prefabs { get; private set; }
    [field: SerializeField] public int ZombiePoolSize { get; private set; }
}
