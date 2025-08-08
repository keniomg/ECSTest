using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "ECS/PlayerData")]
public class PlayerData : ScriptableObject
{
    [field: SerializeField] public AudioClip ZombieCollisionAudio { get; private set; }
    [field: SerializeField] public int MaximumAmmoAmount { get; private set; }
    [field: SerializeField] public GameObject PlayerPrefab { get; private set; }
    [field: SerializeField] public float PlayerSpeed { get; private set; }
    [field: SerializeField] public KeyCode ShootKey { get; private set; }
}
