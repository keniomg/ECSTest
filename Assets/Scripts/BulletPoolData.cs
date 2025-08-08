using UnityEngine;

[CreateAssetMenu(fileName = "BulletPoolData", menuName = "ECS/BulletPoolData")]
public class BulletPoolData : ScriptableObject
{
    [field: SerializeField] public GameObject BulletPrefab { get; private set; }
    [field: SerializeField] public float BulletLifetime { get; private set; }
    [field: SerializeField] public int BulletPoolSize { get; private set; }
}
