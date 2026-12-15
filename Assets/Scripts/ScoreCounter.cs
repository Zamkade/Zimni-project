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
        if (score < 0)
        {
            Debug.Log("Loose");
        }
        else if(score > 1000)
        {
            Debug.Log("Win");
        }
    }
    private void UpdateUI()
    {
        scoreOut.text = $"Score: {score}";
    }
}
