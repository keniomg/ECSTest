using UnityEngine;

[CreateAssetMenu(fileName = "BulletData", menuName = "ECS/BulletData")]
public class BulletData : ScriptableObject
{
    [field: SerializeField] public int BulletDamage { get; private set; }
    [field: SerializeField] public float BulletSpeed { get; private set; }
}
