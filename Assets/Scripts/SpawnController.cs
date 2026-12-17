using System.Collections;
using UnityEngine;

public class SpawnController : MonoBehaviour
{
    [SerializeField] private Transform[] spawns;
    [SerializeField] private GameObject[] prefabs;
    [SerializeField] private ScoreCounter scoreCounter;

    private void Awake()
    {
        for(int i = 0; i < prefabs.Length; i++)
        {
            StartCoroutine(Tutorial(i));
        }
    }
    private IEnumerator Tutorial(int i)
    {
        yield return new WaitForSeconds(5.5f*i - i*i);
        var instanse = Instantiate(prefabs[i],spawns[i]);
        var present = instanse.GetComponent<Present>();
        present.Setup(scoreCounter);
        yield return new WaitForSeconds(i);
        if(i == prefabs.Length-1)
        {
            StartCoroutine(EndTutorial());
        }
    }
    private IEnumerator EndTutorial()
    {
        yield return new WaitForSeconds(5f);
        StartCoroutine(Endless());
    }
    private IEnumerator Endless()
    {
        bool play = true;
        while (play)
        {
            yield return new WaitForSeconds(Random.Range(0.5f, 4));
            int i = Random.Range(0, prefabs.Length);
            int k = Random.Range(0, spawns.Length-1);
            var instanse = Instantiate(prefabs[i], spawns[k]);
            var present = instanse.GetComponent<Present>();
            present.Setup(scoreCounter);
        }
    }
}
