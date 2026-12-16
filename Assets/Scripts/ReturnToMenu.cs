using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ReturnToMenu : MonoBehaviour
{
    [SerializeField] private Button returnButton;

    private void Awake()
    {
        returnButton.onClick.AddListener(Return);
    }
    private void Return()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
