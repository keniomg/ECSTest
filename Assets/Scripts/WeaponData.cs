using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "ECS/WeaponData")]
public class WeaponData : ScriptableObject
{
    [field: SerializeField] public float Cooldown { get; private set; }
}
