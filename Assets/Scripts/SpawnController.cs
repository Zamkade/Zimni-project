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
        yield return new WaitForSeconds(10f);
        Endless();
    }
    private void Endless()
    {
        Debug.Log("Endless Mode");
    }
}
