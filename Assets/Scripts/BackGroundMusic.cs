using System.Collections;
using UnityEngine;

public class BackGroundMusic : MonoBehaviour
{
    [SerializeField] private AudioClip[] audioClips;
    [SerializeField] private Transform position;
    private void Awake()
    {
        StartCoroutine(PlayMusic());
    }
    private IEnumerator PlayMusic()
    {
        yield return new WaitForSeconds(1);
        for (int i = 0; i < audioClips.Length; i++)
        {
            if(SoundManager.instance == null)
            {
                Debug.Log("TFYM null");
            }
            SoundManager.instance.PlayMusic(audioClips[i],position);
            yield return new WaitForSeconds(audioClips[i].length);
        }
        StartCoroutine(PlayMusic());
    }
}
