using TMPro;
using UnityEngine;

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
    }
    private void UpdateUI()
    {
        scoreOut.text = $"Score: {score}";
    }
}
