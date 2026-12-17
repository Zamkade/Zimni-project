using UnityEngine;
using UnityEngine.UI;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [SerializeField] private AudioSource audioSourceObject;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider effectsSlider;
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    public void PlaySound(AudioClip sound, Transform spawnTransform)
    {
        AudioSource audioSource = Instantiate(audioSourceObject,spawnTransform.position, Quaternion.identity);
        audioSource.clip = sound;
        audioSource.volume = masterSlider.value*effectsSlider.value;
        audioSource.Play();
        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject,clipLength);
    }
    public void PlayMusic(AudioClip sound, Transform spawnTransform)
    {
        AudioSource audioSource = Instantiate(audioSourceObject, spawnTransform.position, Quaternion.identity);
        audioSource.clip = sound;
        audioSource.volume = masterSlider.value * musicSlider.value;
        audioSource.Play();
        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }
}
