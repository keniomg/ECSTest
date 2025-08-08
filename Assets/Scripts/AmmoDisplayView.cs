using UnityEngine;
using TMPro;

public class AmmoDisplayView : MonoBehaviour 
{
    public TextMeshProUGUI Text { get; private set; }

    private void Awake()
    {
        if (Text == null)
        {
            Text = GetComponentInChildren<TextMeshProUGUI>();
        }
    }
}
