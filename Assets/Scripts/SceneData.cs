using System.Collections.Generic;
using UnityEngine;

public class SceneData : MonoBehaviour
{
    [SerializeField] private Transform _playerSpawnPoint;
    [SerializeField] private List<Transform> _zombieSpawnPoints;
    [SerializeField] private AmmoDisplayView _displayView;
    [SerializeField] private Camera _camera;
    [SerializeField] private GameOverMenu _gameOverMenu;
    [SerializeField] private AudioSource _audioSource;

    public AmmoDisplayView AmmoDisplayView {get; private set; }
    public Transform PlayerSpawnPoint { get; private set; }
    public List<Transform> ZombieSpawnPoints { get; private set; }
    public Camera Camera {get; private set; }
    public GameOverMenu GameOverMenu {get; private set; }
    public AudioSource AudioSource {get; private set; }

    private void Start()
    {
        AmmoDisplayView = _displayView;
        PlayerSpawnPoint = _playerSpawnPoint;
        ZombieSpawnPoints = _zombieSpawnPoints;
        Camera = _camera;
        GameOverMenu = _gameOverMenu;
        AudioSource = _audioSource;
    }
}