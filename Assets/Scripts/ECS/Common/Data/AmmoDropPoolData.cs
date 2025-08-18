using UnityEngine;

[CreateAssetMenu(fileName = "AmmoDropPoolData", menuName = "ECS/AmmoDropPoolData")]
public class AmmoDropPoolData : ScriptableObject
{
    [field: SerializeField] public GameObject AmmoDropPrefab { get; private set; }
    [field: SerializeField] public int AmmoDropPoolSize { get; private set; }
}
