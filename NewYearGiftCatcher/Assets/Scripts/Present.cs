using UnityEngine;

public class Present : MonoBehaviour
{
    [SerializeField] private ScoreCounter outScore;
    [SerializeField] private LayerMask floor;
    [SerializeField] private Transform present;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Sprite cover;
    [SerializeField] private Sprite loot;
    [SerializeField] private int value;

    private int baseValue = 1;

    private void Awake()
    {
        present.GetComponent<SpriteRenderer>().sprite = cover;
    }
    private void Update()
    {
        if(present.GetComponent<SpriteRenderer>().color == Color.gray)
        {
            Transform();
            present.GetComponent <SpriteRenderer>().color = Color.white;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        outScore.ChangeScore(baseValue);
        Destroy(gameObject);
    }
    private void Transform()
    {
        present.GetComponent<SpriteRenderer>().sprite = loot;
        baseValue = value;
        rb.linearVelocityY = 3;
    }
}
