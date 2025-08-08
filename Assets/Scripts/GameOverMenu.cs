using UnityEngine;
using UnityEngine.UI;

public class GameOverMenu : MonoBehaviour
{
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _quitButton;

    public Button RestartButton => _restartButton;
    public Button QuitButton => _quitButton;
}