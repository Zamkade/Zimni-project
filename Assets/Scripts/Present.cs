using UnityEngine;

public class Present : MonoBehaviour
{
    [SerializeField] private ScoreCounter outScore;
    [SerializeField] private LayerMask player;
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
        if(Physics2D.OverlapCircle(present.position, 0.75f, player))
        {
            outScore.ChangeScore(baseValue);
            Destroy(gameObject);
        }
        else
        {
            outScore.ChangeScore(0-baseValue);
            Destroy(gameObject);
        }
    }
    private void Transform()
    {
        present.GetComponent<SpriteRenderer>().sprite = loot;
        baseValue = value;
        rb.linearVelocityY = 3;
    }
}
