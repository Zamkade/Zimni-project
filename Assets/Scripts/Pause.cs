using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    [SerializeField] private Button toPause;
    [SerializeField] private GameObject scripts;
    [SerializeField] private GameObject panel;
    private bool isPaused;
    private void Awake()
    {
        toPause.onClick.AddListener(PauseGame);
    }
    private void PauseGame()
    {
        if (isPaused)
        {
            isPaused = false;
            Time.timeScale = 1;
            scripts.SetActive(true);
            panel.SetActive(false);
        }
        else
        {
            isPaused = true;
            Time.timeScale = 0;
            scripts.SetActive(false);
            panel.SetActive(true);
        }
    }
}
