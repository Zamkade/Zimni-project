using System.Collections;
using UnityEngine;

public class Present : MonoBehaviour
{
    [SerializeField] private LayerMask player;
    [SerializeField] private Transform present;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Sprite cover;
    [SerializeField] private Sprite loot;
    [SerializeField] private int value;
    [SerializeField] private int baseValue;
    [SerializeField] private bool isBomb;
    [SerializeField] private AudioClip open;
    [SerializeField] private AudioClip pickUp;
    [SerializeField] private AudioClip explode;

    private ScoreCounter outScore;
    public void Setup(ScoreCounter script)
    {
        outScore = script;
    }
    private void Awake()
    {
        present.GetComponent<SpriteRenderer>().sprite = cover;
        if (isBomb)
        {
            StartCoroutine(Bomb());
        }
    }
    private void Update()
    {
        if(present.GetComponent<SpriteRenderer>().color == Color.gray)
        {
            if (isBomb)
            {
                SoundManager.instance.PlaySound(open, present);
                Destroy(gameObject);
            }
            else
            {
                Transform();
                present.GetComponent<SpriteRenderer>().color = Color.white;
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(Physics2D.OverlapCircle(present.position, 0.75f, player))
        {
            if (baseValue>0)
            {
                SoundManager.instance.PlaySound(pickUp,present);
            }
            else
            {
                SoundManager.instance.PlaySound(explode,present);
            }
            outScore.ChangeScore(baseValue);
            Destroy(gameObject);
        }
        else
        {
            if (baseValue < 0)
            {
                SoundManager.instance.PlaySound(pickUp, present);
            }
            else
            {
                SoundManager.instance.PlaySound(explode, present);
            }
            outScore.ChangeScore(0-baseValue);
            Destroy(gameObject);
        }
    }
    private void Transform()
    {
        SoundManager.instance.PlaySound(open, present);
        present.GetComponent<SpriteRenderer>().sprite = loot;
        baseValue = value;
        rb.linearVelocityY = 3;
    }
    private IEnumerator Bomb()
    {
        yield return new WaitForSeconds(1);
        StartCoroutine(Warning());
        yield return new WaitForSeconds(2);
        StartCoroutine(Warning());
        yield return new WaitForSeconds(2);
        Transform();
        yield return new WaitForSeconds(1f);
        StartCoroutine(Explode());
    }
    private IEnumerator Warning()
    {
        yield return new WaitForSeconds(1f);
        present.GetComponent<SpriteRenderer>().color = Color.red;
        yield return new WaitForSeconds(1f);
        present.GetComponent<SpriteRenderer>().color = Color.white;
    }
    private IEnumerator Explode()
    {
        Vector3 expand = present.localScale*10;
        present.GetComponent<Collider2D>().transform.localScale = expand;
        SoundManager.instance.PlaySound(explode, present);
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
