using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreOut;
    [SerializeField] private int quota;
    private int score;

    private void Awake()
    {
        UpdateUI();
    }
    public void ChangeScore(int change)
    {
        score += change ;
        UpdateUI();
        if(score >= quota)
        {
            SceneManager.LoadScene(2);
        }
    }
    private void UpdateUI()
    {
        scoreOut.text = $"Score: {score}/{quota}";
    }
}
