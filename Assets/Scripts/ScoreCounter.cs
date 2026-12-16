using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreOut;
    private int score;

    private void Awake()
    {
        UpdateUI();
    }
    public void ChangeScore(int change)
    {
        score += change ;
        UpdateUI();
        if(score >= 1000)
        {
            SceneManager.LoadScene(2);
        }
    }
    private void UpdateUI()
    {
        scoreOut.text = $"Score: {score}";
    }
}
