using UnityEngine;
using TMPro;

public class UIBinder : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI livesText;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.coinText = coinText;
            GameManager.Instance.livesText = livesText;
        }
    }
}
