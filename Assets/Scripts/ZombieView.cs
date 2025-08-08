using Leopotam.EcsLite;
using UnityEngine;

public class ZombieView : MonoBehaviour
{
    [SerializeField] private int _zombieSpeed;
    [SerializeField] private int _zombieHealth;

    public int ZombieSpeed => _zombieSpeed;
    public int ZombieHealth => _zombieHealth;
}